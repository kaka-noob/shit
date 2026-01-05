using BasicInf;
using static PublicDate.Date;
using InnkrDiagPortal.DriveLayer;
using InnkrDiagPortal.LogiclaLayer;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.View;
using InnkrDiagPortal.ViewModel;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PublicDate;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;


namespace InnkrDiagPortal.Services
{
    public partial class GlobalAppService: ObservableObject
    {

        private static readonly Lazy<GlobalAppService> _instance = new Lazy<GlobalAppService>(() => new GlobalAppService());
        private readonly object _queueLock = new();

        public static GlobalAppService Instance => _instance.Value;

        public byte SA = (byte)0XF0;

        private string _userName = "GUEST";
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                }
            }
        }

		private bool _isBusy;
		public bool IsBusy
		{
			get => _isBusy;
			set => SetProperty(ref _isBusy, value);
		}

		public int num = 0;

        public bool Isopen = false;
        public  bool l_u_SerialOpenStatus = false;
        public  bool rx_thread_stop_flag = false;//线程停止标志
        public  bool rx_thread_start_flag = false;//线程停止标志
        public  bool IsStartSendDatas = false;//0表示不在发送状态，1表示在发送状态
        public  bool IsFinishSendDatas_WriteToECO = false;//0表示不在发送状态，1表示在发送状态

        //Json界面的标志位
        public  bool Is_Json_ReadFromDevice_SendStart = false;    //ReadFromDevice点击之后的标志
        public  bool Is_Json_ReadFromDevice_SendFinish = false;   //ReadFromDevice读取玩数据之后的结束标志
        public  bool Is_Json_WriteToECO_SendStart = false;        //WriteToECO点击之后的标志
        public  bool Is_Json_WriteToECO_SendFinish = false;       //WriteToECO发送完成的标志
        //Diagnostic界面的标志位                                                  
        public  bool Is_Diagnostic_ReceiveFlag = false;



        public int CountSentMSG = 0;//记录需要发送的报文ID的数量

        public MessageContent messageContent = new MessageContent();

        DeviceType deviceType = new DeviceType();
        public SerialPort serialPort;
        public DateProcessing dateProcessing = new DateProcessing();

        public  FlagAndStatus flagAndStatus = new FlagAndStatus();
        public USB usb = new USB();
        public FileUtil fileUtil = FileUtil.Instance;

        string[] l_u_StrSerialPort = System.IO.Ports.SerialPort.GetPortNames();

        public  Byte[] receivedData = new Byte[1024];  //创建串口接收字节数组
        public  Byte[] FrameSentData = new Byte[64];  //创建串口需要发送的字节数组
        public  Byte[] TotalSentData = new Byte[2048];  //创建串口需要发送的字节数组
        public  Queue<Byte[]> dataQueue = new Queue<Byte[]>();//等待发送的数据

        [ObservableProperty]
        private bool isDevVersion = false;


        //计算待发送数据的长度
        public int dataQueueLength = 0;
        public  int TotalSentDataIndex = 0;  // 跟踪写入位置


        public  Date.DataPackMsg l_s_SdMsg;// 发送数据
        public  Date.DataPackMsg l_s_RdMsg;// 接收数据

        //public System.IO.Ports.SerialPort l_u_SerialPort = new System.IO.Ports.SerialPort();

        //串口声明
        public SerialPort l_u_SerialPort = new SerialPort();
        //定时器声明
        public System.Timers.Timer SendDatesOnTime = new System.Timers.Timer();//配置文件的定时器
        public System.Timers.Timer SendDatesOnDiagThread = new System.Timers.Timer();//诊断线程的定时器
        public System.Timers.Timer SendDatesComplete = new System.Timers.Timer();//发送数据结束标志


        public  string controllerParamsJsonPath;//读取控制器参数，需要写入的json文件路径


        public Thread listenThread;

        public  Date.SendStep msg_SendStep = Date.SendStep.SNone;

        public  Date.Upgrade l_n_SendStep = Date.Upgrade.SNone;
        public  Date.Upgrade l_n_LastSendStep = Date.Upgrade.SNone;
        public  Int64 l_u_Start = 0;

        // 定义泛型委托 有参有返回
        public delegate T MyDelegate<T>(T a);



        public  uint l_u_SendCount = 0;//发送次数计数

        public DateTime l_S_SysTime = new DateTime(2000, 1, 1);



        public  Int64 l_n_SystemTimeCount = 0;
        public Int64 l_n_DiagSendTimeCount = 0;
        public Int64 l_n_SystemTime1SCount = 0;
        public  Int64 l_n_LocalTimeCount = 0;
        public  Int64 l_n_ReciveTimeCount = 0;
        public  Int64 l_n_SendTimeCount = 0;


        public  uint MaxFrameSize = 0;

        public  UInt32 l_u_UpageIndex = 0;
        public  UInt32 l_u_UpageIndex_Save = 0;
        public  UInt32 l_u_TransmittedSize = 0;
        public  UInt32 l_u_UpdateTime_S = 0;
        public  byte l_u_UpDateSendFlage = 0;
        public  uint l_u_FrameNumber = 0;
        public  uint l_u_UpdateStatus = 0;    //0: Init, 1: Updating, 2: Fail
        public  uint l_u_TransmitPercent = 0;
        public  uint l_u_CommandPercent = 0;

        public  bool ComPortUsedConnected_db = false;
        public  string ConnectedComName_str = "";

        public  bool WakeupStatus_gdb = false;
        public  uint ConnectTimeout_S_gdu32 = 0;
        public  uint Time_Count_du32 = 0;

        public  bool FirmwareVerionReceived_gdb = false;
        public  uint FirmwareVerionCnt_gdu32 = 0;
        public  uint MCCommTimeout_S_gdu32 = 0;

        public  string[] ComDeviceDescription_astr = new string[15];
        public  string[] ComDeviceName_astr = new string[15];
        public  uint ComNumbers_du32 = 0;

        public  bool IsODOVisible_gdb = false;

        //Diagnotic
        public  uint Encoder_CalibrateStatus_du32 = 0;
        public  uint Encoder_CalibrateTime_ms_du32 = 0;

        public Boolean IsReadInnkrBattery = false;

        [ObservableProperty]
        private SolidColorBrush elpPortIndicatorFill = new(Color.FromArgb(0xFF, 0xA4, 0x9F, 0x9F));

        [ObservableProperty]
        private string txtReminderText = "Not Connected";

        [ObservableProperty]
        private SolidColorBrush txtReminderForeground = new(Colors.Gray);

        [ObservableProperty]
        private string btnConnectContent = "Connect";

        [ObservableProperty]
        private ObservableCollection<string> cobSerialPortList = [];

        [ObservableProperty]
        private int cobSerialPortIndex = 0;

        [ObservableProperty]
        private string cobSerialPortText = "";

        [ObservableProperty]
        private string txtWheelSzCFGText = "";


        [ObservableProperty]
        private double progressBarValue = 0;

        [ObservableProperty]
        private string labConfigTransmitPctContent = "";


        [ObservableProperty]
        private string txtReminderTripResetText = "Trip Reset Success";

        [ObservableProperty]
        private string txtReadDriveCurrentText = "";

        [ObservableProperty]
        private string txtReadMotorSpeedText = "";

        [ObservableProperty]
        private string txtReminderDiagnosticText = "";

        [ObservableProperty]
        private bool devMode=false;

        private LogWindow? _consoleWindow;

        partial void OnDevModeChanged(bool value)
        {
            if (value)
            {
                DevLogger.Enabled = true;
                _consoleWindow = new LogWindow();
                _consoleWindow.Show();
            }
            else
            {
                DevLogger.Enabled = false;
                DevConsoleViewModel.Instance.Logs.Clear();
                _consoleWindow?.Close();
                _consoleWindow = null;
            }
        }


        // 属性 2：提醒文本（初始值 "Not Connected"）
        private string _txtReminderTextCustom = "Not Connected";
        public string TxtReminderTextCustom
        {
            get => _txtReminderTextCustom;
            set
            {
                if (SetProperty(ref _txtReminderTextCustom, value))
                {
                    DevLogger.Log(value); // 自定义逻辑
                }
            }
        }


        public ObservableCollection<string> LanguageList { get; set; } = new();

        private string _languageSelectedItem = "en"; 
        public string LanguageSelectedItem
        {
            get => _languageSelectedItem;
            set
            {
                if (SetProperty(ref _languageSelectedItem, value))
                {

                    // 可选：同步到全局语言服务
                    LocalizationService.Instance.ChangeLanguage(value);
                }
            }
        }



        public void Initialize()
        {
            var currentWindow = Application.Current;
            
            string[] ports = System.IO.Ports.SerialPort.GetPortNames();
			CobSerialPortList = new ObservableCollection<string>([]);
            foreach (string str in l_u_StrSerialPort)
            {
                currentWindow.Dispatcher.Invoke(() =>
                {
                    CobSerialPortList.Add(str);
                });
            }
                CobSerialPortIndex = 0;
            if (CobSerialPortList != null && CobSerialPortIndex < CobSerialPortList.Count)
            {
                CobSerialPortText = CobSerialPortList[CobSerialPortIndex];
            }
            else
            {
                CobSerialPortText = string.Empty;   // 或者保留上次的值
            }



            flagAndStatus.isClinked = true;


            SendDatesOnTime.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedSendDatesEvent);
            SendDatesOnTime.AutoReset = true; // 设置定时器是否重复执行
            SendDatesOnTime.Enabled = false;  // 初始状态为未启动

            //判断结束标志的定时器
            SendDatesComplete.Elapsed += new System.Timers.ElapsedEventHandler(SendDatesCompleteEvent);
            SendDatesComplete.AutoReset = false; // 设置定时器是否重复执行
            SendDatesComplete.Enabled = false;  // 初始状态为未启动

            //1毫秒执行一次
            System.Timers.Timer l_s_SystemTime = new System.Timers.Timer(25);//实例化Timer类，设置间隔时间为25毫秒
            l_s_SystemTime.Elapsed += new System.Timers.ElapsedEventHandler(Execute);//到达时间的时候执行事件；
            l_s_SystemTime.AutoReset = true;//设置是执行一次（false）还是一直执行(true)；
            l_s_SystemTime.Enabled = true;//是否执行System.Timers.Timer.Elapsed事件；
            //l_s_SystemTime.Interval = 1;
            l_s_SystemTime.Start(); //启动定时器

            //1秒执行一次
            System.Timers.Timer t = new System.Timers.Timer(1000);//实例化Timer类，设置间隔时间为1000毫秒；
            t.Elapsed += new System.Timers.ElapsedEventHandler(OnTimer_Event);//到达时间的时候执行事件；
            t.AutoReset = true;//设置是执行一次（false）还是一直执行(true)；
            t.Enabled = true;//是否执行System.Timers.Timer.Elapsed事件


            /* 1秒定时器 */
            SendDatesOnDiagThread.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent_1s);//到达时间的时候执行事件；
            SendDatesOnDiagThread.AutoReset = true;//设置是执行一次（false）还是一直执行(true)；
            SendDatesOnDiagThread.Enabled = true;//是否执行System.Timers.Timer.Elapsed事件；
            SendDatesOnDiagThread.Interval = 1000;
            SendDatesOnDiagThread.Start(); //启动定时器
            #if DEBUG
                DevMode = true;
                IsDevVersion = true;
            #endif

        }



        public void OnTimer_Event(object source, System.Timers.ElapsedEventArgs e)
        {
            var currentWindow = Application.Current;
            var Configuation = ConfigurationVM.Instance;
            var updateVM = UpdateVM.Instance;

            int NumOfCom = Update_Com_List(0);
            //实时检测串口的打开和关闭状态
            if (true == l_u_SerialPort.IsOpen)
            {
                Isopen = true;

                if (true == WakeupStatus_gdb)
                {
                    currentWindow.Dispatcher.Invoke(() =>
                    {
                        ElpPortIndicatorFill = new SolidColorBrush(Color.FromArgb(255, 60, 190, 0));
                        TxtReminderForeground = new SolidColorBrush(Color.FromArgb(255, 60, 190, 0));
                        BtnConnectContent = "Disconnect";
                        TxtReminderText = "Connected";
                    });

                    ConnectTimeout_S_gdu32 = 5;
                }
                else
                {
                    currentWindow.Dispatcher.Invoke(() =>
                    {
                        ElpPortIndicatorFill = new SolidColorBrush(Colors.Orange);
                        TxtReminderText = "Connecting... " + ConnectTimeout_S_gdu32 + "S";
                        TxtReminderForeground = new SolidColorBrush(Colors.Orange);
                        BtnConnectContent = "Connecting...";

                        DevLogger.Log("Connect Timeout:" + ConnectTimeout_S_gdu32 + " S\r\n");

                        SendWakeupCmd();

                        if (ConnectTimeout_S_gdu32 >= 1)
                        {
                            ConnectTimeout_S_gdu32--;
                        }
                        else
                        {
                            ComPortUsedConnected_db = false;
                            usb.CloseSerialPort();
                            ElpPortIndicatorFill = new SolidColorBrush(Colors.Red);
                            TxtReminderText = "Connect Fail";
                            TxtReminderForeground = new SolidColorBrush(Colors.Red);
                            BtnConnectContent = "Connect";
                            
                        }
                    });
                }
            }
            else
            {
                WakeupStatus_gdb = false;
                ConnectTimeout_S_gdu32 = 5;

                currentWindow.Dispatcher.Invoke(() =>
                {
                    ElpPortIndicatorFill = new SolidColorBrush(Colors.Gray);
                    TxtReminderText = "Not Connected";

                    TxtReminderForeground = new SolidColorBrush(Colors.Gray);
                    BtnConnectContent = "Connect";
                    Configuation.ClearConfigureDataShow();
                    ResetUpdateInfo();

                    //尝试重新连接端口
                    if (true == ComPortUsedConnected_db)
                    {
                        if (ConnectedComName_str == CobSerialPortText)
                        {
                            USB usb = new USB();

                            if (true == usb.OpenSerialPort())
                            {
                                Isopen = true;
                            }
                        }
                    }
                });
            }


            if (Is_Json_WriteToECO_SendStart)
            {

            }
            else if (Is_Json_ReadFromDevice_SendStart)
            {

            }
            else if (Is_Diagnostic_ReceiveFlag)
            {

            }
            else if (l_n_SendStep != Upgrade.SNone)
            {

            }
            else
            {
                if ((true == l_u_SerialPort.IsOpen)
                && (true == WakeupStatus_gdb))
                {
                    ReadFirmwareVersion();
                }

                //Control configure
                if (FirmwareVerionReceived_gdb)
                {
                    FirmwareVerionReceived_gdb = false;
                    FirmwareVerionCnt_gdu32++;

                    MCCommTimeout_S_gdu32 = 0;
                }
                else
                {
                    MCCommTimeout_S_gdu32++;
                    if (MCCommTimeout_S_gdu32 > 3)
                    {
                        Configuation.ClearConfigureDataShow();
                        ResetUpdateInfo();
                        FirmwareVerionCnt_gdu32 = 0;
                    }
                }

                if (1 == FirmwareVerionCnt_gdu32)
                {
                    ReadUtil.ReadConfigureData();
                }
            }

            currentWindow.Dispatcher.Invoke(() =>
            {
                //   txtCommPrint.Text = txtCommPrint.Text + "Fwv: " + FirmwareVerionCnt_gdu32 + "\r\n McTo: " + MCCommTimeout_S_gdu32 + "\r\n Fwv_Rx: " + FirmwareVerionReceived_gdb + "\r\n";
            });

            /* Test code */
            /*
            Time_Count_du32 = Time_Count_du32 + 1;
            this.Dispatcher.Invoke(() =>
            {
                //txtCommPrint.AppendText("Send Messages:" + "\n");
                txtCommPrint.Text = txtCommPrint.Text + "Timer = " + Time_Count_du32 + "\r\n";
            });

            if (false == WakeupStatus_gdb)
            {
                // SendWakeupCmd();
                this.Dispatcher.Invoke(() =>
                {
                    ElpWakeupIndicator.Fill = new SolidColorBrush(Colors.Gray);
                });
            }
            else
            {
                this.Dispatcher.Invoke(() =>
                {
                    txtCommPrint.Text = txtCommPrint.Text + "WakeupStatus_gdb = true" + "\r\n";
                    ElpWakeupIndicator.Fill = new SolidColorBrush(Color.FromArgb(255, 60, 190, 0));
                });
            }
            */


            ////////////
            //清空不了
            currentWindow.Dispatcher.Invoke(() =>
            {
                if (TxtReminderText == "Not Connected" && CobSerialPortText != null && Isopen == true)
                {
                    //CobSerialPort.CobSerialPortText = null;
                    Isopen = false;

                }
            });

            //CheckMousePosition();

            //更新刷新进度

            if (2 == l_u_UpdateStatus)
            {
                l_u_UpdateStatus = 0;

                currentWindow.Dispatcher.Invoke(() =>
                {
                    updateVM.UpdateFilesStream.Close();
                    updateVM.LabLeftTimeContent = "Firmware Update Fail (╯＾╰) ";
                });
            }
            else if (1 == l_u_UpdateStatus)
            {
                if (l_u_FrameNumber <= 0)
                {
                    l_u_FrameNumber = 500;
                }

                l_u_TransmitPercent = l_u_UpageIndex * 85 / l_u_FrameNumber;
                updateVM.L_u_UpdatePercent = l_u_TransmitPercent + l_u_CommandPercent;

                if (updateVM.L_u_UpdatePercent > 100)
                {
                    updateVM.L_u_UpdatePercent = 100;
                }

                updateVM.LabTransmitPctContent = "Update Progress: " + updateVM.L_u_UpdatePercent + " %";
                ProgressBarValue = updateVM.L_u_UpdatePercent;

                if ((l_u_UpageIndex > 0) && (l_u_UpageIndex_Save != l_u_UpageIndex))
                {
                    DevLogger.Log(">> " + l_u_UpageIndex + " / " + l_u_FrameNumber + "\r\n");
                }
                l_u_UpageIndex_Save = l_u_UpageIndex;

                if (updateVM.L_u_UpdatePercent < 100)
                {
                    updateVM.LabLeftTimeContent = "Firmware Updating......";
                }

                l_u_UpdateTime_S++;
            }
            else
            {
                currentWindow.Dispatcher.Invoke(() =>
                {
                    updateVM.LabTransmitPctContent = "Update Progress: " + updateVM.L_u_UpdatePercent + " %";
                });
            }


            //配置文件进度条
            CheckWritConfigure();

            if (CountSentMSG > 0)
            {
                updateVM.ConfigureUpdatePercent_gdu16 = updateVM.ConfigureMsgSuccessCount_gdu16 * 100 / (uint)CountSentMSG;
                currentWindow.Dispatcher.Invoke(() =>
                {
                    LabConfigTransmitPctContent = "Transmitted Messages: " + updateVM.ConfigureMsgSuccessCount_gdu16 + "/" + CountSentMSG;
                    updateVM.ConfigProgressBarValue = updateVM.ConfigureUpdatePercent_gdu16;
                });
            }
            else
            {
                currentWindow.Dispatcher.Invoke(() =>
                {
                    LabConfigTransmitPctContent = "Transmitted Messages: 0/0";
                });
            }


            //"配置文件读取完成
            if (Is_Json_ReadFromDevice_SendFinish == true)
            {
                Is_Json_ReadFromDevice_SendStart = false;
                Is_Json_ReadFromDevice_SendFinish = false;

                fileUtil.TxtReminderReadFromDeviceText = "Read successfully";
                //  读取 JSON 文件
                fileUtil.DataGridItems = new ObservableCollection<DataInfo>();
                try
                {
                    // 读取 JSON 文件内容
                    string jsonContent = FileUtil.SafeRead(controllerParamsJsonPath);
                    // 解析 JSON 数据
                    var jsonObject = JsonConvert.DeserializeObject<Dictionary<string, JObject>>(jsonContent);

                    var items = new List<DataInfo>();

                    foreach (var keyValuePair in jsonObject)
                    {
                        var dataInfo = keyValuePair.Value.ToObject<DataInfo>();
                        // 尝试将 MSGID 转换为枚举类型
                        if (int.TryParse(dataInfo.MSGID, System.Globalization.NumberStyles.HexNumber, null, out int msgIdValue))//十六进制字符串，转换为整数
                        {
                            if (Enum.IsDefined(typeof(MessagesId), msgIdValue))
                            {
                                // 将 MSGID 转换为 MessagesId 枚举类型
                                dataInfo.MessageIdEnum = (MessagesId)msgIdValue;
                                items.Add(dataInfo);
                            }
                            else
                            {
                                DevLogger.Log("Conversion of MSGID to enum type failed!\n");
                            }
                        }
                        else
                        {
                            DevLogger.Log("Conversion of MSGID to enum type failed!\n");
                        }
                    }

                    fileUtil.DataGridItems = new ObservableCollection<DataInfo>(items);
                    fileUtil.TxtJsonFilePathText = controllerParamsJsonPath;

                }
                catch (FileNotFoundException ex)
                {
                    //文件不存在
                    DevLogger.Log("The json file written is empty!");
                }
                catch (Exception ex)
                {
                    // 其他异常处理
                    DevLogger.Log("There is an unknown exception!");
                }
            }
            else
            {
                //this.Dispatcher.Invoke(() =>
                //{
                //    this.txtReminderReadFromDevice.Text = "Reading...";
                //    this.txtReminderReadFromDevice.Foreground = new SolidColorBrush(Colors.Yellow);
                //});
            }
            //"Write To Device"结束写入
            if (Is_Json_WriteToECO_SendFinish == true)
            {
                Is_Json_WriteToECO_SendStart = false;
                Is_Json_WriteToECO_SendFinish = false;

                currentWindow.Dispatcher.Invoke(() =>
                {
                    if (updateVM.ConfigureMsgSuccessCount_gdu16 == CountSentMSG)
                    {
                        updateVM.TxtReminderWriteToDeviceText = "Configure File Update Successful";
                    }
                    else
                    {
                        updateVM.TxtReminderWriteToDeviceText = "Configure File Update Fail ";
                    }
                });

            }
            else
            {
                //this.Dispatcher.Invoke(() =>
                //{
                //    this.txtReminderWriteToDevice.Text = "Sending...";
                //    this.txtReminderWriteToDevice.Foreground = new SolidColorBrush(Colors.Yellow);
                //});
            }

            /*
            byte[] PloadData = new byte[16];
            PloadData[0] = 0;

            IsStartSendDatas = true;

            //Software Version 121
            messageContent = DateProcessing.InitializeMessageContent(
                da: (byte)0x10,
                rff: (byte)CmdTpye.Request,
                len: (byte)0x00,
                data: PloadData,
                sendEnabled: false,
                periodSendEnabled: false
            );
            DateProcessing.SendMSG(MessagesId.GEN_INF_SoftwareVersion, messageContent);
            */

            //角度传感器学习
            if (Encoder_CalibrateStatus_du32 > 0)
            {
                //ActiveController(3);
                ReadCalibrateStatus();

                Encoder_CalibrateTime_ms_du32++;
                if (Encoder_CalibrateTime_ms_du32 > 5)
                {
                    ManufactureVM.Instance.CalibrateStatus = "Calibrate Fail ! ";
                    Encoder_CalibrateTime_ms_du32 = 0;
                    Encoder_CalibrateStatus_du32 = 0;
                }
            }
            else
            {
                Encoder_CalibrateTime_ms_du32 = 0;
            }
        }

        int Update_Com_List(byte defsel)
        {
            var currentWindow = Application.Current;
            string[] ports;
            ports = new string[0];

            ports = SerialPort.GetPortNames();//获取串口设备名称

            if (ports.Length > 0)
            {
                bool SameValue = true;
                for (int i = 0; i < ports.Length; i++)
                {
                    SameValue = true;
                    for (int j = 0; j < CobSerialPortList.Count; j++)
                    {
                        if (ports[i] == CobSerialPortList[j].ToString())
                        {
                            SameValue = false;

                            break;
                        }
                    }
                    if (SameValue)
                    {
                        //增加设备描述
                        /*
                        string deviceDescription = Get_DeviceDescription(ports[i]);
                        if (null != deviceDescription)
                        {
                            this.Dispatcher.Invoke(() =>
                            {
                                CobSerialPort.Items.Add(ports[i] + " " + deviceDescription);
                            });
                        }
                        else
                        */
                        {
                            currentWindow.Dispatcher.Invoke(() =>
                            {
                                CobSerialPortList.Add(ports[i]);
                            });
                        }
                    }

                }

                for (int a = 0; a < CobSerialPortList.Count; a++)
                {
                    SameValue = true;
                    for (int b = 0; b < ports.Length; b++)
                    {
                        if (ports[b] == CobSerialPortList[a].ToString())
                        {
                            SameValue = false;

                            break;
                        }

                    }
                    if (SameValue)
                    {
                        currentWindow.Dispatcher.Invoke(() =>
                        {
                            CobSerialPortList.RemoveAt(a);
                        });//加入串口列表
                        break;
                    }

                }

                return ports.Length;
            }
            else
            {
                //l_u_SerialOpenStatus = false;
                currentWindow.Dispatcher.Invoke(() =>
                {
                    CobSerialPortList.Clear();
                });
                CobSerialPortText = string.Empty;
                return 0;
            }
        }

        private void SendWakeupCmd()
        {
            var currentWindow = Application.Current;

            if (true == l_u_SerialPort.IsOpen)
            {
                //发送标志
                IsStartSendDatas = true;

                //*** 存进去 ***//
                byte[] l_b_PloadData = new byte[1];
                l_b_PloadData[0] = 0;

                //**Diagsension 742
                try
                {
                    l_b_PloadData[0] = 1;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xF1,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.DBX_CTL_SetWakeUp, messageContent);
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }
                catch (Exception ex)
                {
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }

                //计算待发送数据的长度
                dataQueueLength = dataQueue.Count;
                DevLogger.Log(">> Wake Up System" + "\n");

                SendDatesOnTime.Interval = 100;
                SendDatesOnTime.Start();
            }

            SessionControl(1);
        }


        private void ResetUpdateInfo()
        {
            //this.Dispatcher.Invoke(() =>
            //{
            //    /* Firmware Update */
            //    labTransmitPct.Content = "Update Progress: 0 %";
            //    ProgressBar.Value = 0;
            //    labLeftTime.Content = "";

            //    /* Configure File */
            //    labConfigTransmitPct.Content = "Transmitted Messages: 0/0";
            //    ConfigProgressBar.Value = 0;
            //    txtReminderWriteToDevice.Text = "";
            //});
        }

        private void ReadFirmwareVersion()
        {
            if (true == l_u_SerialPort.IsOpen)
            {
                //发送标志
                IsStartSendDatas = true;

                //*** 存进去 ***//
                byte[] l_b_PloadData = new byte[0];

                //Firmware version
                try
                {
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_INF_SoftwareVersion, messageContent);
                }
                catch (Exception ex)
                {
                }

                //计算待发送数据的长度
                dataQueueLength = dataQueue.Count;

                SendDatesOnTime.Interval = 30;
                SendDatesOnTime.Start();
            }

        }


        public void CheckWritConfigure()
        {
            UInt16 WrittenMessages_du16 = 0;
            var updateVM = UpdateVM.Instance;

            try
            {
                var selectedItems = fileUtil.DataGridItems.Cast<DataInfo>().Where(item => item.IsReadSelected).ToList();

                var messageCollection = new Dictionary<string, DataInfo>();
                if (selectedItems.Count > 0)
                {
                    foreach (var item in fileUtil.DataGridItems)
                    {
                        if (item is DataInfo dataInfo)
                        {
                            if (true == dataInfo.IsWriteSuccess)
                            {
                                WrittenMessages_du16++;
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            updateVM.ConfigureMsgSuccessCount_gdu16 = WrittenMessages_du16;
        }

        private void ReadCalibrateStatus()
        {
            var currentWindow = Application.Current;

            if (string.Empty == CobSerialPortText)
            {
                MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == l_u_SerialPort.IsOpen)
            {
                MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                SessionControl(1);

                try
                {
                    //25C Enable calibration
                    byte length = 0;
                    byte[] l_b_PloadData = { 0 };
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: length,
                        data: l_b_PloadData,
                        sendEnabled: true,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_MNT_EncoderCalibratePhase, messageContent);

                }
                catch
                {
                }

            }

            DevLogger.Log("Read Calibrate Status" + "\n");
        }

        public void SessionControl(byte Session)
        {
            /*
            0: Normal senssion
            1: Diagnostic senssion
            2: diagnostic senssion
             */
            var currentWindow = Application.Current;


            if (true == l_u_SerialPort.IsOpen)
            {
                //发送标志
                IsStartSendDatas = true;

                //*** 存进去 ***//
                byte[] l_b_PloadData = new byte[0];

                //**Diagsension 100
                try
                {
                    l_b_PloadData[0] = Session;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xFF,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_DiagSessionControl, messageContent);
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }
                catch (Exception ex)
                {
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }

                //**Silent 101
                try
                {
                    if (0 == Session)   //Normal session
                    {
                        l_b_PloadData[0] = 1;
                    }
                    else
                    {
                        l_b_PloadData[0] = 0;
                    }

                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xFF,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_CommunicationControl, messageContent);
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }
                catch (Exception ex)
                {
                    currentWindow.Dispatcher.Invoke(() =>
                    {

                    });
                }

                //计算待发送数据的长度
                dataQueueLength = dataQueue.Count;

                SendDatesOnTime.Interval = 100;
                SendDatesOnTime.Start();
            }
        }


        private void OnTimedSendDatesEvent(Object source, ElapsedEventArgs e)
        {
            byte[] dataToSend=null;
            try
            {
                

                lock (_queueLock)
                {
                    if (dataQueue == null || dataQueue.Count == 0)
                    {
                        // 空了就别报错了：可选：停掉定时器
                        // SendDatesOnTime.Enabled = false;
                        return;
                    }

                    dataToSend = dataQueue.Dequeue();
                }

            }
            catch (Exception ex)
            {
                DevLogger.Log($"队列发送异常: {ex}");
                return;
            }

            Is_Json_ReadFromDevice_SendFinish = false;//数据没发送完，就赋值false
            Is_Json_WriteToECO_SendFinish = false;
            if (!l_u_SerialPort.IsOpen)
            {
                return;
            }
            try
            {
                l_u_SerialPort.Write(dataToSend, 0, dataToSend.Length);
            }
            catch (Exception ex)
            {
                DevLogger.Log($"发送数据时发生错误: {ex.Message}");
                return;
            }

            if (dataQueue.Count == 0)
            {
                IsStartSendDatas = false;
                SendDatesOnTime.Stop();
                dataQueue.Clear();
                Array.Clear(TotalSentData);
                TotalSentDataIndex = 0;
                if (Is_Json_ReadFromDevice_SendStart == true)
                {
                    SendDatesComplete.Interval = WAITFORCOMPLETIONTIME;//0.5s
                    SendDatesComplete.Start();
                }

                if (Is_Json_WriteToECO_SendStart == true)
                {
                    SendDatesComplete.Interval = WAITFORCOMPLETIONTIME;//0.5s
                    SendDatesComplete.Start();
                }
            }
        }

        //判断结束发送的定时器
        private void SendDatesCompleteEvent(Object source, ElapsedEventArgs e)
        {
            if (Is_Json_ReadFromDevice_SendStart == true)
            {
                Is_Json_ReadFromDevice_SendFinish = true;
            }


            if (Is_Json_WriteToECO_SendStart == true)
            {
                Is_Json_WriteToECO_SendFinish = true;
            }

        }

        public void Execute(object source, System.Timers.ElapsedEventArgs e)
        {
            LogiclaLayer.Update.SendStateMachine();
            l_n_SystemTimeCount++;//1ms增加一次

            //if ((l_n_SystemTimeCount - l_n_DiagSendTimeCount) >= 10)  //25*80=2000,2秒种没有收到报文
            //{
                //l_n_DiagSendTimeCount = l_n_SystemTimeCount;
                //ReadUtil.ReadDiagnosticData();
            //}
        }

        private void OnTimedEvent_1s(Object source, ElapsedEventArgs e)
        {
            l_n_SystemTime1SCount++;//1s增加一次
            if (DiagnosticVM.Instance.ReadDiagnostic_Flag)
            {
                ReadUtil.ReadDiagnosticData();
                ReadUtil.ReadBatteryData();
            }
        }

        private readonly PdfGenerationService _pdfService = new PdfGenerationService();

        [RelayCommand]
        private void Connection()
        {
            USB usb = new USB();

            if (string.Empty == CobSerialPortText)
            {
                System.Windows.MessageBox.Show("No Com Port is Selected!", "Error");
            }
            else
            {
                GlobalAppService.Instance.TxtReminderText = "Connected";
                GlobalAppService.Instance.BtnConnectContent = "Disconnect";
                GlobalAppService.Instance.l_n_SendStep = Date.Upgrade.SNone;

                if (false == GlobalAppService.Instance.l_u_SerialOpenStatus)
                {
                    BatteryVM.Instance1.Reset();
                    BatteryVM.Instance2.Reset();
                    GlobalVM.Instance.HasTwoBattery = false;

                    int isok = BatteryInfoReader.ReadBasicInfo(CobSerialPortText);
                    if (isok != 0)
                    {
                        this.IsReadInnkrBattery = true;
                        if (true == usb.OpenSerialPort())
                        {
                            GlobalAppService.Instance.ComPortUsedConnected_db = true;

                            GlobalAppService.Instance.ConnectedComName_str = CobSerialPortText;
                            NavigationVM.ConnectionDialog.Close();
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Open Serial port Fail", "Serial port");
                        }

                        SendWakeupCmd();
                    }
                }
                else
                {
                    GlobalAppService.Instance.ComPortUsedConnected_db = false;
                    //btnConnect.Content = "Connect";
                    usb.CloseSerialPort();
                }
            }
        }

		[RelayCommand]
		private async void ExportBatteryReportAsync()
		{

            if (DiagnosticVM.Instance.TestingVisible.Equals("Hidden"))
            {
                MessageBox.Show("Please start test first!", "Warning");
                return;
            }
            IsBusy = true;
            var model = new BatteryDiagnosticReportModel
			{
				
			};

			try
			{
                byte[] pdfBytes = await Task.Run(() => _pdfService.GenerateBatteryReportPdfAsync(model).Result);

                //string fileName = "NM251121_NEOMOUV EPAC System Diagnostic Report.pdf";
                //string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                //string fullPath = Path.Combine(appDirectory, fileName);
                //byte[] pdfBytes = File.ReadAllBytes(fullPath);
                var saveDialog = new SaveFileDialog
				{
					Filter = "PDF 文件|*.pdf",
					FileName = $"NEOMOUV EPAC System Diagnostic Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
				};

				if (saveDialog.ShowDialog() == true)
				{
					await File.WriteAllBytesAsync(saveDialog.FileName, pdfBytes);
				}
			}
			catch (Exception ex)
			{
				DevLogger.Log($"导出失败: {ex}");
			}
			finally
			{
                IsBusy = false;
                DiagnosticVM.Instance.ReadDiagnostic();
			}
		}

	}
}
