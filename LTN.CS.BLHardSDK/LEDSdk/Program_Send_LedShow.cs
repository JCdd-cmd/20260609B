using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLHardSDK.LEDSDK
{
    public static class Program_Send_LedShow
    {
        //控制卡IP
        public static ushort[] RelateProSerial = new ushort[] { 0 };
        public static int InitialFlag = -1;
        public static void SendMessageToTransLedInfo(DOOR_SHOWINFO inLedShow,DOOR_SHOWINFO outLedShow)
        {
            try
            {
                byte[] byteIp = Encoding.GetEncoding("GBK").GetBytes("172.16.130.158" + "\0");
                if (InitialFlag == -1)
                {
                    InitialFlag = bxdualsdk.bxDual_InitSdk(); //初始化动态库
                }
                bxdualsdk.Ping_data data = new bxdualsdk.Ping_data();
                int pingResult = bxdualsdk.bxDual_cmd_tcpPing(byteIp, 5005, ref data);
                bxdualsdk.EQSound_6G stSoundData = new bxdualsdk.EQSound_6G();
                byte[] font = Encoding.GetEncoding("GBK").GetBytes("宋体\0");
                if (pingResult == 0)
                {
                    byte[] strSoundTxt = Encoding.GetEncoding("GB2312").GetBytes("测试" + "\0");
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
                    string carNoInfo = (inLedShow.CARNO.Length>7? inLedShow.CARNO.Substring(2): inLedShow.CARNO) + " " + (outLedShow.CARNO.Length>7? outLedShow.CARNO.Substring(2): outLedShow.CARNO);
                    if (inLedShow.CAREMMISION == null)
                    {
                        inLedShow.CAREMMISION = "无排放";
                    }
                    if (outLedShow.CAREMMISION == null)
                    {
                        outLedShow.CAREMMISION = "无排放";
                    }
                    string permersion =   inLedShow.CAREMMISION+  " "+  outLedShow.CAREMMISION; 
                    string notice =  inLedShow.CARINOUTENABLE+   " " + outLedShow.CARINOUTENABLE; 
                    string time = inLedShow.CARINOUTTIME.ToString("yyyy-MM-dd HH:mm:ss") + " " + outLedShow.CARINOUTTIME.ToString("yyyy-MM-dd HH:mm:ss");
                    if (inLedShow.REASON == null)
                    {
                        inLedShow.REASON = "";
                    }
                    if (outLedShow.REASON == null)
                    {
                        outLedShow.REASON = "";
                    }
                    string reason = (inLedShow.REASON.Length>7? inLedShow.CARNO.Substring(0,7): inLedShow.REASON) +  " " + (outLedShow.REASON.Length>7? outLedShow.REASON.Substring(0,7): outLedShow.REASON); 
                    //string reason = inLedShow.CARINOUTTIME.ToString("yyyy-MM-dd") + " " + outLedShow.CARINOUTTIME.ToString("yyyy-MM-dd");
                    byte[] byteInCarNo = Encoding.GetEncoding("GBK").GetBytes(carNoInfo + "\0");//内容
                    byte[] byteInPermersion = Encoding.GetEncoding("GBK").GetBytes(permersion + "\0");//内容
                    byte[] byteInNotice = Encoding.GetEncoding("GBK").GetBytes(notice + "\0");//内容
                    byte[] byteInTime = Encoding.GetEncoding("GBK").GetBytes(time + "\0");//内容
                    byte[] byteInReason = Encoding.GetEncoding("GBK").GetBytes(reason + "\0");//内容
                    //string outCarNo = "车牌号码" + "   " + outLedShow.CARNO;ss
                    //string outPermersion = "排放标准" + "   " + outLedShow.CAREMMISION;
                    //string outNotice = "通行提示" + "   " + outLedShow.CARINOUTENABLE;
                    //string outTime = "进厂时间" + "   " + outLedShow.CARINOUTTIME.ToString("yyyy-MM-dd HH:mm:ss");
                    //string outReason = "禁行原因" + "   " + outLedShow.REASON;

                    //byte[] byteOutCarNo = Encoding.GetEncoding("GBK").GetBytes(outCarNo + "\0");//内容
                    //byte[] byteOutPermersion = Encoding.GetEncoding("GBK").GetBytes(outPermersion + "\0");//内容
                    //byte[] byteOutNotice = Encoding.GetEncoding("GBK").GetBytes(outNotice + "\0");//内容
                    //byte[] byteOutTime = Encoding.GetEncoding("GBK").GetBytes(outTime + "\0");//内容
                    //byte[] byteOutReason = Encoding.GetEncoding("GBK").GetBytes(outReason + "\0");//内容

                    // 第一行
                    bxdualsdk.EQareaHeader_G6 aheader;
                    aheader.AreaType = 0x01;
                    aheader.AreaX = 0;
                    aheader.AreaY = 42;
                    aheader.AreaWidth = (ushort)160;
                    aheader.AreaHeight = 15;
                    aheader.BackGroundFlag = 0x00;
                    aheader.Transparency = 101;
                    aheader.AreaEqual = 0x00;
                    // 第二行
                    bxdualsdk.EQareaHeader_G6 aheader1;
                    aheader1.AreaType = 0x01;
                    aheader1.AreaX = 0;
                    aheader1.AreaY = 61;
                    aheader1.AreaWidth = (ushort)160;
                    aheader1.AreaHeight = 15;
                    aheader1.BackGroundFlag = 0x00;
                    aheader1.Transparency = 101;
                    aheader1.AreaEqual = 0x00;
                    // 第三行
                    bxdualsdk.EQareaHeader_G6 aheader2;
                    aheader2.AreaType = 0x01;
                    aheader2.AreaX = 0;
                    aheader2.AreaY = 78;
                    aheader2.AreaWidth = (ushort)160;
                    aheader2.AreaHeight = 15;
                    aheader2.BackGroundFlag = 0x00;
                    aheader2.Transparency = 101;
                    aheader2.AreaEqual = 0x00;
                    //第四行
                    bxdualsdk.EQareaHeader_G6 aheader3;
                    aheader3.AreaType = 0x01;
                    aheader3.AreaX = 0;
                    aheader3.AreaY = 95;
                    aheader3.AreaWidth = (ushort)160;
                    aheader3.AreaHeight = 15;
                    aheader3.BackGroundFlag = 0x00;
                    aheader3.Transparency = 101;
                    aheader3.AreaEqual = 0x00;
                    // 第五行
                    bxdualsdk.EQareaHeader_G6 aheader4;
                    aheader4.AreaType = 0x01;
                    aheader4.AreaX = 0;
                    aheader4.AreaY = 112;
                    aheader4.AreaWidth = (ushort)160;
                    aheader4.AreaHeight = 15;
                    aheader4.BackGroundFlag = 0x00;
                    aheader4.Transparency = 101;
                    aheader4.AreaEqual = 0x00;
                 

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
                    pheader.fontSize = 10;
                    pheader.color = (uint)0x01;
                    pheader.fontBold = 0;
                    pheader.fontItalic = 0;
                    pheader.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
                    pheader.txtSpace = 0;
                    pheader.Valign = 2;
                    pheader.Halign = 0;
                    bxdualsdk.EQpageHeader_G6 pheader1;
                    pheader1.PageStyle = 0x00;
                    pheader1.DisplayMode = 1;
                    pheader1.ClearMode = 0x00;
                    pheader1.Speed = 0;
                    pheader1.StayTime = 100;
                    pheader1.RepeatTime = 1;
                    pheader1.ValidLen = 0;
                    pheader1.CartoonFrameRate = 0x00;
                    pheader1.BackNotValidFlag = 0x00;
                    pheader1.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
                    pheader1.fontSize = 10;
                    pheader1.color = (uint)0x01;
                    pheader1.fontBold = 0;
                    pheader1.fontItalic = 0;
                    pheader1.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
                    pheader1.txtSpace = 0;
                    pheader1.Valign = 2;
                    pheader1.Halign = 0;
                    bxdualsdk.EQpageHeader_G6 pheader2;
                    pheader2.PageStyle = 0x00;
                    pheader2.DisplayMode = 1;
                    pheader2.ClearMode = 0x00;
                    pheader2.Speed = 0;
                    pheader2.StayTime = 100;
                    pheader2.RepeatTime = 1;
                    pheader2.ValidLen = 0;
                    pheader2.CartoonFrameRate = 0x00;
                    pheader2.BackNotValidFlag = 0x00;
                    pheader2.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
                    pheader2.fontSize = 10;
                    pheader2.color = (uint)0x01;
                    pheader2.fontBold = 0;
                    pheader2.fontItalic = 0;
                    pheader2.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
                    pheader2.txtSpace = 0;
                    pheader2.Valign = 2;
                    pheader2.Halign = 0;
                    bxdualsdk.EQpageHeader_G6 pheader3;
                    pheader3.PageStyle = 0x00;
                    pheader3.DisplayMode = 1;
                    pheader3.ClearMode = 0x00;
                    pheader3.Speed = 0;
                    pheader3.StayTime = 100;
                    pheader3.RepeatTime = 1;
                    pheader3.ValidLen = 0;
                    pheader3.CartoonFrameRate = 0x00;
                    pheader3.BackNotValidFlag = 0x00;
                    pheader3.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
                    pheader3.fontSize = 5;
                    pheader3.color = (uint)0x01;
                    pheader3.fontBold = 0;
                    pheader3.fontItalic = 0;
                    pheader3.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
                    pheader3.txtSpace = 0;
                    pheader3.Valign = 2;
                    pheader3.Halign = 0;
                    bxdualsdk.EQpageHeader_G6 pheader4;
                    pheader4.PageStyle = 0x00;
                    pheader4.DisplayMode = 1;
                    pheader4.ClearMode = 0x00;
                    pheader4.Speed = 0;
                    pheader4.StayTime = 100;
                    pheader4.RepeatTime = 1;
                    pheader4.ValidLen = 0;
                    pheader4.CartoonFrameRate = 0x00;
                    pheader4.BackNotValidFlag = 0x00;
                    pheader4.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
                    pheader4.fontSize = 10;
                    pheader4.color = (uint)0x01;
                    pheader4.fontBold = 0;
                    pheader4.fontItalic = 0;
                    pheader4.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
                    pheader4.txtSpace = 0;
                    pheader4.Valign = 2;
                    pheader4.Halign = 0;
                    aheader.stSoundData = stSoundData;
                    aheader1.stSoundData = stSoundData;
                    aheader2.stSoundData = stSoundData;
                    aheader3.stSoundData = stSoundData;
                    aheader4.stSoundData = stSoundData;
   
                    bxdualsdk.DynamicAreaParams[] Param = new bxdualsdk.DynamicAreaParams[5];
                    Param[0].uAreaId = 0;
                    Param[0].oAreaHeader_G6 = aheader;
                    Param[0].stPageHeader = pheader;
                    Param[0].fontName = BytesToIntptr(font);
                    Param[0].strAreaTxtContent = BytesToIntptr(byteInCarNo);
                    Param[1].uAreaId = 1;
                    Param[1].oAreaHeader_G6 = aheader1;
                    Param[1].stPageHeader = pheader1;
                    Param[1].fontName = BytesToIntptr(font);
                    Param[1].strAreaTxtContent = BytesToIntptr(byteInPermersion);
                    Param[2].uAreaId = 2;
                    Param[2].oAreaHeader_G6 = aheader2;
                    Param[2].stPageHeader = pheader2;
                    Param[2].fontName = BytesToIntptr(font);
                    Param[2].strAreaTxtContent = BytesToIntptr(byteInNotice);
                    Param[3].uAreaId = 3;
                    Param[3].oAreaHeader_G6 = aheader3;
                    Param[3].stPageHeader = pheader3;
                    Param[3].fontName = BytesToIntptr(font);
                    Param[3].strAreaTxtContent = BytesToIntptr(byteInTime);
                    Param[4].uAreaId = 4;
                    Param[4].oAreaHeader_G6 = aheader4;
                    Param[4].stPageHeader = pheader4;
                    Param[4].fontName = BytesToIntptr(font);
                    Param[4].strAreaTxtContent = BytesToIntptr(byteInReason);
                    //bxdualsdk.bxDual_dynamicArea_SetDualPixel(bxdualsdk.E_DoubleColorPixel_G56.eDOUBLE_COLOR_PIXTYPE_1);
                    int ConResult = bxdualsdk.bxDual_dynamicAreaS_AddTxtDetails_WithProgram_6G(byteIp, 5005, bxdualsdk.E_ScreenColor_G56.eSCREEN_COLOR_SINGLE, (byte)Param.Length, Param, 0, RelateProSerial);

                }
            }
            catch (Exception ex)
            {

            }
        }


        public static IntPtr BytesToIntptr(byte[] bytes)
        {
            IntPtr pObject = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, pObject, bytes.Length);
            return pObject;

        }

    }
}
