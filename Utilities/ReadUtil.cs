using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Services;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static PublicDate.Date;

namespace InnkrDiagPortal.Utilities
{
    public partial class ReadUtil
    {
        private static MessageContent messageContent = new MessageContent();
        private static int dataQueueLength = 0;
        public static void ReadConfigureData()
        {
            var currentWindow = Application.Current;
            var GlobalService = GlobalAppService.Instance;
            if (true == GlobalService.l_u_SerialPort.IsOpen)
            {
                //发送标志
                GlobalService.IsStartSendDatas = true;

                //*** 存进去 ***//
                byte[] l_b_PloadData = new byte[1024];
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
                ///////////////////////////////////////////////////////////////////////////
                //Product SN 126
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_ProcuctSerialNumber, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_ProductModel, messageContent);

                //Boot Version 122
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_INF_BootloaderVersion, messageContent);

                //Software Version 121
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_INF_SoftwareVersion, messageContent);

                //Hardware Version 124
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_HardwareVersion, messageContent);

                //MC_MNT_BikeODO_KM 161
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_BikeODO_KM, messageContent);

                //Trip 163
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_Trip_KM, messageContent);

                //Display Unit 172
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_HmiUnitType, messageContent);

                //Bike Lock Status 160
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_BikeLockedFlag, messageContent);

                //Wheel Size Configable 170
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_WheelSizeConfigable, messageContent);

                //Wheel size 153
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_WheelPerimeterReal_MM, messageContent);

                //Speed Limit Configure 171
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_SpeedLimitConfigable, messageContent);

                //Speed Limit Configure 271
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistRatio_PCT, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistTorque_PCT, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistDCCurrent_PCT, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistSpeed_PCT, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_AstLvl_AssistResponse_PCT, messageContent);

                //speed limit 157
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_MaxAssistSpeedLimit_KMH, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensState, messageContent);

                /*
                // 1.Read torque sensor zero voltage 0x19D
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensVoltageZero_MV, messageContent);
                // 2.Read torque sensor votlage 0x19C
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensVoltage_MV, messageContent);
                // 3.Read torque value 0x19E
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqueValue_NM, messageContent);
                */

                // =======================
                // Cadence Sensor Requests
                // =======================

                /*
                // 1. Read cadence signal count 0x204
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensPulseCount, messageContent);

                // 2. Read cadence value 0x205
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensValue_RPM, messageContent);

                // 3. Read cadence direction 0x206
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensDirection, messageContent);
                */

                // =======================
                // Speed Sensor Requests
                // =======================

                /*
                // 4. Read real-time bike speed 0x215
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_BikeSpeed_KMH, messageContent);

                // 5. Read speed sensor error status 0x216
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_SpdSensError, messageContent);
                */

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_MNT_EcuState, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_ManufactureDate, messageContent);

                messageContent = DateProcessing.InitializeMessageContent(
                   da: (byte)0x10,
                   rff: (byte)CmdTpye.Request,
                   len: (byte)0x00,
                   data: l_b_PloadData,
                   sendEnabled: false,
                   periodSendEnabled: false
               );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_Customer, messageContent);

                //Voltage Type 17A
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_BatteryVoltageType, messageContent);

                //DC Current Limit 17C
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_DcCurrentLimit_A, messageContent);

                //**Next service ODO 15E
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_NextServiceODO_KM, messageContent);

                //Walk Avriable 290 
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_WalkAvriable, messageContent);

                //Walk Speed 291 
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_WalkSpeed_KMH, messageContent);

                //Pedal Sensor Type 152
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_PedalSensorType, messageContent);

                //Cadence pulse 19F
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_CadSensPulseInCycle, messageContent);

                //speed pulse 210
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_SpdSensPulseInCycle, messageContent);

                //Throttle Avriable 188
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CFG_ThrottleAvriable, messageContent);

                /*
                //throttle state 190
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleState, messageContent);
                //throttle voltage 191
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleVoltage_MV, messageContent);
                //throttle output percentage 192
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleOut_PCT, messageContent);
                */

                /*
                //Read brake sensor status 218
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_BrakeSensorStatus, messageContent);
                */

                /*
                //Turn on/off front light 22A
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_FrontLightOn, messageContent);
                //Turn on/off rear light 22B
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_RearLightOn, messageContent);
                //Turn on/off brake light 22D
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_BrakeLightOn, messageContent);
                */

                /*
                //controller real-time temperature 29c
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_MCTempValue_C, messageContent);
                //motor real-time temperature 2a3
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_MotorTempValue_C, messageContent);
                */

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

                GlobalService.SendDatesOnTime.Interval = 30;
                GlobalService.SendDatesOnTime.Start();
            }


        }

        private static byte[] CreatePayload()
        {
            byte[] payload = new byte[1024];
            payload[0] = 0;
            return payload;
        }

        // read battery data
        public static void ReadBatteryData()
        {
            if (!GlobalAppService.Instance.IsReadInnkrBattery)
            {
                return;
            }
            var GlobalService = GlobalAppService.Instance;

            if (!GlobalService.l_u_SerialPort.IsOpen)
                return;

            byte[] payload = CreatePayload();

            var messageContent1 = DateProcessing.InitializeMessageContent(
                da: 0x30,
                rff: (byte)CmdTpye.Request,
                len: 0x00,
                data: payload,
                sendEnabled: false,
                periodSendEnabled: false
            );
            var messageContent2 = DateProcessing.InitializeMessageContent(
                da: 0x31,
                rff: (byte)CmdTpye.Request,
                len: 0x00,
                data: payload,
                sendEnabled: false,
                periodSendEnabled: false
            );

            // ⭐ 统一发送所有 MessagesId
            foreach (var msgId in BatteryReadIds)
            {
                DateProcessing.SendMSG(msgId, messageContent1);
                DateProcessing.SendMSG(msgId, messageContent2);
            }
        }

        public static void ReadHomeBatteryInformation()
        {
            if (!GlobalAppService.Instance.IsReadInnkrBattery)
            {
                return;
            }
            var GlobalService = GlobalAppService.Instance;

            if (!GlobalService.l_u_SerialPort.IsOpen)
                return;

            byte[] payload = CreatePayload();

            var messageContent = DateProcessing.InitializeMessageContent(
                da: 0x30,
                rff: (byte)CmdTpye.Request,
                len: 0x00,
                data: payload,
                sendEnabled: false,
                periodSendEnabled: false
            );

            foreach (var msgId in BatteryInformationReadIds)
            {
                DateProcessing.SendMSG(msgId, messageContent);
            }
        }

        public static void ReadDiagnosticData()
        {
            var currentWindow = Application.Current;
            var GlobalService = GlobalAppService.Instance;
            if (true == GlobalService.l_u_SerialPort.IsOpen)
            {
                //发送标志
                GlobalService.IsStartSendDatas = true;

                //*** 存进去 ***//
                byte[] l_b_PloadData = new byte[1024];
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
                }
                catch (Exception ex)
                {
                    DevLogger.Log(ex.Message);
                }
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
                ///////////////////////////////////////////////////////////////////////////
                // 1. Read torque sensor status 0x19B
                messageContent = DateProcessing.InitializeMessageContent(
                                    da: (byte)0x10,
                                    rff: (byte)CmdTpye.Request,
                                    len: (byte)0x00,
                                    data: l_b_PloadData,
                                    sendEnabled: false,
                                    periodSendEnabled: false
                                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensState, messageContent);
                // 2. Read torque sensor zero voltage 0x19D
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensVoltageZero_MV, messageContent);
                // 2. Read torque sensor votlage 0x19C
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqSensVoltage_MV, messageContent);
                // 2. Read torque value 0x19E
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_TorqueValue_NM, messageContent);

                // =======================
                // Cadence Sensor Requests
                // =======================

                // 1. Read cadence signal count 0x204
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensPulseCount, messageContent);

                // 2. Read cadence value 0x205
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensValue_RPM, messageContent);

                // 3. Read cadence direction 0x206
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_CadSensDirection, messageContent);


                // =======================
                // Speed Sensor Requests
                // =======================

                // 4. Read real-time bike speed 0x215
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_BikeSpeed_KMH, messageContent);

                // 5. Read speed sensor error status 0x216
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_SpdSensError, messageContent);

                // =======================
                // Throttle Requests
                // =======================

                //throttle state 190
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleState, messageContent);
                //throttle voltage 191
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleVoltage_MV, messageContent);
                //throttle output percentage 192
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_ThrottleOut_PCT, messageContent);

                // =======================
                // eBrake Requests
                // =======================

                //Read brake sensor status 218
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_BrakeSensorStatus, messageContent);

                // =======================
                // Light Requests
                // =======================

                //Turn on/off front light 22A
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_FrontLightOn, messageContent);
                //Turn on/off rear light 22B
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_RearLightOn, messageContent);
                //Turn on/off brake light 22D
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_CTL_BrakeLightOn, messageContent);

                // =======================
                // Motor Requests
                // =======================

                //controller real-time temperature 29c
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_MCTempValue_C, messageContent);
                //motor real-time temperature 2a3
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0x10,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.MC_MNT_MotorTempValue_C, messageContent);

                //计算待发送数据的长度
                dataQueueLength = GlobalService.dataQueue.Count;

                GlobalService.SendDatesOnTime.Interval = 50;
                GlobalService.SendDatesOnTime.Start();
            }

        }

        private static readonly MessagesId[] BatteryInformationReadIds =
        {
            MessagesId.BMS_MNT_BMSModel,
            MessagesId.BMS_MNT_CellModel,
            MessagesId.GEN_CFG_Manufacturer,
            MessagesId.BMS_MNT_CellsInSeries,
            MessagesId.BMS_MNT_CellsInParallel,
            MessagesId.BMS_MNT_BatteryVoltage_V,
            MessagesId.BMS_MNT_DesignCapacity_mAH,
        };

        // 需要读取的 BMS 数据项（全部写在这里）
        private static readonly MessagesId[] BatteryReadIds = BatteryInformationReadIds
        .Concat(new[]
        {
            
            MessagesId.BMS_CFG_NominalVoltage_V,
            MessagesId.BMS_MNT_RealTimeClock,
            MessagesId.BMS_MNT_BatteryHealthDegree,
            MessagesId.BMS_MNT_BatterySoc_Pct,
            
            MessagesId.BMS_MNT_LeftCapacity_mAH,
            MessagesId.BMS_MNT_FullCapacity_mAH,
            MessagesId.BMS_MNT_BatteryCurrent_A,
            MessagesId.BMS_MNT_BatteryCycleCount,
            MessagesId.BMS_MNT_LastChargeTimeInterv_H,
            MessagesId.BMS_MNT_BatteryMaxCellTemp_C,
            MessagesId.BMS_MNT_BatteryMinCellTemp_C,
            MessagesId.BMS_MNT_CellTemp1_C,
            MessagesId.BMS_MNT_CellTemp2_C,
            MessagesId.BMS_MNT_CellTemp3_C,
            MessagesId.BMS_MNT_ChargeMosTemp_C,
            MessagesId.BMS_MNT_DischargeMosTemp_C,
            MessagesId.BMS_MNT_ChargeMosStatus,
            MessagesId.BMS_MNT_DischargeMosStatus,
            MessagesId.BMS_MNT_BatteryStatus,
            MessagesId.BMS_MNT_ChargerConnection,

            // 保护 & 限制相关
            MessagesId.BMS_MNT_MaxContinusDischargeCurrent_A,
            MessagesId.BMS_MNT_MaxChargeCurrent_A,
            MessagesId.BMS_MNT_CellLowVoltageProtect_mV,
            MessagesId.BMS_MNT_ChargeOverTempProtect_C,
            MessagesId.BMS_MNT_ChargeLowTempProtect_C,
            MessagesId.BMS_MNT_DischargeOverTempProtect_C,
            MessagesId.BMS_MNT_DischargeLowTempProtect_C,

            // Log
            MessagesId.BMS_MNT_Log,

            // Cell voltages
            MessagesId.BMS_MNT_CellVoltage_1_4_mV,
            MessagesId.BMS_MNT_CellVoltage_5_8_mV,
            MessagesId.BMS_MNT_CellVoltage_9_12_mV,
            MessagesId.BMS_MNT_CellVoltage_13_16_mV,
            MessagesId.BMS_MNT_BatteryMaxCellVoltage_V,
            MessagesId.BMS_MNT_BatteryMinCellVoltage_V,
            MessagesId.BMS_MNT_MaxCellDifferVoltage_V
        }).ToArray();


    }
}
