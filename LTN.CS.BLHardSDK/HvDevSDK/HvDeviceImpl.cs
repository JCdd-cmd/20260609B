using Common.Logging;
using LTN.CS.Base.Helper;
using LTN.CS.BLEntities.CR;
using LTN.CS.BLEntities.GI;
using LTN.CS.BLHardSDK.DataAnalyse;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.BLService.CR.Interface;
using LTN.CS.Core.Helper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using static LTN.CS.BLHardSDK.HvDevSDK.HVIPCSDK;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    public class HvDeviceImpl: IHvDevice
    {
        private IntPtr deviceHv = IntPtr.Zero;

        private DeviceTalk DevicePlay;

        private string DeviceIP;
        //控制器ID
        private  int _channletype;

        public delegate void ShowLog(string carNo, DateTime dt,int type);


        public static object locker = new object();//添加一个对象作为锁

        public CR_Cars_Result carResultEntity { get; set; }

        public CR_Cars_PlateInfo carPlateInfoEntity { get; set; }

        public delegate void SendBackCarsResult(Object str);

        public static SendBackCarsResult sendCarsResult;

        /// <summary>
        /// 传车号的委托，在摄像机获取车号后，就触发改委托事件
        /// </summary>
        /// <param name="str"></param>
        public delegate void RefreshCarResult(Object str);

        public static RefreshCarResult refreshCarResult;


        public delegate int QueryChannelByIp(Object str);

        public static QueryChannelByIp QueryChannle;

        /// <summary>
        /// 传车牌颜色的委托
        /// </summary>
        /// <param name="str"></param>
        public delegate void SendCarColor(Object str);

        public static SendCarColor sendCarColor;
        public ICR_Cars_InRecordService inRecordService { get; set; }
        public ICR_Cars_OutRecordService outRecordService { get; set; }
        public bool m_bInitSDK { get; set; }
        private Int32[] m_lAlarmHandle = new Int32[3];

        protected ILog logObject;
        //public MainForm mainForm { get; set; }

        //public bool flag = true;
        //public bool outflag = true;

        #region 回调函数的委托变量

        //结果委托
        private HVAPI_CALLBACK_RESULT recordResultDelegate = null;

        public ICE_IPCSDK_OnPlate carResultDelegate = null;
        public DeviceTalkNew deviceTalkNew;

        public HVIPCSDK.ICE_IPCSDK_OnPlate onPlate = null;
        private bool[] bClose = new bool[4] { false, false, false, false };
        public ICE_VDC_PICTRUE_INFO_S vdcInfo ;
        public string _captureType;
        public Int32 lUserID = -1;
        private Int32 m_lFortifyHandle = -1;
        private CHCNetSDK.MSGCallBack m_falarmData = null;
        public string LoginIp;

        #endregion
        public HvDeviceImpl()
        {
            DevicePlay = new DeviceTalk();
            deviceTalkNew = new DeviceTalkNew();
            GolCom.carInResult = new C_CarResult();
            GolCom.carOutResult = new C_CarResult();
            carResultEntity = new CR_Cars_Result();
            onPlate = new HVIPCSDK.ICE_IPCSDK_OnPlate(deviceTalkNew.IPC_CALLBACK_RESULT);
            logObject = LogManager.GetLogger(this.GetType());
        }

        public bool conncet(string ip,int channletype,string CaptureType)
        {
            _captureType = CaptureType;
            _channletype = channletype;      
            if (CaptureType=="华夏智信")
            {
                //HVIPCSDK.ICE_IPCSDK_Init();
                ////DevicePlay.InitHvDevicePlay(ip);
                //deviceHv = HVIPCSDK.ICE_IPCSDK_OpenDevice(ip);
                //if (onPlate == null)
                //{
                //    onPlate = new HVIPCSDK.ICE_IPCSDK_OnPlate(deviceTalkNew.IPC_CALLBACK_RESULT);
                //    GC.KeepAlive(recordResultDelegate);
                //}
                //IntPtr currentObjPtr = Marshal.GetIUnknownForObject(this);
                //HVIPCSDK.ICE_IPCSDK_SetPlateCallback(deviceHv, onPlate, new IntPtr(1));
                ////定义委托来触发这个事件
                //deviceTalkNew.EventResultInfo += new DeviceTalkNew.ResultInfoDelegate(talk_EventResultInfo);
            }
            else if (CaptureType == "海康威视")
            {
                m_bInitSDK = CHCNetSDK.NET_DVR_Init();
                if (m_bInitSDK == false)
                {
                    CHCNetSDK.NET_DVR_SetConnectTime(2000, 1);
                    CHCNetSDK.NET_DVR_SetReconnect(10000, 1);
                }
                else
                {
                    string userName = "admin";   //添加海康威视摄像机车牌识别 20200105 
                    string Pwd = Environment.GetEnvironmentVariable("HIKVISION_CAMERA_PASSWORD") ?? string.Empty;
                    int port = 8000;
                    LoginIp = ip;
                    CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();
                    lUserID = CHCNetSDK.NET_DVR_Login_V30(LoginIp, port, userName, Pwd, ref DeviceInfo);
                    CHCNetSDK.NET_DVR_SETUPALARM_PARAM m_struSetupParam = new CHCNetSDK.NET_DVR_SETUPALARM_PARAM();
                    m_struSetupParam.dwSize = (uint)Marshal.SizeOf(m_struSetupParam);
                    m_struSetupParam.byLevel = 1;
                    m_struSetupParam.byAlarmInfoType = 1;
                    m_lFortifyHandle = CHCNetSDK.NET_DVR_SetupAlarmChan_V41(lUserID, ref m_struSetupParam);
                    m_falarmData = new CHCNetSDK.MSGCallBack(MSgCallback);
                    CHCNetSDK.NET_DVR_SetDVRMessageCallBack_V30(m_falarmData, IntPtr.Zero);
                }                
            }
            else
            {
                DevicePlay.InitHvDevicePlay(ip);
                //结果连接
                deviceHv = HvDeviceSdk.HVAPI_OpenEx(ip, null);
                //设置回调
                SetResultDelegate(true);
                DeviceIP = ip;
                DevicePlay.EventResultInfo += new DeviceTalk.ResultInfoDelegate(talk_EventResultInfo);
            }

            //DevicePlay.AddLog("【" + DeviceIP + "】设备连接成功！");
            return true;
        }

        private void MSgCallback(int lCommand, ref CHCNetSDK.NET_DVR_ALARMER pAlarmer, IntPtr pAlarmInfo, uint dwBufLen, IntPtr pUser)
        {
            //logObject.Error("执行委托：" + System.DateTime.Now);
            switch (lCommand)
            {
                case CHCNetSDK.COMM_ITS_PLATE_RESULT:
                    ProcessCommAlarm_ITSPlate(ref pAlarmer, pAlarmInfo, dwBufLen, pUser);
                    break;
                default:
                    break;
            }
        }

        private void ProcessCommAlarm_ITSPlate(ref CHCNetSDK.NET_DVR_ALARMER pAlarmer, IntPtr pAlarmInfo, uint dwBufLen, IntPtr pUser)
        {
            try
            {
                CHCNetSDK.NET_ITS_PLATE_RESULT struAlarmInfoV30 = new CHCNetSDK.NET_ITS_PLATE_RESULT();
                uint dwSize = (uint)Marshal.SizeOf(struAlarmInfoV30);
                struAlarmInfoV30 = (CHCNetSDK.NET_ITS_PLATE_RESULT)Marshal.PtrToStructure(pAlarmInfo, typeof(CHCNetSDK.NET_ITS_PLATE_RESULT));
                string carInfo = Encoding.GetEncoding("GBK").GetString(struAlarmInfoV30.struPlateInfo.sLicense).TrimEnd('\0').Substring(1);
                string  plateColor= Encoding.GetEncoding("GBK").GetString(struAlarmInfoV30.struPlateInfo.sLicense).TrimEnd('\0').Substring(0,1);
                HvResult resultInfo = new HvResult();
                resultInfo.carPlateColor = plateColor;
                resultInfo.carPlateNo = carInfo;
                resultInfo.RecogniseIP = Encoding.GetEncoding("GBK").GetString(pAlarmer.sDeviceIP).TrimEnd('\0') ;
                if (QueryChannle!=null)
                {
                  int channelType=QueryChannle(resultInfo.RecogniseIP);
                  resultInfo.ChannelType = channelType;
                }
                talk_EventResultInfo(resultInfo);
            }
            catch (Exception)
            {
                
            }
           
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



        /// <summary>
        /// 输出显示所有结果返回事件，包含附加信息  
        /// </summary>
        /// <param name="carResult"></param>
        private void talk_EventResultInfo(HvResult carResult)
        {
           int  _channletype1 = carResult.ChannelType;
            try
            {
                if (_channletype1 == 0)
                {
                    //相同车牌 10秒间隔下发，不同车牌每次都下发
                    if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
                    {
                        for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
                        {
                            GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
                            if (monitoring.Channel.ChannelType.IntValue == _channletype1)
                            {
                                if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
                                {
                                    IList<GI_Cars_Guard_Controller> rs;
                                    rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 0).ToList();
                                    for (int j = 0; j < rs.Count; j++)
                                    {
                                        GI_Cars_Guard_Controller gc = rs[j];
                                        string Ip = rs[j].ControllerIp;  //需要给哪个板子发送车牌识别
                                        string controllerId = rs[j].ControllerId;
                                        
                                        GolCom.carInResult.carPlateNo = carResult.carPlateNo;
                                           //抓到车牌后面入口--当前时间往前20s查询top1、通道类型、手工制卡I_RulesId - 22
                                        //Hashtable ht = new Hashtable();
                                        //ht.Add("InChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));  //入口通道
                                        //DateTime dateTime = System.DateTime.Now.AddSeconds(-20);
                                        //ht.Add("InTime", dateTime);   //车号
                                        //ht.Add("InCarsNo", carResult.carPlateNo);  //有时间
                                        //if (refreshCarResult != null)
                                        //{
                                        //    refreshCarResult(ht);
                                        //}
                                        GolCom.carInResult.opratetime = DateTime.Now;
                                        Send_data cnsenddata = new Send_data();
                                        cnsenddata.EkId = EKCounter.counter;
                                        cnsenddata.ControllerId = controllerId;
                                        cnsenddata.CarNo = carResult.carPlateNo;
                                        cnsenddata.opratetime = GolCom.carInResult.opratetime;
                                        GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
                                        gc.CarNo = carResult.carPlateNo;
                                        gc.DownCount = 0;
                                        Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo, Ip);
                                        //try
                                        //{
                                        //    logObject.Error("识别车牌" + carResult.carPlateNo + "-" + dateTime);
                                        //}
                                        //catch (Exception)
                                        //{
                                        //}                                       
                                    }
                                }
                            }

                        }
                    }
                    else
                    {
                        //相同车牌
                        TimeSpan inseconds = DateTime.Now - GolCom.carInResult.opratetime;
                        if (inseconds.Seconds >= 10)
                        {
                            for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
                            {
                                GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
                                if (monitoring.Channel.ChannelType.IntValue == _channletype1)
                                {
                                    if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
                                    {
                                        IList<GI_Cars_Guard_Controller> rs;
                                        rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 0).ToList();
                                        for (int j = 0; j < rs.Count; j++)
                                        {
                                            GI_Cars_Guard_Controller gc = rs[j];
                                            string controllerId = rs[j].ControllerId;
                                            string ControlerIp = rs[j].ControllerIp;
                                            GolCom.carInResult.carPlateNo = carResult.carPlateNo;
                                            //Hashtable ht = new Hashtable();
                                            //ht.Add("InChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
                                            //DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
                                            //ht.Add("InTime", dateTime);
                                            //ht.Add("InCarsNo", carResult.carPlateNo);
                                            //if (refreshCarResult != null)
                                            //{
                                            //    refreshCarResult(ht);
                                            //}
                                            GolCom.carInResult.opratetime = DateTime.Now;
                                            Send_data cnsenddata = new Send_data();
                                            cnsenddata.EkId = EKCounter.counter;
                                            cnsenddata.ControllerId = controllerId;
                                            cnsenddata.CarNo = carResult.carPlateNo;
                                            cnsenddata.opratetime = GolCom.carInResult.opratetime;
                                            GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
                                            gc.CarNo = carResult.carPlateNo;
                                            gc.DownCount = 0;
                                            Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo, ControlerIp);
                                            //try
                                            //{
                                            //    logObject.Error("识别车牌" + carResult.carPlateNo + "-" + dateTime);
                                            //}
                                            //catch (Exception)
                                            //{
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }
                    IList<GI_Cars_Guard_Controller> obj;
                    try
                    {
                        carResultEntity = new CR_Cars_Result();
                        carPlateInfoEntity = new CR_Cars_PlateInfo();
                        obj = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == _channletype1).ToList();
                        carPlateInfoEntity.CarsNo = carResult.carPlateNo;
                        carPlateInfoEntity.PlateColor = carResult.carPlateColor;
                        setCarResult(carResult);
                        carResultEntity.ChannelID = obj.FirstOrDefault().Channel.IntId;
                        carResultEntity.ChannelName = obj.FirstOrDefault().Channel.ChannelName;
                        if (sendCarsResult != null)
                        {
                            sendCarsResult(carResultEntity);
                        }
                    }
                    catch (Exception)
                    {
                        logObject.Error("错误车号" + System.DateTime.Now.ToString());
                    }
                }
                else
                {
                    //出口
                    if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
                    {
                        for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
                        {
                            GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
                            if (monitoring.Channel.ChannelType.IntValue == _channletype1)
                            {
                                if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
                                {
                                    IList<GI_Cars_Guard_Controller> rs;
                                    rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 1).ToList();
                                    for (int j = 0; j < rs.Count; j++)
                                    {
                                        GI_Cars_Guard_Controller gc = rs[j];
                                        string controllerId = rs[j].ControllerId;
                                        string ControllerIp = rs[j].ControllerIp;
                                        GolCom.carOutResult.carPlateNo = carResult.carPlateNo;
                                        GolCom.carOutResult.opratetime = DateTime.Now;
                                        //缓存数据
                                            //Hashtable ht = new Hashtable();
                                            //ht.Add("OutChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
                                            //DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
                                            //ht.Add("OutTime", dateTime);
                                            //ht.Add("OutCarsNo", carResult.carPlateNo);
                                            //if (refreshCarResult != null)
                                            //{
                                            //    refreshCarResult(ht);
                                            //}
                                        Send_data cnsenddata = new Send_data();
                                        cnsenddata.EkId = EKCounter.counter;
                                        cnsenddata.ControllerId = controllerId;
                                        cnsenddata.CarNo = carResult.carPlateNo;
                                        cnsenddata.opratetime = GolCom.carInResult.opratetime;
                                        GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
                                        gc.CarNo = carResult.carPlateNo;
                                        gc.DownCount = 0;
                                        Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo, ControllerIp);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        TimeSpan outseconds = DateTime.Now - GolCom.carOutResult.opratetime;
                        if (outseconds.Seconds >= 10)
                        {
                            for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
                            {
                                GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
                                if (monitoring.Channel.ChannelType.IntValue == _channletype1)
                                {
                                    if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
                                    {
                                        IList<GI_Cars_Guard_Controller> rs;
                                        rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 1).ToList();
                                        for (int j = 0; j < rs.Count; j++)
                                        {
                                            GI_Cars_Guard_Controller gc = rs[j];
                                            string controllerId = rs[j].ControllerId;
                                            string ControllerIp = rs[j].ControllerIp;
                                            GolCom.carOutResult.carPlateNo = carResult.carPlateNo;
                                            //Hashtable ht = new Hashtable();
                                            //ht.Add("OutChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
                                            //DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
                                            //ht.Add("OutTime", dateTime);
                                            //ht.Add("OutCarsNo", carResult.carPlateNo);
                                            //if (refreshCarResult != null)
                                            //{
                                            //    refreshCarResult(ht);
                                            //}
                                            GolCom.carOutResult.opratetime = DateTime.Now;
                                            //缓存数据
                                            Send_data cnsenddata = new Send_data();
                                            cnsenddata.EkId = EKCounter.counter;
                                            cnsenddata.ControllerId = controllerId;
                                            cnsenddata.CarNo = carResult.carPlateNo;
                                            cnsenddata.opratetime = GolCom.carInResult.opratetime;
                                            GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
                                            gc.CarNo = carResult.carPlateNo;
                                            gc.DownCount = 0;
                                            Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo, ControllerIp);
                                        }
                                    }
                                }
                            }
                        }

                    }
                    //插入，数据库
                    IList<GI_Cars_Guard_Controller> obj;
                    try
                    {
                        carResultEntity = new CR_Cars_Result();
                        carPlateInfoEntity = new CR_Cars_PlateInfo();
                        obj = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == _channletype1).ToList();
                        carPlateInfoEntity.CarsNo = carResult.carPlateNo;
                        carPlateInfoEntity.PlateColor = carResult.carPlateColor;
                        setCarResult(carResult);
                        carResultEntity.ChannelID = obj.FirstOrDefault().Channel.IntId;
                        carResultEntity.ChannelName = obj.FirstOrDefault().Channel.ChannelName;
                        if (sendCarsResult != null)
                        {
                            sendCarsResult(carResultEntity);
                        }
                    }
                    catch (Exception ex)
                    {
                        logObject.Error("错误" + ex.Message.ToString() + System.DateTime.Now.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                logObject.Error("错误" + ex.Message.ToString() + System.DateTime.Now.ToString());
            }

        }

        #region 无效代码
        //private void talk_EventResultInfo1(HvResult carResult)
        //{
        //    //bool flag = true;
        //    //bool outflag = true;
        //    try
        //    {
        //        if (_channletype == 0)
        //        {
        //            //相同车牌 10秒间隔下发，不同车牌每次都下发
        //            if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
        //            {
        //                for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
        //                {
        //                    GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
        //                    if (monitoring.Channel.ChannelType.IntValue == _channletype)
        //                    {
        //                        if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
        //                        {
        //                            IList<GI_Cars_Guard_Controller> rs;
        //                            rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 0).ToList();
        //                            for (int j = 0; j < rs.Count; j++)
        //                            {
        //                                GI_Cars_Guard_Controller gc = rs[j];
        //                                string controllerId = rs[j].ControllerId;
        //                                GolCom.carInResult.carPlateNo = carResult.carPlateNo;
        //                                //抓到车牌后面入口--当前时间往前20s查询top1、通道类型、手工制卡I_RulesId - 22
        //                                Hashtable ht = new Hashtable();
        //                                ht.Add("InChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
        //                                DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
        //                                ht.Add("InTime", dateTime);
        //                                ht.Add("InCarsNo", carResult.carPlateNo);
        //                                if (refreshCarResult != null)
        //                                {
        //                                    refreshCarResult(ht);
        //                                }
        //                                GolCom.carInResult.opratetime = DateTime.Now;
        //                                Send_data cnsenddata = new Send_data();
        //                                cnsenddata.EkId = EKCounter.counter;
        //                                cnsenddata.ControllerId = controllerId;
        //                                cnsenddata.CarNo = carResult.carPlateNo;
        //                                cnsenddata.opratetime = GolCom.carInResult.opratetime;
        //                                GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
        //                                gc.CarNo = carResult.carPlateNo;
        //                                gc.DownCount = 0;
        //                                //Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo);
        //                            }
        //                        }
        //                    }

        //                }
        //            }
        //            else
        //            {
        //                //相同车牌
        //                TimeSpan inseconds = DateTime.Now - GolCom.carInResult.opratetime;
        //                if (inseconds.Seconds >= 10)
        //                {
        //                    for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
        //                    {
        //                        GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
        //                        if (monitoring.Channel.ChannelType.IntValue == _channletype)
        //                        {
        //                            if (carResult.carPlateNo != GolCom.carInResult.carPlateNo)
        //                            {
        //                                IList<GI_Cars_Guard_Controller> rs;
        //                                rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 0).ToList();
        //                                for (int j = 0; j < rs.Count; j++)
        //                                {
        //                                    GI_Cars_Guard_Controller gc = rs[j];
        //                                    string controllerId = rs[j].ControllerId;
        //                                    GolCom.carInResult.carPlateNo = carResult.carPlateNo;
        //                                    Hashtable ht = new Hashtable();
        //                                    ht.Add("InChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
        //                                    DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
        //                                    ht.Add("InTime", dateTime);
        //                                    ht.Add("InCarsNo", carResult.carPlateNo);
        //                                    if (refreshCarResult != null)
        //                                    {
        //                                        refreshCarResult(ht);
        //                                    }
        //                                    GolCom.carInResult.opratetime = DateTime.Now;
        //                                    Send_data cnsenddata = new Send_data();
        //                                    cnsenddata.EkId = EKCounter.counter;
        //                                    cnsenddata.ControllerId = controllerId;
        //                                    cnsenddata.CarNo = carResult.carPlateNo;
        //                                    cnsenddata.opratetime = GolCom.carInResult.opratetime;
        //                                    GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
        //                                    gc.CarNo = carResult.carPlateNo;
        //                                    gc.DownCount = 0;
        //                                    Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo);
        //                                }
        //                            }
        //                        }

        //                    }
        //                }
        //            }
        //            IList<GI_Cars_Guard_Controller> obj;
        //            try
        //            {
        //                carResultEntity = new CR_Cars_Result();
        //                carPlateInfoEntity = new CR_Cars_PlateInfo();
        //                obj = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == _channletype).ToList();
        //                carPlateInfoEntity.CarsNo = carResult.carPlateNo;
        //                carPlateInfoEntity.PlateColor = carResult.carPlateColor;
        //                setCarResult(carResult);
        //                carResultEntity.ChannelID = obj.FirstOrDefault().Channel.IntId;
        //                carResultEntity.ChannelName = obj.FirstOrDefault().Channel.ChannelName;
        //                if (sendCarsResult != null)
        //                {
        //                    sendCarsResult(carResultEntity);
        //                }
        //            }
        //            catch (Exception)
        //            {
        //            }
        //        }
        //        else
        //        {
        //            //出口
        //            if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
        //            {
        //                for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
        //                {
        //                    GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
        //                    if (monitoring.Channel.ChannelType.IntValue == _channletype)
        //                    {
        //                        if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
        //                        {
        //                            IList<GI_Cars_Guard_Controller> rs;
        //                            rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 1).ToList();
        //                            for (int j = 0; j < rs.Count; j++)
        //                            {
        //                                GI_Cars_Guard_Controller gc = rs[j];
        //                                string controllerId = rs[j].ControllerId;
        //                                GolCom.carOutResult.carPlateNo = carResult.carPlateNo;
        //                                GolCom.carOutResult.opratetime = DateTime.Now;
        //                                //缓存数据
        //                                Hashtable ht = new Hashtable();
        //                                ht.Add("OutChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
        //                                DateTime dateTime = System.DateTime.Now.AddSeconds(-10);
        //                                ht.Add("OutTime", dateTime);
        //                                ht.Add("OutCarsNo", carResult.carPlateNo);
        //                                if (refreshCarResult != null)
        //                                {
        //                                    refreshCarResult(ht);
        //                                }

        //                                Send_data cnsenddata = new Send_data();
        //                                cnsenddata.EkId = EKCounter.counter;
        //                                cnsenddata.ControllerId = controllerId;
        //                                cnsenddata.CarNo = carResult.carPlateNo;
        //                                cnsenddata.opratetime = GolCom.carInResult.opratetime;
        //                                GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
        //                                gc.CarNo = carResult.carPlateNo;
        //                                gc.DownCount = 0;
        //                                Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo);
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                TimeSpan outseconds = DateTime.Now - GolCom.carOutResult.opratetime;
        //                if (outseconds.Seconds >= 10)
        //                {
        //                    for (int i = 0; i < GolCom.gi_Cars_Guard_Monitoringlist.Count; i++)
        //                    {
        //                        GI_Cars_Guard_Monitoring monitoring = GolCom.gi_Cars_Guard_Monitoringlist[i];
        //                        if (monitoring.Channel.ChannelType.IntValue == _channletype)
        //                        {
        //                            if (carResult.carPlateNo != GolCom.carOutResult.carPlateNo)
        //                            {
        //                                IList<GI_Cars_Guard_Controller> rs;
        //                                rs = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == 1).ToList();
        //                                for (int j = 0; j < rs.Count; j++)
        //                                {
        //                                    GI_Cars_Guard_Controller gc = rs[j];
        //                                    string controllerId = rs[j].ControllerId;
        //                                    GolCom.carOutResult.carPlateNo = carResult.carPlateNo;
        //                                    GolCom.carOutResult.opratetime = DateTime.Now;
        //                                    //缓存数据
        //                                    Send_data cnsenddata = new Send_data();
        //                                    cnsenddata.EkId = EKCounter.counter;
        //                                    cnsenddata.ControllerId = controllerId;
        //                                    cnsenddata.CarNo = carResult.carPlateNo;
        //                                    cnsenddata.opratetime = GolCom.carInResult.opratetime;
        //                                    GolCom.EKstrings.TryAdd(cnsenddata.EkId, cnsenddata);
        //                                    gc.CarNo = carResult.carPlateNo;
        //                                    gc.DownCount = 0;
        //                                    Sendcndata(cnsenddata.EkId, controllerId, carResult.carPlateNo);
        //                                    Hashtable ht = new Hashtable();
        //                                    ht.Add("OutChannelName", rs[0].ControllerName.Substring(0, rs[0].ControllerName.Length - 1));
        //                                    DateTime dateTime = System.DateTime.Now.AddSeconds(-15);
        //                                    ht.Add("OutTime", dateTime);
        //                                    ht.Add("OutCarsNo", carResult.carPlateNo);
        //                                    if (refreshCarResult != null)
        //                                    {
        //                                        refreshCarResult(ht);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //            }
        //            //插入，数据库
        //            IList<GI_Cars_Guard_Controller> obj;
        //            try
        //            {

        //                carResultEntity = new CR_Cars_Result();
        //                carPlateInfoEntity = new CR_Cars_PlateInfo();
        //                obj = GolCom.gi_Cars_Guard_Controllerlist.Where(m => m.Channel.ChannelType.IntValue == _channletype).ToList();

        //                carPlateInfoEntity.CarsNo = carResult.carPlateNo;
        //                carPlateInfoEntity.PlateColor = carResult.carPlateColor;
        //                setCarResult(carResult);
        //                carResultEntity.ChannelID = obj.FirstOrDefault().Channel.IntId;
        //                carResultEntity.ChannelName = obj.FirstOrDefault().Channel.ChannelName;
        //                if (sendCarsResult != null)
        //                {
        //                    sendCarsResult(carResultEntity);
        //                }
        //            }
        //            catch (Exception)
        //            {
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {

        //    }

        //}
        #endregion


        public void setCarResult(HvResult carResult)
        {
            carResultEntity.CarPlateColor = carResult.carPlateColor;
            carResultEntity.CarPlateNo = carResult.carPlateNo;
            carResultEntity.CarPlateTimeMs = MyDateTimeHelper.GetNowDateTimeYyyyMMddHHmmss(DateTime.Now);
            carResultEntity.RecogniseIP = carResult.RecogniseIP;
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


        public bool SetNewResultDeletegate(bool siGetResult)
        {
            InitializeNewDelegateVar();
            IntPtr currentObjPtr = Marshal.GetIUnknownForObject(this);

            //出牌结果回调设置
            HVIPCSDK.ICE_IPCSDK_SetPlateCallback(deviceHv, carResultDelegate, IntPtr.Zero);
            return true;
        }

        private void InitializeNewDelegateVar()
        {
            //if (recordResultDelegate == null)
            //{
            //    recordResultDelegate = new HVAPI_CALLBACK_RESULT(DevicePlay.HVAPI_CALLBACK_RESULT);
            //    carResultDelegate = new  ICE_IPCSDK_OnPlate(DeviceTalkNew.IPC_CALLBACK_RESULT);
            //    GC.KeepAlive(recordResultDelegate);
            //}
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

        //private void InitializeNewDelegateVar()
        //{
        //    if (recordNewResultDelete == null)
        //    {
        //        recordNewResultDelete = new ICE_IPCSDK_RESULT(DevicePlay.HVAPI_CALLBACK_RESULT);
        //        GC.KeepAlive(recordNewResultDelete);
        //    }
        //}

        public bool stop()
        {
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

        public static void Sendcndata(int EK,string controllerId,string carNo,string ControllerIp)
        {
            //更新车牌
            try
            {
                CN_Data cndata = new CN_Data();
                cndata.EkId = EK.ToString();
                cndata.CarNo = carNo;
                cndata.ControllerId = controllerId;
                SocketBase cnbusiness = MySpringHelper.ApplicationContext.GetObject("NewCN_BusinessImpl") as SocketBase;
                if (GolCom.hashSocket[ControllerIp] != null)
                {
                    Socket socketClinetSend = GolCom.hashSocket[ControllerIp] as Socket;
                    if (socketClinetSend.Connected)
                    {
                        cnbusiness.SendData(cndata, GolCom.hashSocket[ControllerIp] as Socket);
                    }
                    else
                    {
                        socketClinetSend.Close();
                        socketClinetSend = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        socketClinetSend.Connect(System.Net.IPAddress.Parse(ControllerIp), 5672);   //5672 为测试端口  
                        GolCom.hashSocket[ControllerIp] = socketClinetSend;
                        cnbusiness.SendData(cndata, GolCom.hashSocket[ControllerIp] as Socket);
                    }
                }
            }
            catch (Exception)
            {

            }
            
        }

        /// <summary>
        /// 中文转UTF-8  16进制
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string getUTFData(string data)
        {
            string Indata = data.Substring(1);
            byte[] buffer = Encoding.UTF8.GetBytes(data);
            string newData = ""; string s3d = "";
            foreach (byte b in buffer)
            {
                newData += string.Format("{0:X2}", b) + " ";
                s3d += b + " ";
            }
            return newData + Indata;
        }
    }
}
