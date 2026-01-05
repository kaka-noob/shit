using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public class BatteryInfo
    {
        public string Model { get; set; } = "Powermax";
        public string CellModel { get; set; } = "INR21700-50GB";
        public string SerialNumber { get; set; } = "KPMP480481091720001";

        public int CellsInSeries { get; set; } = 13;

        public string SOC { get; set; } = "36%";
        public string Voltage { get; set; } = "38.31 V";

        public string RemainingCapacity { get; set; } = "7233 mAh";

        public string HealthDegree { get; set; } = "100%";

        public string MaxDischarge { get; set; } = "18 A";
        public string ChargeOverTemp { get; set; } = "65℃";
    }
}
