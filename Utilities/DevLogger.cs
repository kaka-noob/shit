using InnkrDiagPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Utilities
{
    public static class DevLogger
    {
        public static bool Enabled { get; set; } = false;

        public static void Log(string msg)
        {
            if (Enabled)
            {
                string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
                DevConsoleViewModel.Instance.AddLog(line);
            }
        }
    }

}
