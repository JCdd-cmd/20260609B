using Common.Logging;
using LTN.CS.BLHardSDK.Tool;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.SDKInterface
{
    public class VideoOperateImpl : IVideoOperate
    {
        private ILog log = null;
        private CHCNetSDK.MSGCallBack m_falarmData = null;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 m_struDeviceInfo;//设备信息
        private CHCNetSDK.NET_DVR_JPEGPARA jpegpara;
        public Int32 m_lUserID = -1;//用户ID值
        private bool m_bInitSDK = false;
        private Int32 m_lRealHandle = -1; private bool m_bGuard = false;
        private Int32 m_lFortifyHandle = -1;
        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// 
        public VideoOperateImpl()
        {
            GolCom.byJpegPicBuffers = new byte[400000];
            log = LogManager.GetLogger(this.GetType());
        }
        public bool Login(string ip, int port, string userName, string password)
        {
            try
            {
                m_bInitSDK = CHCNetSDK.NET_DVR_Init();
                if (m_bInitSDK == false) return false;
                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(ip, port, userName, password, ref m_struDeviceInfo);
                return m_lUserID != -1;
                //return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 注销
        /// </summary>
        /// <returns></returns>
        public bool Logout()
        {
            return CHCNetSDK.NET_DVR_Logout_V30(m_lUserID);
        }

        public bool LogoutWithUserId(int UserId)
        {
            return CHCNetSDK.NET_DVR_Logout_V30(UserId);
        }


        /// <summary>
        /// 拍照
        /// </summary>
        /// <param name="iChannelNum"></param>
        /// <param name="ipSavePath"></param>
        /// <returns></returns>
        public bool JPEGCapturePicture(int iChannelNum, string ipSavePath)
        {
            CHCNetSDK.NET_DVR_JPEGPARA jpegpara;
            jpegpara.wPicQuality = 0;
            jpegpara.wPicSize = 0;
            return CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, iChannelNum, ref jpegpara, ipSavePath);
        }

        //public bool JPEGCapturePictureWithOutLogin(int iChannelNum, string ipSavePath,int _UrserId, out string failReason)
        //{
        //    failReason = "";
        //    bool flag = false;
        //    CHCNetSDK.NET_DVR_JPEGPARA jpegpara;
        //    jpegpara.wPicQuality = 0;
        //    jpegpara.wPicSize = 0;
        //    flag= CHCNetSDK.NET_DVR_CaptureJPEGPicture(_UrserId, iChannelNum, ref jpegpara, ipSavePath);
        //    if (!flag)
        //    {
        //        uint error = CHCNetSDK.NET_DVR_GetLastError();
        //        failReason = error.ToString();
        //    }           
        //    return flag;
        //}

        public bool JPEGCapturePictureWithOutLogin(int iChannelNum, string ipSavePath, int _UrserId, out string failReason)
        {
            failReason = "";
            bool flag = false;
            try
            {
                // 检查目录是否存在，不存在则创建
                string directory = Path.GetDirectoryName(ipSavePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                CHCNetSDK.NET_DVR_JPEGPARA jpegpara;
                jpegpara.wPicQuality = 0;
                jpegpara.wPicSize = 0;
                // 执行抓拍
                flag = CHCNetSDK.NET_DVR_CaptureJPEGPicture(_UrserId, iChannelNum, ref jpegpara, ipSavePath);
                if (flag)
                {
                    if (File.Exists(ipSavePath))
                    {
                        FileInfo fileInfo = new FileInfo(ipSavePath);
                        if (fileInfo.Length == 0)
                        {
                            uint error = CHCNetSDK.NET_DVR_GetLastError();
                            // 文件大小为0的情况
                            failReason = $"SDK错误: {error}";
                            log.Error($"抓拍失败文件大小为0: SDK错误 {error} (通道:{iChannelNum}, 路径:{ipSavePath})");

                            return false;
                        }
                        else
                        {
                            return flag;
                        }
                    }
                    else
                    {
                        // 文件未生成的情况
                        uint error = CHCNetSDK.NET_DVR_GetLastError();
                        // 文件大小为0的情况
                        failReason = $"SDK错误: {error}";
                        log.Error($"抓拍失败文件大小为0: SDK错误 {error} (通道:{iChannelNum}, 路径:{ipSavePath})");
                        return false;
                    }
                }
                else
                {
                    // SDK返回失败的情况
                    uint error = CHCNetSDK.NET_DVR_GetLastError();
                    failReason = $"SDK错误: {error}";
                    log.Error($"抓拍失败: SDK错误 {error} (通道:{iChannelNum}, 路径:{ipSavePath})");
                    return false;
                }
            }
            catch (Exception ex)
            {
                failReason = $"异常: {ex.Message}";
                log.Error($"抓拍异常: {ex.Message} (通道:{iChannelNum}, 路径:{ipSavePath})", ex);
                return false;
            }
        }

        private uint iLastErr = 0;
        /// <summary>
        /// 缓存照片
        /// </summary>
        /// <param name="iChannelNum"></param>
        /// <param name="ipSavePath"></param>
        /// <returns></returns>
        public bool JPEGCapturePictureNEW(int iChannelNum, string ipSavePath)
        {
            //JEPG抓图，数据保存在缓冲区中 Capture a JPEG picture and save in the buffer
            uint iBuffSize = 400000; //缓冲区大小需要不小于一张图片数据的大小 The buffer size should not be less than the picture size
            string byJpegPicBuffer="" ;
            uint dwSizeReturned = 0;
            CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
            lpJpegPara.wPicQuality = 0; //图像质量 Image quality
            lpJpegPara.wPicSize = 0xff; //抓图分辨率 Picture size: 0xff-Auto(使用当前码流分辨率) 
                                        //抓图分辨率需要设备支持，更多取值请参考SDK文档

            //JEPG抓图，数据保存在缓冲区中 Capture a JPEG picture and save in the buffer
            uint iBuffSizee = 400000; //缓冲区大小需要不小于一张图片数据的大小 The buffer size should not be less than the picture size
            byte[] byJpegPicBuffere = new byte[iBuffSizee];
   
            ////JPEG抓图保存成文件 Capture a JPEG picture
            //string sJpegPicFileName;
            //sJpegPicFileName = "filetest.jpg";//图片保存路径和文件名 the path and file name to save

            if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture_NEW(m_lUserID, iChannelNum, ref lpJpegPara, byJpegPicBuffere, iBuffSize, ref dwSizeReturned))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                return false;
            }
            else
            {
                //将缓冲区里的JPEG图片数据写入文件 save the data into a file
                //string str = "buffertest.jpg";
                FileStream fs = new FileStream(ipSavePath, FileMode.Create);
                int iLen = (int)dwSizeReturned;
               // byte[] bytes = Convert.FromBase64String(byJpegPicBuffer);
                //给全局变量赋图片缓存，后续保存成功清除缓存
                GolCom.byJpegPicBuffers = byJpegPicBuffere;
                fs.Write(byJpegPicBuffere, 0, iLen);
                fs.Close();
            
                return true;
            }

        }




        public int play(PictureBox pb ,int i)
        {
            CHCNetSDK.NET_DVR_CLIENTINFO lpClientInfo = new CHCNetSDK.NET_DVR_CLIENTINFO();

            lpClientInfo.lChannel = i;
            lpClientInfo.lLinkMode = 0x0000;
            lpClientInfo.sMultiCastIP = "";
            lpClientInfo.hPlayWnd = IntPtr.Zero;// todo!!! 这边应该做2中情况考虑去编写代码
            lpClientInfo.hPlayWnd = pb.Handle;
            CHCNetSDK.REALDATACALLBACK m_fRealData = null;
            IntPtr pUser = new IntPtr();
            int m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V30(m_lUserID, ref lpClientInfo, m_fRealData, pUser, 1);
            return m_lRealHandle;
        }



        

    }
}