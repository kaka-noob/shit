using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.ViewModel
{
    public partial class GlobalVM : ObservableObject
    {
        private static readonly Lazy<GlobalVM> _instance = new Lazy<GlobalVM>(() => new GlobalVM());

        public static GlobalVM Instance => _instance.Value;
        /// <summary>
        /// 是否有两块电池
        /// </summary>
        [ObservableProperty]
        private bool hasTwoBattery;

        /// <summary>
        /// Battery 标题，根据 hasTwoBattery 动态变化
        /// </summary>
        public string BatteryTitle => hasTwoBattery ? "Battery 1" : "Battery";
        public string ShowBattery2 => hasTwoBattery ? "Visible" : "Collapsed";

        /// <summary>
        /// 当 hasTwoBattery 改变时，通知 BatteryTitle 更新
        /// </summary>
        partial void OnHasTwoBatteryChanged(bool value)
        {
            OnPropertyChanged(nameof(BatteryTitle));
            OnPropertyChanged(nameof(ShowBattery2));
        }
    }
}
