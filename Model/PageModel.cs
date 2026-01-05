using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public class PageModel
    {
        public int CustomerCount { get; set; }
        public string Diagnostictatus { get; set; }
        public DateOnly OrderDate { get; set; }
        public decimal ManufactureValue { get; set; }
        public TimeOnly EngineerDelivery { get; set; }
        public bool LocationStatus { get; set; }

    }
}
