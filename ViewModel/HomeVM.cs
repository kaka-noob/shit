using CommunityToolkit.Mvvm.ComponentModel;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace InnkrDiagPortal.ViewModel
{
    public partial class HomeVM : ObservableObject
    {

        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<HomeVM> _instance =
            new Lazy<HomeVM>(() => new HomeVM());

        // 2. 公共静态访问点
        public static HomeVM Instance => _instance.Value;

        public HomeVM()
        {
            var entries = new List<DiagnosticsEntry>
            {
                new() { Code = "E010", Time = "8/06/2024, 16:45", Description = "Motor error - temperature sensor fault" },
                new() { Code = "E011", Time = "7/26/2024, 12:12", Description = "Motor error - drive mos fault" },
                new() { Code = "E012", Time = "6/18/2024, 08:36", Description = "Motor error - hall sensor fault" },
                new() { Code = "E014", Time = "5/31/2024, 21:29", Description = "Motor error - loss phase fault" }
            };
            DiagnosticsList = new ObservableCollection<DiagnosticsEntry>(entries);
        }

        [ObservableProperty]
        private ObservableCollection<DiagnosticsEntry> diagnosticsList = new();

        [ObservableProperty]
        private string txtTotalTrip = "--"; 

        [ObservableProperty]
        private string txtTrip = "--";

        [ObservableProperty]
        private string txtSpdLimit = "--";

        [ObservableProperty]
        private string txtProductSN = "--";

        [ObservableProperty]
        private string txtHardwareVersion = "--";

        [ObservableProperty]
        private string txtSoftwareVersion = "--";

        [ObservableProperty]
        private string txtBikeStatus = "--";

        [ObservableProperty]
        private string txtBrandName = "--";

        [ObservableProperty]
        private string txtModelDate = "--";

        [ObservableProperty]
        private string txtUnit = "--";

        [ObservableProperty]
        private string txtWheelCircumference = "--";

        [ObservableProperty]
        private string txtWalkAssistSpeed = "--";

        [ObservableProperty]
        private string txtNextServiceTurn = "--";

        [ObservableProperty]
        private string txtControllerFirmware = "--";

        [ObservableProperty]
        private string txtDisplayFirmware = "--";

        [ObservableProperty]
        private string txtBatteryFirmware = "Battery_Firmware";

        [ObservableProperty]
        private string txtProductModel = "--";

        //[ObservableProperty]
        //private string txtSpdLimit = "";

        //[ObservableProperty]
        //private string txtSpdLimit = "";

    }
}
