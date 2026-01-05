using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace InnkrDiagPortal.Utilities
{
    public class RadioBtn : RadioButton
    {
        static RadioBtn()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RadioBtn), new FrameworkPropertyMetadata(typeof(RadioBtn)));
        }
    }
}
