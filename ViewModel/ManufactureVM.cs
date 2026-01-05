using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InnkrDiagPortal.Model;
using InnkrDiagPortal.ProtocolLayer;
using InnkrDiagPortal.Services;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static PublicDate.Date;

namespace InnkrDiagPortal.ViewModel
{
    public partial class ManufactureVM : ObservableObject
    {

        private static readonly Lazy<ManufactureVM> _instance = new Lazy<ManufactureVM>(() => new ManufactureVM());

        private MessageContent messageContent = new MessageContent();

        public static ManufactureVM Instance => _instance.Value;

        private GlobalAppService GlobalService = GlobalAppService.Instance;

        [ObservableProperty] 
        private string calibrateStatus = "";

        public ManufactureVM()
        {
        }

        [RelayCommand]
        private void StartCalibrate()
        {
            StartCalibrate(1);
        }

        private void StartCalibrate(byte EnableCal)
        {
            if (string.Empty == GlobalService.CobSerialPortText)
            {
                MessageBox.Show("Serial port is empty!", "Serial port");
            }
            else if (false == GlobalService.l_u_SerialPort.IsOpen)
            {
                MessageBox.Show("Serial port is not Open!", "Serial port");
            }
            else
            {
                GlobalService.SessionControl(1);

                try
                {
                    //258 Enable calibration
                    byte length = 1;
                    byte[] l_b_PloadData = { 1 };
                    messageContent = DateProcessing.InitializeMessageContent(
                        da: (byte)0x10,
                        rff: (byte)CmdTpye.Request,
                        len: length,
                        data: l_b_PloadData,
                        sendEnabled: true,
                        periodSendEnabled: false
                    );
                    DateProcessing.SendMSG(MessagesId.MC_CTL_EncoderCalibrateEnable, messageContent);

                }
                catch
                {
                }

                GlobalService.SessionControl(1);
            }

            if (1 == EnableCal)
            {
                GlobalService.Encoder_CalibrateStatus_du32 = 1;
                GlobalService.Encoder_CalibrateTime_ms_du32 = 0;
            }
            else
            {
                GlobalService.Encoder_CalibrateStatus_du32 = 0;
            }

            CalibrateStatus = "Start Encoder Calibrate";
        }
    }
}
