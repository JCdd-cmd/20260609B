/*
 * 文件名：Hv_Base.cs
 * 创建日期：20151022
 * 文件功能：提供具体的功能接口，包括连接，断开，开闸，软触发，黑白名单上传下载等。
 * 关联文件：DeviceTalk.cs （回调操作的执行代码）
 *           HvDeviceSdk.cs（设备提供的底层接口文件）
 *           HvDevieVideoSDK.cs（视频解码相关操作）
 */



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    //public class DeviceInfo
    //{
    //    public Hv_Base BaseDevice;
    //    public IntPtr VideoHandle;
    //    public string IPAddr;
    //}

    public class Hv_Base
    {
        private IntPtr deviceHv = IntPtr.Zero;

        private DeviceTalk DevicePlay;

        private string DeviceIP;
        //实例化视频播放相关函数
        HvDeviceVideoSDK VideoPlayer = new HvDeviceVideoSDK();

        #region 回调函数的委托变量

        //结果委托
        private HVAPI_CALLBACK_RESULT recordResultDelegate = null;
        #endregion


        public Hv_Base(DeviceTalk dev)
        {
            DevicePlay = dev;
        }

        //连接设备
        public bool ConnectDevice(IntPtr _VideoHan, string IPAddr,ref string OtherInfo)
        {
            DevicePlay.InitHvDevicePlay(IPAddr);
            //播放视频
            VideoPlayer.Play(_VideoHan, IPAddr);
            //结果连接
            deviceHv = HvDeviceSdk.HVAPI_OpenEx(IPAddr, null);
            OtherInfo = deviceHv.ToString();
            //设置回调
            SetResultDelegate(true);
            
            DeviceIP = IPAddr;

            //DevicePlay.AddLog("【" + DeviceIP + "】设备连接成功！");

            return true;
        }

        /// <summary>
        /// 设置接收的识别器结果
        /// </summary>
        /// <param name="isGetResult">为真时设置接收的结果类型,为假设置不接数据</param>
        /// <returns>
        /// 设置是否成功
        /// </returns>
        private bool SetResultDelegate(bool isGetResult)
        {

            //对回调函数进行初始化
            InitializeDelegateVar();

            IntPtr currentObjPtr = Marshal.GetIUnknownForObject(this);

            //出牌结果回调设置
            if (HvDeviceSdk.HVAPI_StartRecvResult(deviceHv, Marshal.GetFunctionPointerForDelegate(recordResultDelegate), currentObjPtr, 0, 0, 0, 0, (uint)HvDeviceRecvType.RESULT_RECV_FLAG_REALTIME) != HRESULT.S_OK)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 初始化回调委托变量
        /// </summary>
        private void InitializeDelegateVar()
        {
            //回调结果委托
            if (recordResultDelegate == null)
            {
                recordResultDelegate = new HVAPI_CALLBACK_RESULT(DevicePlay.HVAPI_CALLBACK_RESULT);
                GC.KeepAlive(recordResultDelegate);
            }
        }

        //断开和设备的连接
        public bool CloseDevice()
        {
            VideoPlayer.Stop(DeviceIP);

            if (deviceHv != IntPtr.Zero)
            {
                if (HvDeviceSdk.HVAPI_CloseEx(deviceHv) == HRESULT.S_OK)//关闭实时数据链路
                {
                    //DevicePlay.AddLog("【" + DeviceIP + "】设备断开连接！");

                    DeviceIP = "";

                    return true;
                }
            }
            return false;
        }

        //开闸操作调用HVAPI_TriggerSignal接口
        public bool TriggerSignal()
        {
            if (deviceHv != IntPtr.Zero)
            {
                if (HvDeviceSdk.HVAPI_TriggerSignal(deviceHv, 0) == HRESULT.S_OK)//开闸
                    return true;
            }

            return false;
        }

        //软触发调用HVAPI_ExecCmdEx接口
        public bool SoftTriggerCapture()
        {
            if (deviceHv != IntPtr.Zero)
            {
                //int iLen = 1024 * 10;
                //StringBuilder szRetBuf = new StringBuilder(iLen,iLen);
                
                //int iRetLen = 0;

                //if (HvDeviceSdk.HVAPI_ExecCmdEx(deviceHv, "SoftTriggerCapture", szRetBuf, iLen, ref iRetLen) == HRESULT.S_OK)//软触发
                //    return true;
                if (HvDeviceSdk.HVAPI_SoftTriggerCapture(deviceHv) == HRESULT.S_OK)
                {
                    return true;
                }
            }

            return false;
        }

        //抓拍函数
        public bool GetCaptureImage(string SaveAddr)
        {
            if (deviceHv != IntPtr.Zero)
            {
                if (HvDeviceSdk.HVAPI_GetCaptureImage(deviceHv, 0, SaveAddr) == HRESULT.S_OK)
                    return true;
            }
            return false; 
        }

        //设置设备的自定义字符串
        public bool SetCustomInfo(string CustomInfo)
        {
            if (deviceHv != IntPtr.Zero)
            {
                string cmd = "SetCusTomInfo,Value[" + CustomInfo + "]"; 
                int iLen = 1024 * 10;
                StringBuilder szRetBuf = new StringBuilder(iLen,iLen);
                int iRetLen = 0;

                if (HvDeviceSdk.HVAPI_ExecCmdEx(deviceHv, cmd, szRetBuf, iLen, ref iRetLen) == HRESULT.S_OK)
                    return true;
            }
            return false;
        }

        //获取设备的自定义字符串
        public string GetCustomInfo()
        {
            if (deviceHv != IntPtr.Zero)
            {
                string cmd = "GetCusTomInfo";
                int iLen = 1024 * 10;
                StringBuilder szRetBuf = new StringBuilder(iLen, iLen);
                int iRetLen = 0;

                if (HvDeviceSdk.HVAPI_ExecCmdEx(deviceHv, cmd, szRetBuf, iLen, ref iRetLen) == HRESULT.S_OK)
                {
                    StringBuilder infoValue = new StringBuilder(iLen, iLen);

                    HvDeviceSdk.HVAPIUTILS_GetExeCmdRetInfoEx(true, szRetBuf.ToString(), cmd, "RetMsg", infoValue);

                    return infoValue.ToString();
                }
            }
            return "";
        }

        //下载设备的黑白名单
        public bool InportBlackWhiteList(string WhiteList, string BlackList)
        {
            if (deviceHv != IntPtr.Zero)
            {
                int WiteLen = System.Text.Encoding.Default.GetBytes(WhiteList).Length;
                int BlackLen = System.Text.Encoding.Default.GetBytes(BlackList).Length;

                //如果需要清空名单，则输入""，长度为1
                WiteLen = (WiteLen == 0) ? (1) : (WiteLen);
                BlackLen = (BlackLen == 0) ? (1) : (BlackLen);

                if (HvDeviceSdk.HVAPI_InportNameList(deviceHv,
                            WhiteList, WiteLen,
                            BlackList, BlackLen
                            ) == HRESULT.S_OK)
                    return true;
            }
            return false;
        }

        //上传设备的黑白名单
        public bool GetBlackWhiteList(ref string WhiteList,ref string BlackList)
        {
            if (deviceHv != IntPtr.Zero)
            { 
                int BlackLine = 1024*100;
                int WhiteLine = 1024*100;
                StringBuilder szBlackNameList = new StringBuilder(BlackLine, BlackLine);
                StringBuilder szWhiteNameList = new StringBuilder(WhiteLine, WhiteLine);

                if (HvDeviceSdk.HVAPI_GetNameList(deviceHv,
                        szWhiteNameList, ref WhiteLine,
                        szBlackNameList, ref BlackLine) == HRESULT.S_OK)
                {
                    WhiteList = strBuilderChange(szWhiteNameList, WhiteLine);
                    BlackList = strBuilderChange(szBlackNameList, BlackLine);

                    return true;
                }
            }
            return false;
        }
        //黑白名单解析
        private string strBuilderChange(StringBuilder BuilderTest, int Length)
        {
            string Result = "";

            if (Length == 0)
                return Result;

            //有效字符截取
            byte[] Re = System.Text.Encoding.Default.GetBytes(BuilderTest.ToString());
            byte[] Se = new byte[Length];
            Array.Copy(Re,Se,Length);

            string[] ListResult = System.Text.Encoding.Default.GetString(Se).Split('$');//白名单的解析

            for (int i = 0; i < ListResult.Length ; i++)
            {
                if (ListResult[i].Length > 10)
                    Result = Result + ListResult[i] + " ";
            }
            return Result;
        }

        //搜索局域网内的设备数
        public int SearchDeviceCount()
        {
            int DeviceCount = 0;

            HvDeviceSdk.HVAPI_SearchDeviceCount(ref DeviceCount);

            return DeviceCount;
        }

        //搜索设备
        public void SearchDeviceEx(ref CDevBasicInfo[] DeviceInfo,int Count)
        {
            IntPtr coll = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CDevBasicInfo)) * Count);
            string IP;
            int Num = Count;

            HvDeviceSdk.HVAPI_SearchDeviceEx(coll, ref Num);

            IntPtr temp=coll;
            for (int i = 0; i < Count; i++)
            {
                DeviceInfo[i] = (CDevBasicInfo)Marshal.PtrToStructure(temp, typeof(CDevBasicInfo));
                temp = (IntPtr)(temp.ToInt32() + Marshal.SizeOf(typeof(CDevBasicInfo)));
                
                IP = DeviceInfo[i].szIP.ToString();
            }
            Marshal.FreeHGlobal(coll);
        }
        //获取设备连接状态
        public string HvGetStatus()
        {
            string state;
            string VideoSta;
            string DeviceSta;

            DeviceSta = GetDeviceStr() + ",";
            VideoSta = GetVideoStr(VideoPlayer.GetVideoState(DeviceIP));
            
            state = DeviceSta + VideoSta;

            //DevicePlay.AddLog(DeviceIP + "    " + state);

            return state;
        }

        public string GetVideoStr(player_state state)
        {
            if (state == player_state.PLAYER_CONNECTING)
                return "视频正在连接";
            else if (state == player_state.PLAYER_PLAYING)
                return "视频连接正常";
            else
                return "视频断开连接";
        }

        public string GetDeviceStr()
        {
            if (deviceHv != IntPtr.Zero)
            {
                uint state = (uint)CONN_STATUS.CONN_STATUS_UNKNOWN;

                if (HvDeviceSdk.HVAPI_GetConnStatusEx(deviceHv, (uint)CONN_TYPE.CONN_TYPE_RECORD, out state) == 0)
                {
                    if (state == (uint)CONN_STATUS.CONN_STATUS_NORMAL)
                    {
                        return "结果连接正常";
                    }
                    else if (state == (uint)CONN_STATUS.CONN_STATUS_RECONN)
                    {
                        return "结果重连中";
                    }
                }
            }
            return "结果连接断开";
        }

        public string GetDeviceBaseInfo()
        {
            string Result = "xx";
            if (deviceHv != IntPtr.Zero)
            {
                IntPtr coll = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CDevBasicInfo)));

                HvDeviceSdk.HVAPI_GetDevBasicInfo(deviceHv, coll);

                CDevBasicInfo DeviceInfo;

                DeviceInfo = (CDevBasicInfo)Marshal.PtrToStructure(coll, typeof(CDevBasicInfo));

                Result = DeviceInfo.szIP.ToString();

                Marshal.FreeHGlobal(coll);
            }
            return Result;
        }

        public string GetDeviceBaseInfo_1()
        {
            string Result = "";
            if (deviceHv != IntPtr.Zero)
            {
                int iLen = 1024 * 10;
                StringBuilder szRetBuf = new StringBuilder(iLen,iLen);
                
                int iRetLen = 0;

                if (HvDeviceSdk.HVAPI_ExecCmdEx(deviceHv, "GetDevBasicInfo", szRetBuf, iLen, ref iRetLen) == HRESULT.S_OK)
                {
                    szRetBuf.ToString();

                    return szRetBuf.ToString();
                }
            }
            return Result;
        }

        public string GetDevConnInfo()
        {
            string Result = "";
            if (deviceHv != IntPtr.Zero)
            {
                CDevState s = new CDevState();
                HvDeviceSdk.HVAPI_GetDevState(deviceHv, ref s);
                Result = s.szRecordLinkIP;
            }
            
            return Result;
        }

        public int MakeHvPlayerVideoRedraw(IntPtr panel)
        { 
            int Result = 1;
            if (deviceHv != IntPtr.Zero)
            {
                Result = VideoPlayer.VideoRedraw(panel, DeviceIP);
            }
            
            return Result;
        }

        public string GetDevParmaInfo(int MENU)
        {
            string Re = "";
            if (deviceHv != IntPtr.Zero)
            {
                int sLen = 1024 * 1000;
                StringBuilder szParma = new StringBuilder(sLen, sLen);
                int eLen = 0;

                if (HvDeviceSdk.HVAPI_GetParamEx(deviceHv, szParma, sLen, ref eLen) == HRESULT.S_OK)
                {
                    Re = "Get YES!";
                    WirtePlateParkConductTriggerModleFlag(szParma.ToString(),"Befors Parma");

                    string ss = szParma.ToString();
                    int x = ss.IndexOf("</VALUE><CHNAME type=\"STR\">停车场自动开闸模式</CHNAME>")-1;
                    ss = ss.Substring(0, x) + MENU.ToString() + ss.Substring(x + 1);

                    WirtePlateParkConductTriggerModleFlag(ss,"After Parma");

                    if (HvDeviceSdk.HVAPI_SetParamEx(deviceHv, ss) == HRESULT.S_OK)
                    {
                        Re += "Set YES!";
                    }
                    else
                    {
                        Re += "Set No!";
                    }
                }
            }
            return Re;
        }

        public void WirtePlateParkConductTriggerModleFlag(string k,string s)
        {
            string[] Sp = k.ToString().Split('\n');
            string strFind = "";
            for (int i = 0; i < Sp.Length; i++)
            {
                strFind = Sp[i];
                if (strFind.Contains("停车场自动开闸模式"))
                {
                    break;
                }
            }
            DevicePlay.AddLog(s + "   " + strFind);
        }
    }
}
