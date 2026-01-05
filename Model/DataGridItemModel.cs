using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public partial class DataGridItemModel: ObservableObject
    {
        [ObservableProperty]
        private string msgName;

        [ObservableProperty]
        private string msgId;

        [ObservableProperty]
        private string dataType;

        [ObservableProperty]
        private int byteLen;

        [ObservableProperty]
        private int offset;

        [ObservableProperty]
        private double factor;

        [ObservableProperty]
        private double min;

        [ObservableProperty]
        private double max;

        [ObservableProperty]
        private string unit;

        [ObservableProperty]
        private string accessType;

        [ObservableProperty]
        private string data;

        [ObservableProperty]
        private bool isReadSelected;

        [ObservableProperty]
        private bool isWriteSelected;

        [ObservableProperty]
        private bool isWriteSuccess;

        [ObservableProperty]
        private bool isReadSuccess;
    }
}
