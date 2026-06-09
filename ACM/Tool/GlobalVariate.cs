using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
namespace ACM.Tool
{
    public class GlobalVariate
    {
        public static string LoginNO;                     // 保存登录名
        public static SerialPort ReadCard_SerialPort;     // 保存开发板串口--ReadCard
        public static SerialPort PCB_OutSerialPort;       // 保存开发板串口--Out
        public static SerialPort PCB_InSerialPort;        // 保存开发板串口--In
        public static string OutDoorFlag;                 // 保存门岗信息--Out
        public static string InDoorFlag;                  // 保存门岗信息--In
        public static int HandleResultFlag_Out;           // 保存操作是否成功的状态--Out
        public static int HandleResultFlag_In;            // 保存操作是否成功的状态--In
        public static string CameraOutIP;                 // 保存相机IP地址--Out
        public static string CameraInIP;                  // 保存相机IP地址--In

        #region 保存数据更新是的卡信息和返回值信息

        /// <summary>
        /// 保存更新数据的返回值
        /// </summary>
        private static string OutResult;
        private static string InResult;
        public static void SetResult(string result,string OutOrIn)
        {
            if(OutOrIn == "OUT")
            {
                if (result == null)
                {
                    OutResult = null;
                }
                else
                {
                    OutResult += result.Replace("\0", "") + " ";
                }
            }
            else
            {
                if (result == null)
                {
                    InResult = null;
                }
                else
                {
                    InResult += result.Replace("\0", "") + " ";
                }
            }
          
        }
        public static string GetResult(string OutOrIn) 
        {
            if (OutOrIn == "OUT") return OutResult;
            else return InResult;
        }


        /// <summary>
        /// 保存数据更新时的卡号
        /// </summary>
        private static string OutCardInfo;
        private static string InCardInfo;
        public static void SetCardInfo(string cardInfo, string OutOrIn) 
        {
            if (OutOrIn == "OUT")
            {
                if (cardInfo == null)
                {
                    OutCardInfo = null;
                }
                else
                {
                    OutCardInfo += cardInfo.Replace("\0", "").Replace(" ", "") + " ";
                }
            }
            else
            {
                if (cardInfo == null)
                {
                    InCardInfo = null;
                }
                else
                {
                    InCardInfo += cardInfo.Replace("\0", "").Replace(" ", "") + " ";
                }
            }
           
        }
        public static string GetCardInfo(string OutOrIn)
        {
            if (OutOrIn == "OUT") return OutCardInfo;
            else return InCardInfo;
        }

        #endregion
    }
}
