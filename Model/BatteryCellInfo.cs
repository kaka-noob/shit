using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public class BatteryCellInfo
    {
        public int Voltage { get; set; }

        public int VoltagePercent => (int)((Voltage - 3700) / 20.0);
        public string VoltageText => $"{Voltage} mV";
    }
}
