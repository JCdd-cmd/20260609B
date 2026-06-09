/*
 * 文件名：HvDeviceSdk.cs
 * 创建日期：20151022
 * 文件功能：设备提供的底层接口文件，以及回调结果的委托定义、基本数据类型的设定等
 * 关联动态库：HvDevice.dll
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
        //定义数据流类型
    #region HvDevice Data Stream Type
    public enum HvDeviceStreamType : uint
    {
        CALLBACK_TYPE_RECORD_PLATE = 0xFFFF0001,
        CALLBACK_TYPE_RECORD_BIGIMAGE = 0xFFFF0002,
        CALLBACK_TYPE_RECORD_SMALLIMAGE = 0xFFFF0003,
        CALLBACK_TYPE_RECORD_BINARYIMAGE = 0xFFFF0004,
        CALLBACK_TYPE_RECORD_INFOBEGIN = 0xFFFF0005,
        CALLBACK_TYPE_RECORD_INFOEND = 0xFFFF0006,
        CALLBACK_TYPE_STRING = 0xFFFF0007,
        CALLBACK_TYPE_JPEG_FRAME = 0xFFFF0008,
        CALLBACK_TYPE_H264_VIDEO = 0xFFFF0009,
        CALLBACK_TYPE_HISTORY_VIDEO = 0xFFFF0010
    }
    #endregion

    //定义请求结果类型
    #region HvDevice RecvType
    public enum HvDeviceRecvType : uint
    {
        RESULT_RECV_FLAG_REALTIME = 0xffff0500,                 /**< 请求实时结果 */
        RESULT_RECV_FLAG_HISTORY = 0xffff0501,                  /**< 请求历史结果 */
        RESULT_RECV_FLAG_HISTROY_ONLY_PECCANCY = 0xffff0502     /**< 请求历史违章结果 */
    }
    #endregion

    #region HvDevice ResultType 识别结果类型
    public enum HvDeviceResultType : uint
    {
        RECORD_TYPE_UNKNOWN = 0xffff0300,	/**< 未知 */
        RECORD_TYPE_NORMAL = 0xffff0301,	/**< 实时结果 */
        RECORD_TYPE_HISTORY = 0xffff0302,	/**< 历史结果 */
        RECORD_TYPE_STRING = 0xffff0303,	/**< 事件检测信息 */
        RECORD_TYPE_INLEFT = 0xffff0304,	/**< 车牌到达离开标识 */
    }
    #endregion

    #region HvDevice ResultFlag 结果标志
    public enum HvDeviceResultFlag : uint
    {
        RESULT_FLAG_INVAIL = 0xffff0600,   /**< 无效结果数据 */
        RESULT_FLAG_VAIL = 0xffff0601,   /**< 有效结果数据 */
        RESULT_FLAG_HISTROY_END	= 0xffff0602    /**< 历史结果结束标志 */
    }
    #endregion

    /* 结果图片类型 */
    public enum RECORD_IMAGE_TYPE
    {
        RECORD_IMAGE_BEST_SNAPSHOT = 1,	/**< 最清晰大图。	注：数据格式为Jpeg */
        RECORD_IMAGE_LAST_SNAPSHOT, 	/**< 最后大图。		注：数据格式为Jpeg */
        RECORD_IMAGE_BEGIN_CAPTURE,		/**< 第一张抓拍图。	注：数据格式为Jpeg */
        RECORD_IMAGE_BEST_CAPTURE,		/**< 第二张抓拍图。	注：数据格式为Jpeg */
        RECORD_IMAGE_LAST_CAPTURE		/**< 第三张抓拍图。	注：数据格式为Jpeg */
    }

    //连接类型定义
    public enum CONN_TYPE : uint
    {
        CONN_TYPE_UNKNOWN = 0xffff0000,	/**< 未知 */
        CONN_TYPE_IMAGE = 0xffff0001,	/**< 图片 */
        CONN_TYPE_VIDEO = 0xffff0002,	/**< 视频 */
        CONN_TYPE_RECORD = 0xffff0003	/**< 识别结果 */
    }

    //连接状态
    public enum CONN_STATUS : uint
    {
        CONN_STATUS_UNKNOWN = 0xffff0400,	/**< 未知 */
        CONN_STATUS_NORMAL = 0xffff0401,	/**< 正常 */
        CONN_STATUS_DISCONN = 0xffff0402,	/**< 断开 */
        CONN_STATUS_RECONN = 0xffff0403,	/**< 重连中 */
        CONN_STATUS_RECVDONE = 0xffff0404	/**< 历史数据接收完成 */
    }

    public enum DeviceType:uint
    {
        /// <summary>
        ///  /*未知设备*/
        /// </summary>
        DEV_TYPE_UNKNOWN = 0x00000000,        
        /// <summary>
        /// /*一体机200万设备*/
        /// </summary>
        DEV_TYPE_HVCAM_200W = 0x00000001,      
        /// <summary>
        /// /*一体机500万设备*/
        /// </summary>
        DEV_TYPE_HVCAM_500W = 0x00000002,      
        /// <summary>
        /// /*高清2.0 设备*/
        /// </summary>
        DEV_TYPE_HVSIGLE = 0x00000004,          
        /// <summary>
        /// /*简化版一体机*/
        /// </summary>
        DEV_TYPE_HVCAM_SINGLE = 0x00000008,     
        /// <summary>
        /// /*纯相机*/
        /// </summary>
        DEV_TYPE_HVCAMERA = 0x00000010,         
        /// <summary>
        ///  /*水星设备*/
        /// </summary>
        DEV_TYPE_HVMERCURY = 0x00000020,       
        /// <summary>
        ///  /*所有设备*/
        /// </summary>
        DEV_TYPE_ALL=0x0000ffff                

////////        /* 设备类型 */
////////#define DEV_TYPE_UNKNOWN		0x00000000 /**< 未知设备 */
////////#define DEV_TYPE_HVCAM_200W		0x00000001 /**< 200万一体机 */
////////#define DEV_TYPE_HVCAM_500W		0x00000002 /**< 500万一体机 */
////////#define DEV_TYPE_HVSIGLE		0x00000004 /**< 高清2.0识别器 */
////////#define DEV_TYPE_HVCAM_SINGLE	0x00000008 /**< 简化版一体机 */
////////#define DEV_TYPE_HVCAMERA       0x00000010 /**< 纯相机 */
////////#define DEV_TYPE_ALL            0x0000ffff	/**< 所有设备 */
    }
    /// <summary>
    /// 识别结果类型
    /// </summary>
    public enum RECORDTYPE : uint
    {
       
        /// <summary>
        /// 未知
        /// </summary>
        RECORD_TYPE_UNKNOWN = 0xffff0300,
       /// <summary>
        /// 实时
       /// </summary>
        RECORD_TYPE_NORMAL = 0xffff0301,	
        /// <summary>
        /// 实时结果 
        /// </summary>
        RECORD_TYPE_HISTORY = 0xffff0302,	
        /// <summary>
        /// 事件检测信息
        /// </summary>
        RECORD_TYPE_STRING = 0xffff0303,	
        /// <summary>
        /// 车牌到达离开标识
        /// </summary>
        RECORD_TYPE_INLEFT = 0xffff0304
    }

    /*执行结果*/
    public enum HRESULT
    {
        S_OK = 0,
        E_FAIL
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct CDevBasicInfo
    {
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 64)]
        public string szIP;				//设备IP，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 64)]
        public string szMask;			//设备子网掩码，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 64)]
        public string szGateway; 		//设备网关，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szMac;			//设备物理地址，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szModelVersion;	//设备模型版本，此字段保留
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szSN; 			//设备编号，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szWorkMode; 		//设备工作模式，仅适用于PCC200、PCC600、PCC200A
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szDevType; 		//设备类型，仅适用于PCC200、PCC600、PCC200A
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szDevVersion; 	//设备版本，仅适用于PCC200、PCC600、PCC200A
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szMode; 			//设备运行模式，如正常模式，适用于所有设备类型
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szRemark;		    //保留字段，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szBackupVersion;	//备份版本，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szFPGAVersion;	//FPGA版本，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szKernelVersion;	//Kernel版本，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szUbootVersion;	//Uboot版本，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szUBLVersion;	    //UBL版本，仅适用于PCC200、PCC600
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szFirmwareVersion;
        
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 128)]
        public string szNetPackageVersion;
    }

    /// <summary>
    /// 结果图片信息
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct CImageInfo
    {
        [MarshalAs(UnmanagedType.U4)]
        public UInt32 wSize;			//结构体大小
        [MarshalAs(UnmanagedType.U4)]
        public UInt32 wImgType;			//图片类型
        [MarshalAs(UnmanagedType.U4)]
        public UInt32 wWidth;			//图片宽
        [MarshalAs(UnmanagedType.U4)]
        public UInt32 wHeight;			//图片高度

        public IntPtr pbData;		    //图片数据指针

        [MarshalAs(UnmanagedType.U4)]
        public UInt32 dwDataLen;		//图片数据长度
        [MarshalAs(UnmanagedType.U8)]
        public UInt64 dw64TimeMS;		//图片时标
        [MarshalAs(UnmanagedType.U4)]
        public UInt32 fHasData;
    }

    /// <summary>
    /// 设备基本状态信息
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct CDevState
    {
        [MarshalAs(UnmanagedType.U4)]
    	public Int32 nTemperature;		//温度。例：50 ，即50摄氏度，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
	    public Int32 nCpuUsage;			//CPU使用率。例：50，即50%，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nMemUsage;			//内存使用率。例：50，即50%，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nHddState;			//硬盘使用状态。0：正常，1：异常，仅适用于PCC200、PCC600
        [MarshalAs(UnmanagedType.Bool)]
        public Boolean fOCGateEnable;		//OC门使能状态，仅适用于PCC200A
        [MarshalAs(UnmanagedType.Bool)]
        public Boolean fRTSPMulticastEnable;	//RTSP广播开关，仅适用于PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nTraceRank;				//调试输出等级，仅适用于PCC200、PCC600

        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=512)]
        public string szRecordLinkIP;   //连接此设备的结果连接PC端的ip列表，仅适用于PCC200、 PCC600
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=512)]
        public string szVideoLinkIP;	//连接此设备的视频连接PC端的ip列表，仅适用于PCC200、PCC600
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=512)]
        public string szImageLinkIP; 	//连接此设备的图片连接PC端的ip列表，仅适用于PCC200、PCC600

	    [MarshalAs(UnmanagedType.Bool)]
	    public Boolean fNTPEnable;			//NTP开关，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)]
        public string szNTPServerIP;	    //NTP服务器IP地址，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nNTPServerUpdateInterval;	//NTP更新间隔，仅适用于PCC200、PCC600
	    //时区
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nTimeZone;		//时区，仅适用于PCC200、PCC600、PCC200A
        //时间
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nYear;			//年，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nMon; 			//月，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nDay; 			//日，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nHour; 			//时，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nMin; 			//分，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nSec; 			//秒，仅适用于PCC200、PCC600、PCC200A
        [MarshalAs(UnmanagedType.U4)]
        public Int32 nMSec; 			//毫秒，仅适用于PCC200、PCC600、PCC200A
    }

    #region HvDevice Delegate
    //结果回调
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int HVAPI_CALLBACK_RESULT(IntPtr pUserData,
                                            uint dwImageFlag,
                                            uint dwImageType,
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
                                            CImageInfo pLastCapture
                                            );

    #endregion


    public class HvDeviceSdk
    {
        #region HvDevice Function

        //连接设备
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_OpenEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr HVAPI_OpenEx(string szIp, string szApiVer);


        //断开和设备连接
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_CloseEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_CloseEx(IntPtr hHandle);

        //获取设备类型
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetDevTypeEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetDevTypeEx(string strAddr, ref int deviceType);

        //向设备发送触发信号，设备收到信号后触发抓拍，返回抓拍结果。
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SoftTriggerCapture", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SoftTriggerCapture(IntPtr hHandle);

        //执行命令函数
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_ExecCmdEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_ExecCmdEx(IntPtr hHandle, string szCmd, [MarshalAs(UnmanagedType.LPStr)]StringBuilder szRetBuf, int nBuffer, ref int iRetLen);

        //设置结果回调
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetCallBackEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetCallBackEx(IntPtr hHandle, IntPtr pFunc, IntPtr pUserData, int iVideoID, uint nStreamType, string szConnCmd);

        //开始结果回调
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_StartRecvResult", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_StartRecvResult(IntPtr hHandle, IntPtr pFunc, IntPtr pUserData, int iVideoID, ulong dw64BeginTimeMS, ulong dw64EndTimeMS, uint dwStartIndex, uint dwRecvFlag);

        //获取连接状态
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetConnStatusEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetConnStatusEx(IntPtr hHandle, uint nStreamType, out uint pdwConnStatus);

        //获取单独抓拍图片
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetCaptureImage", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetCaptureImage(IntPtr hHandle, int iVideoID, string strFileName);

        //public static extern HRESULT HVAPI_GetConnStatusEx(IntPtr hHandle, uint nStreamType, out uint pdwConnStatus);

        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPIUTILS_SmallImageToBitmapEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPIUTILS_SmallImageToBitmapEx(IntPtr pbSmallImageData, int nSmallImageWidth, int nSmallImageHeight, Byte[] pbBitmapData, ref int pnBitmapDataLen);


        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPIUTILS_ParsePlateXmlStringEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPIUTILS_ParsePlateXmlStringEx(string pszXmlPlateInfo, [MarshalAs(UnmanagedType.LPStr)]StringBuilder pszPlateInfoBuf, int iPlateInfoBufLen);

        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPIUTILS_GetExeCmdRetInfoEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPIUTILS_GetExeCmdRetInfoEx(bool fIsNewXmlProtocol, string retXmlStr, string cmdName, string infoName, [MarshalAs(UnmanagedType.LPStr)]StringBuilder infoValue);

        //开闸
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_TriggerSignal", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_TriggerSignal(IntPtr hHandle, int iVideoID);

        /// <summary>
        /// 导入黑白名单
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="szWhiteNameList"></param>
        /// <param name="iWhiteListLen"></param>
        /// <param name="szBlackNameList"></param>
        /// <param name="iBlackListLen"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_InportNameList", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_InportNameList(IntPtr hHandle, string szWhiteNameList, int iWhiteListLen, string szBlackNameList, int iBlackListLen);

        /// <summary>
        /// 获取黑白名单
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="szWhiteNameList"></param>
        /// <param name="iWhiteListLen"></param>
        /// <param name="szBlackNameList"></param>
        /// <param name="iBlackListLen"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetNameList", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetNameList(IntPtr hHandle, [MarshalAs(UnmanagedType.LPStr)]StringBuilder szWhiteNameList, ref int iWhiteListLen, [MarshalAs(UnmanagedType.LPStr)]StringBuilder szBlackNameList, ref int iBlackListLen);
  
        /// <summary>
        /// 设置字符叠加在图像视频上
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="szCharacterDataBuff"></param>
        /// <param name="nTopLeftX"></param>
        /// <param name="nTopLeftY"></param>
        /// <param name="nDateType"></param>
        /// <param name="nSize"></param>
        /// <param name="nR"></param>
        /// <param name="nG"></param>
        /// <param name="nB"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPIUTILS_SetCharacterValue", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPIUTILS_SetCharacterValue(IntPtr hHandle,
                                                                   string szCharacterDataBuff,
            int len,
                                                                   int nTopLeftX,
                                                                   int nTopLeftY,
                                                                   int nDateType,
                                                                   int nSize,
                                                                   int nR,
                                                                   int nG,
                                                                   int nB
                                                                  );

        ////2.10.8	HVAPI_SetOSDEnable	75
        ////2.10.9	HVAPI_SetOSDPlateEnable	75
        ////2.10.10	HVAPI_SetOSDTimeEnable	76
        ////2.10.11	HVAPI_SetOSDText	76
        ////2.10.12	HVAPI_SetOSDFont	77
        ////2.10.13	HVAPI_SetOSDPos	77

        /// <summary>
        /// 设置字符叠加开关
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="fOSDEnable"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDEnable", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDEnable(IntPtr hHandle, int nStreamId, bool fOSDEnable);
        /// <summary>
        /// 设置车牌字符叠加开关
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="fOSDEnable"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDPlateEnable", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDPlateEnable(IntPtr hHandle, int nStreamId, bool fOSDEnable);
        /// <summary>
        /// 设置字符叠加字符串
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="szText"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDText", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDText(IntPtr hHandle, int nStreamId, string szText);
        /// <summary>
        /// 设置字符叠加的时间叠加开关
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="fEnable"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDTimeEnable", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDTimeEnable(IntPtr hHandle, int nStreamId, bool fEnable);
        /// <summary>
        /// 设置字符叠加字体
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="nFontSize"></param>
        /// <param name="nColorR"></param>
        /// <param name="nColorG"></param>
        /// <param name="nColorB"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDFont", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDFont(IntPtr hHandle, int nStreamId, int nFontSize, int nColorR, int nColorG, int nColorB);
        /// <summary>
        /// 设置字符叠加位置
        /// </summary>
        /// <param name="hHandle"></param>
        /// <param name="nStreamId"></param>
        /// <param name="nPosX"></param>
        /// <param name="nPosY"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetOSDPos", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetOSDPos(IntPtr hHandle, int nStreamId, int nPosX, int nPosY);
        /// <summary>
        /// 搜索设备总数。搜索局域网内所有的视频处理设备，返回设备数目
        /// </summary>
        /// <param name="pdwDeviceCount"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SearchDeviceCount", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SearchDeviceCount(ref int pdwDeviceCount);

        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SearchDeviceEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SearchDeviceEx(IntPtr pdwDeviceCount, ref int pnDevCount);

        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetDevBasicInfo", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetDevBasicInfo(IntPtr hHandle, IntPtr pbasicInfo);

        /// <summary>
        /// 获取设备IP地址信息
        /// </summary>
        /// <param name="dwIndex"></param>
        /// <param name="dw64MacAddr"></param>
        /// <param name="dwIP"></param>
        /// <param name="dwMask"></param>
        /// <param name="dwGateWay"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetDeviceAddr", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetDeviceAddr(int dwIndex, ref  Int64 dw64MacAddr, ref  int dwIP, ref  int dwMask, ref  int dwGateWay);
        /// <summary>
        /// 通过MAC地址设置设备IP地址。
        /// </summary>
        /// <param name="dw64MacAddr"></param>
        /// <param name="dwIP"></param>
        /// <param name="dwMask"></param>
        /// <param name="dwGateway"></param>
        /// <returns></returns>
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetIPByMacAddr", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetIPByMacAddr(Int64 dw64MacAddr, int dwIP, int dwMask, int dwGateway);

        //获取设备状态
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetDevState", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetDevState(IntPtr hHandle, ref CDevState pState);

        //获取设备参数状态
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_GetParamEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_GetParamEx(IntPtr hHandle, [MarshalAs(UnmanagedType.LPStr)]StringBuilder szParamDoc, int nBufLen, ref int pnRetLen);

        //获取设备参数状态
        [DllImport(@"\HvDevSDK\HvDevice.dll", EntryPoint = "HVAPI_SetParamEx", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern HRESULT HVAPI_SetParamEx(IntPtr hHandle, string szParamDoc);

        #endregion
    }
}
