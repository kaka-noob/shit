using BasicInf;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Userinterface;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.View;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PublicDate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using static PublicDate.Date;

namespace InnkrDiagPortal.ViewModel
{
    public partial class UpdateVM : ObservableObject
    {
        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<UpdateVM> _instance =
            new Lazy<UpdateVM>(() => new UpdateVM());

        // 2. 公共静态访问点
        public static UpdateVM Instance => _instance.Value;

        private OpenFileDialog ofdSelectFile;
        public  UInt32 l_u_FileSize = 0;
        public  UInt32 FileSendCrc = 0;
        public  string FirmwareCRC_Str = "";
        public  byte UpdataDeviceId = 0;
        private Name l_u_Inf = new Name();
        public  bool IsUpdate = false;//0表示未在刷新状态

        public  Dialog updateDialog = null;
        public Dialog updateConfigDialog = null;

        public uint ConfigureUpdatePercent_gdu16 = 0;
        public uint ConfigureMsgSuccessCount_gdu16 = 0;


        public String openedJsonPath;

        public FileStream UpdateFilesStream;

        [ObservableProperty]
        public uint l_u_UpdatePercent = 0;

        [ObservableProperty]
        private String txtFirmwarePathText="";


        private string btnUpdateContent = "Update";
        public string BtnUpdateContent
        {
            get => btnUpdateContent;
            set
            {
                if (SetProperty(ref btnUpdateContent, value))
                {
                    // 只有当值确实改变时才执行
                    UpdateDialogVisibility = value.Equals("Update") ? Visibility.Visible : Visibility.Hidden;
                }
            }
        }

        [ObservableProperty]
        private ObservableCollection<string> cobDeviceItems = new();

        [ObservableProperty]
        private int cobDeviceSelectedIndex = 0;

        [ObservableProperty]
        private String cobDeviceSelectedItem = "Controller";

        private String txtReminderWriteToDeviceText = "";
        public String TxtReminderWriteToDeviceText
        {
            get => txtReminderWriteToDeviceText;
            set
            {
                if (SetProperty(ref txtReminderWriteToDeviceText, value))
                {
                    // 只有当值确实改变时才执行
                    UpdateConfigDialogVisibility = value.Equals("...Configure File is Updating") ? Visibility.Hidden : Visibility.Visible;
                }
            }
        }

        

        [ObservableProperty]
        private String labTransmitPctContent = "Update Progress:0%";

        [ObservableProperty]
        private String labLeftTimeContent = "Updated Status";

        [ObservableProperty]
        private double configProgressBarValue = 0;

        [ObservableProperty]
        private Visibility updateDialogVisibility = Visibility.Visible;
        [ObservableProperty]
        private Visibility updateConfigDialogVisibility = Visibility.Visible;
        


        [RelayCommand]
        public void Path(){
            var GlobalService = GlobalAppService.Instance;
            ofdSelectFile = new OpenFileDialog();
            ofdSelectFile.Title = "Open File";
            ofdSelectFile.Filter = "UpdataFile (.bin)|*.bin";
            ofdSelectFile.RestoreDirectory = true;
            if (true == ofdSelectFile.ShowDialog())//todo
            {
                TxtFirmwarePathText = System.IO.Path.GetFileName(ofdSelectFile.SafeFileName);
                string StrFileUpdataPath = System.IO.Path.GetFullPath(ofdSelectFile.FileName);
                ArrayList al = new ArrayList();


                FileStream fs = File.OpenRead(StrFileUpdataPath);
                l_u_FileSize = (UInt32)fs.Length;
                for (UInt32 i = 0; i < l_u_FileSize; ++i)
                {
                    al.Add(Convert.ToByte(fs.ReadByte()));
                }
                byte[] array = (byte[])al.ToArray(typeof(byte));
                FileSendCrc = Functions.CRC32(array, 0, (UInt32)l_u_FileSize);

                byte[] FirmwareCRC_Arr = new byte[10];
                FirmwareCRC_Arr[1] = (byte)(FileSendCrc & 0xFF);
                FirmwareCRC_Arr[2] = (byte)((FileSendCrc >> 8) & 0xFF);
                FirmwareCRC_Arr[3] = (byte)((FileSendCrc >> 16) & 0xFF);
                FirmwareCRC_Arr[4] = (byte)((FileSendCrc >> 24) & 0xFF);

                FirmwareCRC_Str = Functions.ToHexString(FirmwareCRC_Arr, 4, 1)
                                + Functions.ToHexString(FirmwareCRC_Arr, 3, 1)
                                + Functions.ToHexString(FirmwareCRC_Arr, 2, 1)
                                + Functions.ToHexString(FirmwareCRC_Arr, 1, 1) + "\r\n";
                DevLogger.Log("Read Firmware Success \r\nFirmware CRC: 0x" + FirmwareCRC_Str);
            }
        
        }
        [RelayCommand]

        public void Update()
        {
            var GlobalService = GlobalAppService.Instance;
            if (string.Empty == CobDeviceSelectedItem)
            {
                System.Windows.MessageBox.Show("Device Name is empty!", "Device");
            }
            else if (string.Empty == GlobalService.CobSerialPortText)
            {
                System.Windows.MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (string.Empty == TxtFirmwarePathText)
            {
                System.Windows.MessageBox.Show("Update File is empty!", "Files");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                System.Windows.MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                if ("Update" == BtnUpdateContent as string)
                {
                    //UpdataDeviceId = byte.Parse(CobDevice.Text, System.Globalization.NumberStyles.HexNumber);
                    UpdataDeviceId = l_u_Inf.l_u_StrDeviceNameCode[CobDeviceSelectedIndex];

                    string StrFileUpdataPath = System.IO.Path.GetFullPath(ofdSelectFile.FileName);
                    DevLogger.Log(StrFileUpdataPath);

                    UpdateFilesStream = new FileStream(StrFileUpdataPath, FileMode.Open, FileAccess.Read);// File.OpenRead(StrFileUpdataPath);
                    //DevLogger.Log(UpdateFilesStream);

          

                    GlobalService.l_u_UpageIndex = 0;
                    BtnUpdateContent = "Stop";


                    IsUpdate = true;

                    updateDialog = Dialog.Show(new UpdateDialog()); 

                    GlobalService.l_n_SendStep = Upgrade.SWakeUp;
                    GlobalService.l_u_UpdateStatus = 1;
                    GlobalService.l_u_CommandPercent = 0;
                    GlobalService.l_u_TransmitPercent = 0;
                    L_u_UpdatePercent = 0;
                }
                else
                {
                    GlobalService.l_u_UpageIndex = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                    UpdateFilesStream.Close();
                    BtnUpdateContent = "Update";
                    //l_n_SendStep = Date.Upgrade.SNone;
                    DevLogger.Log("\r\n" + "Update failed, the process has Stopped\r\n");

                    IsUpdate = false;
                }
            }
        }
        [RelayCommand]
        public void WriteToDevice(){
            var GlobalService = GlobalAppService.Instance;

            GlobalService.Is_Json_WriteToECO_SendStart = true;
            byte[] l_b_PloadData;

            ConfigureMsgSuccessCount_gdu16 = 0;
            ConfigProgressBarValue = 0;
            if (string.Empty == GlobalService.CobSerialPortText)
            {
                System.Windows.MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                System.Windows.MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {

                TxtReminderWriteToDeviceText = "Configure File is Updating...";

                updateConfigDialog = Dialog.Show(new UpdateConfigDialog());
                try
                {
                    //var selectedItems = DataGridItems.Where(item => item.IsWriteSelected).ToList();
                    var selectedItems = FileUtil.Instance.DataGridItems.Where(item => item.IsWriteSelected).ToList();

                    GlobalService.CountSentMSG = selectedItems.Count;//计算需要发送的数据量，在接收时统计

                    // 显示选中的项
                    if (selectedItems.Count > 0)
                    {
                        GlobalService.SessionControl(1);

                        foreach (var item in selectedItems)
                        {
                            var dataInfo = item as DataInfo;
                            if (dataInfo != null)
                            {
                                dataInfo.IsReadSuccess = false;
                                dataInfo.IsWriteSuccess = false;

                                //只读
                                if ("RO" == dataInfo.AccessType)
                                {
                                    DevLogger.Log("Error: " + "message-" + dataInfo.MSGID + " read-only" + "\n");
                                }
                                // string
                                else if ("string" == dataInfo.DataType)
                                {
                                    try
                                    {
                                        string ArrayProductSN;//输入的序列号

                                        ArrayProductSN = dataInfo.Data;
                                        //int length= ArrayProductSN.Length;
                                        byte[] bytes = Encoding.ASCII.GetBytes(ArrayProductSN); ;//转为ascii数组
                                        byte[] asciiBytesWithNullTerminator = new byte[bytes.Length + 1];//增加一个长度，存储00
                                        bytes.CopyTo(asciiBytesWithNullTerminator, 0);//把bytes中的数，复制到新数组
                                        asciiBytesWithNullTerminator[bytes.Length] = 0;  // 手动在末尾添加"\0"
                                        l_b_PloadData = asciiBytesWithNullTerminator;
                                        GlobalService.messageContent = DateProcessing.InitializeMessageContent(
                                            da: (byte)0x10,
                                            rff: (byte)CmdTpye.Request,
                                            len: (byte)l_b_PloadData.Length,
                                            data: l_b_PloadData,
                                            sendEnabled: false,
                                            periodSendEnabled: false
                                        );

                                        DateProcessing.SendMSG(dataInfo.MessageIdEnum, GlobalService.messageContent);
                                    }
                                    catch
                                    {
                                        DevLogger.Log("Error: " + "message-" + dataInfo.MSGID + "\n");
                                    }
                                }
                                // hex
                                else if ("hex" == dataInfo.DataType)
                                {
                                    try
                                    {
                                        l_b_PloadData = Functions.ConvertHexStringToByteArray(dataInfo.Data, DataInfoAssignment.dataInfoList, dataInfo.MessageIdEnum);
                                        GlobalService.messageContent = DateProcessing.InitializeMessageContent(
                                             da: (byte)0x10,
                                             rff: (byte)CmdTpye.Request,
                                             len: (byte)l_b_PloadData.Length,
                                             data: l_b_PloadData,
                                             sendEnabled: false,
                                             periodSendEnabled: false
                                         );
                                        DateProcessing.SendMSG(dataInfo.MessageIdEnum, GlobalService.messageContent);
                                    }
                                    catch (Exception ex)
                                    {
                                        DevLogger.Log("Error: " + "message-" + dataInfo.MSGID + "\n");

                                    }
                                }
                                // uint8_t / uint16_t / uint_32_t
                                else
                                {
                                    try
                                    {
                                        l_b_PloadData = Functions.ConvertStringToByteArray(dataInfo.Data, DataInfoAssignment.dataInfoList, dataInfo.MessageIdEnum);
                                        GlobalService.messageContent = DateProcessing.InitializeMessageContent(
                                             da: (byte)0x10,
                                             rff: (byte)CmdTpye.Request,
                                             len: (byte)l_b_PloadData.Length,
                                             data: l_b_PloadData,
                                             sendEnabled: false,
                                             periodSendEnabled: false
                                         );
                                        DateProcessing.SendMSG(dataInfo.MessageIdEnum, GlobalService.messageContent);
                                    }
                                    catch (Exception ex)
                                    {
                                        DevLogger.Log("Error: " + "message-" + dataInfo.MSGID + "\n");
                                    }
                                }

                            }
                        }
                        //计算待发送数据的长度
                        GlobalService.dataQueueLength = GlobalService.dataQueue.Count;
                        if (GlobalService.dataQueueLength > 0)
                        {
                            DevLogger.Log("Write Configure to Controller" + "\n");

                            GlobalService.SendDatesOnTime.Interval = 60;
                            GlobalService.SendDatesOnTime.Start();
                        }
                        else
                        {
                            DevLogger.Log("No Message require sent" + "\n");

                        }

                        GlobalService.SessionControl(1);
                    }
                    else
                    {
                        TxtReminderWriteToDeviceText = "No MSG selected!";
                    }
                }
                catch (Exception ex)
                {
                    TxtReminderWriteToDeviceText = "No data loaded!";
                }
            }
        }


        

        

        public UpdateVM()
        {
            ofdSelectFile = new OpenFileDialog();
            ofdSelectFile.Title = "Open File";
            ofdSelectFile.Filter = "UpdataFile (.bin)|*.bin";
            ofdSelectFile.RestoreDirectory = true;

            for (int i = 0; i < l_u_Inf.l_u_DeviceNum; i++)
            {
                CobDeviceItems.Add(l_u_Inf.l_u_StrDeviceNameId[i]);

            }

        }


    }
}
