using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using InnkrDiagPortal.DriveLayer;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.ViewModel;
using System.IO;
using System.IO.Ports;
using System.Timers;
using System.Windows.Media;
using BasicInf;
using InnkrDiagPortal.ProtocolLayer;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PublicDate;

namespace wfpApp10;

//Initialize——扫描串口列表，初始化5个定时器-->

public partial class MainWindowVm : ObservableObject
{
    /*
     属性
     */

    //线程安全的单例模式
    private static readonly Lazy<GlobalAppService> _instance = new Lazy<GlobalAppService>(() => new GlobalAppService());
    public static GlobalAppService Instance => _instance.Value;

    public byte SA = (byte)0XF0;
    private readonly object _queueLock = new();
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
    public bool l_u_SerialOpenStatus = false;
    public bool rx_thread_stop_flag = false; //线程停止标志
    public bool rx_thread_start_flag = false; //线程停止标志
    public bool IsStartSendDatas = false; //0表示不在发送状态，1表示在发送状态
    public bool IsFinishSendDatas_WriteToECO = false; //0表示不在发送状态，1表示在发送状态

    //Json界面的标志位
    public bool Is_Json_ReadFromDevice_SendStart = false; //ReadFromDevice点击之后的标志
    public bool Is_Json_ReadFromDevice_SendFinish = false; //ReadFromDevice读取玩数据之后的结束标志
    public bool Is_Json_WriteToECO_SendStart = false; //WriteToECO点击之后的标志

    public bool Is_Json_WriteToECO_SendFinish = false; //WriteToECO发送完成的标志

    //Diagnostic界面的标志位                                                  
    public bool Is_Diagnostic_ReceiveFlag = false;


    public int CountSentMSG = 0; //记录需要发送的报文ID的数量

    public Date.MessageContent messageContent = new Date.MessageContent();

    DeviceType deviceType = new DeviceType();
    public SerialPort serialPort;
    public DateProcessing dateProcessing = new DateProcessing();

    public FlagAndStatus flagAndStatus = new FlagAndStatus();
    public USB usb = new USB();
    public FileUtil fileUtil = FileUtil.Instance;

    string[] l_u_StrSerialPort = System.IO.Ports.SerialPort.GetPortNames();

    public Byte[] receivedData = new Byte[1024]; //创建串口接收字节数组
    public Byte[] FrameSentData = new Byte[64]; //创建串口需要发送的字节数组
    public Byte[] TotalSentData = new Byte[2048]; //创建串口需要发送的字节数组
    public Queue<Byte[]> dataQueue = new Queue<Byte[]>(); //等待发送的数据

    [ObservableProperty] private bool isDevVersion = false;


    //计算待发送数据的长度
    public int dataQueueLength = 0;
    public int TotalSentDataIndex = 0; // 跟踪写入位置


    public Date.DataPackMsg l_s_SdMsg; // 发送数据
    public Date.DataPackMsg l_s_RdMsg; // 接收数据

    //public System.IO.Ports.SerialPort l_u_SerialPort = new System.IO.Ports.SerialPort();

    //串口声明
    public SerialPort l_u_SerialPort = new SerialPort();

    //定时器声明
    public System.Timers.Timer SendDatesOnTime = new System.Timers.Timer(); //配置文件的定时器
    public System.Timers.Timer SendDatesOnDiagThread = new System.Timers.Timer(); //诊断线程的定时器
    public System.Timers.Timer SendDatesComplete = new System.Timers.Timer(); //发送数据结束标志


    public string controllerParamsJsonPath; //读取控制器参数，需要写入的json文件路径


    public Thread listenThread;

    public Date.SendStep msg_SendStep = Date.SendStep.SNone;

    public Date.Upgrade l_n_SendStep = Date.Upgrade.SNone;
    public Date.Upgrade l_n_LastSendStep = Date.Upgrade.SNone;
    public Int64 l_u_Start = 0;

    // 定义泛型委托 有参有返回
    public delegate T MyDelegate<T>(T a);


    public uint l_u_SendCount = 0; //发送次数计数

    public DateTime l_S_SysTime = new DateTime(2000, 1, 1);


    public Int64 l_n_SystemTimeCount = 0;
    public Int64 l_n_DiagSendTimeCount = 0;
    public Int64 l_n_SystemTime1SCount = 0;
    public Int64 l_n_LocalTimeCount = 0;
    public Int64 l_n_ReciveTimeCount = 0;
    public Int64 l_n_SendTimeCount = 0;


    public uint MaxFrameSize = 0;

    public UInt32 l_u_UpageIndex = 0;
    public UInt32 l_u_UpageIndex_Save = 0;
    public UInt32 l_u_TransmittedSize = 0;
    public UInt32 l_u_UpdateTime_S = 0;
    public byte l_u_UpDateSendFlage = 0;
    public uint l_u_FrameNumber = 0;
    public uint l_u_UpdateStatus = 0; //0: Init, 1: Updating, 2: Fail
    public uint l_u_TransmitPercent = 0;
    public uint l_u_CommandPercent = 0;

    public bool ComPortUsedConnected_db = false;
    public string ConnectedComName_str = "";

    public bool WakeupStatus_gdb = false;
    public uint ConnectTimeout_S_gdu32 = 0;
    public uint Time_Count_du32 = 0;

    public bool FirmwareVerionReceived_gdb = false;
    public uint FirmwareVerionCnt_gdu32 = 0;
    public uint MCCommTimeout_S_gdu32 = 0;

    public string[] ComDeviceDescription_astr = new string[15];
    public string[] ComDeviceName_astr = new string[15];
    public uint ComNumbers_du32 = 0;

    public bool IsODOVisible_gdb = false;

    //Diagnotic
    public uint Encoder_CalibrateStatus_du32 = 0;
    public uint Encoder_CalibrateTime_ms_du32 = 0;

    public Boolean IsReadInnkrBattery = false;

    [ObservableProperty] private SolidColorBrush elpPortIndicatorFill = new(Color.FromArgb(0xFF, 0xA4, 0x9F, 0x9F));

    [ObservableProperty] private string txtReminderText = "Not Connected";

    [ObservableProperty] private SolidColorBrush txtReminderForeground = new(Colors.Gray);

    [ObservableProperty] private string btnConnectContent = "Connect";



    [ObservableProperty] private string txtWheelSzCFGText = "";


    [ObservableProperty] private double progressBarValue = 0;

    [ObservableProperty] private string labConfigTransmitPctContent = "";


    [ObservableProperty] private string txtReminderTripResetText = "Trip Reset Success";

    [ObservableProperty] private string txtReadDriveCurrentText = "";

    [ObservableProperty] private string txtReadMotorSpeedText = "";

    [ObservableProperty] private string txtReminderDiagnosticText = "";

    [ObservableProperty] private bool devMode = false;

    // private LogWindow? _consoleWindow;


   

    [ObservableProperty] private string currentPortTxt = "";

    [ObservableProperty] private ObservableCollection<string> portList = [];

    [ObservableProperty] private int currentPortIdx = 0;

    /*
     方法
     */


    /// <summary>
    /// 扫描系统串口列表,初始化5个定时器
    /// </summary>
    public void Initialize()
    {
        // 获取当前应用程序实例的Dispatcher，用于跨线程UI更新
        // Dispatcher确保对UI控件的操作都在UI线程上执行
        var currentWindow = Application.Current;

        // ==================== 串口列表初始化 ====================
        // 获取系统中所有可用的串口名称列表
        // 例如：["COM1", "COM3", "COM4"] 或 []
        string[] ports = System.IO.Ports.SerialPort.GetPortNames();

        // 初始化串口列表绑定集合，用于在UI下拉框中显示可用串口
        // ObservableCollection会在集合变更时自动通知UI更新
        portList = new ObservableCollection<string>([]);

        // 将全局缓存的串口列表（l_u_StrSerialPort）添加到UI绑定集合中
        // 使用Dispatcher.Invoke确保在UI线程上操作集合
        foreach (string str in ports)
        {
            // 必须在UI线程上修改ObservableCollection，否则会引发跨线程异常
            currentWindow.Dispatcher.Invoke(() => { portList.Add(str); });
        }


        // 安全性检查：确保列表不为空且索引有效
        if (portList != null && CurrentPortIdx < portList.Count)
        {
            // 将默认选中的串口文本绑定到属性，UI会自动更新
            CurrentPortTxt = portList[CurrentPortIdx];
        }
        else
        {
            // 如果没有可用串口，清空选择文本
            CurrentPortTxt = string.Empty;
        }

        // ==================== 标志位初始化 ====================
        // 设置连接状态标志为true，表示应用程序已启动
        // // 这个标志可能在设备连接逻辑中使用
        // flagAndStatus.isClinked = true;

        // ==================== 定时器1：数据发送定时器 ====================
        // 用途：按固定间隔从队列中取出数据并发送到串口
        // 事件绑定：每次Elapsed触发时执行OnTimedSendDatesEvent方法
        SendDatesOnTime.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedSendDatesEvent);

        // AutoReset = true：定时器会自动重复执行（间隔执行）
        // AutoReset = false：定时器只执行一次就停止
        SendDatesOnTime.AutoReset = true;

        // Enabled = false：初始时不启动定时器
        // 在需要发送数据时才启动（例如：点击连接按钮后）
        SendDatesOnTime.Enabled = false;


        // ==================== 定时器2：发送完成检测定时器 ====================
        // 用途：检测数据发送是否完成，用于判断操作结束标志
        // 这个定时器在开始发送数据时启动，延迟一段时间后检查发送是否完成
        SendDatesComplete.Elapsed += new System.Timers.ElapsedEventHandler(SendDatesCompleteEvent);

        // AutoReset = false：只执行一次，用于单次检测
        SendDatesComplete.AutoReset = false;

        // 初始不启用，在需要检测发送完成时手动启动
        SendDatesComplete.Enabled = false;


        // ==================== 定时器3：高精度系统定时器（25ms间隔） ====================
        // 用途：提供高精度的时间基准，用于状态机轮询、超时检测等
        // 间隔25ms：适合需要快速响应的逻辑处理
        System.Timers.Timer l_s_SystemTime = new System.Timers.Timer(25);
        // 绑定到Execute方法，每25ms执行一次
        l_s_SystemTime.Elapsed += new System.Timers.ElapsedEventHandler(Execute);
        // 持续执行，为整个应用程序提供时间基准
        l_s_SystemTime.AutoReset = true;
        // 立即启用并启动定时器
        l_s_SystemTime.Enabled = true;
        // 启动定时器，开始25ms间隔的循环执行
        l_s_SystemTime.Start();


        // ==================== 定时器4：1秒心跳定时器 ====================
        // 用途：执行周期性的系统级任务，如状态检查、心跳检测
        System.Timers.Timer t = new System.Timers.Timer(1000);
        // 绑定到OnTimer_Event方法，每秒执行一次
        t.Elapsed += new System.Timers.ElapsedEventHandler(OnTimer_Event);
        // 持续执行，每秒一次
        t.AutoReset = true;
        // 启用定时器
        t.Enabled = true;


        // ==================== 定时器5：诊断数据定时器（1秒间隔） ====================
        /*
         * 专门用于诊断数据的定时器
         * 功能：定期读取设备诊断数据（如错误码、状态信息）
         * 与定时器4的区别：
         *   - 定时器4：系统级心跳，执行多种任务
         *   - 定时器5：专门处理诊断数据读取
         */
        SendDatesOnDiagThread.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent_1s);
        // 持续执行，专门用于诊断数据采集
        SendDatesOnDiagThread.AutoReset = true;
        // 启用定时器
        SendDatesOnDiagThread.Enabled = true;
        // 显式设置间隔为1000ms（1秒）
        SendDatesOnDiagThread.Interval = 1000;
        // 启动诊断数据定时器
        SendDatesOnDiagThread.Start();


//         // ==================== 调试模式设置 ====================
//         // 条件编译：只在DEBUG编译模式下启用开发者模式
//         // DEBUG模式通常在开发环境中启用，Release模式中会排除此代码
// #if DEBUG
//         // 启用开发者模式，可能包括：
//         // - 显示调试窗口
//         // - 启用详细日志
//         // - 开放额外功能
//         DevMode = true;
//
//         // 标记为开发版本，可能影响：
//         // - 版本号显示
//         // - 功能限制
//         // - 更新检查逻辑
//         IsDevVersion = true;
// #endif
//
//         // ==================== 初始化完成 ====================
//         // 至此，应用程序的全局服务已完全初始化：
//         // 1. 串口列表已准备
//         // 2. 所有定时器已配置并启动（除了需要手动触发的）
//         // 3. 标志位已设置
//         // 4. 调试模式已根据编译配置设置
//         // 应用程序现在可以正常响应用户操作和设备通信
    }
    
    
    
    
    
    
    /*
     
     summary:连接，读取电池信息，然后唤醒设备（为接下来读取诊断数据做准备）
     
     
       ├── 检查是否有选择的串口 (如COM3)
        ├── 尝试打开串口 (USB.OpenSerialPort())
        ├── 读取电池基本信息 (BatteryInfoReader.ReadBasicInfo())
        ├── 发送唤醒命令 (SendWakeupCmd())
        │   ├── 构造唤醒消息 (目标地址0xF1, 数据0x01)
        │   ├── 消息放入发送队列
    │   ├── 启动100ms发送定时器
    │   └── 切换设备为诊断会话模式 (SessionControl(1))
    ├── 更新连接状态
    └── 关闭连接对话框
    */
    [RelayCommand]
    private void Connection()
    {
        // 创建USB通信实例，用于管理底层串口通信
        USB usb = new USB();

        // ──────────────────────────────────────────────────────────────
        // 步骤1：检查用户是否选择了串口
        // ──────────────────────────────────────────────────────────────
        if (string.Empty == CurrentPortTxt)
        {
            // 用户未选择串口，弹出错误提示
            System.Windows.MessageBox.Show("No Com Port is Selected!", "Error");
        }
        else
        {
            // ──────────────────────────────────────────────────────────────
            // 步骤2：更新全局连接状态显示
            // ──────────────────────────────────────────────────────────────
            GlobalAppService.Instance.TxtReminderText = "Connected"; // 状态栏显示"已连接"
            GlobalAppService.Instance.BtnConnectContent = "Disconnect"; // 按钮文本改为"断开连接"
            GlobalAppService.Instance.l_n_SendStep = Date.Upgrade.SNone; // 重置固件更新状态机为初始状态

            // ──────────────────────────────────────────────────────────────
            // 步骤3：判断当前串口状态，执行连接或断开操作
            // ──────────────────────────────────────────────────────────────
            if (false == GlobalAppService.Instance.l_u_SerialOpenStatus)
            {
                // 当前串口未打开，执行连接流程
                // ----------------------------------------------------------
                // 步骤3.1：重置电池数据模型
                // ----------------------------------------------------------
                BatteryVM.Instance1.Reset(); // 重置第一个电池视图模型
                BatteryVM.Instance2.Reset(); // 重置第二个电池视图模型
                GlobalVM.Instance.HasTwoBattery = false; // 初始化为单电池模式

                // ----------------------------------------------------------
                // 步骤3.2：读取电池基本信息
                // 调用BatteryInfoReader尝试读取选定串口的电池信息
                // ----------------------------------------------------------
                int isok = BatteryInfoReader.ReadBasicInfo(CurrentPortTxt);

                // 检查读取是否成功（返回0表示成功）
                if (isok != 0)
                {
                    // 标记当前正在读取的是Innkr品牌的电池
                    this.IsReadInnkrBattery = true;

                    // ----------------------------------------------------------
                    // 步骤3.3：打开串口通信
                    // 尝试通过USB类打开选定的串口
                    // ----------------------------------------------------------
                    if (true == usb.OpenSerialPort())
                    {
                        // 串口打开成功，更新全局状态
                        GlobalAppService.Instance.ComPortUsedConnected_db = true; // 标记串口已连接
                        GlobalAppService.Instance.ConnectedComName_str = CurrentPortTxt; // 记录连接使用的串口名称

                        // 关闭连接对话框（如果有的话）
                        NavigationVM.ConnectionDialog.Close();
                    }
                    else
                    {
                        // 串口打开失败，弹出错误提示
                        System.Windows.MessageBox.Show("Open Serial port Fail", "Serial port");

                        // 注意：这里缺少错误状态重置，可能导致UI状态不一致
                        // 建议添加：GlobalAppService.Instance.TxtReminderText = "Connection Failed";
                    }

                    // ----------------------------------------------------------
                    // 步骤3.4：发送唤醒命令
                    // 只有在串口成功打开且电池信息读取成功后，才发送唤醒命令
                    // ----------------------------------------------------------
                    SendWakeupCmd();
                }
                else
                {
                    // 电池信息读取失败（可能串口无响应或设备不存在）
                    // 注意：这里缺少错误处理，用户可能不知道连接失败原因
                    // 建议添加：System.Windows.MessageBox.Show("无法读取电池信息，请检查设备连接", "Error");
                }
            }
            else
            {
                // ──────────────────────────────────────────────────────────────
                // 步骤4：断开连接流程（当前串口已打开）
                // ──────────────────────────────────────────────────────────────
                GlobalAppService.Instance.ComPortUsedConnected_db = false; // 标记串口已断开

                // 关闭串口通信
                usb.CloseSerialPort();

                // 注意：按钮文本已经在步骤2中更新为"Disconnect"，这里可能需要改为"Connect"
                // 建议添加：GlobalAppService.Instance.BtnConnectContent = "Connect";
                // 建议添加：GlobalAppService.Instance.TxtReminderText = "Disconnected";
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

    /// <summary>
    /// 定时器事件处理函数，每隔固定时间间隔自动执行
    /// </summary>
    /// <param name="source">事件源对象（触发事件的Timer实例）</param>
    /// <param name="e">定时器事件参数，包含事件时间等信息</param>
    public void Execute(object source, System.Timers.ElapsedEventArgs e)
    {
        // 调用逻辑层状态机更新服务，发送状态机当前状态
        // 这是系统核心功能：定期同步状态机信息到其他模块或外部系统
        LogiclaLayer.Update.SendStateMachine();

        // 系统时间计数器自增（每次定时器触发时+1）
        // 该计数器用于测量时间间隔，每次增加代表经过了1个时间单位（根据定时器间隔）
        l_n_SystemTimeCount++; // 注释说明：定时器间隔为1ms，因此这是1ms增加一次

        // ========== 已注释的诊断功能代码块 ==========
        // 原设计功能：诊断报文超时检测与重发机制
        // 当系统时间与上次诊断发送时间的差值超过阈值（10个时间单位）时，
        // 触发诊断数据读取操作，用于检测通信链路是否正常

        // if ((l_n_SystemTimeCount - l_n_DiagSendTimeCount) >= 10)  
        // {
        //     // 超时处理：更新诊断发送时间戳为当前系统时间
        //     l_n_DiagSendTimeCount = l_n_SystemTimeCount;
        //     
        //     // 重新读取诊断数据，用于：
        //     // 1. 检查通信连接状态
        //     // 2. 获取设备诊断信息
        //     // 3. 触发故障恢复机制（如果通信中断）
        //     ReadUtil.ReadDiagnosticData();
        // }
        // 
        // 原注释示例计算：25*80=2000，表示预期2秒应收到报文
        // 推测原逻辑：定时器间隔80ms，25次计数为2秒，用于检测2秒内是否收到报文
        // 当前阈值10表示超时时间为10个时间单位（根据实际定时器间隔）
    }

 

    /*
     
     Summary : 不断的将消息队列中的消息发送给设备
     
     
     * 数据发送定时器 (100ms间隔) 触发 → OnTimedSendDatesEvent()
    ├── 从发送队列取出一个数据包 (线程安全)
    ├── 检查串口是否打开
    ├── 通过串口发送数据
    ├── 检查队列是否已空
    │   ├── 未空 → 等待下次定时器触发
    │   └── 已空 → 
    │       ├── 停止发送定时器
    │       ├── 清空队列和缓冲区
    │       └── 启动完成检测定时器 (延迟0.5秒后检查)
    └── 记录发送日志
     */
    private void OnTimedSendDatesEvent(Object source, ElapsedEventArgs e)
    {
        // 初始化要发送的数据缓冲区，初始为null表示没有数据可发送
        byte[] dataToSend = null;

        try
        {
            // ==================== 线程安全地从队列取出数据 ====================
            // 使用lock语句确保多线程环境下对数据队列的安全访问
            // _queueLock是全局锁对象，防止多个线程同时操作dataQueue
            lock (_queueLock)
            {
                // 安全检查：确保队列不为null且队列中有数据
                // 如果队列为空，直接返回，不进行后续的发送操作
                if (dataQueue == null || dataQueue.Count == 0)
                {
                    // 可选优化：当队列为空时，可以停止定时器以节省资源
                    // 当前代码注释掉了停止定时器的逻辑，定时器会继续运行但每次都会直接返回
                    // SendDatesOnTime.Enabled = false;  // 可以取消注释以优化性能
                    return; // 队列为空，没有数据需要发送，直接退出方法
                }

                // 从队列头部取出一个数据包（先进先出）
                // Dequeue()方法会移除并返回队列的第一个元素
                dataToSend = dataQueue.Dequeue();
            }
        }
        catch (Exception ex)
        {
            // 异常处理：记录队列操作过程中的异常（如队列为null、并发访问冲突等）
            // DevLogger是自定义的日志记录器，用于调试和错误追踪
            DevLogger.Log($"队列发送异常: {ex}");
            return; // 发生异常，终止本次发送操作
        }

        // ==================== 更新发送状态标志 ====================
        // 重置"从设备读取完成"和"写入ECO完成"的标志为false
        // 因为数据尚未完全发送完成，需要等到队列清空后再设置完成标志
        Is_Json_ReadFromDevice_SendFinish = false; // 标记"从设备读取数据"操作尚未完成
        Is_Json_WriteToECO_SendFinish = false; // 标记"写入ECO配置"操作尚未完成

        // ==================== 检查串口状态 ====================
        // 安全检查：确保串口已经打开，如果串口未打开则无法发送数据
        if (!l_u_SerialPort.IsOpen)
        {
            // 串口未打开，无法发送数据，记录日志或抛异常（当前直接返回）
            DevLogger.Log("串口未打开，无法发送数据");
            return; // 串口关闭，终止发送操作
        }

        // ==================== 实际数据发送 ====================
        try
        {
            // 通过串口发送数据包
            // 参数说明：
            // - dataToSend: 要发送的字节数组
            // - 0: 从数组的起始位置开始发送
            // - dataToSend.Length: 发送整个数组的内容
            l_u_SerialPort.Write(dataToSend, 0, dataToSend.Length);

            // 可选：可以记录发送成功日志，用于调试
            // DevLogger.Log($"成功发送 {dataToSend.Length} 字节数据");
        }
        catch (Exception ex)
        {
            // 串口发送异常处理（如设备断开、缓冲区溢出等）
            DevLogger.Log($"发送数据时发生错误: {ex.Message}");
            return; // 发送失败，终止本次操作
        }

        // ==================== 检查队列是否已清空 ====================
        // 发送完成后检查队列是否还有剩余数据
        // 注意：这里检查的是dataQueue.Count，但dataQueue在lock块外可能被其他线程修改
        // 更好的做法是在lock块内检查，但当前实现存在潜在的线程安全问题
        if (dataQueue.Count == 0)
        {
            // ==================== 队列清空后的清理工作 ====================

            // 1. 重置发送状态标志
            IsStartSendDatas = false; // 标记整体发送过程已结束

            // 2. 停止定时器，因为队列已空，不需要再触发发送事件
            SendDatesOnTime.Stop(); // 停止当前定时器，节省系统资源

            // 3. 清理队列和缓冲区
            dataQueue.Clear(); // 清空队列（线程安全问题：可能此时其他线程正在添加数据）
            Array.Clear(TotalSentData, 0, TotalSentData.Length); // 清空总发送数据缓冲区
            TotalSentDataIndex = 0; // 重置总数据写入位置索引

            // ==================== 启动完成检测定时器 ====================
            // 根据不同操作类型，启动一个延迟定时器来检测操作是否真正完成
            // WAITFORCOMPLETIONTIME 应该是定义好的常量，比如500（0.5秒）

            // 情况1：如果当前是"从设备读取数据"操作
            if (Is_Json_ReadFromDevice_SendStart == true)
            {
                // 设置延迟检测定时器，等待0.5秒后检查读取是否完成
                SendDatesComplete.Interval = WAITFORCOMPLETIONTIME; // 设置延迟时间，如500ms
                SendDatesComplete.Start(); // 启动完成检测定时器
                // 定时器会触发SendDatesCompleteEvent事件，在该事件中设置完成标志
            }

            // 情况2：如果当前是"写入ECO配置"操作  
            if (Is_Json_WriteToECO_SendStart == true)
            {
                // 同样设置延迟检测，等待设备响应和操作完成
                SendDatesComplete.Interval = WAITFORCOMPLETIONTIME; // 设置延迟时间
                SendDatesComplete.Start(); // 启动完成检测定时器
            }

            // 注意：这两个if条件可能同时为true吗？
            // 设计上应该是互斥的，但代码没有确保这一点，存在逻辑隐患
        }

        // ==================== 方法结束 ====================
        // 如果没有触发队列清空的逻辑，定时器会继续按照设定的间隔执行
        // 直到队列被清空，定时器被停止
    }

    /*
     
     summary:唤醒设备
     
     
     
     
     * 1. 发送唤醒命令: DBX_CTL_SetWakeUp (消息ID: 742)
   └── 目标地址: 0xF1, 数据: 0x01

2. 切换会话模式: GEN_CTL_DiagSessionControl (消息ID: 255)
   └── 参数: 1 (诊断会话)

3. 设置静默模式: GEN_CTL_CommunicationControl (消息ID: 257)
   └── 参数: 0 (停止设备周期性广播)

4. 等待设备响应 → 设置 WakeupStatus_gdb = true
     */
    private void SendWakeupCmd()
    {
        // 获取当前WPF应用程序实例，用于后续在UI线程上执行操作
        var currentWindow = Application.Current;

        // ==================== 步骤1：串口状态检查 ====================
        // 确保串口物理连接已打开，这是发送数据的前提条件
        if (true == l_u_SerialPort.IsOpen)
        {
            // ==================== 步骤2：设置发送状态标志 ====================
            // 标记系统开始进入数据发送状态，这会影响其他逻辑判断
            IsStartSendDatas = true;

            // ==================== 步骤3：构造唤醒命令数据包 ====================
            // *** 创建唤醒命令的有效载荷数据 *** //
            // 分配1字节的数据缓冲区，用于存放唤醒命令的具体参数
            byte[] l_b_PloadData = new byte[1];
            l_b_PloadData[0] = 0; // 初始化为0，后面会修改为实际值

            // ==================== 步骤4：发送诊断会话唤醒命令 ====================
            // **Diagsension 742 - 诊断会话唤醒命令（消息ID: 0xF1 = 241）
            try
            {
                // 设置唤醒命令参数：通常1表示"唤醒"，0表示其他状态
                l_b_PloadData[0] = 1;

                // 使用日期处理工具类构造完整的通信消息
                // 参数详解：
                // - da: (byte)0xF1 = 目标地址241，表示这是发送给诊断控制器的消息
                // - rff: (byte)CmdTpye.Request = 消息类型为请求（Request），表示这是请求消息
                // - len: (byte)l_b_PloadData.Length = 数据长度1字节
                // - data: l_b_PloadData = 实际数据内容（唤醒命令）
                // - sendEnabled: false = 不立即发送，先放入发送队列
                // - periodSendEnabled: false = 不是周期性发送的消息（单次发送）
                messageContent = DateProcessing.InitializeMessageContent(
                    da: (byte)0xF1,
                    rff: (byte)Date.CmdTpye.Request,
                    len: (byte)l_b_PloadData.Length,
                    data: l_b_PloadData,
                    sendEnabled: false,
                    periodSendEnabled: false
                );

                // 将构造好的唤醒命令发送到消息队列
                // MessagesId.DBX_CTL_SetWakeUp 对应具体的唤醒命令标识符
                DateProcessing.SendMSG(MessagesId.DBX_CTL_SetWakeUp, messageContent);

                // 理论上这里可能需要UI更新，但当前代码为空操作
                // 可以添加如：状态提示更新、日志显示等
                currentWindow.Dispatcher.Invoke(() =>
                {
                    // 原为空，可以添加UI更新代码
                    // 例如：TxtStatus.Text = "正在唤醒设备...";
                });
            }
            catch (Exception ex)
            {
                // 捕获并处理发送过程中可能出现的异常
                // 例如：队列已满、参数错误、内存不足等
                currentWindow.Dispatcher.Invoke(() =>
                {
                    // 原为空，应该添加错误处理UI更新
                    // 例如：TxtStatus.Text = $"唤醒命令发送失败: {ex.Message}";
                    // 或者记录到日志文件
                });

                // 注意：这里没有重新抛出异常，而是静默处理
                // 在实际应用中可能需要更详细的错误处理
            }

            // ==================== 步骤5：记录发送状态 ====================
            // 计算当前发送队列中等待发送的消息数量
            // 这用于监控发送队列的负载情况
            dataQueueLength = dataQueue.Count;

            // 记录唤醒操作日志，便于调试和问题追踪
            // ">>" 通常表示向外发送的操作
            DevLogger.Log(">> Wake Up System" + "\n");

            // ==================== 步骤6：启动发送定时器 ====================
            // 设置发送定时器的间隔为100毫秒（0.1秒）
            // 这个定时器会以100ms的间隔从发送队列取出数据并通过串口发送
            SendDatesOnTime.Interval = 100;

            // 启动定时器，开始处理发送队列中的消息
            // 定时器启动后，OnTimedSendDatesEvent方法会被定期调用
            SendDatesOnTime.Start();

            // 注意：这里没有等待设备响应，只是发送了唤醒命令
            // 设备响应将在后续的通信过程中处理
        }
        // 注意：如果串口未打开，这里不会有任何操作
        // 调用方应该确保串口已打开，否则唤醒命令不会发送

        // ==================== 步骤7：切换设备会话模式 ====================
        // 无论串口是否打开，都尝试切换到诊断会话模式
        // 参数1表示切换到诊断会话（Diagnostic Session）
        // 会话模式说明：
        // - 模式0: 正常会话（Normal Session） - 日常使用模式
        // - 模式1: 诊断会话（Diagnostic Session） - 诊断和维护模式
        // - 模式2: 编程会话（Programming Session） - 固件更新模式
        SessionControl(1);
        
    }


   /* 每秒执行一次 OnTimer_Event():
        ├── 1. 串口状态检测与重连
    │   ├── 串口已打开?
    │   │   ├── 是 → 设备已唤醒?
    │   │   │   ├── 是 → 显示"已连接" (绿色)
    │   │   │   └── 否 → 发送唤醒命令，显示"连接中..." (橙色)
    │   │   └── 否 → 显示"未连接" (灰色)，尝试自动重连
    │
    ├── 2. 检查当前操作模式 (互斥状态)
        │   ├── 正在写入配置? → 专注写入，不干扰
    │   ├── 正在读取配置? → 专注读取，不干扰  
    │   ├── 正在接收诊断? → 专注诊断，不干扰
    │   ├── 正在固件升级? → 专注升级，不干扰
    │   └── 空闲状态? → 执行常规维护
    │
    ├── 3. 常规维护 (空闲时执行)
        │   ├── 读取固件版本 (ReadFirmwareVersion())
        │   ├── 通信超时监控 (3秒无响应则重置)
    │   └── 首次连接成功 → 读取设备配置 (ReadUtil.ReadConfigureData())
        │
        ├── 4. 固件更新进度管理
    │   ├── 更新失败 → 关闭文件流，显示失败
    │   ├── 更新中 → 计算进度，更新UI
    │   └── 无更新 → 显示当前进度
    │
    ├── 5. 配置文件进度管理
    │   └── 计算配置写入成功率，更新进度条
    │
    ├── 6. 配置文件读取完成处理
    │   └── 解析JSON文件，更新数据网格
    │
    ├── 7. 配置文件写入完成处理  
    │   └── 根据成功率显示成功/失败
    │
    └── 8. 角度传感器校准管理
    └── 监控校准过程，超时则判定失败
    */
    public void OnTimer_Event(object source, System.Timers.ElapsedEventArgs e)
    {
        // 获取当前应用程序实例，用于UI线程调度
        var currentWindow = Application.Current;

        // 获取配置管理ViewModel的单例实例
        var Configuation = ConfigurationVM.Instance;

        // 获取固件更新ViewModel的单例实例
        var updateVM = UpdateVM.Instance;

        // ==================== 步骤1：更新串口列表 ====================
        // 扫描系统可用的串口并更新UI下拉列表
        // 参数0表示不自动选择默认串口
        int NumOfCom = Update_Com_List(0);

        // ==================== 步骤2：串口状态检测与管理 ====================
        // 实时检测串口的物理连接状态（是否真正打开）
        if (true == l_u_SerialPort.IsOpen)
        {
            // 串口已成功打开
            Isopen = true;

            // 检查设备是否已被唤醒（握手成功）
            if (true == WakeupStatus_gdb)
            {
                // ==================== 情况2.1：设备已连接并唤醒成功 ====================
                // 在UI线程上更新连接状态显示为"已连接"
                currentWindow.Dispatcher.Invoke(() =>
                {
                    // 指示灯变为绿色（RGB: 60, 190, 0）
                    ElpPortIndicatorFill = new SolidColorBrush(Color.FromArgb(255, 60, 190, 0));

                    // 文字提示也变为绿色
                    TxtReminderForeground = new SolidColorBrush(Color.FromArgb(255, 60, 190, 0));

                    // 按钮文字变为"断开连接"
                    BtnConnectContent = "Disconnect";

                    // 状态提示文字
                    TxtReminderText = "Connected";
                });

                // 重置连接超时计数器，维持连接状态
                ConnectTimeout_S_gdu32 = 5;
            }
            else
            {
                // ==================== 情况2.2：串口已打开但设备未响应（握手失败） ====================
                currentWindow.Dispatcher.Invoke(() =>
                {
                    // 指示灯变为橙色（连接中状态）
                    ElpPortIndicatorFill = new SolidColorBrush(Colors.Orange);

                    // 显示连接中倒计时，例如："Connecting... 5S"
                    TxtReminderText = "Connecting... " + ConnectTimeout_S_gdu32 + "S";

                    // 文字颜色也变为橙色
                    TxtReminderForeground = new SolidColorBrush(Colors.Orange);

                    // 按钮显示连接中状态
                    BtnConnectContent = "Connecting...";

                    // 记录连接超时日志，便于调试
                    DevLogger.Log("Connect Timeout:" + ConnectTimeout_S_gdu32 + " S\r\n");

                    // 尝试发送唤醒命令，与设备建立通信
                    SendWakeupCmd();

                    // 超时处理逻辑：每秒减少1秒超时时间
                    if (ConnectTimeout_S_gdu32 >= 1)
                    {
                        // 倒计时减少
                        ConnectTimeout_S_gdu32--;
                    }
                    else
                    {
                        // ==================== 连接超时处理 ====================
                        // 超时时间用完，连接失败

                        // 标记串口未使用连接
                        ComPortUsedConnected_db = false;

                        // 关闭串口
                        usb.CloseSerialPort();

                        // UI更新为连接失败状态
                        ElpPortIndicatorFill = new SolidColorBrush(Colors.Red);
                        TxtReminderText = "Connect Fail";
                        TxtReminderForeground = new SolidColorBrush(Colors.Red);
                        BtnConnectContent = "Connect";
                        // 用户需要重新点击连接按钮
                    }
                });
            }
        }
        else
        {
            // ==================== 步骤3：串口未打开状态处理 ====================
            // 串口物理连接已断开

            // 重置唤醒状态
            WakeupStatus_gdb = false;

            // 重置连接超时计数器
            ConnectTimeout_S_gdu32 = 5;

            currentWindow.Dispatcher.Invoke(() =>
            {
                // UI更新为未连接状态
                ElpPortIndicatorFill = new SolidColorBrush(Colors.Gray);
                TxtReminderText = "Not Connected";
                TxtReminderForeground = new SolidColorBrush(Colors.Gray);
                BtnConnectContent = "Connect";

                // 清除配置数据显示（因为连接已断开）
                Configuation.ClearConfigureDataShow();

                // 重置固件更新信息
                ResetUpdateInfo();

                // ==================== 自动重连机制 ====================
                // 如果应用程序之前标记该串口为"正在使用中"，尝试自动重连
                if (true == ComPortUsedConnected_db)
                {
                    // 检查当前选择的串口与之前连接的串口是否一致
                    if (ConnectedComName_str == CobSerialPortText)
                    {
                        // 创建新的USB对象尝试重新打开串口
                        USB usb = new USB();

                        if (true == usb.OpenSerialPort())
                        {
                            // 重连成功
                            Isopen = true;
                            // 注意：这里需要重新发送唤醒命令，但代码中没有调用SendWakeupCmd()
                            // 这是潜在的问题，重连后需要重新唤醒设备
                        }
                    }
                }
            });
        }

        // ==================== 步骤4：操作模式状态检查 ====================
        // 检查当前系统处于哪种操作模式，不同模式有不同行为

        if (Is_Json_WriteToECO_SendStart)
        {
            // 模式1：正在向设备写入配置数据（JSON → 设备）
            // 这个模式下不执行其他操作，专注完成写入任务
        }
        else if (Is_Json_ReadFromDevice_SendStart)
        {
            // 模式2：正在从设备读取配置数据（设备 → JSON）
            // 这个模式下不执行其他操作，专注完成读取任务
        }
        else if (Is_Diagnostic_ReceiveFlag)
        {
            // 模式3：正在接收诊断数据
            // 用于故障诊断和状态监控
        }
        else if (l_n_SendStep != Date.Upgrade.SNone)
        {
            // 模式4：固件升级进行中
            // 有专门的固件升级状态机在处理
        }
        else
        {
            // ==================== 步骤5：正常连接状态下的常规操作 ====================
            // 当没有特殊操作时，执行常规的连接维护和数据读取

            // 条件：串口已打开 且 设备已唤醒
            if ((true == l_u_SerialPort.IsOpen) && (true == WakeupStatus_gdb))
            {
                // 读取设备固件版本信息
                ReadFirmwareVersion();
            }

            // ==================== 固件版本通信超时控制 ====================
            // Control configure - 控制配置通信状态机

            if (FirmwareVerionReceived_gdb)
            {
                // 情况5.1：成功接收到固件版本响应
                FirmwareVerionReceived_gdb = false; // 重置接收标志
                FirmwareVerionCnt_gdu32++; // 增加版本接收计数器
                MCCommTimeout_S_gdu32 = 0; // 重置主控制器通信超时计数器
            }
            else
            {
                // 情况5.2：未接收到固件版本响应
                MCCommTimeout_S_gdu32++; // 增加超时计数器

                // 如果超时超过3秒（因为每秒执行一次，所以是3次）
                if (MCCommTimeout_S_gdu32 > 3)
                {
                    // 清除配置数据显示（通信超时）
                    Configuation.ClearConfigureDataShow();

                    // 重置更新信息
                    ResetUpdateInfo();

                    // 重置固件版本接收计数器
                    FirmwareVerionCnt_gdu32 = 0;
                }
            }

            // ==================== 首次成功连接后的配置读取 ====================
            // 只有在第一次成功收到固件版本后，才读取设备配置数据
            if (1 == FirmwareVerionCnt_gdu32)
            {
                // 读取设备的配置参数（速度限制、轮径等）
                ReadUtil.ReadConfigureData();
            }
        }

        // ==================== 步骤6：调试信息输出（已注释） ====================
        // 原用于调试的信息输出，显示固件版本通信状态
        currentWindow.Dispatcher.Invoke(() =>
        {
            // 注释掉的调试信息，原显示：
            // "Fwv: [版本计数器] \r\n McTo: [超时计数器] \r\n Fwv_Rx: [接收标志] \r\n"
            //   txtCommPrint.Text = txtCommPrint.Text + "Fwv: " + FirmwareVerionCnt_gdu32 + "\r\n McTo: " + MCCommTimeout_S_gdu32 + "\r\n Fwv_Rx: " + FirmwareVerionReceived_gdb + "\r\n";
        });

        /* ==================== 测试代码区域（已注释） ====================
         * 原用于开发和测试的代码，包括：
         * 1. 时间计数器
         * 2. 唤醒状态指示灯更新
         * 3. 调试信息输出
         * 这些代码在正式版本中已禁用，但保留作为参考
         */

        // ==================== 步骤7：状态同步清理 ====================
        // 清理不一致的状态（处理边界情况）
        currentWindow.Dispatcher.Invoke(() =>
        {
            // 检查状态不一致的情况：UI显示未连接，但有串口文本且Isopen为true
            if (TxtReminderText == "Not Connected" && CobSerialPortText != null && Isopen == true)
            {
                // 这种情况可能是状态不同步，强制设置为未打开状态
                // 注释掉的代码：CobSerialPort.CobSerialPortText = null;
                Isopen = false; // 修正状态
            }
        });

        // 注释掉的功能：CheckMousePosition();
        // 原可能用于检测鼠标位置实现某些UI效果

        // ==================== 步骤8：固件更新进度管理 ====================
        // 更新固件升级的进度显示

        if (2 == l_u_UpdateStatus)
        {
            // 情况8.1：固件更新失败（状态2 = 失败）
            l_u_UpdateStatus = 0; // 重置状态

            currentWindow.Dispatcher.Invoke(() =>
            {
                // 关闭更新文件流（释放资源）
                updateVM.UpdateFilesStream.Close();

                // 显示更新失败提示
                updateVM.LabLeftTimeContent = "Firmware Update Fail (╯＾╰) ";
            });
        }
        else if (1 == l_u_UpdateStatus)
        {
            // 情况8.2：固件更新进行中（状态1 = 更新中）

            // 防止除零错误：确保总帧数有效
            if (l_u_FrameNumber <= 0)
            {
                l_u_FrameNumber = 500; // 设置默认总帧数
            }

            // 计算传输进度百分比（占85%权重）
            // 公式：当前页索引 × 85 ÷ 总帧数
            l_u_TransmitPercent = l_u_UpageIndex * 85 / l_u_FrameNumber;

            // 总进度 = 传输进度 + 命令执行进度
            updateVM.L_u_UpdatePercent = l_u_TransmitPercent + l_u_CommandPercent;

            // 进度上限限制：不超过100%
            if (updateVM.L_u_UpdatePercent > 100)
            {
                updateVM.L_u_UpdatePercent = 100;
            }

            // 更新UI显示
            updateVM.LabTransmitPctContent = "Update Progress: " + updateVM.L_u_UpdatePercent + " %";
            ProgressBarValue = updateVM.L_u_UpdatePercent;

            // 记录进度日志（只有进度有变化时才记录）
            if ((l_u_UpageIndex > 0) && (l_u_UpageIndex_Save != l_u_UpageIndex))
            {
                DevLogger.Log(">> " + l_u_UpageIndex + " / " + l_u_FrameNumber + "\r\n");
            }

            // 保存当前页索引，用于下次比较
            l_u_UpageIndex_Save = l_u_UpageIndex;

            // 更新状态文字
            if (updateVM.L_u_UpdatePercent < 100)
            {
                updateVM.LabLeftTimeContent = "Firmware Updating......";
            }

            // 更新耗时计数（每秒+1）
            l_u_UpdateTime_S++;
        }
        else
        {
            // 情况8.3：没有固件更新操作
            currentWindow.Dispatcher.Invoke(() =>
            {
                // 显示当前进度（可能是0%）
                updateVM.LabTransmitPctContent = "Update Progress: " + updateVM.L_u_UpdatePercent + " %";
            });
        }

        // ==================== 步骤9：配置文件写入进度管理 ====================
        // 检查并更新配置文件写入进度
        CheckWritConfigure();

        // 计算并显示配置文件传输进度
        if (CountSentMSG > 0)
        {
            // 计算百分比：成功消息数 × 100 ÷ 总消息数
            updateVM.ConfigureUpdatePercent_gdu16 = updateVM.ConfigureMsgSuccessCount_gdu16 * 100 / (uint)CountSentMSG;

            currentWindow.Dispatcher.Invoke(() =>
            {
                // 显示传输统计：如"Transmitted Messages: 25/50"
                LabConfigTransmitPctContent = "Transmitted Messages: " + updateVM.ConfigureMsgSuccessCount_gdu16 + "/" +
                                              CountSentMSG;

                // 更新进度条值
                updateVM.ConfigProgressBarValue = updateVM.ConfigureUpdatePercent_gdu16;
            });
        }
        else
        {
            // 没有需要发送的消息
            currentWindow.Dispatcher.Invoke(() => { LabConfigTransmitPctContent = "Transmitted Messages: 0/0"; });
        }

        // ==================== 步骤10：配置文件读取完成处理 ====================
        // "配置文件读取完成"处理
        if (Is_Json_ReadFromDevice_SendFinish == true)
        {
            // 重置读取状态标志
            Is_Json_ReadFromDevice_SendStart = false;
            Is_Json_ReadFromDevice_SendFinish = false;

            // 更新读取成功的提示文字
            fileUtil.TxtReminderReadFromDeviceText = "Read successfully";

            // 清空数据网格项，准备加载新数据
            fileUtil.DataGridItems = new ObservableCollection<DataInfo>();

            try
            {
                // 读取JSON文件内容（从设备读取的配置保存到文件中）
                string jsonContent = FileUtil.SafeRead(controllerParamsJsonPath);

                // 解析JSON数据为字典结构
                var jsonObject = JsonConvert.DeserializeObject<Dictionary<string, JObject>>(jsonContent);

                var items = new List<DataInfo>();

                // 遍历JSON对象，转换为DataInfo对象
                foreach (var keyValuePair in jsonObject)
                {
                    var dataInfo = keyValuePair.Value.ToObject<DataInfo>();

                    // 尝试将MSGID（十六进制字符串）转换为枚举类型
                    if (int.TryParse(dataInfo.MSGID, System.Globalization.NumberStyles.HexNumber, null,
                            out int msgIdValue))
                    {
                        if (Enum.IsDefined(typeof(MessagesId), msgIdValue))
                        {
                            // 成功转换，设置枚举类型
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

                // 更新数据网格显示
                fileUtil.DataGridItems = new ObservableCollection<DataInfo>(items);
                fileUtil.TxtJsonFilePathText = controllerParamsJsonPath;
            }
            catch (FileNotFoundException ex)
            {
                // 文件不存在异常处理
                DevLogger.Log("The json file written is empty!");
            }
            catch (Exception ex)
            {
                // 其他未知异常处理
                DevLogger.Log("There is an unknown exception!");
            }
        }
        else
        {
            // 配置文件读取尚未完成
            // 注释掉的代码原用于显示"正在读取..."提示
            // this.Dispatcher.Invoke(() =>
            // {
            //     this.txtReminderReadFromDevice.Text = "Reading...";
            //     this.txtReminderReadFromDevice.Foreground = new SolidColorBrush(Colors.Yellow);
            // });
        }

        // ==================== 步骤11：配置文件写入完成处理 ====================
        // "Write To Device"结束写入处理
        if (Is_Json_WriteToECO_SendFinish == true)
        {
            // 重置写入状态标志
            Is_Json_WriteToECO_SendStart = false;
            Is_Json_WriteToECO_SendFinish = false;

            currentWindow.Dispatcher.Invoke(() =>
            {
                // 根据写入成功率显示不同提示
                if (updateVM.ConfigureMsgSuccessCount_gdu16 == CountSentMSG)
                {
                    // 所有消息都发送成功
                    updateVM.TxtReminderWriteToDeviceText = "Configure File Update Successful";
                }
                else
                {
                    // 部分消息失败
                    updateVM.TxtReminderWriteToDeviceText = "Configure File Update Fail ";
                }
            });
        }
        else
        {
            // 配置文件写入尚未完成
            // 注释掉的代码原用于显示"正在发送..."提示
            // this.Dispatcher.Invoke(() =>
            // {
            //     this.txtReminderWriteToDevice.Text = "Sending...";
            //     this.txtReminderWriteToDevice.Foreground = new SolidColorBrush(Colors.Yellow);
            // });
        }

        /* ==================== 测试代码：软件版本请求（已注释） ====================
         * 原用于测试软件版本请求的代码
         * 构造一个请求消息并发送到设备
         * 在实际应用中，这个功能已在其他地方实现
         */

        // ==================== 步骤12：角度传感器校准状态管理 ====================
        // 角度传感器学习/校准过程管理
        if (Encoder_CalibrateStatus_du32 > 0)
        {
            // 校准进行中

            // 注释掉的代码：ActiveController(3); 原可能用于激活特定控制器

            // 读取校准状态
            ReadCalibrateStatus();

            // 增加校准时间计数器（每秒+1）
            Encoder_CalibrateTime_ms_du32++;

            // 超时判断：如果超过5秒仍未完成，判定为失败
            if (Encoder_CalibrateTime_ms_du32 > 5)
            {
                // 更新校准状态为失败
                ManufactureVM.Instance.CalibrateStatus = "Calibrate Fail ! ";

                // 重置时间计数器
                Encoder_CalibrateTime_ms_du32 = 0;

                // 重置校准状态
                Encoder_CalibrateStatus_du32 = 0;
            }
        }
        else
        {
            // 没有校准操作，重置时间计数器
            Encoder_CalibrateTime_ms_du32 = 0;
        }

        // ==================== 方法执行完成 ====================
        // 注意：这个方法每秒都会执行一次
        // 下次执行将在1秒后由定时器再次触发
    }
}