using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicInf
{
    public enum DeviceType
    {
        USB,
        UART,
        USBCAN,
        SERIALPORT,
        DiagBox
    }
    public class Name
    {
        public string l_u_UpdataStepInfo = string.Empty;//升级信息
        public string[] l_u_StrResNameId = { "4.8K ohm", "60 ohm", "120 ohm" };

                                            /*  0               1                2               3               4               5     */
        public string[] l_u_StrDeviceNameId = {"Controller",   "Display",       "Battery",      "iBox",         "iBLE G1",      "Gateway" };
        public byte[] l_u_StrDeviceNameCode = {0x10,            0x20,           0x30,           0x40,           0x41,           0x51 };
        public int l_u_DeviceNum = 6;
    }
}
