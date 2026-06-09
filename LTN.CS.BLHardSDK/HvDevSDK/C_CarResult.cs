using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    public class C_CarResult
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
        /// 不能入厂原因   事由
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
        /// <summary>
        /// 记录时间
        /// </summary>
        public DateTime opratetime;
    }
}
