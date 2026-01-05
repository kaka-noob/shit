using CommunityToolkit.Mvvm.ComponentModel;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.ViewModel
{
    public partial class BatteryVM : ObservableObject
    {
        private static readonly Lazy<BatteryVM> _instance1 = new Lazy<BatteryVM>(() => new BatteryVM());

        private static readonly Lazy<BatteryVM> _instance2 = new Lazy<BatteryVM>(() => new BatteryVM());

        public static BatteryVM Instance1 => _instance1.Value;

        public static BatteryVM Instance2 => _instance2.Value;



        public void Reset()
        {
            var type = this.GetType();
            var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            foreach (var prop in props)
            {
                // 只初始化 string 类型属性
                if (prop.PropertyType == typeof(string))
                {
                    prop.SetValue(this, "--");
                }

                // 初始化电芯集合，创建 13 个 CellItem，所有值都设为 -1（或 "-1"）
                if (prop.PropertyType == typeof(ObservableCollection<CellItem>))
                {
                    var list = new ObservableCollection<CellItem>();
                    for (int i = 0; i < 13; i++)
                    {
                        var cell = new CellItem();
                        // 使用生成的属性名设置值（ObservableProperty 会生成公开属性）
                        cell.Name = $"Cell {i+1}";
                        cell.Voltage = -1;
                        list.Add(cell);
                    }

                    prop.SetValue(this, list);
                }
            }
        }

        private BatteryVM()
        {
            Reset();
        }

        // ================================
        // 🔋 Real-time package status
        // ================================

        [ObservableProperty] private string soc = "--";
        [ObservableProperty] private string healthDegree = "--";
        [ObservableProperty] private string timeSinceLastCharge = "--";
        [ObservableProperty] private string clockDate = "--";
        [ObservableProperty] private string clockTime = "--";
        [ObservableProperty] private string chargeStatus = "--";
        [ObservableProperty] private string chargerConnectionStatus = "--";
        [ObservableProperty] private string batteryVoltage = "--";
        [ObservableProperty] private string remainingCapacity = "--";
        [ObservableProperty] private string fullChargeCapacity = "--";

        [ObservableProperty] private string current = "--";
        [ObservableProperty] private string chargeMosStatus = "--";
        [ObservableProperty] private string dischargeMosStatus = "--";
        [ObservableProperty] private string numberOfCycles = "--";
        [ObservableProperty] private string cellTemperature3 = "--";
        [ObservableProperty] private string dischargeMosTemperature = "--";
        [ObservableProperty] private string cellTemperature1 = "--";
        [ObservableProperty] private string cellTemperature2 = "--";
        [ObservableProperty] private string chargeMosTemperature = "--";

        // ================================
        // 🔋 Real-time cells status
        // ================================

        [ObservableProperty] private string maximumCellVoltage = "--";
        [ObservableProperty] private string minimumCellVoltage = "--";
        [ObservableProperty] private string maximumVoltageDifference = "--";
        [ObservableProperty] private string minimumVoltageDifference = "--";

        [ObservableProperty]
        private ObservableCollection<CellItem> batteryCells = new();

        // ================================
        // ⚙ Configuration parameters
        // ================================

        // 左侧
        [ObservableProperty] private string maximumContinuousDischargeCurrent = "--";
        [ObservableProperty] private string maximumChargingCurrent = "--";
        [ObservableProperty] private string lowVoltageProtectionValue = "--";
        [ObservableProperty] private string chargeOverTemperatureProtection = "--";

        // 右侧
        [ObservableProperty] private string chargeLowTemperatureProt = "--";
        [ObservableProperty] private string dischargeLowTemperature = "--";
        [ObservableProperty] private string dischargeOverTemperature = "--";

        // ================================
        // 🔋 Battery information
        // ================================

        // Left column
        [ObservableProperty] private string model = "--";
        [ObservableProperty] private string serialNumber = "--";
        [ObservableProperty] private string productionDate = "--";
        [ObservableProperty] private string manufacturer = "--";

        // Middle column
        [ObservableProperty] private string cellModel = "--";
        [ObservableProperty] private string bmsModel = "--";
        [ObservableProperty] private string hardwareVersion = "--";
        [ObservableProperty] private string softwareVersion = "--";

        // Right column
        [ObservableProperty] private string cellsInSeries = "--";
        [ObservableProperty] private string cellsInParallel = "--";
        [ObservableProperty] private string designCapacity = "--";
        [ObservableProperty] private string designVoltage = "--";

        public void ParseCellVoltage(string hexString, int startIndex)
        {
            if (string.IsNullOrWhiteSpace(hexString))
                return;

            hexString = hexString.Replace(" ", "").Replace("0x", "");

            // 4 个 cell × 2 字节 × 2 hex
            if (hexString.Length < 16)
                return;

            EnsureCells(startIndex + 4);

            for (int i = 0; i < 4; i++)
            {
                int hexIndex = i * 4;

                // 小端：低字节在前
                byte low = Convert.ToByte(hexString.Substring(hexIndex, 2), 16);
                byte high = Convert.ToByte(hexString.Substring(hexIndex + 2, 2), 16);

                int mv = (high << 8) | low;

                int cellIndex = startIndex + i;

                // 合理范围保护
                if (mv < 2000 || mv > 5000)
                    mv = 0;
                BatteryCells[cellIndex].Voltage = mv;
            }
        }

        /// <summary>
        /// 确保 BatteryCells 至少有 requiredCount 个元素，并填好 Name（Cell 1...）
        /// </summary>
        private void EnsureCells(int requiredCount)
        {
            while (BatteryCells.Count < requiredCount)
            {
                int idx = BatteryCells.Count;
                BatteryCells.Add(new CellItem
                {
                    Name = $"Cell {idx + 1}",
                    Voltage = 0
                });
            }
        }



    }
}
