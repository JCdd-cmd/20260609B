using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLHardSDK.DataAnalyse;
using LTN.CS.BLHardSDK.HvDevSDK;
using LTN.CS.BLHardSDK.SerialPorts;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;

namespace LTN.CS.BLHardSDK.Tool
{
    public class GolCom
    {
        public static IDictionary<string, ISerialPort> dictionarySerialPort { get; set; }
        public static IList<DOOR_DISCERN_DEVICE> gi_Cars_Guard_Controllerlist { get; set; } //车牌识别设备
        public static C_CarResult carInResult { get; set; }

        public static List<CarResultStatus> InResults { get; set; }
        public static List<CarResultStatus> OutResults { get; set; }
        public static bool carInNewResult { get; set; } = false;
        public static bool carOutNewResult { get; set; } = false;
        public static C_CarResult carOutResult { get; set; }
        public static ConcurrentDictionary<int, Send_data> EKstrings { get; set; }
        public static byte[] byJpegPicBuffers { get; set; }
        public static string resultno { get; set; }
        public static int devnew { get; set; }

        public static string CarInBuffer { get; set; }  // 入厂缓存车牌

        public static string CarOutBuffer { get; set; }  // 出厂缓存车牌

        public static DOOR_AREA_MSG AreaBaseInfo { get; set; }

        public static DOOR_BASE_MANAGE DoorBaseInfo { get; set; }

       public static List<LoginInfoForCapture> LoginCapture { get; set; }

       public static List<LoginInfoCarRec> LoginCarList { get; set; }

       public static DateTime InRecTime { get; set; }

       public static DateTime OutRecTime { get; set; }
        //public static List<int> LoginUserId { get; set; }

    }
}
