using InnkrDiagPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InnkrDiagPortal.View
{
    /// <summary>
    /// Interaction logic for Diagnostic.xaml
    /// </summary>
    public partial class Diagnostic : UserControl
    {
        public Diagnostic()
        {
            InitializeComponent();
        }

        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var sv = sender as ScrollViewer;
            sv.ScrollToVerticalOffset(sv.VerticalOffset - e.Delta);
            e.Handled = true; // 防止事件被父控件截走
        }

        private void MainScroll_OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            var sv = sender as ScrollViewer;
            if (sv == null) return;

            // 当前滚动位置（顶部）
            double offset = sv.VerticalOffset;

            // 找到距离顶部最近的 section
            string section = FindCurrentSection(offset);

            if (section != null)
            {
                // 通知 ViewModel（你可绑定到 ScrollToAnchorName）
                var vm = this.DataContext as DiagnosticVM;
                if (vm != null)
                {
                    vm.CurrentSection = section;  // 自动高亮
                }
            }
        }


        private string FindCurrentSection(double offset)
        {
            // 这里放你的各个 section
            var sections = new (string Name, FrameworkElement Element)[]
            {
        ("TorqueSection", TorqueSection),
        ("CadenceSection", CadenceSection),
        ("SpeedSection", SpeedSection),
        ("ThrottleSection", ThrottleSection),
        ("BrakeSection", BrakeSection),
        ("LightSection", LightSection),
        ("MotorSection", MotorSection),
        // Battery 1 extra
        ("PackageStatusSection1", PackageStatusSection1),
        ("CellsStatusSection1", CellsStatusSection1),
        ("BatteryConfigSection1", BatteryConfigSection1),

        // Battery 2
        ("PackageStatusSection2", PackageStatusSection2),
        ("CellsStatusSection2", CellsStatusSection2),
        ("BatteryConfigSection2", BatteryConfigSection2),
            };

            foreach (var (name, ui) in sections)
            {
                if (ui == null) continue;

                // 计算 section 在 ScrollViewer 中的绝对坐标
                var pos = ui.TransformToAncestor(MainScroll).Transform(new Point(0, 0));

                // 当该 section 的顶部已经进入可视区域时
                if (pos.Y + MainScroll.VerticalOffset >= offset)
                {
                    return name;
                }
            }

            return null;
        }

    }
}
