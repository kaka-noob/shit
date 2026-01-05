using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using InnkrDiagPortal.DriveLayer;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.View;
using Microsoft.Win32;
using PublicDate;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static PublicDate.Date;

namespace InnkrDiagPortal.ViewModel
{
    public partial class NavigationVM : ObservableObject
    {
        private readonly GlobalAppService _globalAppService = GlobalAppService.Instance;

        [ObservableProperty]
        private object? _currentView;

        public NavigationVM()
        {
            // 设置初始视图
            CurrentView = new HomeVM();

            // 订阅全局服务属性变化
            //_globalAppService.PropertyChanged += OnGlobalAppServicePropertyChanged;
        }
        [RelayCommand]
        private void CobSerialPort_SelectionChanged(SelectionChangedEventArgs e)
        {
            _globalAppService.ComPortUsedConnected_db = false;
            _globalAppService.BtnConnectContent = "Connect";
            _globalAppService.usb.CloseSerialPort();
        }


        [RelayCommand]
        private void Home() => CurrentView = new HomeVM();

        [RelayCommand]
        private void Configuration() => CurrentView = ConfigurationVM.Instance;

        [RelayCommand]
        private void Diagnostic() => CurrentView = new DiagnosticVM();

        [RelayCommand]
        private void Update() => CurrentView = UpdateVM.Instance;

        [RelayCommand]
        private void Manufacture() => CurrentView = new ManufactureVM();

        [RelayCommand]
        private void Engineer() => CurrentView = new EngineerVM();


        public Dialog SettingDialog = null;

        public static Dialog ConnectionDialog = null;
        [RelayCommand]
        private void OpenSettingDialog()
        {
            SettingDialog = Dialog.Show(new Setting());
        }

        [RelayCommand]
        private void OpenQuestionDialog()
        {
            System.Windows.MessageBox.Show("Work in progress ...");
        }

        [RelayCommand]
        private void OpenConnectionDialog()
        {
            ConnectionDialog = Dialog.Show(new LostConnectionDialog());
        }

        public void OpenConnection()
        {
            ConnectionDialog = Dialog.Show(new LostConnectionDialog());
        }

    }
}
