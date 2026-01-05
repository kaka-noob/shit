using InnkrDiagPortal.ProtocolLayer;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PublicDate.Date;
using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.ViewModel;
using InnkrDiagPortal.Utilities;

namespace InnkrDiagPortal.LogiclaLayer
{
    public class Update
    {
        public static void SendStateMachine()
        {
            var GlobalService = GlobalAppService.Instance;
            var updateVM = UpdateVM.Instance;

            MessageContent messageContent = new MessageContent();
            byte[] l_b_PloadData = new byte[1024];
            byte[] l_b_SendData = new byte[4096];


            //DevLogger.Log(GlobalService.l_n_SendStep);

            //跟随GlobalService.l_n_SendStep
            if (GlobalService.l_n_LastSendStep != GlobalService.l_n_SendStep)
            {
                GlobalService.l_u_SendCount = 0;
                GlobalService.l_n_LastSendStep = GlobalService.l_n_SendStep;
            }
            if (GlobalService.l_n_SendStep == Upgrade.SWakeUp && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= 2))//50ms
            {
                //写请求报文
                l_b_PloadData[0] = 1;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0xF1,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x01,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.DBX_CTL_SetWakeUp, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount = 0;
            }
            else if ((GlobalService.l_n_SendStep == Upgrade.SSessionControl) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))//100ms
            {
                //写请求报文
                l_b_PloadData[0] = 2;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x01,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_DiagSessionControl, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 56)//1400ms
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SCommunicationSilentl) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0xFF,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x01,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_CommunicationControl, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;

                if ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_ReciveTimeCount) >= 80  //25*80=2000,2秒种没有收到报文
                || (GlobalService.l_u_SendCount >= 50))                             //25*4*50=5000,5S 超时，则继续执行后续流程
                {
                    GlobalService.l_n_SendStep = Date.Upgrade.SBootloaderVersion;
                    GlobalService.l_u_SendCount = 0;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SBootloaderVersion) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_INF_BootloaderVersion, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//50*25*4=5000，5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SHardwareVersion) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x00,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CFG_HardwareVersion, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Upgrade.SReadSecurityAccess) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                Array.Clear(l_b_PloadData, 0, l_b_PloadData.Length);
                l_b_PloadData[0] = 4;
                l_b_PloadData[1] = 1;
                l_b_PloadData[2] = 0;
                l_b_PloadData[3] = 0;
                l_b_PloadData[4] = 0;
                l_b_PloadData[5] = 0;
                l_b_PloadData[6] = 0;
                l_b_PloadData[7] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)8,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_SecurityAccess, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SSecurityAccess) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 4;
                l_b_PloadData[1] = 2;
                l_b_PloadData[2] = 1;
                l_b_PloadData[3] = 2;
                l_b_PloadData[4] = 3;
                l_b_PloadData[5] = 4;
                l_b_PloadData[6] = 0;
                l_b_PloadData[7] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x08,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_SecurityAccess, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SEresaCmd) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                if (GlobalService.l_u_SendCount % 150 == 0)//
                {
                    l_b_PloadData[0] = (byte)Date.DownloadCmd.EresaCmd;
                    l_b_PloadData[1] = (byte)0x01;
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)updateVM.UpdataDeviceId,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)0x02,
                        data: l_b_PloadData,
                        sendEnabled: true,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_DownloadCmd, messageContent);
                }

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 150)//15秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SReadMaxFrameSize) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = (byte)DownloadCmd.MaxFrameSize; //读取最大文件长度
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)1,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_DownloadCmd, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Upgrade.SSendFirmwareParamete) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = (byte)DownloadCmd.FirmwareParamete;//发送bin文件大小
                l_b_PloadData[1] = (byte)(updateVM.l_u_FileSize & 0xFF);
                l_b_PloadData[2] = (byte)((updateVM.l_u_FileSize >> 8) & 0xFF);
                l_b_PloadData[3] = (byte)((updateVM.l_u_FileSize >> 16) & 0xFF);
                l_b_PloadData[4] = (byte)((updateVM.l_u_FileSize >> 24) & 0xFF);
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)5,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_DownloadCmd, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SSendFirmwareTransferParameter) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = (byte)Date.DownloadCmd.FirmwareTransferParameter;//发送每帧报文长度和传数报文数量
                l_b_PloadData[1] = (byte)(GlobalService.MaxFrameSize & 0xFF);
                l_b_PloadData[2] = (byte)((GlobalService.MaxFrameSize >> 8) & 0xFF);
                GlobalService.l_u_FrameNumber = updateVM.l_u_FileSize / GlobalService.MaxFrameSize;
                if (updateVM.l_u_FileSize % GlobalService.MaxFrameSize > 0)
                {
                    GlobalService.l_u_FrameNumber++;
                }
                l_b_PloadData[3] = (byte)(GlobalService.l_u_FrameNumber & 0xFF);
                l_b_PloadData[4] = (byte)((GlobalService.l_u_FrameNumber >> 8) & 0xFF);
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0x05,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_DownloadCmd, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SSendFirmwareTransmission))
            {
                
                if (GlobalService.l_u_UpDateSendFlage == 1)
                {
                    GlobalService.num++;

                    int l_u_Readlen = updateVM.UpdateFilesStream.Read(l_b_PloadData, 0, (int)GlobalService.MaxFrameSize);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)updateVM.UpdataDeviceId,
                        rff: (byte)CmdTpye.Request,
                        len: (uint)l_u_Readlen,
                        data: l_b_PloadData,
                        sendEnabled: true,
                        periodSendEnabled: false
                    );
                    GlobalService.l_u_UpDateSendFlage = 0;
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_FirmwareTransmission, messageContent);

                    GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                }
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 1200)//120秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SSendFirmwareCRC) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                if (GlobalService.l_u_SendCount == 0)
                {
                    l_b_PloadData[0] = (byte)DownloadCmd.FirmwareCRC;//发送每帧报文长度和传数报文数量
                    l_b_PloadData[1] = (byte)(updateVM.FileSendCrc & 0xFF);
                    l_b_PloadData[2] = (byte)((updateVM.FileSendCrc >> 8) & 0xFF);
                    l_b_PloadData[3] = (byte)((updateVM.FileSendCrc >> 16) & 0xFF);
                    l_b_PloadData[4] = (byte)((updateVM.FileSendCrc >> 24) & 0xFF);
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)updateVM.UpdataDeviceId,
                        rff: (byte)CmdTpye.Request,
                        len: (byte)5,
                        data: l_b_PloadData,
                        sendEnabled: true,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.GEN_CTL_DownloadCmd, messageContent);

                    DevLogger.Log("Firmware CRC: 0x"
                                + Functions.ToHexString(l_b_PloadData, 4, 1)
                                + Functions.ToHexString(l_b_PloadData, 3, 1)
                                + Functions.ToHexString(l_b_PloadData, 2, 1)
                                + Functions.ToHexString(l_b_PloadData, 1, 1) + "\r\n");

                }
                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 50)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Date.Upgrade.SReadFirmwareVersion) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 0;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)updateVM.UpdataDeviceId,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)0,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_INF_SoftwareVersion, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                if (GlobalService.l_u_SendCount >= 100)//5秒超时
                {
                    GlobalService.l_u_SendCount = 0;
                    GlobalService.l_n_SendStep = Upgrade.SUpdateFail;
                }
            }
            else if ((GlobalService.l_n_SendStep == Upgrade.SDisableCommunicationSilentl) && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                //mainWindow.Dispatcher.Invoke(() =>
                //{
                //    mainWindow.txtSerialPort.Text += "@@@@@@@" + "\r\n";
                //});
                l_b_PloadData[0] = 1;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0xFF,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)1,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.GEN_CTL_CommunicationControl, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount++;
                //mainWindow.Dispatcher.Invoke(() =>
                //{
                //    mainWindow.txtSerialPort.Text += "GlobalService.l_u_SendCount:" + GlobalService.l_u_SendCount + "\r\n";
                //});
                if (GlobalService.l_u_SendCount >= 50)
                {
                    GlobalService.l_u_SendCount = 0;
                    //GlobalService.l_n_SendStep = Date.Upgrade.SUpdateFail;
                    GlobalService.l_n_SendStep = Upgrade.SDisableWakeUp;
                }
            }

            if (GlobalService.l_n_SendStep == Upgrade.SDisableWakeUp && ((GlobalService.l_n_SystemTimeCount - GlobalService.l_n_LocalTimeCount) >= Date.SEND_INTERVAL_TIME))
            {
                l_b_PloadData[0] = 1;
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0xF1,
                    rff: (byte)CmdTpye.Request,
                    len: (byte)1,
                    data: l_b_PloadData,
                    sendEnabled: true,
                    periodSendEnabled: false
                );
                DateProcessing.SendMSG(MessagesId.DBX_CTL_SetWakeUp, messageContent);

                GlobalService.l_n_LocalTimeCount = GlobalService.l_n_SystemTimeCount;
                GlobalService.l_u_SendCount = 0;
            }
            if (GlobalService.l_n_SendStep == Date.Upgrade.SUpdateFail)
            {
                GlobalService.l_u_UpdateStatus = 2;
                updateVM.UpdateFilesStream.Close();
                DevLogger.Log("Update Fail \r\n\n");

                updateVM.BtnUpdateContent = "Update";
                GlobalService.l_n_SendStep = Date.Upgrade.SNone;
            }
        }

    }
}
