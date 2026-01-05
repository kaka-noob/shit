using BasicInf;
using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Userinterface;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.ViewModel;
using PublicDate;
using System;
using System.Collections.Generic;
//using InnkrDiagPortal.ProtocolLayer;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
//using InnkrDiagPortal.Public.Functions;
using static PublicDate.Date;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InnkrDiagPortal.ProtocolLayer
{
    public class DateProcessing
    {

        //数据打包函数（打包的数组，负载数组，数据段）
        //帧起始  目标地址  源地址  请求帧标记  报文ID  报文长度  数据段  校验段  帧结尾
        //1byte   1byte     1byte     1byte      2byte    2byte    nbyte   2byte  1byte
        public static UInt32 SendLoadData(ref Byte[] data, ref Byte[] data2, ref PublicDate.Date.DataPackMsg data1)
        {
            var currentWindow = Application.Current;
            var GlobalService = GlobalAppService.Instance;

            UInt32 l_u_SendDataCount = 0;
            //Array.Clear(data1.data, 0, data1.data.Length);

            data[l_u_SendDataCount++] = 0XAA;//帧头
            data[l_u_SendDataCount++] = data1.DA;//示情况而定
            data[l_u_SendDataCount++] = data1.SA;//示情况而定
            data[l_u_SendDataCount++] = data1.RFF;//示情况而定
            data[l_u_SendDataCount++] = (byte)data1.MsgId;//示情况而定
            data[l_u_SendDataCount++] = (byte)(data1.MsgId >> 8);
            data[l_u_SendDataCount++] = (byte)data1.Len;//示情况而定
            data[l_u_SendDataCount++] = (byte)(data1.Len >> 8);
            //数据段nbyte
            //复制data2的数据，到data数组中；从当前位置开始，长度为data1
            Array.Copy(data2, 0, data, l_u_SendDataCount, data1.Len);
            l_u_SendDataCount = (uint)(l_u_SendDataCount + data1.Len);
            //CRC校验
            uint l_u_Crc = Functions.CRC16_ModBus(data, 1, data1.Len + 7);
            data[l_u_SendDataCount++] = (byte)((l_u_Crc) & 0xFF);//小端模式
            data[l_u_SendDataCount++] = (byte)((l_u_Crc >> 8) & 0xFF);
            data[l_u_SendDataCount++] = 0XEE;//帧尾

            //调试用
            byte[] l_b_SendData = new byte[4096];
            Array.Copy(data, l_b_SendData, l_u_SendDataCount);

            currentWindow.Dispatcher.Invoke(() =>
            {
                string receivedString2 = Functions.ToHexString(l_b_SendData, 0, (int)l_u_SendDataCount);

                //print Debug info
                //              mainWindow.txtCommPrint.AppendText("Tx: " + receivedString2 + "\n");
            });

            return l_u_SendDataCount;
        }

        public static void ProcessReceivedData(byte[] receivedData, ref int Rcv_len)
        {
            var GlobalService = GlobalAppService.Instance;
            var currentWindow = Application.Current;

            uint Offset = 0;
            uint RecvTotalLen = 0;//总帧的长度
            uint RecvRealLen = 0;//数据的长度

            //while循环，寻找正确的数据端
            while (Rcv_len > 0)
            {
                if (Rcv_len <= 7)//防止数据过短
                {
                    break;
                }
                else
                {
                    //0xAA帧头 0xF0电脑的地址
                    if (0xAA == receivedData[Offset + 0] && 0xF0 == receivedData[Offset + 1])
                    {
                        //一帧数据总长度 = 数据段长度+（帧起始 + 目标地址 + 源地址 + 请求帧标志 + 报文ID + 数据长度）+（CRC校验+帧结尾）
                        //                     n           0        1          2         3         4 5       6 7          8 9     10
                        RecvTotalLen = (uint)(receivedData[Offset + 7] * 256 + receivedData[Offset + 6] + 8 + 3);//计算一帧数据段长度n
                        uint l_u_SourceCrc = Functions.CRC16_ModBus(receivedData, (Offset + 1), (RecvTotalLen - 4));//计算CRC校验
                        uint l_u_TargetCrc = (uint)(receivedData[Offset + RecvTotalLen - 2] * 256 + receivedData[Offset + RecvTotalLen - 3]);//收到的CRC校验
                        //Task.Run(() =>
                        //{
                        //    ////***调试用
                        //    mainWindow.Dispatcher.Invoke(() =>
                        //    {
                        //        string receivedString2 = Functions.ToHexString(receivedData, 0, receivedData.Length);
                        //        //mainWindow.txtSerialPort.AppendText("!" + MainWindow.l_s_RdMsg.MsgId.ToString("X") + "\n");
                        //        mainWindow.txtSerialPort.AppendText("!" + receivedString2 + "\n");
                        //        //mainWindow.txtSerialPort.AppendText(receivedData[Offset + RecvTotalLen - 1].ToString("X") + "\n");
                        //        //mainWindow.txtSerialPort.AppendText(l_u_SourceCrc.ToString("X") + "\n");
                        //        //mainWindow.txtSerialPort.AppendText(l_u_TargetCrc.ToString("X") + "\n");
                        //        mainWindow.txtSerialPort.AppendText("~~~~~~~~~~" + "\n");
                        //        //string result = BitConverter.ToString(MainWindow.l_s_RdMsg.Data);
                        //        //mainWindow.txtSerialPort.AppendText("#" + result + "\n");
                        //    });
                        //});
                        if (l_u_SourceCrc == l_u_TargetCrc && (0xEE == receivedData[Offset + RecvTotalLen - 1]))//判断数据是否正确，帧尾是否为EE
                        {
                            //获得真实的数据长度
                            RecvRealLen = (uint)(receivedData[Offset + 7] * 256 + receivedData[Offset + 6]);
                            byte[] realdata = new Byte[RecvRealLen];//数据段
                            Array.Copy(receivedData, Offset + 8, realdata, 0, RecvRealLen);

                            GlobalService.l_s_RdMsg.DA = receivedData[Offset + 1];
                            GlobalService.l_s_RdMsg.SA = receivedData[Offset + 2];
                            GlobalService.l_s_RdMsg.RFF = receivedData[Offset + 3];
                            GlobalService.l_s_RdMsg.MsgId = (uint)(receivedData[Offset + 5] * 256 + receivedData[Offset + 4]);//小端模式
                            GlobalService.l_s_RdMsg.Len = (uint)(receivedData[Offset + 7] * 256 + receivedData[Offset + 6]);//小端模式
                            GlobalService.l_s_RdMsg.Data = realdata;

                            Task.Run(() =>
                            {
                                ////***调试用
                                currentWindow.Dispatcher.Invoke(() =>
                                {
                                    string receivedString2 = Functions.ToHexString(GlobalService.l_s_RdMsg.Data, 0, GlobalService.l_s_RdMsg.Data.Length);
                                    //print Debug info
                                    //                           mainWindow.txtCommPrint.AppendText("Rx: 0x" + MainWindow.l_s_RdMsg.MsgId.ToString("X") + " " + receivedString2 + "\n");
                                });
                            });

                            Display.ProcesseBoot();
                            Display.ProcesseConfigure();
                            ReadUtil.ReadHomeBatteryInformation();
                            if (GlobalService.l_s_RdMsg.SA == 0x30) {
                                Display.ProcessBattery(BatteryVM.Instance1);
                            }
                            if (GlobalService.l_s_RdMsg.SA == 0x31)
                            {
                                GlobalVM.Instance.HasTwoBattery = true;
                                Display.ProcessBattery(BatteryVM.Instance2);
                            }
                            Offset++;
                            //break;//退循环
                        }
                        else
                        {
                            Offset++;
                        }

                        //***调试用
                        //string receivedString = Functions.ToHexString(MainWindow.receivedData, 0, Rcv_len);
                        //mainWindow.Dispatcher.Invoke(() =>
                        //{
                        //    mainWindow.txtSerialPort.AppendText("#" + MainWindow.l_s_RdMsg.MsgId.ToString("X") + "\n");
                        //    string result = BitConverter.ToString(MainWindow.l_s_RdMsg.Data);
                        //    mainWindow.txtSerialPort.AppendText("#" + result + "\n");
                        //});
                    }
                    else
                    {
                        Offset++;
                        if (Offset > Rcv_len - 5)
                        {
                            break;//退出循环
                        }
                    }
                }

            }

        }

        public static bool SendMSG(MessagesId messageID, MessageContent messageContent)
        {
            var GlobalService = GlobalAppService.Instance;

            byte[] l_b_SendData = new byte[4096];
            messageContent.dataPackMsg.MsgId = (uint)messageID;
            //是否发送使能
            if (messageContent.SendEnabled)
            {
                //周期发送使能
                if (messageContent.PeriodSendEnabled)
                {
                    messageContent.IsSent = true;

                }
                //不周期发送使能
                else
                {
                    messageContent.IsSent = true;
                }
            }
            else
            {
                messageContent.IsSent = false;

            }


            if (messageContent.IsSent)
            {
                //发送的总帧数据                      数据起始位        长度
                //缓存的数据（发送的总数据）           真实数据        帧数据 
                //MainWindow.l_u_SerialPort.Write(l_b_SendData, 0, (int)DateProcessing.SendLoadData(ref l_b_SendData, ref messageContent.dataPackMsg.Data, ref messageContent.dataPackMsg));

                DateProcessing.SendLoadData(ref l_b_SendData, ref messageContent.dataPackMsg.Data, ref messageContent.dataPackMsg);
                //获得有效长度，并创建数组
                int effectiveLength = Functions.GetEffectiveLength(l_b_SendData);
                byte[] ArrayToBeSent = new byte[effectiveLength];
                // 将有效数据复制到新数组中
                Array.Copy(l_b_SendData, ArrayToBeSent, effectiveLength);

                GlobalService.l_u_SerialPort.Write(ArrayToBeSent, 0, ArrayToBeSent.Length);

                //调试用
                /*
                mainWindow.Dispatcher.Invoke(() =>
                {
                    string receivedString2 = Functions.ToHexString(l_b_SendData, 0, effectiveLength);

                    //print Debug info
                    mainWindow.txtCommPrint.AppendText("Tx: " + receivedString2 + "\n");
                });
                */

                return true;
            }
            else
            {
                DateProcessing.SendLoadData(ref l_b_SendData, ref messageContent.dataPackMsg.Data, ref messageContent.dataPackMsg);
                //获得有效长度，并创建数组
                int effectiveLength = Functions.GetEffectiveLength(l_b_SendData);
                byte[] ArrayToBeSent = new byte[effectiveLength];
                // 将有效数据复制到新数组中
                Array.Copy(l_b_SendData, ArrayToBeSent, effectiveLength);

                GlobalService.dataQueue.Enqueue(ArrayToBeSent);

                return false;
            }

        }

        public static MessageContent InitializeMessageContent(byte da, byte rff, uint len, byte[] data, bool sendEnabled, bool periodSendEnabled)
        {
            MessageContent msgContent = new MessageContent
            {
                dataPackMsg = new DataPackMsg
                {
                    DA = da,
                    SA = GlobalAppService.Instance.SA,
                    RFF = rff,
                    Len = len,
                    Data = data
                },
                SendEnabled = sendEnabled,
                PeriodSendEnabled = periodSendEnabled,
            };

            return msgContent;
        }

    }
}


