using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Userinterface;
using InnkrDiagPortal.ViewModel;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PublicDate.Date;

namespace InnkrDiagPortal.Utilities
{
    public partial class FileUtil : ObservableObject
    {
        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<FileUtil> _instance =
            new Lazy<FileUtil>(() => new FileUtil());

        // 2. 公共静态访问点
        public static FileUtil Instance => _instance.Value;

        [ObservableProperty]
        private String txtJsonFilePathText = "";

        public String openedJsonPath;

        [ObservableProperty]
        private String txtReminderLoadJSONText = "";

        [ObservableProperty]
        private String txtReminderReadFromDeviceText = "";

        [ObservableProperty]
        private ObservableCollection<DataInfo> dataGridItems = new();

        [ObservableProperty]
        private String txtReminderSaveJsonText;

        [RelayCommand]
        private void LoadJson()
        {
            var GlobalService = GlobalAppService.Instance;
            // 选择 JSON 文件
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                //获取JSON文件路径
                openedJsonPath = openFileDialog.FileName;
                //将文件路径显示在 TextBox 中

                TxtJsonFilePathText = openFileDialog.SafeFileName;
                //清空表格
                DataGridItems = new ObservableCollection<DataInfo>();
                try
                {
                    // 读取 JSON 文件内容
                    string jsonContent = FileUtil.SafeRead(openedJsonPath);
                    // 解析 JSON 数据
                    var jsonObject = JsonConvert.DeserializeObject<Dictionary<string, JObject>>(jsonContent);

                    var items = new List<DataInfo>();

                    foreach (var keyValuePair in jsonObject)
                    {
                        var dataInfo = keyValuePair.Value.ToObject<DataInfo>();

                        if (dataInfo.AccessType == "RO")
                        {
                            dataInfo.IsWriteSelected = false;
                        }
                        else
                        {
                            dataInfo.IsWriteSelected = true;
                        }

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
                                DevLogger.Log($"Error: The MSGID - '{msgIdValue.ToString("X")}' isn't in the valid enum range!" + "\n");
                            }
                        }
                        else
                        {
                            DevLogger.Log("Error: Conversion of MSGID to enum type failed!\n");
                        }
                    }
                    DataGridItems = new ObservableCollection<DataInfo>(items);
                    TxtReminderLoadJSONText = "Load Json Success";
                }
                catch (FileNotFoundException ex)
                {
                    //文件不存在
                    DevLogger.Log(ex.Message);
                }
                catch (Exception ex)
                {
                    // 其他异常处理
                    DevLogger.Log(ex.Message);
                }
            }
            else
            {
                TxtReminderLoadJSONText = "Load JsonFile Failed";
            }

        }

        public static string SafeRead(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs);
            return sr.ReadToEnd();
        }

        public static void SafeWrite(string path, string content)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            using var sw = new StreamWriter(fs);
            sw.Write(content);
        }

        [RelayCommand]
        private void ReadFromDevice()
        {
            var GlobalService = GlobalAppService.Instance;

            byte[] l_b_PloadData = { 0 };
            //l_b_PloadData[0] = 0;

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
                GlobalService.Is_Json_ReadFromDevice_SendStart = true;    //开始标志
                // 获取当前应用程序的目录并指定文件路径
                string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string fileCachePath = System.IO.Path.Combine(currentDirectory, "File_Cache.json");
                // 检查文件是否存在，存在则删除
                if (System.IO.File.Exists(fileCachePath))
                {
                    System.IO.File.Delete(fileCachePath);
                }
                // 创建文件
                using (System.IO.FileStream fs = System.IO.File.Create(fileCachePath))
                {
                    // 如果需要，可以在这里写入一些初始内容
                    byte[] initialContent = new UTF8Encoding(true).GetBytes("{}");
                    fs.Write(initialContent, 0, initialContent.Length);
                }

                //如果存在表格数据
                if (DataGridItems.Count != 0)
                {
                    GlobalService.SessionControl(1);

                    Display.isProcessReadFromECOForOnce = false;
                    try
                    {
                        var selectedItems = DataGridItems.Where(item => item.IsWriteSelected).ToList();

                        var messageCollection = new Dictionary<string, DataInfo>();
                        if (selectedItems.Count > 0)
                        {
                            foreach (var item in DataGridItems)
                            {
                                if (item is DataInfo dataInfo)
                                {
                                    dataInfo.IsWriteSuccess = false;
                                }
                            }

                            foreach (var item in selectedItems)
                            {
                                var dataInfo = item as DataInfo;
                                if (dataInfo != null)
                                {
                                    //组成写入json的内容
                                    messageCollection[dataInfo.MSGID] = dataInfo;
                                    //消息发送
                                    GlobalService.messageContent = DateProcessing.InitializeMessageContent(
                                        da: (byte)0x10,
                                        rff: (byte)CmdTpye.Request,
                                        len: 0,
                                        data: l_b_PloadData,
                                        sendEnabled: false,
                                        periodSendEnabled: false
                                    );
                                    DateProcessing.SendMSG(item.MessageIdEnum, GlobalService.messageContent);
                                }
                            }
                            //转Json格式
                            string json = JsonConvert.SerializeObject(messageCollection, Formatting.Indented);
                            try
                            {
                                // 写入文件
                                FileUtil.SafeWrite(fileCachePath, json);
                                GlobalService.controllerParamsJsonPath = fileCachePath;
                            }
                            catch
                            {
                                TxtReminderReadFromDeviceText = "File Cache Path does not exist!";
                            }


                            //计算待发送数据的长度
                            GlobalService.dataQueueLength = GlobalService.dataQueue.Count;

                            GlobalService.SendDatesOnTime.Interval = 60;
                            GlobalService.SendDatesOnTime.Start();

                        }
                        else
                        {
                            TxtReminderReadFromDeviceText = "No MSG selected!";

                        }
                    }
                    catch
                    {
                        TxtReminderReadFromDeviceText = "No data loaded!";

                    }

                    GlobalService.SessionControl(1);
                }
                //不存在表格数据
                else
                {
                    // 获取当前路径
                    string CurrentDirectory = Directory.GetCurrentDirectory();
                    // 查找当前路径下名为 message.json 的文件
                    string[] jsonFiles = Directory.GetFiles(CurrentDirectory, "messages.json");

                    //this.Dispatcher.Invoke(() =>
                    //{
                    //    // 如果没找到文件，不会抛出异常，执行else分支的逻辑
                    //    this.txtCommPrint.Text += jsonFiles[0];
                    //});

                    var messageCollection = new Dictionary<string, DataInfo>();


                    // 检查是否找到文件
                    if (jsonFiles.Length > 0)
                    {
                        try
                        {
                            // 读取 JSON 文件内容
                            string jsonContent = FileUtil.SafeRead(jsonFiles[0]);
                            // 解析 JSON 数据
                            var jsonObject = JsonConvert.DeserializeObject<Dictionary<string, JObject>>(jsonContent);

                            foreach (var keyValuePair in jsonObject)
                            {
                                //this.Dispatcher.Invoke(() =>
                                //{
                                //    // 如果没找到文件，不会抛出异常，执行else分支的逻辑
                                //    this.txtCommPrint.Text += "/" + keyValuePair + "\n";
                                //});
                                var dataInfo = keyValuePair.Value.ToObject<DataInfo>();

                                if (dataInfo != null)
                                {
                                    //组成写入json的内容
                                    messageCollection[dataInfo.MSGID] = dataInfo;
                                    //消息发送
                                    GlobalService.messageContent = DateProcessing.InitializeMessageContent(
                                        da: (byte)0x10,
                                        rff: (byte)CmdTpye.Request,
                                        len: 0,
                                        data: l_b_PloadData,
                                        sendEnabled: false,
                                        periodSendEnabled: false
                                    );
                                    DateProcessing.SendMSG(dataInfo.MessageIdEnum, GlobalService.messageContent);

                                }
                                //转Json格式
                                string json = JsonConvert.SerializeObject(messageCollection, Formatting.Indented);
                                // 写入文件
                                try
                                {
                                    // 写入文件
                                    FileUtil.SafeWrite(fileCachePath, json);
                                    GlobalService.controllerParamsJsonPath = fileCachePath;
                                }
                                catch
                                {

                                    TxtReminderReadFromDeviceText = "File Cache Path does not exist!";

                                }
                            }

                            //计算待发送数据的长度
                            GlobalService.dataQueueLength = GlobalService.dataQueue.Count;
                            DevLogger.Log("Send Messages" + "\n");

                            GlobalService.SendDatesOnTime.Interval = 60;
                            GlobalService.SendDatesOnTime.Start();
                        }
                        catch (FileNotFoundException ex)
                        {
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
                        // 如果没找到文件，不会抛出异常，执行else分支的逻辑
                        TxtReminderReadFromDeviceText = "JSON file not found!";
                    }
                }
            }
        }

        [RelayCommand]
        private void SaveJson2()
        {
            var GlobalService = GlobalAppService.Instance;
            // 创建 SaveFileDialog 实例
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON files (*.json)|*.json"; // 过滤器设置为只显示 JSON 文件
            saveFileDialog.Title = "Save JSON File";
            if (saveFileDialog.ShowDialog() == true)
            {
                // 获取用户选择的文件路径
                string savedJsonFilePath = saveFileDialog.FileName;
                // 检查文件是否存在
                if (File.Exists(savedJsonFilePath))
                {
                }
                else
                {
                    // 如果文件不存在，则创建文件
                    using (FileStream fs = new FileStream(savedJsonFilePath, FileMode.Create, FileAccess.Write))
                    {
                    }
                }

                var messageCollection = new Dictionary<string, DataInfo>();
                if (DataGridItems.Count > 0)
                {
                    foreach (var item in DataGridItems)
                    {
                        var dataInfo = item as DataInfo;
                        if (dataInfo != null)
                        {
                            //messageCollection[dataInfo.MSGID] = dataInfo;

                            // 尝试将 MSGID 转换为枚举类型
                            if (int.TryParse(dataInfo.MSGID, System.Globalization.NumberStyles.HexNumber, null, out int msgIdValue))//十六进制字符串，转换为整数
                            {
                                if (Enum.IsDefined(typeof(MessagesId), msgIdValue))
                                {
                                    // 将 MSGID 转换为 MessagesId 枚举类型
                                    dataInfo.MessageIdEnum = (MessagesId)msgIdValue;
                                    messageCollection[dataInfo.MSGID] = dataInfo;
                                }
                                else
                                {
                                    DevLogger.Log($"Error: The MSGID - '{msgIdValue.ToString("X")}' isn't in the valid enum range!");
                                }
                            }
                            else
                            {
                                DevLogger.Log("Conversion of MSGID to enum type failed!\n");
                            }
                        }
                    }
                    //转JSON
                    string json = JsonConvert.SerializeObject(messageCollection, Formatting.Indented);
                    try
                    {
                        var fileInfo = new FileInfo(savedJsonFilePath);

                        // 检查文件是否为只读
                        if (fileInfo.IsReadOnly)
                        {
                            // 提示用户文件为只读

                            TxtReminderSaveJsonText = "File is read-only!";
                        }
                        else
                        {
                            // 写入文件
                            FileUtil.SafeWrite(savedJsonFilePath, json);

                            TxtReminderSaveJsonText = "Save Successfully!";

                        }
                    }
                    catch (Exception ex)
                    {
                        // 捕获任何异常并提示用户

                        TxtReminderSaveJsonText = $"Error: {ex.Message}.";

                    }
                }
                else
                {

                    TxtReminderSaveJsonText = "MyDataGridList is empty!";

                }
            }
            else
            {
                TxtReminderSaveJsonText = "No file selected!";

            }
        }
    }
}
