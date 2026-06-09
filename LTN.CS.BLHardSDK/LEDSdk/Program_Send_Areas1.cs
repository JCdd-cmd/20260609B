using Common.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.LEDSDK
{

    public class Program_Send_Areas1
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

        public static void LEDBarScreen(string berth, string traffic, string carNo)
        {
            string Ip = GetAppConfig(berth);
            byte[] byteIp = Encoding.GetEncoding("GBK").GetBytes(Ip);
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
                    dynamicArea_6(berth, traffic, carNo, byteIp);
                    dynamicArea_6(berth, traffic, carNo, byteIp);
                }
                catch (Exception)
                {
                    dynamicArea_6(berth, traffic, carNo, byteIp);
                    dynamicArea_6(berth, traffic, carNo, byteIp);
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

        public static void dynamicArea_6(string berthName, string ImageLight, string BerthContent, byte[] ipAddress)   //动态区域文本
        {

            int Result = 0;
            string NumerForLed = "";
            switch (berthName)
            {
                case "一号泊位":
                    NumerForLed = "1";
                    break;
                case "二号泊位":
                    NumerForLed = "2";
                    break;
                case "三号泊位":
                    NumerForLed = "3";
                    break;
                case "四号泊位":
                    NumerForLed = "4";
                    break;
                case "五号泊位":
                    NumerForLed = "5";
                    break;
                case "六号泊位":
                    NumerForLed = "6";
                    break;
                case "七号泊位":
                    NumerForLed = "7";
                    break;
                case "八号泊位":
                    NumerForLed = "8";
                    break;
                default:
                    break;
            }
            if (ImageLight == "h")  //红灯
            {
                imgForLed = Encoding.Default.GetBytes("红灯.png");
            }
            else
            {
                imgForLed = Encoding.Default.GetBytes("绿灯.png");
            }
            byte[] BerthNumForLed = Encoding.Default.GetBytes(NumerForLed);
            byte[] BerthCon = Encoding.Default.GetBytes(BerthContent);
            byte[] font = Encoding.Default.GetBytes("宋体");
            bxdualsdk.EQareaHeader_G6 aheader;
            aheader.AreaType = 0;
            aheader.AreaX = 0;
            aheader.AreaY = 0;
            aheader.AreaWidth = 20;
            aheader.AreaHeight = 32;
            aheader.BackGroundFlag = 0x00;
            aheader.Transparency = 101;
            aheader.AreaEqual = 0x00;
            bxdualsdk.EQareaHeader_G6 aheader1;
            aheader1.AreaType = 0;
            aheader1.AreaX = 38;
            aheader1.AreaY = 0;
            aheader1.AreaWidth = 122;
            aheader1.AreaHeight = 32;
            aheader1.BackGroundFlag = 0x00;
            aheader1.Transparency = 101;
            aheader1.AreaEqual = 0x00;
            bxdualsdk.EQareaHeader_G6 aheader2;
            if (ImageLight == "h")
            {
                aheader2.AreaType = 0;
                aheader2.AreaX = 21;
                aheader2.AreaY = 0;
                aheader2.AreaWidth = 16;
                aheader2.AreaHeight = 16;
                aheader2.BackGroundFlag = 0x00;
                aheader2.Transparency = 101;
                aheader2.AreaEqual = 0x00;
            }
            else
            {
                aheader2.AreaType = 0;
                aheader2.AreaX = 21;
                aheader2.AreaY = 16;
                aheader2.AreaWidth = 16;
                aheader2.AreaHeight = 16;
                aheader2.BackGroundFlag = 0x00;
                aheader2.Transparency = 101;
                aheader2.AreaEqual = 0x00;
            }
            bxdualsdk.EQSound_6G stSoundData = new bxdualsdk.EQSound_6G();
            byte[] strSoundTxt = Encoding.GetEncoding("GB2312").GetBytes("测试");
            stSoundData.SoundFlag = 0x00;
            stSoundData.SoundPerson = 0x01;
            stSoundData.SoundVolum = 6;
            stSoundData.SoundSpeed = 0x2;
            stSoundData.SoundDataMode = 0x00;
            stSoundData.SoundReplayTimes = 0x01;
            stSoundData.SoundReplayDelay = 200;
            stSoundData.SoundReservedParaLen = 0x03;
            stSoundData.Soundnumdeal = 0x00;
            stSoundData.Soundlanguages = 0x00;
            stSoundData.Soundwordstyle = 0x00;
            stSoundData.SoundDataLen = strSoundTxt.Length;
            stSoundData.SoundData = BytesToIntptr(strSoundTxt);
            aheader.stSoundData = stSoundData;
            aheader1.stSoundData = stSoundData;
            aheader2.stSoundData = stSoundData;
            bxdualsdk.EQpageHeader_G6 pheader;
            pheader.PageStyle = 0x00;
            pheader.DisplayMode = 1;
            pheader.ClearMode = 0x00;
            pheader.Speed = 0;
            pheader.StayTime = 100;
            pheader.RepeatTime = 1;
            pheader.ValidLen = 0;
            pheader.CartoonFrameRate = 0x00;
            pheader.BackNotValidFlag = 0x00;
            pheader.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader.fontSize = 32;
            pheader.color = (uint)0x01;
            pheader.fontBold = 1;
            pheader.fontItalic = 0;
            pheader.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader.txtSpace = 0;
            pheader.Valign = 1;
            pheader.Halign = 1;
            bxdualsdk.EQpageHeader_G6 pheader1;
            pheader1.PageStyle = 0x00;
            pheader1.DisplayMode = 1;
            pheader1.ClearMode = 0x01;
            pheader1.Speed = 0;
            pheader1.StayTime = 500;
            pheader1.RepeatTime = 1;
            pheader1.ValidLen = 0;
            pheader1.CartoonFrameRate = 0x00;
            pheader1.BackNotValidFlag = 0x00;
            pheader1.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader1.fontSize = 14;
            pheader1.color = (uint)0x01;
            pheader1.fontBold = 1;
            pheader1.fontItalic = 0;
            pheader1.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader1.txtSpace = 0;
            pheader1.Valign = 2;
            pheader1.Halign = 0;
            bxdualsdk.EQpageHeader_G6 pheader2;
            pheader2.PageStyle = 0x00;
            pheader2.DisplayMode = 1;
            pheader2.ClearMode = 0x00;
            pheader2.Speed = 15;
            pheader2.StayTime = 0;
            pheader2.RepeatTime = 1;
            pheader2.ValidLen = 0;
            pheader2.CartoonFrameRate = 0x00;
            pheader2.BackNotValidFlag = 0x00;
            pheader2.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader2.fontSize = 12;
            pheader2.color = (uint)0x01;
            pheader2.fontBold = 0;
            pheader2.fontItalic = 0;
            pheader2.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader2.txtSpace = 0;
            pheader2.Valign = 1;
            pheader2.Halign = 1;
            bxdualsdk.DynamicAreaParams[] Params = new bxdualsdk.DynamicAreaParams[2];
            Params[0].uAreaId = 0;
            Params[0].oAreaHeader_G6 = aheader;
            Params[0].stPageHeader = pheader;
            Params[0].fontName = BytesToIntptr(font);
            // byte[] see = Encoding.Default.GetBytes(text.ToString());
            Params[0].strAreaTxtContent = BytesToIntptr(BerthNumForLed);
            Params[1].uAreaId = 1;
            Params[1].oAreaHeader_G6 = aheader1;
            Params[1].stPageHeader = pheader1;
            Params[1].fontName = BytesToIntptr(font);
            Params[1].strAreaTxtContent = BytesToIntptr(BerthCon);
            bxdualsdk.DynamicAreaParams[] Params1 = new bxdualsdk.DynamicAreaParams[1];
            Params1[0].uAreaId = 2;
            Params1[0].oAreaHeader_G6 = aheader2;
            Params1[0].stPageHeader = pheader2;
            Params1[0].fontName = BytesToIntptr(font);
            Params1[0].strAreaTxtContent = BytesToIntptr(imgForLed);
            int ResetColor= bxdualsdk.bxDual_dynamicArea_SetDualPixel(bxdualsdk.E_DoubleColorPixel_G56.eDOUBLE_COLOR_PIXTYPE_2);
            Result = bxdualsdk.bxDual_dynamicAreaS_AddTxtDetails_6G(ipAddress, 5005, bxdualsdk.E_ScreenColor_G56.eSCREEN_COLOR_DOUBLE, 2, Params);
            logger.Error(Result + System.DateTime.Now.ToString());
            Result = bxdualsdk.bxDual_dynamicAreaS_AddAreaPic_6G(ipAddress, 5005, bxdualsdk.E_ScreenColor_G56.eSCREEN_COLOR_DOUBLE, 1, Params1);
            logger.Error(Result + System.DateTime.Now.ToString());
            bxdualsdk.bxDual_ReleaseSdk();
            //err = bxdualsdk.bxDual_dynamicArea_DelArea_6G(ip, 5005, 0xff);
        }

        public static IntPtr BytesToIntptr(byte[] bytes)
        {
            GCHandle hObject = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            IntPtr pObject = hObject.AddrOfPinnedObject();

            if (hObject.IsAllocated)
                hObject.Free();
            return pObject;
        }

        public static string GetAppConfig(string strKey)
        {
            //string file = Application.ExecutablePath;
            //Common.Logging.Configuration config = ConfigurationManager.OpenExeConfiguration(file);
            //int i = 0;
            //foreach (string key in config.AppSettings.Settings.AllKeys)
            //{
            //    ++i;
            //    if (key == strKey)
            //    {
            //        Berth = i.ToString();
            //        return config.AppSettings.Settings[strKey].Value.ToString();
            //    }
            //}
            return null;
        }

    }
}
