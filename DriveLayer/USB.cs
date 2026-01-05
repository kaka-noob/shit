//using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Userinterface;
using InnkrDiagPortal.Utilities;
using System.IO.Ports;
using System.Windows;

namespace InnkrDiagPortal.DriveLayer
{
    public class USB
    {
        private DateTime lastProcessTime = DateTime.Now;
        private List<byte> dataBuffer = new List<byte>();


        public  byte[] ReceivedValidData;
        private Queue<byte[]> ReceivedDataQueue = new Queue<byte[]>();
        private object queueLock = new object();
        private static readonly object _serialLock = new object();

        public static uint ReceivedDatasCount = 0;
        //public static Byte[] receivedData = new Byte[1024];  //创建串口接收字节数组
        //public PublicDate.Date.DataPackMsg l_s_SdMsg;//发送数据
        //public PublicDate.Date.DataPackMsg l_s_RdMsg;//接收数据
        public DateProcessing dateProcessing = new DateProcessing();


        private Dictionary<string, SerialPort> _serialPorts = new Dictionary<string, SerialPort>();
        //public static SerialPort l_u_SerialPort = new SerialPort();


        public bool OpenSerialPort()
        {
            var GlobalService = GlobalAppService.Instance;
            var currentWindow = Application.Current;

            bool l_u_RetCode = false;

            if (true == GlobalService.l_u_SerialPort.IsOpen)
            {
                Array.Clear(GlobalService.receivedData, 0, GlobalService.receivedData.Length);
                GlobalService.l_u_SerialPort.DiscardInBuffer();
                CloseSerialPort();
            }

            if (true == GlobalService.l_u_SerialPort.IsOpen)
            {
                l_u_RetCode = false;
            }
            else
            {
                //串口设置
                GlobalService.l_u_SerialPort.PortName = GlobalService.CobSerialPortText;
                GlobalService.l_u_SerialPort.BaudRate = 115200;
                GlobalService.l_u_SerialPort.DataBits = 8;
                GlobalService.l_u_SerialPort.Parity = 0;
                GlobalService.l_u_SerialPort.StopBits = (StopBits)1;
                try
                {
                    GlobalService.l_u_SerialPort.DataReceived += new SerialDataReceivedEventHandler(ReceiveData); //订阅委托 只有订阅委托之后，我们才可以处理接收数据的事件
                    GlobalService.l_u_SerialPort.Open(); //打开串口

                    //                    listenThread = new Thread(() => ReceiveData());//开启一个线程来不断的接收数据
                    //                    listenThread.IsBackground = true;
                    //                    listenThread.Start();

                    GlobalService.l_u_SerialOpenStatus = true;
                    l_u_RetCode = true;
                }
                catch
                {
                    l_u_RetCode = false;
                }
            }

            return l_u_RetCode;
        }

        public bool CloseSerialPort()
        {
            bool l_u_RetCode = false;
            var GlobalService = GlobalAppService.Instance;

            try
            {
                GlobalService.l_u_SerialPort.Close();

                GlobalService.rx_thread_stop_flag = true;

                GlobalService.rx_thread_stop_flag = false;

                l_u_RetCode = true;

                GlobalService.l_u_SerialOpenStatus = false;
            }
            catch (Exception)
            {

                MessageBox.Show("串口关闭失败！");
            }
            return l_u_RetCode;
        }

        public void ReceiveData(object sender, SerialDataReceivedEventArgs e)
        {
            var GlobalService = GlobalAppService.Instance;
            var currentWindow = Application.Current;

            lock (_serialLock)
            {
                int Rcv_len = 0;
                try
                {
                    if (GlobalService.l_u_SerialPort.IsOpen == false)
                    {
                        return;
                    }
                    //串口的缓存区要尽快的读出来，不然一直阻塞在缓存区
                    Rcv_len = GlobalService.l_u_SerialPort.BytesToRead;
                    //在后台处理接收的程序
                    Task.Run(() =>
                    {
                        lock (_serialLock)
                        {
                            //接收的数据量过大
                            if (Rcv_len > GlobalService.receivedData.Length)
                            {
                                Array.Clear(GlobalService.receivedData, 0, GlobalService.receivedData.Length);
                                GlobalService.l_u_SerialPort.DiscardInBuffer();
                                DevLogger.Log("数据过大，退出" + "\n");
                            }
                            else if (Rcv_len > 0)
                            {
                                GlobalService.l_u_SerialPort.Read(GlobalService.receivedData, 0, Rcv_len);
                                GlobalService.l_n_ReciveTimeCount = GlobalService.l_n_SystemTimeCount;

                                //获取有效的数据段
                                try
                                {
                                    ReceivedValidData = Functions.TrimData(GlobalService.receivedData, Rcv_len);
                                    //mainWindow.Dispatcher.Invoke(() =>
                                    //{
                                    //    string receivedString = Functions.ToHexString(ReceivedValidData, 0, Rcv_len);
                                    //    mainWindow.txtCommPrint.AppendText(Rcv_len + "\n");
                                    //    mainWindow.txtCommPrint.AppendText(receivedString + "\n\n");
                                    //});
                                }
                                catch (Exception trimEx)
                                {
                                    DevLogger.Log("TrimData异常: " + trimEx.Message + "\n");
                                }
                                //排队等候处理
                                lock (queueLock)
                                {
                                    ReceivedDataQueue.Enqueue(ReceivedValidData);
                                }
                                try
                                {
                                    Rcv_len = ReceivedValidData.Length;
                                    //mainWindow.Dispatcher.Invoke(() =>
                                    //{
                                    //    mainWindow.txtCommPrint.AppendText("Rcv_len：" + Rcv_len + "\n");
                                    //});

                                    //if (ReceivedValidData[4] == 40)
                                    //{
                                    //    int i = 0;
                                    //}
                                    DateProcessing.ProcessReceivedData(ReceivedValidData, ref Rcv_len);
                                }
                                catch (Exception taskEx)
                                {
                                    string receivedString = Functions.ToHexString(ReceivedValidData, 0, Rcv_len);
                                    DevLogger.Log("******" + receivedString + "\n\n");
                                    DevLogger.Log("数据处理异常: " + taskEx.Message + "\n");
                                }
                            }
                            if (GlobalService.Is_Json_WriteToECO_SendStart)
                            {
                                Display.ProcessWriteToDevice();
                            }

                            if (GlobalService.Is_Json_ReadFromDevice_SendStart)
                            {
                                Display.ProcessReadFromECO();
                            }

                            if (GlobalService.Is_Diagnostic_ReceiveFlag)
                            {
                                Display.ProcessDiagnostic();
                            }

                            Display.ProcessGeneralReceive();
                        }
                    });

                }
                catch (Exception eInfo)
                {
                    DevLogger.Log("软件异常: " + eInfo.Message + "\n");
                }
            }

            Thread.Sleep(1);//延时用于区分帧间隔
        }


    }
}

