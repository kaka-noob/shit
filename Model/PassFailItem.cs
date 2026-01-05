using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnkrDiagPortal.Model
{
    public class PassFailItem : ObservableObject
    {
        private bool _isPass;
        public bool IsPass
        {
            get => _isPass;
            set
            {
                if (SetProperty(ref _isPass, value))
                {
                    if (value) IsFail = false;
                }
            }
        }

        private bool _isFail;
        public bool IsFail
        {
            get => _isFail;
            set
            {
                if (SetProperty(ref _isFail, value))
                {
                    if (value) IsPass = false;
                }
            }
        }
    }

}
