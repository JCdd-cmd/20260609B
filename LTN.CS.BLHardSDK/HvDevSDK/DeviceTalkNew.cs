/*
 * 文件名：DeviceTalk.cs
 * 创建日期：20151022
 * 文件功能：识别结果的处理情况。包括识别结果的回调以及结果事件的返回。
 * 关联文件：DeviceTalk.cs （调用本文件的回调结果）
 *           HvDeviceSdk.cd（设备提供的底层接口文件）
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;
using Common.Logging;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    static class HVConstants1
    {
        public const uint BIG_IMGE_COUNT = 5;
        public const uint IMAGE_SMALL_LEN = 1024 * 500;  //小图最大大小
        public const uint IMAGE_BIG_LEN = 1024 * 1024;    //大图的最大小
    }

    //识别器识别出的结果
    public class HvResult1
    {

        /// <summary>
        /// 车序号
        /// </summary>
        public uint carIndex = 0;
        /// <summary>
        /// 是否是软触发结果
        /// </summary>
        public bool softResult = false;
        /// <summary>
        /// 车牌号码
        /// </summary>
        public string carPlateNo = "";
        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string carPlateColor = "";
        /// <summary>
        /// 车牌附加信息
        /// </summary>
        public string carAppendInfo = "";
        /// <summary>
        /// 车牌序号
        /// </summary>
        public uint carPlateIndex = 0;
        /// <summary>
        /// 车牌时间
        /// </summary>
        public ulong carPlateTimeMs = 0;
        /// <summary>
        /// 抓拍时间
        /// </summary>
        public DateTime dtCaputure;
        /// <summary>
        /// 小图缓存
        /// </summary>
        public Byte[] carSmallImg = new Byte[HVConstants.IMAGE_SMALL_LEN];
        /// <summary>
        /// 小图长度
        /// </summary>
        public int carSmallImgeLen = 0;
        public string carSmallLen = "";
        /// <summary>
        /// 
        /// </summary>
        public uint[] carBigImageIndex = new uint[] { 0, 0, 0, 0, 0 };
        /// <summary>
        /// 大图缓存
        /// </summary>
        public Byte[][] carBigImge = new Byte[HVConstants.BIG_IMGE_COUNT][];
        /// <summary>
        /// 大图长度
        /// </summary>
        public int[] carBigImgeLen = new int[HVConstants.BIG_IMGE_COUNT];
        /// <summary>
        /// 
        /// </summary>
        public ulong[] carBigImgeTimeMs = new ulong[] { 0, 0, 0, 0, 0 };
        /// <summary>
        /// 
        /// </summary>
        public string[] carBigImageTime = new string[] { "", "", "", "", "" };

        /// <summary>
        /// 大图1路径
        /// </summary>
        public string bigImageFile1 = "";
        /// <summary>
        /// 大图二路径
        /// </summary>
        public string bigImageFile2 = "";
        /// <summary>
        /// 小图路径
        /// </summary>
        public string smallImageFile = "";

        /// <summary>
        /// 视频附加信息 
        /// </summary>
        public string videoExtInfo = "";
        /// <summary>
        /// 实时数据脱机数据标志  emRecordType枚举 1实时 2脱机
        /// </summary>
        public int RecordType = 1;
        /// <summary>
        /// 识别器IP
        /// </summary>
        public string RecogniseIP = "";
        /// <summary>
        /// 结果来源于哪一路视频（用于区分高清一体机和高清双路）
        /// </summary>
        public int VideoID = 0;
        /// <summary>
        /// 大图路径
        /// </summary>
        public string PicFile = "";

        public string LogInfo = "";

        public HvResult1()
        {
            carIndex = 0;
            carPlateNo = "";
            carPlateColor = "";
            carAppendInfo = "";
            carSmallImgeLen = 0;
            carPlateTimeMs = 0;
            carPlateIndex = 0;

            // bigImageFile = new string[2];

            for (int index = 0; index < HVConstants.BIG_IMGE_COUNT; index++)
            {
                carBigImge[index] = null;
            }

            videoExtInfo = "";
        }
    };

    public  class DeviceTalkNew
    {
        protected ILog logObj;
        public ICE_VDC_PICTRUE_INFO_S vdcInfo = new ICE_VDC_PICTRUE_INFO_S();
        public ICE_VBR_RESULT_S vbrResult = new ICE_VBR_RESULT_S();
        private static bool[] bClose = new bool[4] { false, false, false, false };

        private  bool m_bExit = false;

        public string IPAddr;

        private HvResult carResult; //结果

        private static int DevResultCount = 0;

        public delegate void ResultInfoDelegate(HvResult carResult);

        public event ResultInfoDelegate EventResultInfo = null;

        public delegate int getChanelTypeDelegate(object str);


        public static getChanelTypeDelegate getChannel;


        #region 委托函数的定义

        public DeviceTalkNew()
        {
            logObj = LogManager.GetLogger(this.GetType());
            carResult = new HvResult();
            DevResultCount = 0;
        }

        public void InitHvDevicePlay(string IP)
        {
            IPAddr = IP;
        }

        private string GetConnIP()
        {
            return IPAddr;
        }

        //委托函数的定义
        //结果回调
        public  void IPC_CALLBACK_RESULT(System.IntPtr pvParam,
                    [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcIP,
                    [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcNumber,
                    [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcColor,
                     System.IntPtr pcPicData,
                    uint u32PicLen,
                    System.IntPtr pcCloseUpPicData,
                    uint u32CloseUpPicLen,
                    short nSpeed,
                    short nVehicleType,
                    short nReserved1,
                    short nReserved2,
                    float fPlateConfidence,
                    uint u32VehicleColor,
                    uint u32PlateType,
                    uint u32VehicleDir,
                    uint u32AlarmType,
                    uint u32SerialNum,
                    uint uCapTime,
                    uint u32ResultHigh,
                    uint u32ResultLow)
        {
            try
            {
                int index = (int)pvParam;
                if (m_bExit || bClose[index])
                    return;
                on_plate(pcIP, pcNumber, pcColor, pcPicData, u32PicLen, pcCloseUpPicData, u32CloseUpPicLen,
                    nSpeed, nVehicleType, nReserved1, nReserved2, fPlateConfidence,
                    u32VehicleColor, u32PlateType, u32VehicleDir, u32ResultHigh, u32ResultLow);
                return ;
            }
            catch (Exception exception)
            {
                return ;
            }          
        }



        #endregion

        //结果回调
        public int RecordResult(uint dwImageFlag,//回调结果的是否有效的标志
                                uint dwImageType,//回调结果类型，历史数据或实时数据
                                uint dwCarID,
                                string pcPlateNo,
                                string pcAppendInfo,
                                ulong dw64TimeMS,
                                CImageInfo pPlate,
                                CImageInfo pPlateBin,
                                CImageInfo pBestSnapshot,
                                CImageInfo pLastSnapshot,
                                CImageInfo pBeginCapture,
                                CImageInfo pBestCapture,
                                CImageInfo pLastCapture)
        {
            try
            {

                if (carResult == null)
                {
                    carResult = new HvResult();
                }
                if (dwImageFlag != (uint)HvDeviceResultFlag.RESULT_FLAG_VAIL)
                {
                    return 0;
                }
                if (dwImageType == (uint)HvDeviceResultType.RECORD_TYPE_NORMAL)
                    carResult.RecordType = 1;//实时数据类型
                else
                    carResult.RecordType = 2;//历史数据类型

                carResult.carIndex = dwCarID;

                if (pcPlateNo == "无车牌" || pcPlateNo == "未检测")
                {
                    pcPlateNo = " " + pcPlateNo;
                }

                int length = pcPlateNo.Length;
                //车牌颜色
                carResult.carPlateColor = pcPlateNo.Substring(0, 1);
                //车牌号码
                carResult.carPlateNo = pcPlateNo.Substring(1, length - 1);

                //时间的转化
                long time_C_Long = (long)dw64TimeMS; //C++长整型日期，毫秒为单位
                DateTime dt_1970 = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                long tricks_1970 = dt_1970.Ticks; //1970年1月1日刻度
                long time_tricks = tricks_1970 + time_C_Long * 10000;//日志日期刻度
                DateTime dt = new DateTime(time_tricks);//转化为DateTime(世界时间)

                carResult.dtCaputure = dt.ToLocalTime();      //将世界时间转化为当前时间（本时区的时间）

                DevResultCount++;
                /*
                int t = 3;
                while (t-- > 0)
                {
                    Thread.Sleep(1000);
                }
                */
                StringBuilder appendinfo = new StringBuilder(10240);
                int iPlateInfoBufLen = 10240;
                HvDeviceSdk.HVAPIUTILS_ParsePlateXmlStringEx(pcAppendInfo, appendinfo, iPlateInfoBufLen);

                //附加信息，转XML 到 文本文件 
                carResult.carAppendInfo = appendinfo.ToString();
                carResult.carPlateTimeMs = dw64TimeMS;

                string appendtime = "出牌时间：" + carResult.dtCaputure.ToString();
                string[] strAppendInfo = carResult.carAppendInfo.Split('\n');
                for (int i = 0; i < strAppendInfo.Length; i++)
                {
                    if (strAppendInfo[i].Contains("车辆检测时间"))
                    {
                        appendtime = strAppendInfo[i];
                    }
                }
                AddLog("车牌号【" + carResult.carPlateNo + "】,【" + appendtime + "】序号【" + DevResultCount + "】");

                //小图数据获取
                CImageInfo cInfo = new CImageInfo();
                cInfo = pPlate;
                if (cInfo.fHasData == 1)
                {
                    int XX = (int)(cInfo.wHeight * cInfo.wWidth);
                    carResult.carSmallLen = "Type: " + cInfo.wImgType.ToString() + " W: " + cInfo.wHeight.ToString() + "  H: " + cInfo.wWidth.ToString() + "  Len: " + cInfo.dwDataLen.ToString();
                    int readLen = (int)HVConstants.IMAGE_SMALL_LEN;//500*1024
                    if (HvDeviceSdk.HVAPIUTILS_SmallImageToBitmapEx(cInfo.pbData, (int)cInfo.wWidth, (int)cInfo.wHeight, carResult.carSmallImg, ref readLen) == HRESULT.S_OK)
                    {
                        carResult.carSmallImgeLen = readLen;
                    }
                    else
                        carResult.carSmallImgeLen = 0;
                }

                //大图数据获取
                //  RECORD_BIGIMG_BEST_SNAPSHOT	0x0001	最清晰识别图
                //  RECORD_BIGIMG_LAST_SNAPSHOT	0x0002	最后一张识别图
                //  RECORD_BIGIMG_BEGIN_CAPTURE	0x0003	第一张抓拍图
                //  RECORD_BIGIMG_BEST_CAPTURE	0x0004	最清晰抓拍图
                //  RECORD_BIGIMG_LAST_CAPTURE	0x0005	最后一张抓拍图
                int index = 0;
                cInfo = pLastSnapshot;// LastSnapshot;
                                      //此处选取的是最后一张大图，故index为2
                index = 2;
                if (cInfo.fHasData == 1)
                {
                    int imageDataLen = (int)cInfo.dwDataLen;

                    if (carResult.carBigImge[index] == null)
                    {
                        carResult.carBigImge[index] = new Byte[HVConstants.IMAGE_BIG_LEN];
                    }
                    //明确大图数据长度与缓存空间长度的实际数值
                    AddLog("BIGLEN = " + HVConstants.IMAGE_BIG_LEN.ToString() + "   datalen = " + imageDataLen.ToString());
                    if (HVConstants.IMAGE_BIG_LEN >= cInfo.dwDataLen) //排查缓存空间溢出
                    {
                        Marshal.Copy(cInfo.pbData, carResult.carBigImge[index], 0, imageDataLen);

                        carResult.carBigImgeLen[index] = imageDataLen;
                        carResult.carBigImgeTimeMs[index] = dw64TimeMS;
                    }
                    else
                    {
                        AddLog("Error Data!!");
                    }
                    //经此修改如仍出现报错则说明为SDK返回的大图长度有问题
                }

                #region 图片保存及处理
                {
                    string BigfileDir = System.AppDomain.CurrentDomain.BaseDirectory + @"PicBig\";
                    string SmallfileDir = System.AppDomain.CurrentDomain.BaseDirectory + @"PicSmall\";

                    //定义一个唯一的文件名
                    //string fileName = fileDir + base.GetConnectAddr() + "_"+ "0.jpg";

                    if (!Directory.Exists(BigfileDir))
                        Directory.CreateDirectory(BigfileDir);

                    if (!Directory.Exists(SmallfileDir))
                        Directory.CreateDirectory(SmallfileDir);

                    string fileName;
                    fileName = BigfileDir + GetConnIP() + "_" + carResult.carIndex + "_" + Convert.ToDateTime(carResult.dtCaputure).ToString("yyyyMMddHHmmss") + "_0.jpg";


                    int iIndex = -1;
                    if (carResult.carBigImgeLen[0] != 0)
                        iIndex = 0;
                    else if (carResult.carBigImgeLen[1] != 0)
                        iIndex = 1;
                    else if (carResult.carBigImgeLen[2] != 0)
                        iIndex = 2;
                    else
                        iIndex = -1;

                    if (iIndex != -1)
                    {
                        //if (JpegDataToFile(fileName, carResult.carBigImge[iIndex], carResult.carBigImgeLen[iIndex]))
                        //{
                        //    carResult.bigImageFile2 = fileName;
                        //}
                    }

                    if (carResult.carSmallImg != null && carResult.carSmallImgeLen != 0)
                    {
                        fileName = SmallfileDir + GetPosNum(pcAppendInfo) + "_CarID" + carResult.carIndex + "_" + Convert.ToDateTime(carResult.dtCaputure).ToString("HHmmss") + "_0_small.bmp";
                        //if (JpegDataToFile(fileName, carResult.carSmallImg, carResult.carSmallImgeLen))
                        //{
                        //    carResult.smallImageFile = fileName;
                        //}
                    }
                    #region 返回一个统一的大图
                    if (carResult.bigImageFile1 != "")
                    {
                        carResult.PicFile = carResult.bigImageFile1;
                    }
                    if (carResult.bigImageFile2 != "")
                    {
                        carResult.PicFile = carResult.bigImageFile2;
                    }
                    #endregion

                    #region  增加返回结果类事件
                    if (EventResultInfo != null)
                    {
                        EventResultInfo(carResult);
                    }
                    #endregion
                }
                #endregion
                carResult = null;
                GC.Collect();

                return 0;
            }
            catch (Exception ex)
            {
                logObj.Error("CarResult异常:" + ex.Message.ToString());
                //throw;
            }
            return 0;
        }
        //获取小图在大图中的坐标
        public string GetPosNum(string s)
        {
            string Result = "";
            int start = s.IndexOf("<Image1 ") + "<Image1 ".Length;
            int end = s.IndexOf(" Time=");
            if (start <= end)
            {
                Result = s.Substring(start, end - start);
                Result = Result.Replace("PlatePosLeft", "Left");
                Result = Result.Replace("PlatePosRight", "Right");
                Result = Result.Replace("PlatePosTop", "Top");
                Result = Result.Replace("PlatePosBottom", "Bottom");
                Result = Result.Replace("\"", "_");
                Result = Result.Replace(" ", "-");
            }
            else
            {
                Result = "";
            }


            return Result;
        }

        public bool JpegDataToFile(string fileName, byte[] pImage, int imageSize)
        {
            FileStream fs = null;
            bool retValue = false;
            try
            {
                fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write);
                if (fs != null)
                {
                    //fs.Write(pImage, 0, imageSize);
                    fs.Close();
                    fs = null;
                    retValue = true;
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
            return retValue;
        }

        //打印日志函数
        public void AddLog(string Log)
        {
            try
            {
                string fileDir = System.AppDomain.CurrentDomain.BaseDirectory + "\\Log\\";
                string fileName = fileDir + "IP_" + IPAddr + ".log.txt";
                string Time = DateTime.Now.ToString() + "   ";

                if (!Directory.Exists(fileDir))
                    Directory.CreateDirectory(fileDir);

                FileStream fs = new FileStream(fileName, FileMode.Append);
                StreamWriter sw = new StreamWriter(fs, Encoding.Default);

                sw.Write(Time + Log + "\r\n");
                sw.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                ILog logObj = LogManager.GetLogger(this.GetType());
                logObj.Error(ex.Message);
            }
        }

        public void SDK_OnPlate(System.IntPtr pvParam,
                   [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcIP,
                   [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcNumber,
                   [System.Runtime.InteropServices.InAttribute()] [System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.LPStr)] string pcColor,
                   System.IntPtr pcPicData, uint u32PicLen, System.IntPtr pcCloseUpPicData, uint u32CloseUpPicLen,
                   short nSpeed, short nVehicleType, short nReserved1, short nReserved2,
                   float fPlateConfidence, uint u32VehicleColor, uint u32PlateType, uint u32VehicleDir, uint u32ResultHigh, uint u32ResultLow)
        {
            int index = (int)pvParam;
            if (m_bExit || bClose[index])
                return;
            on_plate(pcIP, pcNumber, pcColor, pcPicData, u32PicLen, pcCloseUpPicData, u32CloseUpPicLen,
                nSpeed, nVehicleType, nReserved1, nReserved2, fPlateConfidence,
                u32VehicleColor, u32PlateType, u32VehicleDir, u32ResultHigh,  u32ResultLow);


        }

        public  void on_plate(string bstrIP, string bstrNumber, string bstrColor, IntPtr vPicData, UInt32 nPicLen,
          IntPtr vCloseUpPicData, UInt32 nCloseUpPicLen, short nSpeed, short nVehicleType, short nReserved1, short nReserved2, Single fPlateConfidence,
          UInt32 nVehicleColor, UInt32 nPlateType, UInt32 nVehicleDir,uint u32ResultHigh, uint u32ResultLow)
        {
            if (m_bExit)
                return;
            IntPtr vdcPtr = (IntPtr)u32ResultLow;
            if (vdcPtr != IntPtr.Zero)
            {
                if (carResult==null)
                {
                    carResult = new HvResult();
                }
                carResult.carPlateNo = bstrNumber;
                carResult.carPlateColor = bstrColor.Substring(0,1);
                carResult.RecogniseIP = bstrIP;
                carResult.Caputre = "华夏智信";
                if (getChannel != null)
                {
                     int channleType= getChannel(carResult.RecogniseIP);
                     carResult.ChannelType = channleType;
                }
                if (EventResultInfo != null)
                {
                    EventResultInfo.Invoke(carResult);
                }
                carResult = null;
                GC.Collect();
                //将数据拷贝到ICE_VDC_PICTRUE_INFO_S结构体
                //vdcInfo = (ICE_VDC_PICTRUE_INFO_S)Marshal.PtrToStructure(vdcPtr, typeof(ICE_VDC_PICTRUE_INFO_S));
                //获得车款结构体指针，并拷贝
                //if (vdcInfo.pstVbrResult != IntPtr.Zero)
                //{
                //    vbrResult = (ICE_VBR_RESULT_S)Marshal.PtrToStructure(vdcInfo.pstVbrResult, typeof(ICE_VBR_RESULT_S));

                //}
            }
        }
    }
 }
