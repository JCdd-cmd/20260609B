using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.LEDSDK
{
    /// <summary>
    /// 向控制卡发送节目，多区域
    /// </summary>
    public static class Program_Send_Areas2
    {

        //控制卡IP
        private static byte[] IP;
        private static ushort Port = 5005;
        private static string Berth = "";
        private static string TraLight;
        private static string CarNo;
        public static void LEDBarScreen(string berth, string traffic, string carNo)
        {
            string Ip = GetAppConfig(berth);
            if (ping(Ip))
            {
                IP = Encoding.GetEncoding("GBK").GetBytes(Ip);
                TraLight = traffic;
                CarNo = carNo;
                bxdualsdk.bxDual_InitSdk(); //初始化动态库
                try
                {
                    Send_program_areas_6();
                }
                catch (Exception)
                {
                    Send_program_areas_6();
                }

                //try
                //{
                //    bxdualsdk.bxDual_ReleaseSdk();
                //}
                //catch (Exception)
                //{
                //}
                //释放动态库
            }
        }
        public static void ErrNoEqu0()
        {
            Send_program_areas_6();
        }
        public static bool ping(string ip)
        {
            Ping pingSender = new Ping();
            PingReply reply = pingSender.Send(ip, 200);
            if (reply.Status == IPStatus.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static string GetAppConfig(string strKey)
        {
            //string file = Application.ExecutablePath;
            //Configuration config = ConfigurationManager.OpenExeConfiguration(file);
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
        /// <summary>
        /// BX-6代控制卡发送节目多区域
        /// </summary>
        public static void Send_program_areas_6()
        {
            //指定IP ping控制卡获取控制卡数据，屏参相关参数已知的情况可省略该步骤
            bxdualsdk.Ping_data data = new bxdualsdk.Ping_data();
            int err = bxdualsdk.bxDual_cmd_tcpPing(IP, Port, ref data);
            if(err!=0)
            {
                ErrNoEqu0();
                return;
            }
            //显示屏屏基色
            byte cmb_ping_Color = 1;
            if (data.Color == 1) { cmb_ping_Color = 1; }
            else if (data.Color == 3) { cmb_ping_Color = 2; }
            else if (data.Color == 7) { cmb_ping_Color = 3; }
            else { cmb_ping_Color = 4; }

            //设置屏幕参数相关  发送节目必要接口，发送动态区可忽略
            err = bxdualsdk.bxDual_program_setScreenParams_G56((bxdualsdk.E_ScreenColor_G56)cmb_ping_Color, data.ControllerType, bxdualsdk.E_DoubleColorPixel_G56.eDOUBLE_COLOR_PIXTYPE_1);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //创建节目，设置节目属性
            bxdualsdk.EQprogramHeader_G6 header;
            header.FileType = 0x00;
            header.ProgramID = 0;
            header.ProgramStyle = 0x00;
            header.ProgramPriority = 0x00;
            header.ProgramPlayTimes = 1;
            header.ProgramTimeSpan = 0;
            header.SpecialFlag = 0;
            header.CommExtendParaLen = 0x00;
            header.ScheduNum = 0;
            header.LoopValue = 0;
            header.Intergrate = 0x00;
            header.TimeAttributeNum = 0x00;
            header.TimeAttribute0Offset = 0x0000;
            header.ProgramWeek = 0xff;
            header.ProgramLifeSpan_sy = 0xffff;
            header.ProgramLifeSpan_sm = 0x03;
            header.ProgramLifeSpan_sd = 0x14;
            header.ProgramLifeSpan_ey = 0xffff;
            header.ProgramLifeSpan_em = 0x03;
            header.ProgramLifeSpan_ed = 0x14;
            header.PlayPeriodGrpNum = 0;
            err = bxdualsdk.bxDual_program_addProgram_G6(ref header);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //创建显示分区，设置区域显示位置，示例创建一个区域编号为0，区域大小64*32的图文分区
            bxdualsdk.EQareaHeader_G6 aheader;
            aheader.AreaType = 0;
            aheader.AreaX = 0;
            aheader.AreaY = 0;
            aheader.AreaWidth = 20;
            aheader.AreaHeight = 32;
            aheader.BackGroundFlag = 0x00;
            aheader.Transparency = 101;
            aheader.AreaEqual = 0x00;
            bxdualsdk.EQSound_6G stSoundData = new bxdualsdk.EQSound_6G();
            stSoundData.SoundFlag = 0;
            stSoundData.SoundVolum = 0;
            stSoundData.SoundSpeed = 0;
            stSoundData.SoundDataMode = 0;
            stSoundData.SoundReplayTimes = 0;
            stSoundData.SoundReplayDelay = 0;
            stSoundData.SoundReservedParaLen = 0;
            stSoundData.Soundnumdeal = 0;
            stSoundData.Soundlanguages = 0;
            stSoundData.Soundwordstyle = 0;
            stSoundData.SoundDataLen = 0;
            byte[] t = new byte[1];
            t[0] = 0;
            stSoundData.SoundData = IntPtr.Zero;
            aheader.stSoundData = stSoundData;
            err = bxdualsdk.bxDual_program_addArea_G6(0, ref aheader);  //添加图文区域
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //添加显示内容，此处为图文分区0添加字符串
            byte[] str = Encoding.GetEncoding("GBK").GetBytes(Berth);
            byte[] font = Encoding.GetEncoding("GBK").GetBytes("宋体");
            bxdualsdk.EQpageHeader_G6 pheader;
            pheader.PageStyle = 0x00;
            pheader.DisplayMode = 0x02;//移动模式
            pheader.ClearMode = 0x01;
            pheader.Speed = 15;//速度
            pheader.StayTime = 1000;//停留时间
            pheader.RepeatTime = 1;
            pheader.ValidLen = 0;
            pheader.CartoonFrameRate = 0x00;
            pheader.BackNotValidFlag = 0x00;
            pheader.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader.fontSize = 32;
            pheader.color = (uint)0x01;
            pheader.fontBold = 0;
            pheader.fontItalic = 0;
            pheader.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader.txtSpace = 0;
            pheader.Valign = 1;
            pheader.Halign = 0;
            err = bxdualsdk.bxDual_program_picturesAreaAddTxt_G6(0, str, font, ref pheader);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            //
            //------------------------------------------------------------------------------------------------------------------------------------------------
            //
            //第二分区

            //创建显示分区，设置区域显示位置，示例创建一个区域编号为1，区域大小64 * 32的时间分区，Y轴64，区域之间不可重叠
            bxdualsdk.EQareaHeader_G6 aheader1;
            aheader1.AreaType = 0;
            string TrafficLight = "";
            if (TraLight == "h")
            {
                aheader1.AreaX = 21;
                aheader1.AreaY = 0;
                TrafficLight = "红灯.png";
            }
            else
            {
                aheader1.AreaX = 21;
                aheader1.AreaY = 16;
                TrafficLight = "绿灯.png";
            }
            aheader1.AreaWidth = 16;
            aheader1.AreaHeight = 16;
            aheader1.BackGroundFlag = 0x00;
            aheader1.Transparency = 101;
            aheader1.AreaEqual = 0x00;
            aheader1.stSoundData = stSoundData;
            err = bxdualsdk.bxDual_program_addArea_G6(1, ref aheader1);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //--------添加图片区域显示内容---------------
            byte[] img = Encoding.GetEncoding("GBK").GetBytes(TrafficLight);
            bxdualsdk.EQpageHeader_G6 pheader1;
            pheader1.PageStyle = 0x00;
            pheader1.DisplayMode = 0x02;//移动模式
            pheader1.ClearMode = 0x01;
            pheader1.Speed = 15;//速度
            pheader1.StayTime = 0;//停留时间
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
            pheader1.Valign = 1;
            pheader1.Halign = 0;
            err = bxdualsdk.bxDual_program_pictureAreaAddPic_G6(1, 0, ref pheader1, img);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //
            //第三分区
            //
            //创建显示分区，设置区域显示位置，示例创建一个区域编号为1，区域大小64 * 32的时间分区，Y轴64，区域之间不可重叠
            bxdualsdk.EQareaHeader_G6 aheader2;
            aheader2.AreaType = 0;
            aheader2.AreaX = 38;
            aheader2.AreaY = 0;
            aheader2.AreaWidth = 122;
            aheader2.AreaHeight = 32;
            aheader2.BackGroundFlag = 0x00;
            aheader2.Transparency = 101;
            aheader2.AreaEqual = 0x00;
            aheader2.stSoundData = stSoundData;
            err = bxdualsdk.bxDual_program_addArea_G6(2, ref aheader2);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            ////添加文本区域显示内容
            bxdualsdk.EQpageHeader_G6 pheader2;
            byte[] str1 = Encoding.GetEncoding("GBK").GetBytes(CarNo);
            pheader2.PageStyle = 0x00;
            pheader2.DisplayMode = 0x02;//移动模式
            pheader2.ClearMode = 0x01;
            pheader2.Speed = 15;//速度
            pheader2.StayTime = 0;//停留时间
            pheader2.RepeatTime = 1;
            pheader2.ValidLen = 0;
            pheader2.CartoonFrameRate = 0x00;
            pheader2.BackNotValidFlag = 0x00;
            pheader2.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader2.fontSize = 15;
            pheader2.color = (uint)0x01;
            pheader2.fontBold = 0;
            pheader2.fontItalic = 0;
            pheader2.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader2.txtSpace = 0;
            pheader2.Valign = 2;    //水平—0：；1：左对齐；2：居中
            pheader2.Halign = 0;    //垂直—0：居中；1：上
            err = bxdualsdk.bxDual_program_picturesAreaAddTxt_G6(2, str1, font, ref pheader2);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            //发送节目到显示屏
            bxdualsdk.EQprogram_G6 program = new bxdualsdk.EQprogram_G6();
            err = bxdualsdk.bxDual_program_IntegrateProgramFile_G6(ref program);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            err = bxdualsdk.bxDual_program_deleteProgram_G6();
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            err = bxdualsdk.bxDual_cmd_ofsStartFileTransf(IP, Port);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            err = bxdualsdk.bxDual_cmd_ofsWriteFile(IP, Port, program.dfileName, program.dfileType, program.dfileLen, 1, program.dfileAddre);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            err = bxdualsdk.bxDual_cmd_ofsWriteFile(IP, Port, program.fileName, program.fileType, program.fileLen, 1, program.fileAddre);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }
            err = bxdualsdk.bxDual_cmd_ofsEndFileTransf(IP, Port);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

            err = bxdualsdk.bxDual_program_freeBuffer_G6(ref program);
            if (err != 0)
            {
                ErrNoEqu0();
                return;
            }

        }
    }
}
