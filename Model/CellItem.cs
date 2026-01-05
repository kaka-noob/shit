using CommunityToolkit.Mvvm.ComponentModel;

namespace InnkrDiagPortal.Model
{
    public partial class CellItem : ObservableObject
    {
        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(LevelHeight))]
        [NotifyPropertyChangedFor(nameof(VoltageDisplay))]
        private int voltage;

        public string VoltageDisplay =>
            Voltage > 0 ? $"{Voltage} mV" : "NA";

        public double LevelHeight =>
            Voltage > 0 ? (Voltage - 3000) * 0.12 : 0;
    }


}
