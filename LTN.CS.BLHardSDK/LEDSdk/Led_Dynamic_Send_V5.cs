using Common.Logging;
using LTN.CS.BLHardSDK.LEDSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLHardSDK.LEDSdk
{
  public  class Led_Dynamic_Send_V5
    {
        int Initial = bxdualsdk.bxDual_InitSdk();
        private static byte[] IP;
        private static ushort Port = 5005;
        private static string Berth = "";
        private static string TraLight;
        private static string CarNo;
        private static byte[] imgForLed;
        private static readonly ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static int nums = 0;    //循环连接次数限制

        public static void LEDBarScreen(string ConnectIp, string LedContent)
        {
            byte[] byteIp = Encoding.GetEncoding("GBK").GetBytes(ConnectIp);
            bxdualsdk.Ping_data data = new bxdualsdk.Ping_data();
            await:
            int PingResult = bxdualsdk.bxDual_cmd_tcpPing(byteIp, Port, ref data);
            logger.Error(PingResult + "ping结果");
            if (PingResult == 0)
            {
                nums = 0;
                bxdualsdk.bxDual_InitSdk(); //初始化动态库
                try
                {
                    dynamicArea_5(LedContent, byteIp);
                    dynamicArea_5(LedContent, byteIp);
                }
                catch (Exception)
                {
                    dynamicArea_5(LedContent, byteIp);
                    dynamicArea_5(LedContent, byteIp);
                }
            }
            else
            {
                if (nums++ > 5)
                {
                    nums = 0;
                    return;
                }
                goto await;
            }
        }

        private static void dynamicArea_5( string LedContent,byte[] byteIp)
        {
            //实现显示LED内容
        }
    }
}
