using Greenway_4._0_DLL_V1;
using GwInterface;
using InnkrDiagPortal.DriveLayer;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ViewModel;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;

namespace InnkrDiagPortal.Utilities
{

    public static class BatteryInfoReader
    {

        private readonly static GwConnectInfo gwConnectInfo = new();
        private static string configPath = "config/CFG_BRXXX_1304_N_1.0_LG_M50LT_B3_20251011.gwconfig";
        public static Dictionary<string, string> BasicInfoMap = new();
        public static bool gwFlag=false;

        /// <summary>
        /// 读取电池基础信息（文档接口封装）
        /// </summary>
        public  static  int ReadBasicInfo(string portName)
        {
            var batteryVM = BatteryVM.Instance1;
            SetCanParameters(portName);
            if (!File.Exists(configPath))
            {
                MessageBox.Show("Battery config file not existing" + Path.GetFullPath(configPath));
            }
            List<NewBasicIformation> ReturnBasicInformation = new List<NewBasicIformation>();
            // 清空旧数据
            BasicInfoMap.Clear();
            int isok = -1;
            var task = Task.Run(() =>
            {
                isok=BasicInformation.ReadBatteryBasicInformation(configPath, gwConnectInfo, ReturnBasicInformation);
            });

            if (!task.Wait(TimeSpan.FromSeconds(2)))
            {
                DevLogger.Log("ReadBatteryBasicInformation 超时未返回，疑似内部阻塞/死锁/无超时IO等待");
                // 这里不要强行 Thread.Abort（不安全），先记录并提示用户
            }
            
            if (isok != 0)
            {
                gwFlag = false;
                DevLogger.Log($"走innkr协议查看电池,Greenway读取信息返回代码：{isok}");

            }
            else
            {
                gwFlag = true;
                // ================================
                // 🔥 EnglishName → Value 直接放 map
                // ================================
                foreach (var item in ReturnBasicInformation)
                {
                    BasicInfoMap[item.EnglishName] = item.logValue;
                }
                batteryVM.Reset();
                ApplyBasicInfoToBatteryVM(BasicInfoMap);
            }
            
            return isok;

        }

        private static void ApplyBasicInfoToBatteryVM(Dictionary<string, string> BasicInfoMap)
        {
            var vm = BatteryVM.Instance1;

            vm.BatteryVoltage = BasicInfoMap.GetValueOrDefault("Internal Total Voltage");
            vm.Current = BasicInfoMap.GetValueOrDefault("Pack Current");
            vm.DesignCapacity = BasicInfoMap.GetValueOrDefault("Design Capacity Duplicate");
            vm.FullChargeCapacity = BasicInfoMap.GetValueOrDefault("Full Charged Capacity Duplicate");
            vm.RemainingCapacity = BasicInfoMap.GetValueOrDefault("Remain Capacity");

            vm.Soc = BasicInfoMap.GetValueOrDefault("Pack SOC");
            vm.HealthDegree = BasicInfoMap.GetValueOrDefault("Pack SOH");

            vm.ChargeMosStatus = BasicInfoMap.GetValueOrDefault("Charge Mosfet Status");
            vm.DischargeMosStatus = BasicInfoMap.GetValueOrDefault("Discharge Mosfet Status");

            vm.ClockDate = BasicInfoMap.GetValueOrDefault("RTC Date");
            vm.ClockTime = BasicInfoMap.GetValueOrDefault("RTC Time");

            vm.MinimumCellVoltage = BasicInfoMap.GetValueOrDefault("Min Cell Voltage");
            vm.MaximumCellVoltage = BasicInfoMap.GetValueOrDefault("Max Cell Voltage");

            vm.ChargeMosTemperature = BasicInfoMap.GetValueOrDefault("Max Mosfet Temp");
            vm.CellTemperature1 = BasicInfoMap.GetValueOrDefault("Cell Temp 1");
            vm.CellTemperature2 = BasicInfoMap.GetValueOrDefault("Cell Temp 2");
            vm.CellTemperature3 = BasicInfoMap.GetValueOrDefault("Cell Temp 3");

            vm.DischargeMosTemperature = BasicInfoMap.GetValueOrDefault("Discharging Mosfet Temp");
            vm.ChargeMosTemperature = BasicInfoMap.GetValueOrDefault("Charging Mosfet Temp");

            vm.ChargerConnectionStatus = BasicInfoMap.GetValueOrDefault("Charger Connection Status");

            vm.ChargeStatus = BasicInfoMap.GetValueOrDefault("Charger Identification Status");
            // 你图里写的是 "charge status"，即 BatteryVM.ChargeStatus

            vm.RemainingCapacity = BasicInfoMap.GetValueOrDefault("Remaining Power Capability");
            // BatteryVM 属性 = remaining capacity

            vm.ChargeStatus = BasicInfoMap.GetValueOrDefault("Battery Charging State");
            // 你图里右边写的是 "Charge ststus"（应该是 Charge status）

            vm.RemainingCapacity = BasicInfoMap.GetValueOrDefault("Remain Capacity For Show");

            vm.FullChargeCapacity = BasicInfoMap.GetValueOrDefault("Full Charged Capacity");

            vm.NumberOfCycles = BasicInfoMap.GetValueOrDefault("Cycle Count");

            vm.TimeSinceLastCharge = BasicInfoMap.GetValueOrDefault("Last Charge End Time");

            vm.SoftwareVersion = BasicInfoMap.GetValueOrDefault("Software Version Before Next Upgrade");

            vm.BatteryCells.Clear();


           
            for (int i = 1; i <= 13; i++)
            {
                string key = $"Cell Voltage {i}";

                if (BasicInfoMap.TryGetValue(key, out var value))
                {
                    if (int.TryParse(value, out int voltage))
                    {
                        vm.BatteryCells.Add(new CellItem
                        {
                            Name = $"Cell {i}",
                            Voltage = voltage
                        });
                    }
                    else
                    {
                        // 如果无法解析为int，可以选择跳过或赋予默认值
                        vm.BatteryCells.Add(new CellItem
                        {
                            Name = $"Cell {i}",
                            Voltage = -1
                        });
                    }
                }
            }
        }




        /// <summary>
        /// 读取事件/告警信息
        /// </summary>
        public static string ReadEventInfo(string portName)
        {
            SetCanParameters(portName);
            string returnValue = "";

            int result = EventInformation.ReadBatteryEventInformation(
                configPath,
                gwConnectInfo,
                out returnValue);

            if (result != 0)
            {
                DevLogger.Log($"读取事件失败，错误码={result}");
            }

            return returnValue;  // "" 代表无事件
        }

        private static int ExtractNumericValue(string input)
        {
            return int.Parse(Regex.Replace(input, @"[^0-9]+", ""));
        }

        private static void SetCanParameters(string portName)
        {
            gwConnectInfo.PortName = portName;
            gwConnectInfo.OperationType = 2;
            gwConnectInfo.isConfigCan = true;
            // 配置CAN参数
            gwConnectInfo.appCanPort.PortName = portName;
            gwConnectInfo.appCanPort.BaudRate = ExtractNumericValue("500K");
            gwConnectInfo.appCanPort.ReadId = Convert.ToInt32("0x544", 16);
            gwConnectInfo.appCanPort.WriteId = Convert.ToInt32("0x528", 16);
            // 配置默认串口参数
            gwConnectInfo.appUartPort.PortName = portName;
            gwConnectInfo.appUartPort.BaudRate = 115200;
            gwConnectInfo.appUartPort.DataBits = 8;
            gwConnectInfo.appUartPort.Parity = SerialPortHelperLib.Parity.None;
            gwConnectInfo.appUartPort.StopBits = SerialPortHelperLib.StopBits.One;

            gwConnectInfo.isSingle = false;
        }

        
    }

}
