//using InnkrDiagPortal.DriveLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using InnkrDiagPortal.DriveLayer;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static PublicDate.Date;

namespace InnkrDiagPortal.ViewModel
{
    public partial class LostConnectionVM : ObservableObject
    {
        // 1. 使用 Lazy<T> 实现线程安全的懒加载单例
        private static readonly Lazy<LostConnectionVM> _instance =
            new Lazy<LostConnectionVM>(() => new LostConnectionVM());

        // 2. 公共静态访问点
        public static LostConnectionVM Instance => _instance.Value;

        [ObservableProperty]
        private string titleText = "Welcome";

        public int clickCount = 0;

        public LostConnectionVM()
        {
        }

    }
}
