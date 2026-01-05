using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.ViewModel
{
    public partial class DevConsoleViewModel : ObservableObject
    {
        public static DevConsoleViewModel Instance { get; } = new();

        public ObservableCollection<string> Logs { get; } = new();

        public void AddLog(string message)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add(message);
            });
        }
    }
}
