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
    /// 向控制卡发送节目文本调用示例
    /// </summary>
    public static class Program_Send_txt
    {

        //控制卡IP
        private static byte[] IP= Encoding.GetEncoding("GBK").GetBytes("192.168.6.39");
        private static ushort Port = 5005;
        private static string Message;
        public static void LEDBarScreen(string ip, string message)
        {
            if (ping("192.168.6.39"))
            {
                //IP = Encoding.GetEncoding("GBK").GetBytes(ip);
                Message = message;
                bxdualsdk.bxDual_InitSdk(); //初始化动态库
                Send_program_txt_6();

                bxdualsdk.bxDual_ReleaseSdk();  //释放动态库
            }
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
        /// <summary>
        /// BX-6代控制卡发送节目文本
        /// </summary>
        public static void Send_program_txt_6()
        {
            //指定IP ping控制卡获取控制卡数据，屏参相关参数已知的情况可省略该步骤
            bxdualsdk.Ping_data data = new bxdualsdk.Ping_data();
            int err = bxdualsdk.bxDual_cmd_tcpPing(IP, Port, ref data);

            //显示屏屏基色
            byte cmb_ping_Color = 1;
            if (data.Color == 1) { cmb_ping_Color = 1; }
            else if (data.Color == 3) { cmb_ping_Color = 2; }
            else if (data.Color == 7) { cmb_ping_Color = 3; }
            else { cmb_ping_Color = 4; }

            //第一步.设置屏幕参数相关  发送节目必要接口，发送动态区可忽略
            err = bxdualsdk.bxDual_program_setScreenParams_G56((bxdualsdk.E_ScreenColor_G56)cmb_ping_Color, data.ControllerType, bxdualsdk.E_DoubleColorPixel_G56.eDOUBLE_COLOR_PIXTYPE_1);

            //第二步，创建节目，设置节目属性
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
            
            //第三步，创建显示分区，设置区域显示位置，示例创建一个区域编号为0，区域大小64*32的图文分区
            bxdualsdk.EQareaHeader_G6 aheader;
            aheader.AreaType = 0;
            aheader.AreaX = 0;
            aheader.AreaY = 0;
            aheader.AreaWidth = 384;
            aheader.AreaHeight = 192;
            aheader.BackGroundFlag = 0x00;
            aheader.Transparency = 101;
            aheader.AreaEqual = 0x00;
            bxdualsdk.EQSound_6G stSoundData = new bxdualsdk.EQSound_6G();//该语音属性在节目无效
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

            //第四步，添加显示内容，此处为图文分区0添加字符串
            byte[] str = Encoding.GetEncoding("GBK").GetBytes("欢迎各位领导莅临指导工作");
            byte[] font = Encoding.GetEncoding("GBK").GetBytes("宋体");
            bxdualsdk.EQpageHeader_G6 pheader;
            pheader.PageStyle = 0x00;
            pheader.DisplayMode = 0x02;//移动模式
            pheader.ClearMode = 0x01;
            pheader.Speed =55;//速度
            pheader.StayTime = 1000;//停留时间
            pheader.RepeatTime = 1;
            pheader.ValidLen = 10;
            pheader.CartoonFrameRate = 0x00;
            pheader.BackNotValidFlag = 0x00;
            pheader.arrMode = bxdualsdk.E_arrMode.eSINGLELINE;
            pheader.fontSize = 80;
            pheader.color = (uint)0x01;
            pheader.fontBold = 0;
            pheader.fontItalic = 0;
            pheader.tdirection = bxdualsdk.E_txtDirection.pNORMAL;
            pheader.txtSpace = 0;
            pheader.Valign = 1;
            pheader.Halign = 0;
            err = bxdualsdk.bxDual_program_picturesAreaAddTxt_G6(0, str, font, ref pheader);

            //第五步，发送节目到显示屏
            bxdualsdk.EQprogram_G6 program = new bxdualsdk.EQprogram_G6();
            err = bxdualsdk.bxDual_program_IntegrateProgramFile_G6(ref program);
            err = bxdualsdk.bxDual_program_deleteProgram_G6();
            err = bxdualsdk.bxDual_cmd_ofsStartFileTransf(IP, Port);

            err = bxdualsdk.bxDual_cmd_ofsWriteFile(IP, Port, program.dfileName, program.dfileType, program.dfileLen, 1, program.dfileAddre);
            err = bxdualsdk.bxDual_cmd_ofsWriteFile(IP, Port, program.fileName, program.fileType, program.fileLen, 1, program.fileAddre);
            err = bxdualsdk.bxDual_cmd_ofsEndFileTransf(IP, Port);

            err = bxdualsdk.bxDual_program_freeBuffer_G6(ref program);
        }
    }
}
