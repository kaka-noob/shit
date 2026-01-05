using InnkrDiagPortal.Public.Functions;
using InnkrDiagPortal.Services;
using PublicDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace InnkrDiagPortal.Utilities
{
    public class ParseUtil
    {
        
        public static String ParseAsciiString()
        {
            int temp = 0;
            string str = string.Empty;
            Application.Current.Dispatcher.Invoke(() =>
            {
                for (int i = 8; i < GlobalAppService.Instance.receivedData.Length; i++)
                {
                    char asciiChar = (char)GlobalAppService.Instance.receivedData[i];

                    if (GlobalAppService.Instance.receivedData[i] == 0x00)
                    {
                        temp = i;
                        break;
                    }
                    str += asciiChar.ToString();
                }
            });
            return str;
        }
        public static String ParseByteArray(MessagesId messageId)
        {
            return Functions.ConvertByteArrayToRealData(
                    DataInfoAssignment.dataInfoList,
                    messageId,
                    GlobalAppService.Instance.l_s_RdMsg.Data);
        }
        public static List<string> ParseHexAssistSetting(string hexString)
        {
            var result = new List<string>();

            // 每两个字符一组
            for (int i = 0; i < hexString.Length; i += 2)
            {
                string part = hexString.Substring(i, 2);

                // 跳过第一组
                if (i == 0)
                    continue;

                // 跳过末尾 FFFF
                if (part.ToUpper() == "FF" && i >= hexString.Length - 4)
                    continue;

                // 转 10 进制，并转成字符串
                int val = Convert.ToInt32(part, 16);
                if (val > 100)
                {
                    result.Add("--");
                }
                else
                {
                    result.Add(val.ToString());
                }
            }

            return result;
        }

        /// <summary>
        /// 将 5 个 Assist Level 的百分比组装成写回控制器的 Hex 字符串
        /// </summary>
        /// <param name="list">ListRideAssistRatio = List<string>，长度=5，每个是 "10" "20" 或 "--"</param>
        /// <returns>例如： "00 0A 14 28 3C 50 FFFF"</returns>
        public static string BuildRideAssistHexString(List<string> list)
        {
            if (list == null || list.Count != 5)
                throw new ArgumentException("Assist list must contain exactly 5 values.");

            StringBuilder sb = new StringBuilder();

            // 第一个字节一般是保留字节（你解析的时候 i==0 是跳过的）
            sb.Append("32");

            // 5 个档位值
            for (int i = 0; i < 5; i++)
            {
                string valStr = list[i];

                // "--" 或 空值 视为 0
                if (string.IsNullOrEmpty(valStr) || valStr == "--")
                {
                    sb.Append("00");
                    continue;
                }

                // 数字 → 0~100 → Hex
                if (int.TryParse(valStr, out int val))
                {
                    if (val < 0) val = 0;
                    if (val > 100) val = 100;

                    sb.Append(val.ToString("X2"));   // 转十六进制 两位补齐
                }
                else
                {
                    sb.Append("00");
                }
            }

            // 加上协议尾部 FFFF
            sb.Append("FFFF");

            return sb.ToString();
        }

    }
}
