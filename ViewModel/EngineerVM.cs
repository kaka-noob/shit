using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.Services;
using InnkrDiagPortal.Utilities;
using InnkrDiagPortal.View;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.ViewModel
{
    public partial class EngineerVM : ObservableObject
    {

        private static readonly Lazy<EngineerVM> _instance =
            new Lazy<EngineerVM>(() => new EngineerVM());

        // 2. 公共静态访问点
        public static EngineerVM Instance => _instance.Value;

        public EditJsonDialog editJsonWindow = null;

        public EngineerVM()
        {
        }


        [RelayCommand]
        public void OpenEditJsonDialog()
        {
            if (string.Empty == FileUtil.Instance.TxtJsonFilePathText)
            {
                System.Windows.MessageBox.Show("Update File is empty!", "Files");
                return;
            }

            editJsonWindow = new EditJsonDialog();
            editJsonWindow.Show();
        }
    }
}
