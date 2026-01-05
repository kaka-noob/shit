using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InnkrDiagPortal.Behaviors;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace InnkrDiagPortal.ViewModel
{
    public partial class DiagnosticVM : ObservableObject
    {
        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<DiagnosticVM> _instance =
            new Lazy<DiagnosticVM>(() => new DiagnosticVM());

        // 2. 公共静态访问点
        public static DiagnosticVM Instance => _instance.Value;
        public bool ReadDiagnostic_Flag = false;

        [ObservableProperty]
        private string? scrollToAnchorName;

        [ObservableProperty]
        private ObservableCollection<CellItem> batteryCells = new();

        [ObservableProperty]
        private string currentSection;


        [RelayCommand]
        private void ScrollToSection(string sectionName)
        {
            ScrollToAnchorName = sectionName;
        }

        [RelayCommand]
        public void ReadDiagnostic()
        {
            var GlobalService = GlobalAppService.Instance;
            
            if (string.Empty == GlobalService.CobSerialPortText)
            {
                MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                ReversalDiagnosticFlag();
            }
        }

        private void init()
        {
            BatteryVM.Instance1.Reset();
            BatteryVM.Instance2.Reset();
            this.TxtThrottleState = "--";
            this.TxtMotorTempValue_C = "--";
            this.TxtMCTempValue_C = "--";
            this.TxtBrakeLightOn = "--";
            this.TxtRearLightOn = "--";
            this.TxtFrontLightOn = "--";
            this.TxtBrakeSensorStatus = "--";
            this.TxtThrottleOut_PCT = "--";
            this.TxtThrottleVoltage_MV = "--";
            this.TxtThrottleState = "--";
            this.TxtTorqueSensorStatus = "--";
            this.TxtSpdSensError = "--";
            this.TxtBikeSpeed_KMH = "--";
            this.TxtCadSensDirection = "--";
            this.TxtCadSensValue_RPM = "--";
            this.TxtCadSensPulseCount = "--";
            this.TxtTorqueValue = "--";
            this.TxtTorqVoltage = "--";
            this.TxtTorqZeroVoltage = "--";
            this.TxtTorqueSensorStatus = "--";
        }

        public void ReversalDiagnosticFlag()
        {
            var GlobalService = GlobalAppService.Instance;
            GlobalService.dataQueue.Clear();
            if (ReadDiagnostic_Flag)
            {
                ReadDiagnostic_Flag = false;
                this.TestingVisible = "Hidden";
                this.TxtTestButtonContent = "Start test";
                this.init();
            }
            else
            {
                this.TxtTestButtonContent = "Stop test";
                this.TestingVisible = "Visible";
                ReadDiagnostic_Flag = true;

            }
        }

        [ObservableProperty]
        private string testingVisible = "Hidden";

        [ObservableProperty]
        private string txtTestButtonContent = "Start test";

        // 1. Torque sensor status
        [ObservableProperty]
        private string txtTorqueSensorStatus = "";

        [ObservableProperty]
        private string txtCadSensValue_RPM = "";

        [ObservableProperty]
        private string txtCadSensPulseCount = "";

        [ObservableProperty]
        private string txtCadSensDirection = "";

        [ObservableProperty]
        private string txtBikeSpeed_KMH = "";

        [ObservableProperty]
        private string txtSpdSensError = "";

        [ObservableProperty]
        private string txtThrottleState = "";

        [ObservableProperty]
        private string txtThrottleVoltage_MV = "";

        [ObservableProperty]
        private string txtThrottleOut_PCT = "";

        [ObservableProperty]
        private string txtBrakeSensorStatus = "";

        [ObservableProperty]
        private string txtFrontLightOn = "";

        [ObservableProperty]
        private string txtRearLightOn = "";

        [ObservableProperty]
        private string txtBrakeLightOn = "";

        [ObservableProperty]
        private string txtMCTempValue_C = "";

        [ObservableProperty]
        private string txtMotorTempValue_C = "";

        // 2. Torque sensor zero voltage（你已有）  
        [ObservableProperty]
        private string txtTorqZeroVoltage = "";

        // 3. Torque sensor voltage
        [ObservableProperty]
        private string txtTorqVoltage = "";

        // 4. Torque value (Nm)
        [ObservableProperty]
        private string txtTorqueValue = "";


        public PassFailItem TorqueSensorCheck { get; set; } = new PassFailItem();


        // Cadence Sensor
        public PassFailItem CadenceSensorCheck { get; set; } = new PassFailItem();

        // Speed Sensor
        public PassFailItem SpeedSensorCheck { get; set; } = new PassFailItem();

        public PassFailItem BatteryCheck1 { get; set; } = new PassFailItem();

        public PassFailItem BatteryCheck2 { get; set; } = new PassFailItem();


        // Throttle
        public PassFailItem ThrottleCheck { get; set; } = new PassFailItem();

        // eBrake
        public PassFailItem BrakeCheck { get; set; } = new PassFailItem();

        // Light
        public PassFailItem LightCheck { get; set; } = new PassFailItem();

        // Motor
        public PassFailItem MotorCheck { get; set; } = new PassFailItem();

        public DiagnosticVM()
        {
            this.init();
        }
    }
}
