using InnkrDiagPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public class BatteryDiagnosticReportModel
    {

        public HomeVM homeVM = HomeVM.Instance;
        public DiagnosticVM diagVM = DiagnosticVM.Instance;
        public ConfigurationVM configVM = ConfigurationVM.Instance;
        public BatteryVM batteryVM1 = BatteryVM.Instance1;

        public string currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public string TxtWalkFunc => configVM.TxtWalkFunc == "1" ? "Enabled" : "Disabled";
        public string TxtWheelSizeConfig => configVM.TxtWheelSizeConfig == "1" ? "Enabled" : "Disabled";
        public string TxtSpdLmtConfig => configVM.TxtSpdLmtConfig == "1" ? "Enabled" : "Disabled";
        public string TxtThrottleFunc => configVM.TxtThrottleFunc == "1" ? "Enabled" : "Disabled";

        public string TorqueSensorCheck =>
    diagVM.TorqueSensorCheck.IsPass ? "PASS" :
    diagVM.TorqueSensorCheck.IsFail ? "FAIL" : "NA";

        public string CadenceSensorCheck =>
            diagVM.CadenceSensorCheck.IsPass ? "PASS" :
            diagVM.CadenceSensorCheck.IsFail ? "FAIL" : "NA";

        public string SpeedSensorCheck =>
            diagVM.SpeedSensorCheck.IsPass ? "PASS" :
            diagVM.SpeedSensorCheck.IsFail ? "FAIL" : "NA";

        public string ThrottleCheck =>
            diagVM.ThrottleCheck.IsPass ? "PASS" :
            diagVM.ThrottleCheck.IsFail ? "FAIL" : "NA";

        public string BrakeCheck =>
            diagVM.BrakeCheck.IsPass ? "PASS" :
            diagVM.BrakeCheck.IsFail ? "FAIL" : "NA";

        public string LightCheck =>
            diagVM.LightCheck.IsPass ? "PASS" :
            diagVM.LightCheck.IsFail ? "FAIL" : "NA";

        public string MotorCheck =>
            diagVM.MotorCheck.IsPass ? "PASS" :
            diagVM.MotorCheck.IsFail ? "FAIL" : "NA";

        public string BatteryCheck1 =>
            diagVM.BatteryCheck1.IsPass ? "PASS" :
            diagVM.BatteryCheck1.IsFail ? "FAIL" : "NA";

        public string BatteryCheck2 =>
            diagVM.BatteryCheck2.IsPass ? "PASS" :
            diagVM.BatteryCheck2.IsFail ? "FAIL" : "NA";
    }

}
