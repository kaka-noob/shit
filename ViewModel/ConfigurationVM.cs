using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using Microsoft.CodeAnalysis.CSharp;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using static PublicDate.Date;

namespace InnkrDiagPortal.ViewModel
{
    public partial class ConfigurationVM : ObservableObject
    {
        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<ConfigurationVM> _instance =
            new Lazy<ConfigurationVM>(() => new ConfigurationVM());

        // 2. 公共静态访问点
        public static ConfigurationVM Instance => _instance.Value;

        private MessageContent messageContent = new MessageContent();
        private int dataQueueLength = 0;


        // 3. 私有构造函数：防止外部 new
        private ConfigurationVM()
        {

        }


        [ObservableProperty]
        private string txtProductSNText = "";

        [ObservableProperty]
        private string txtSpdLimitCfgText = "";

        [ObservableProperty]
        private string txtSpdPulseText = "";

        [ObservableProperty]
        private List<string> listRideAssistRatio = new List<string> { "", "", "", "", "" };

        [ObservableProperty]
        private List<string> listAssistanceTorque = new List<string> { "", "", "", "", "" };

        [ObservableProperty]
        private List<string> listAssistancePower = new List<string> { "", "", "", "", "" };

        [ObservableProperty]
        private List<string> listAssistanceSpeed = new List<string> { "", "", "", "", "" };

        [ObservableProperty]
        private List<string> listAssistanceMotor = new List<string> { "", "", "", "", "" };


        [ObservableProperty]
        private string txtSpdLimitText = "";

        [ObservableProperty]
        private string txtWheelSzCFGText = "";

        [ObservableProperty]
        private string txtWheelSizeText = "";

        [ObservableProperty]
        private string txtWalkAvriText = "";

        [ObservableProperty]
        private string txtWalkSpdText = "";

        [ObservableProperty]
        private string txtRideAssistRatioText = "";

        [ObservableProperty]
        private string txtThrottleText = "";

        [ObservableProperty]
        private string txtCadPulseText = "";

        [ObservableProperty]
        private string txtTorqueSensorTypeText = "";

        [ObservableProperty]
        private string txtBootVersionText = "";

        [ObservableProperty]
        private string txtSwVersionText = "";

        [ObservableProperty]
        private string txtDisplayUnitText = ""; 

        [ObservableProperty]
        private string txtViTypeText = "";

        [ObservableProperty]
        private string txtDcCutLimitText = "";

        [ObservableProperty]
        private string txtBkLockStateText = "";

        [ObservableProperty]
        private string txtODOText = "";

        [ObservableProperty]
        private string txtTripText = "";

        [ObservableProperty]
        private string txtSetODOText = "";

        [ObservableProperty]
        private string txtPasswordText = "";

        [ObservableProperty]
        private string txtNextServiceODOText = "";

        //新
        //ebike setting
        [ObservableProperty]
        private string txtWheelSizeConfig = "";

        [ObservableProperty]
        private string txtWheelCircumference = "";

        [ObservableProperty]
        private string txtSpdLmtConfig = "";

        [ObservableProperty]
        private string txtMaxSpdLmt = "";

        [ObservableProperty]
        private string txtPedalSensorType = "";

        [ObservableProperty]
        private string txtNextServiceODO = "";

        [ObservableProperty]
        private string txtBatteryVoltageType = "";

        [ObservableProperty]
        private string txtSmartAssistanceLevelAvriable = "";

        [ObservableProperty]
        private string txtDisplayUnit = "";

        [ObservableProperty]
        private string txtAssistanceLvMemorized = "";

        //walk assistance setting
        [ObservableProperty]
        private string txtWalkFunc = "";

        [ObservableProperty]
        private string txtWalkSpd = "";

        //speed sensor
        [ObservableProperty]
        private string txtSpdSensorPulse = "";

        //cadence sensor
        [ObservableProperty]
        private string txtCadenceSensePulse = "";

        //Light
        [ObservableProperty]
        private string txtLightOperateAvriable = "";

        [ObservableProperty]
        private string txtLightWorkMode = "";

        [ObservableProperty]
        private string txtBrakeLightFunc = "";

        //throttle
        [ObservableProperty]
        private string txtThrottleFunc = "";

        [ObservableProperty]
        private string txtThrottleDeviceType = "";

        [ObservableProperty]
        private string txtThrottleAlgorithm = "";

        [ObservableProperty]
        private string txtThrottleSpdLmt = "";

        [ObservableProperty]
        private string txtThrottleActiveSpd = "";

        [ObservableProperty]
        private string txtThrottleInactiveSpd = "";

        [ObservableProperty]
        private string txtThrottleMinVoltage = "";

        [ObservableProperty]
        private string txtThrottleMaxVoltage = "";

        [ObservableProperty]
        private string txtThrottleInactiveVoltage = "";

        [ObservableProperty]
        private string txtThrottleActiveTime = "";

        //protection setting
        [ObservableProperty]
        private string txtMaxProtTemp = "";

        [ObservableProperty]
        private string txtMinProtTemp = "";

        [ObservableProperty]
        private string txtMotorMaxProtTemp = "";

        [ObservableProperty]
        private string txtMotorMinProtTemp = "";




        public void ClearConfigureDataShow()
        {
            //清空
            TxtSpdLimitCfgText = "";
            TxtSpdPulseText = "";
            TxtSpdLimitText = "";
            TxtWheelSzCFGText = "";
            TxtWheelSizeText = "";
            TxtWalkAvriText = "";
            TxtWalkSpdText = "";
            TxtThrottleText = "";
            TxtCadPulseText = "";
            TxtTorqueSensorTypeText = "";
            TxtBootVersionText = "";
            TxtSwVersionText = "";
            TxtProductSNText = "";
            TxtDisplayUnitText = "";
            TxtViTypeText = "";
            TxtDcCutLimitText = "";
            TxtBkLockStateText = "";
            TxtODOText = "";
            TxtTripText = "";
            TxtSetODOText = "";
            TxtPasswordText = "";
            TxtNextServiceODOText = "";
            TxtRideAssistRatioText = "";
            ListRideAssistRatio = new List<string> { "", "", "", "", "" };
            ListAssistanceTorque = new List<string> { "", "", "", "", "" };
            ListAssistancePower = new List<string> { "", "", "", "", "" };
            ListAssistanceSpeed = new List<string> { "", "", "", "", "" };
            ListAssistanceMotor = new List<string> { "", "", "", "", "" };
        }


        [RelayCommand]
        private void ReadConfig()
        {
            var GlobalService = GlobalAppService.Instance;
            DevLogger.Log("BtnRead_Click");
            if (string.Empty == GlobalService.CobSerialPortText)
            {
                MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                this.ClearConfigureDataShow();
                ReadUtil.ReadConfigureData();
            }
        }

        [RelayCommand]
        private void WriteConfig()
        {
            var GlobalService = GlobalAppService.Instance;
            var currentWindow = Application.Current;

            if (string.Empty == GlobalService.CobSerialPortText)
            {
                MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                //发送标志
                GlobalService.IsStartSendDatas = true;
                //参数
                byte[] l_b_PloadData = new byte[1];


                //**Diagsension 100
                try
                {
                    l_b_PloadData[0] = 1;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xFF,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_DiagSessionControl, messageContent);
                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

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
                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Silent 101
                try
                {
                    l_b_PloadData[0] = 0;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xFF,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_CommunicationControl, messageContent);
                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //////////////////////////////////////////////////////////
                /*
                try
                {
                    
                    //Product SN 126
                    string ArrayProductSN;//输入的序列号
                    ArrayProductSN = txtProductSN.Text.Trim();//去掉空格 回车
                                                              //int length= ArrayProductSN.Length;
                    byte[] bytes = Encoding.ASCII.GetBytes(ArrayProductSN); ;//转为ascii数组
                    byte[] asciiBytesWithNullTerminator = new byte[bytes.Length + 1];//增加一个长度，存储00
                    bytes.CopyTo(asciiBytesWithNullTerminator, 0);//把bytes中的数，复制到新数组
                    asciiBytesWithNullTerminator[bytes.Length] = 0;  // 手动添加"\0"
                    
                    l_b_PloadData = asciiBytesWithNullTerminator;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CFG_ProcuctSerialNumber, messageContent);
                    
                }
                catch (Exception ex)
                {

                }
                */

                //**Display Unit 172
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtDisplayUnit, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_HmiUnitType);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_HmiUnitType, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //Bike Lock Status 160
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtBkLockStateText, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_BikeLockedFlag);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_BikeLockedFlag, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Wheel Size Configable 170 
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtWheelSizeConfig, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_WheelSizeConfigable);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_WheelSizeConfigable, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Wheel size 153
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtWheelCircumference, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_WheelPerimeterReal_MM);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_WheelPerimeterReal_MM, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Speed Limit Configure 171
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtSpdLmtConfig, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_SpeedLimitConfigable);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_SpeedLimitConfigable, messageContent);
                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);

                }

                //**speed limit 157
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtMaxSpdLmt, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_MaxAssistSpeedLimit_KMH);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_MaxAssistSpeedLimit_KMH, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //Voltage Type 17A
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtBatteryVoltageType, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_BatteryVoltageType);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_BatteryVoltageType, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //DC Current Limit 17C
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtDcCutLimitText, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_DcCurrentLimit_A);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_DcCurrentLimit_A, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Next service ODO 15E
                //Bike Lock Status 160
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtNextServiceODO, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_NextServiceODO_KM);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_NextServiceODO_KM, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Walk Avriable 290 
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtWalkFunc, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_WalkAvriable);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_WalkAvriable, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Walk Speed 291 
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtWalkSpd, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_WalkSpeed_KMH);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_WalkSpeed_KMH, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Pdeal Sensor Type 152
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtPedalSensorType, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_PedalSensorType);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_PedalSensorType, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Cadence pulse 19F
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtCadenceSensePulse, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_CadSensPulseInCycle);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_CadSensPulseInCycle, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**speed pulse 210
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtSpdSensorPulse, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_SpdSensPulseInCycle);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_SpdSensPulseInCycle, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                //**Throttle Avriable 188
                try
                {
                    l_b_PloadData = Functions.ConvertStringToByteArray(TxtThrottleFunc, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_ThrottleAvriable);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_ThrottleAvriable, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                try
                {
                    string parseString = ParseUtil.BuildRideAssistHexString(ListRideAssistRatio);
                    l_b_PloadData = Functions.ConvertHexStringToByteArray(parseString, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_AstLvl_AssistRatio_PCT);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistRatio_PCT, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                try
                {
                    string parseString = ParseUtil.BuildRideAssistHexString(ListAssistanceTorque);
                    l_b_PloadData = Functions.ConvertHexStringToByteArray(parseString, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_AstLvl_AssistTorque_PCT);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistTorque_PCT, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                try
                {
                    string parseString = ParseUtil.BuildRideAssistHexString(ListAssistancePower);
                    l_b_PloadData = Functions.ConvertHexStringToByteArray(parseString, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_AstLvl_AssistDCCurrent_PCT);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistDCCurrent_PCT, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                try
                {
                    string parseString = ParseUtil.BuildRideAssistHexString(ListAssistanceSpeed);
                    l_b_PloadData = Functions.ConvertHexStringToByteArray(parseString, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_AstLvl_AssistSpeed_PCT);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistSpeed_PCT, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }

                try
                {
                    string parseString = ParseUtil.BuildRideAssistHexString(ListAssistanceMotor);
                    l_b_PloadData = Functions.ConvertHexStringToByteArray(parseString, DataInfoAssignment.dataInfoList, MessagesId.MC_CFG_AstLvl_AssistResponse_PCT);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistResponse_PCT, messageContent);

                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }
                /*
                //Silent 101
                try
                {
                    l_b_PloadData[0] = 1;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0xFF,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)l_b_PloadData.Length,
                        data: l_b_PloadData,
                        sendEnabled: false,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_CommunicationControl, messageContent);
                    this.Dispatcher.Invoke(() =>
                    {

                    });
                }
                catch (Exception ex)
                {
                    this.Dispatcher.Invoke(() =>
                    {

                    });
                }
                */

                //计算待发送数据的长度
                dataQueueLength = GlobalService.dataQueue.Count;
                DevLogger.Log(">> Write Configure" + "\n");

                GlobalService.SendDatesOnTime.Interval = 100;
                GlobalService.SendDatesOnTime.Start();
            }
        }

    }
}