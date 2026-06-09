using Common.Logging;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using LTN.CS.Base;
using LTN.CS.Base.CustomFrm;
using LTN.CS.Base.CustomUI;
using LTN.CS.Base.Helper;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.PM;
using LTN.CS.BLForm.Common;
using LTN.CS.BLHardSDK.EamilSdk;
using LTN.CS.BLHardSDK.LEDSDK;
using LTN.CS.BLHardSDK.SDKInterface;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.BLService.CM.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.BLService.PM.Interface;
using LTN.CS.BLService.SM.Interface;
using LTN.CS.Core.Helper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LTN.CS.BLHardSDK.EamilSdk.EmailHelper;

namespace LTN.CS.BLForm.BaseForm
{
    public partial class MainForm : RibbonForm
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            log = LogManager.GetLogger(this.GetType());
            mainRibbon.MdiMergeStyle = RibbonMdiMergeStyle.Always;
            LTN.CS.BLForm.CM.VideoForm.sendMain = new LTN.CS.BLForm.CM.VideoForm.SendMainForm(SendMsgCars);
            this.nbg__Requery.LargeImage = MySpringHelper.GetImageResource("Requery");


        }

        private void SendMsgCars(object str)
        {
            videoForm = null;
        }

        #endregion

        #region 实例变量
        public static Size HoverSkinImageSize = new Size(116, 86);
        public static Size SkinImageSize = new Size(58, 43);
        public bool IsClose = true;
        private ILog log = null;
        public Hashtable hashtable;
        public Int32 lUserID = -1;

        public static string activeUrl = "https://dgwl.czdftg.com:7999/mobile/public/activateDispatchBill?carNo={0}";
        //public string Url = "https://dgwl.czdftg.com/carInterface/uploadImageForFastDfs";
        public string Url = "http://192.168.100.17:8080/carInterface/uploadImageForFastDfs";
        private IList<System.Threading.Timer> List_Timers = new List<System.Threading.Timer>();

        public object locker1 = new object();
        private VideoLoginStatus videoLoginStatus { get; set; }
        private CaptureInPhotoStatus captureInPhotoStatus { get; set; }

        public IDOOR_DISCERN_DEVICE_Service DEVICE_Service { get; set; }
        public IDOOR_AREA_MSG_Service AreaService { get; set; }

        public string LedMessage = "";
        public string ImUrl = "";
        private string dir = "";
        public ISM_MATERIEL_LEVELTWO_Service MATERIELLEVELTWO_Service { get; set; }

        public ISM_MATERIEL_LEVELONE_Service MATERIELLEVELONE_Service { get; set; }

        public ICM_BASIC_BUSINESS_Service BUSINESSInfoService { get; set; }

        public INEWIM_ErpMaterielInfoHis_Service ErpMaterielInfoHis_Service { get; set; }
        public IDOOR_CARS_INRECORD_Service INRECORD_Service { get; set; }
        public IDOOR_CARS_OUTRECORD_Service OUTRECORD_Service { get; set; }
        public IDOOR_BASE_MANAGE_Service MANAGE_Service { get; set; }
        public IDOOR_CARS_RECORD_FINISHED_Service RECORD_FINISHED_Service { get; set; }
        public IDOOR_CARS_RECORD_UNFINISHED_Service RECORD_UNFINISHED_Service { get; set; }

        public IPM_Bill_Cars_Service Bill_Cars_Service { get; set; }


        public ICM_WZCarsInfo_Service WZCarsInfo_Service { get; set; }

        public ICAR_DISPATCH_ORIGINAL_Service origialService { get; set; }

        System.Threading.Timer timerShow { get; set; }

        #endregion



        [DllImport("user32.dll")]
        public static extern int MessageBoxTimeoutA(IntPtr hWnd, string msg, string Caps, int type, int Id, int time);//引用DLL  

        //string ipaddress = "172.17.190.30";  //九号门
        //string ipaddress = "172.20.120.30";  //二号号门
        //string ipaddress = "172.16.200.30";  //八号们
        //string ipaddress = "172.17.90.40";
        // string ipaddress = "172.17.90.30";  //五号门  //172.17.190.30
        //string ipaddress = "172.16.130.157";
        //string ipaddress = "172.17.100.30";  // 七号门
        private string ipaddress = MySessionHelper.IP;
        //string ipaddress = "172.16.130.157";
        /// <summary>
        /// ////
        /// </summary>
        public DOOR_BASE_MANAGE DoorInfo { get; set; }

        public DOOR_AREA_MSG AreaInfo { get; set; }

        public List<LoginInfoCarRec> carLoginList { get; set; }
        public List<LoginInfoForCapture> captureLoginList { get; set; }
        public IList<DOOR_DISCERN_DEVICE> listCar { get; set; }
        public IList<DOOR_DISCERN_DEVICE> listCapture { get; set; }



        public ICAR_AUTHORIZATION_MAIN_Service AUTHORIZATION_MAIN_Service { get; set; }
        public ICAR_BASE_MANAGE_Service CarBase_Service { get; set; }
        public IDOOR_CARRESULT_Service CARRESULT_Service { get; set; }

        public ICAR_AUTHORIZATION_DETAIL_Service DETAIL_Service { get; set; }

        public ICM_CarExceptionInfo_Service ExceptionInfoService { get; set; }

        public IDOOR_OpenInfo_Service openInfo_Service { get; set; }
        public IBLACK_LIST_Service blackService { get; set; }

        public ISM_MaterielInfo_Service materielService { get; set; }

        public IDoor_CarEmsionInfoService EmsionInfoService { get; set; }

        public IDRIVER_MSG_POOL_Service msgPoolService { get; set; }

        public IPM_Pond_Bill_Cars_Service pondBillService { get; set; }

        public IDOOR_SHOWINFO_Service showInfoService { get; set; }

        private readonly ConcurrentDictionary<string, DateTime> _processedInPlates = new ConcurrentDictionary<string, DateTime>();
        private readonly ConcurrentDictionary<string, DateTime> _processedOutPlates = new ConcurrentDictionary<string, DateTime>();

        private bool IsMalazDoor = false;
        /// <summary>
        /// 窗口加载
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            log.Error("main form  protected override void OnLoad(EventArgs e)");

            InitSkins();
            setStatus();
            WindowState = FormWindowState.Maximized;//将该窗体设置为最大化
            mainRibbon.SelectedPageChanged += mainRibbon_SelectedPageChanged;
            GolCom.carInResult = new BLHardSDK.HvDevSDK.C_CarResult();
            GolCom.InResults = new List<CarResultStatus>();
            GolCom.OutResults = new List<CarResultStatus>();
            GolCom.carOutResult = new BLHardSDK.HvDevSDK.C_CarResult();
            GolCom.gi_Cars_Guard_Controllerlist = new List<DOOR_DISCERN_DEVICE>();
            carLoginList = new List<LoginInfoCarRec>();
            captureLoginList = new List<LoginInfoForCapture>();
            GolCom.LoginCapture = new List<LoginInfoForCapture>();
            GolCom.LoginCarList = new List<LoginInfoCarRec>();
            GetUppPcInfo(ipaddress);
            //var iii = Bill_Cars_Service.Affairs_QueryObjectByCarNo("E");
            //var lEVELTWO = MATERIELLEVELTWO_Service.Affairs_QueryForObjectByMaterielName("干熄焦炭");
            //var LEVELONE = MATERIELLEVELONE_Service.Affairs_QueryForObjectById("1946");
            //var lEVELTWO = LEVELONEQueryForObjectByMaterielName("干熄焦炭");
            ////int sql = LEVELONE();
            ///
            //string CarNo = "苏GM7877";
            //string CarColor = "蓝";
            //CarBaseQueryCondition condition = new CarBaseQueryCondition();
            //condition.carNo = CarNo;
            //if (CarNo.Length == 7)
            //{
            //    condition.carColor = (CarColor == "蓝" ? "1" : "2");
            //}
            //else
            //{
            //    condition.carColor = "";
            //}
            //CAR_BASE_MANAGE CarInfo = CarBase_Service.Affairs_QueryByCondition(condition);
            //ProcessForInGC(CarInfo, CarColor);
            //ProcessForNewInHC(CarInfo, CarColor);

            //INorOUTCar();
            //string CarNo = "苏DJS660";
            //decimal weight = 98.22M;
            //CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            //CAR_AUTHORIZATION_MAIN AuthorizationMian2 = AUTHORIZATION_MAIN_Service.Affairs_QueryTopForObjectByCarNo(carNo);

            //var inMaterial = new StringBuilder();
            //var inWeight = new StringBuilder();
            //var outMaterial = new StringBuilder();
            //var outWeight = new StringBuilder();
            ////AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(AuthorizationMian.METERIALNAME), weight);
            ////string ss = inMaterial.ToString();
            //AppendMaterial(inMaterial, LEVELONEQueryForObjectByMaterielName(AuthorizationMian.METERIALNAME));
            //AppendWeight(inWeight, weight);
            //string bb = inMaterial.ToString();
            //CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
            //AuthContition contition2 = new AuthContition();
            //contition2.CarNo = CarNo;
            //contition2.PastId = DoorInfo.ID;
            //CAR_BASE_MANAGE CarInfo = CarBase_Service.Affairs_QueryByCarNo("苏A7E356");
            //ProcessForOutNewHC(CarInfo,"");


            //DOOR_CARS_RECORD_FINISHED02025926();
            //string s = SelectSumIN_WEIGHT();
            if (DoorInfo != null)
            {
                GetAreaInfo(DoorInfo.AREA_ID);
                GetAllMonitoringDevice(DoorInfo.ID);
            }
            else
            {
                MyMessageDxUtil.ShowWarning("没有注册门岗信息!");
                return;
            }
            //登录抓拍机
            if (listCapture != null)
            {
                for (int i = 0; i < listCapture.Count; i++)
                {
                    LoginVideo(listCapture[i].CAMERA_IP, listCapture[i].CAMERA_NAME, listCapture[i].CAMERA_PSW, "0", listCapture[i].CAMERA_TYPE, listCapture[i].CONTROLLER_NAME);
                }
            }
            // 
            ////登录车牌识别
            if (listCar != null)
            {
                for (int i = 0; i < listCar.Count; i++)
                {
                    LoginVideo(listCar[i].CAMERA_IP, listCar[i].CAMERA_NAME, listCar[i].CAMERA_PSW, "1", listCar[i].CAMERA_TYPE, "");
                }
            }
            // 定时清理内存防止内存泄露
            StartCleanupInTask();
            StartCleanupOutTask();
            if (DoorInfo.PAST_NAME.Contains("马拉兹"))
            {
                timerShow = new System.Threading.Timer(showLed, null, 0, 2000);
            }
        }

        object Lock = new object();

        private void showLed(object state)
        {
            // 进出全部更新
            // 设备IP 写死
            var dataShow = showInfoService.Affairs_QueryForListByDoorInfo(DoorInfo.PAST_NAME);
            var inLed = dataShow.Where(x => x.INOUTSTATUS == 0).FirstOrDefault();
            var outLed = dataShow.Where(x => x.INOUTSTATUS == 1).FirstOrDefault();
            Program_Send_LedShow.SendMessageToTransLedInfo(inLed, outLed);
        }

        private void StartCleanupOutTask()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromMinutes(5));
                    var threshold = DateTime.Now - clearWindow;
                    lockOutSlim.EnterWriteLock();
                    foreach (var kvp in processedOutPlates)
                    {
                        if (kvp.Value < threshold)
                        {
                            processedOutPlates.TryRemove(kvp.Key, out _);
                        }
                    }
                    lockOutSlim.ExitWriteLock();
                }
            });
        }

        private void StartCleanupInTask()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromMinutes(5));
                    var threshold = DateTime.Now - clearWindow;
                    lockInSlim.EnterWriteLock();
                    foreach (var kvp in processedInPlates)
                    {
                        if (kvp.Value < threshold)
                        {
                            processedInPlates.TryRemove(kvp.Key, out _);
                        }
                    }
                    lockInSlim.ExitWriteLock();
                }
            });
        }

        /// <summary>
        /// 获取所有门岗设备信息
        /// </summary>
        /// <param name="iD"></param>
        private void GetAllMonitoringDevice(int PastId)
        {
            listCar = DEVICE_Service.Affairs_QueryForListByPastId(PastId.ToString()).Where(x => x.DEVICE_TYPE == "1").ToList();
            listCapture = DEVICE_Service.Affairs_QueryForListByPastId(PastId.ToString()).Where(x => x.DEVICE_TYPE == "0").ToList();
            GolCom.gi_Cars_Guard_Controllerlist = listCapture;
        }



        /// <summary>
        /// 根据区域ID获取区域信息
        /// </summary>
        /// <param name="aREA_ID"></param>
        private void GetAreaInfo(string aREA_ID)
        {
            AreaInfo = AreaService.Affairs_QueryByForAreaId(aREA_ID);
            GolCom.AreaBaseInfo = AreaInfo;
        }

        /// <summary>
        /// 根据ip 查询门岗基础信息
        /// </summary>
        /// <param name="ipaddress"></param>
        private void GetUppPcInfo(string ipaddress)
        {
            DoorInfo = MANAGE_Service.Affairs_QueryByPcIp(ipaddress);
            if (DoorInfo != null && DoorInfo.PAST_NAME.Contains("马拉兹"))
            {
                IsMalazDoor = true;
            }
            GolCom.DoorBaseInfo = DoorInfo;
        }

        private Int32 m_lFortifyHandle = -1;
        private CHCNetSDK.MSGCallBack m_falarmData = null;


        private void LoginVideo(string pAST_VEDIO_IP, string VideoName, string VideoPwd, string DeviceType, string channel, string controllerName)
        {
            bool initHandle = CHCNetSDK.NET_DVR_Init();
            if (initHandle == false)
            {
                CHCNetSDK.NET_DVR_SetConnectTime(2000, 1);
                CHCNetSDK.NET_DVR_SetReconnect(10000, 1);
            }
            else
            {
                CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();
                lUserID = CHCNetSDK.NET_DVR_Login_V30(pAST_VEDIO_IP, 8000, "admin", "df123456", ref DeviceInfo);
                uint logerror = CHCNetSDK.NET_DVR_GetLastError();
                if (lUserID != -1)
                {

                    if (DeviceType == "1")
                    {
                        //车牌识别执行布防，报警
                        CHCNetSDK.NET_DVR_SETUPALARM_PARAM m_struSetupParam = new CHCNetSDK.NET_DVR_SETUPALARM_PARAM();
                        m_struSetupParam.dwSize = (uint)Marshal.SizeOf(m_struSetupParam);
                        m_struSetupParam.byLevel = 1;
                        m_struSetupParam.byAlarmInfoType = 1;
                        m_lFortifyHandle = CHCNetSDK.NET_DVR_SetupAlarmChan_V41(lUserID, ref m_struSetupParam);
                        m_falarmData = new CHCNetSDK.MSGCallBack(MSgCallback);
                        if (CHCNetSDK.NET_DVR_SetDVRMessageCallBack_V30(m_falarmData, IntPtr.Zero))
                        {
                        }
                        LoginInfoCarRec loginCar = new LoginInfoCarRec();
                        loginCar.mUserId = lUserID;
                        loginCar.LoginIp = pAST_VEDIO_IP;
                        loginCar.ChannelType = channel;
                        carLoginList.Add(loginCar);
                        GolCom.LoginCarList.Add(loginCar);
                    }
                    else
                    {
                        LoginInfoForCapture loginCapture = new LoginInfoForCapture();
                        loginCapture.mUserId = lUserID;
                        loginCapture.loginIp = pAST_VEDIO_IP;
                        loginCapture.channelType = channel;
                        loginCapture.controllerName = controllerName;
                        captureLoginList.Add(loginCapture);
                        GolCom.LoginCapture.Add(loginCapture);
                    }
                    videoLoginStatus = VideoLoginStatus.Success;
                    //videoLoginEmailStatus = VideoLoginEmailStatus.UnSend;
                }
                //=-1登录失败发邮件
                else
                {
                    if (videoLoginStatus == VideoLoginStatus.Success)
                    {
                        StatusSendEmail(pAST_VEDIO_IP, "登录失败", "登录");
                    }
                }

            }
        }
        //type = "抓拍" 和"登录"
        private void StatusSendEmail(string pAST_VEDIO_IP, string msg, string type)
        {
            if (type == "登录")
            {
                videoLoginStatus = VideoLoginStatus.Failure;
            }
            else
            {
                captureInPhotoStatus = CaptureInPhotoStatus.Failure;
            }

            string emailMsg = $"{DoorInfo.PAST_NAME} {pAST_VEDIO_IP} {msg} {DateTime.Now}";
            EmailHelper.SendEmail(emailMsg);
        }



        private void MSgCallback(int lCommand, ref CHCNetSDK.NET_DVR_ALARMER pAlarmer, IntPtr pAlarmInfo, uint dwBufLen, IntPtr pUser)
        {
            switch (lCommand)
            {
                case CHCNetSDK.COMM_ITS_PLATE_RESULT:

                    ProcessCommAlarm_ITSPlate(ref pAlarmer, pAlarmInfo, dwBufLen, pUser);
                   
                    break;
                default:
                    break;
            }
        }
        public string PastName = "";

        private readonly ConcurrentDictionary<string, DateTime> processedInPlates = new ConcurrentDictionary<string, DateTime>();
        private readonly ConcurrentDictionary<string, DateTime> processedOutPlates = new ConcurrentDictionary<string, DateTime>();
        private readonly ReaderWriterLockSlim lockInSlim = new ReaderWriterLockSlim();
        private readonly ReaderWriterLockSlim lockOutSlim = new ReaderWriterLockSlim();
        private readonly TimeSpan recognitionWindow = TimeSpan.FromMinutes(5); // 识别时间窗口

        private readonly TimeSpan clearWindow = TimeSpan.FromMinutes(20); // 识别时间窗口

        // 车牌识别回调
        private void ProcessCommAlarm_ITSPlate(ref LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_DVR_ALARMER pAlarmer, IntPtr pAlarmInfo, uint dwBufLen, IntPtr pUser)
        {
            
            //stopWatch.Start();
            uint dwSize = (uint)Marshal.SizeOf((object)default(LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_ITS_PLATE_RESULT));
            LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_ITS_PLATE_RESULT struAlarmInfoV30 = (LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_ITS_PLATE_RESULT)Marshal.PtrToStructure(pAlarmInfo, typeof(LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_ITS_PLATE_RESULT));
            string plateNumber = Encoding.GetEncoding("GBK").GetString(struAlarmInfoV30.struPlateInfo.sLicense).TrimEnd(default(char))
                .Substring(1);
            log.Info($"{plateNumber} 车牌已识别，时间 {DateTime.Now}");
            string plateColor = Encoding.GetEncoding("GBK").GetString(struAlarmInfoV30.struPlateInfo.sLicense).TrimEnd(default(char))
                .Substring(0, 1);
            string RecogniseIp = Encoding.GetEncoding("GBK").GetString(pAlarmer.sDeviceIP).TrimEnd(default(char));
            LoginInfoCarRec carInfo = carLoginList.Where((LoginInfoCarRec x) => x.LoginIp == RecogniseIp).FirstOrDefault();
            string _Channel = "";
            if (carInfo != null)
            {
                _Channel = carInfo.ChannelType;
            }
            log.Info($"{plateNumber} 车牌已识别 在道闸 {_Channel}，时间 {DateTime.Now}");
            DOOR_CARRESULT carResult = new DOOR_CARRESULT();
            carResult.CarNo = plateNumber;
            carResult.CarPlateColor = plateColor;
            carResult.IP = RecogniseIp;
            carResult.ReadChannel = _Channel == "0" ? DoorInfo.PAST_NAME + "入口" : DoorInfo.PAST_NAME + "出口";

            //stopWatch.Stop();
            //string temp = stopWatch.ElapsedMilliseconds.ToString();
            //log.Info($" 解析完成消耗 {temp}，时间 {DateTime.Now}");
            //stopWatch.Restart();
            CARRESULT_Service.Affairs_Insert(carResult);
            //stopWatch.Stop();
            //string temp1 = stopWatch.ElapsedMilliseconds.ToString();
            //log.Info($" 插入完成消耗 {temp1}，时间 {DateTime.Now}");
            //stopWatch.Restart();
            //CaptureCarTempPhoto_New(struAlarmInfoV30, plateNumber, carResult.ReadChannel);
            //stopWatch.Stop();
            //string temp2 = stopWatch.ElapsedMilliseconds.ToString();
            //log.Info($"抓拍完成消耗 {temp2}，时间 {DateTime.Now}");
            if (carResult.CarNo.Length <= 6)
            {
                return;
            }
            //临时车牌相机抓拍(设备不支持)
            //CaptureCarTempPhoto(_Channel, plateNumber);
            // 处理 车牌识别逻辑
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            log.Info($"开始计时，时间 {DateTime.Now}");
            try
            {
                ProcessRecognitionResult(_Channel, plateNumber, plateColor, DateTime.Now);
            }
            catch (Exception ex )
            {
                log.Error($"车牌识别逻辑执行异常", ex);
                //throw;
            }
            
            stopWatch.Stop();
            string temp3 = stopWatch.ElapsedMilliseconds.ToString();
            log.Info($"处理 车牌识别逻辑消耗 {temp3}，时间 {DateTime.Now}");
            #region  之前车牌识别业务逻辑
            //if (_Channel == "0")
            //{
            //CarResultStatus carRecInfo2 = new CarResultStatus();
            //carRecInfo2.CarNo = RecCarNo;
            //carRecInfo2.ReadTime = DateTime.Now;
            //carRecInfo2.isDeal = false;
            //carResult.ReadChannel = DoorInfo.PAST_NAME + "入口";
            //if (GolCom.InResults.Count > 0)
            //{
            //    if (GolCom.InResults.Where(( x) => x.CarNo == RecCarNo).FirstOrDefault() != null)
            //    {
            //        var data = GolCom.InResults.Where((x) => x.CarNo == RecCarNo).FirstOrDefault();
            //        double span2 = (DateTime.Now - data.ReadTime).TotalMinutes;
            //        if (span2 > 10.0)
            //        {
            //            GolCom.InResults.Clear();
            //            GolCom.InResults.Add(carRecInfo2);
            //        }
            //        else
            //        {
            //            GolCom.InResults.Clear();
            //        }    
            //    }
            //    else
            //    {
            //        GolCom.InResults.Clear();
            //        GolCom.InResults.Add(carRecInfo2);
            //    }
            //}
            //else
            //{
            //    GolCom.InResults.Add(carRecInfo2);
            //}
            //CARRESULT_Service.Affairs_Insert(carResult);
            //if (GolCom.InResults.Count >0)
            //{
            //    GolCom.carInNewResult = true;
            //    ProcessInCarNo(RecCarNo, _PlateColor);                        
            //}                          
            //}
            //else
            //{
            //CarResultStatus carRecInfo = new CarResultStatus();
            //carRecInfo.CarNo = RecCarNo;
            //carRecInfo.ReadTime = DateTime.Now;
            //carRecInfo.isDeal = false;
            //if (GolCom.OutResults.Count > 0)
            //{
            //    if (GolCom.OutResults.Where((CarResultStatus x) => x.CarNo == RecCarNo).FirstOrDefault() != null)
            //    {
            //        var data = GolCom.OutResults.Where((x) => x.CarNo == RecCarNo).FirstOrDefault();
            //        double span = (DateTime.Now - data.ReadTime).TotalMinutes;
            //        if (span > 10.0)
            //        {
            //            GolCom.OutResults.Clear();
            //            GolCom.OutResults.Add(carRecInfo);
            //        }
            //        else
            //        {
            //            GolCom.OutResults.Clear();
            //        }
            //    }
            //    else
            //    {
            //        GolCom.OutResults.Clear();
            //        GolCom.OutResults.Add(carRecInfo);
            //    }
            //}
            //else
            //{
            //    GolCom.OutResults.Add(carRecInfo);
            //}
            //carResult.ReadChannel = DoorInfo.PAST_NAME + "出口";
            //CARRESULT_Service.Affairs_Insert(carResult);
            //GolCom.carOutResult.carPlateNo = RecCarNo;
            //GolCom.carOutResult.opratetime = DateTime.Now;
            //if (GolCom.OutResults.Count >0)
            //{
            //    ProcessOutCarNo(RecCarNo, _PlateColor);
            //}                
            //}    
            #endregion
        }
        private void ProcessRecognitionResult(string channle, string plateNumber, string plateColor, DateTime recognitionTime)
        {

            if (channle == "0")// 进口
            {
                try
                {
                    lockInSlim.EnterUpgradeableReadLock();
                    if (processedInPlates.TryGetValue(plateNumber, out var lastProcessed))
                    {
                        // 夜间模式处理：超过时间窗口视为新记录
                        if (recognitionTime - lastProcessed > recognitionWindow)
                        {
                            lockInSlim.EnterWriteLock();
                            processedInPlates[plateNumber] = recognitionTime;
                            lockInSlim.ExitWriteLock();
                            // 业务逻辑
                            ProcessInCarNo(plateNumber, plateColor);
                        }
                    }
                    else
                    {
                        lockInSlim.EnterWriteLock();
                        processedInPlates.TryAdd(plateNumber, recognitionTime);
                        lockInSlim.ExitWriteLock();
                        // 业务逻辑
                        ProcessInCarNo(plateNumber, plateColor);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("进口业务处理错误" + ex.Message);
                }
                finally
                {
                    lockInSlim.ExitUpgradeableReadLock();
                }

            }
            else // 出口
            {
                try
                {
                    lockOutSlim.EnterUpgradeableReadLock();
                    if (processedOutPlates.TryGetValue(plateNumber, out var lastProcessed))
                    {
                        // 夜间模式处理：超过时间窗口视为新记录
                        if (recognitionTime - lastProcessed > recognitionWindow)
                        {

                            lockOutSlim.EnterWriteLock();
                            processedOutPlates[plateNumber] = recognitionTime;
                            lockOutSlim.ExitWriteLock();
                            // 业务逻辑
                            ProcessOutCarNo(plateNumber, plateColor);
                        }
                    }
                    else
                    {
                        lockOutSlim.EnterWriteLock();
                        processedOutPlates.TryAdd(plateNumber, recognitionTime);
                        lockOutSlim.ExitWriteLock();
                        // 业务逻辑
                        ProcessOutCarNo(plateNumber, plateColor);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("出口业务处理错误" + ex.Message);
                }
                finally
                {
                    lockOutSlim.ExitUpgradeableReadLock();
                }
            }
        }



        private CarBusInfo CheckBusinessType(string CarNo)
        {
            CarBusInfo carBusInfo = new CarBusInfo();
            PM_Bill_Cars item = Bill_Cars_Service.Affairs_QueryObjectByCarNoForBusinessType(CarNo);
            if (item != null)
            {
                switch (item.BasicType)
                {
                    case 1:
                        carBusInfo.businessType = "采购";
                        break;
                    case 2:
                        carBusInfo.businessType = "内倒";
                        break;
                    case 3:
                        carBusInfo.businessType = "销售";
                        break;
                }
                carBusInfo.billStatus = item.BillStatus;
                carBusInfo.materiname = item.MaterielName;
                carBusInfo.materialNo = item.MaterielNo;
            }
            return carBusInfo;
        }

        private void SetShonInfoMsg(string channel, DOOR_SHOWINFO showInfo)
        {
            int channelType = Convert.ToInt16(channel);
            string doorName = DoorInfo.PAST_NAME;
            var dataShow = showInfoService.Affairs_QueryForListByDoorInfo(doorName).Where(x => x.INOUTSTATUS == channelType).FirstOrDefault();
            dataShow.CARNO = showInfo.CARNO;
            dataShow.CAREMMISION = showInfo.CAREMMISION;
            dataShow.CARINOUTENABLE = showInfo.CARINOUTENABLE;
            dataShow.CARINOUTTIME = showInfo.CARINOUTTIME;
            dataShow.REASON = showInfo.REASON;
            showInfoService.Affairs_Update(dataShow);
        }

        //车辆出厂识别与处理
        private async void ProcessOutCarNo(string CarNo, string CarColor)
        {
            string Dir = "D:\\抓拍图片";
            CAR_BASE_MANAGE CarInfo = CarBase_Service.Affairs_QueryByCarNo(CarNo);
            if( CarInfo == null){
                CarInfo = CarBase_Service.Affairs_QueryByCarNo_S(CarNo);
            }
            if (CheckBlackCar(CarNo))
            {
                if (CarInfo != null)
                {
                    switch (CarInfo.TYPE_OF)
                    {
                        case "J":
                            //ProcessForOutJC(CarInfo, CarColor);
                            await Task.Run(() => ProcessForOutJC(CarInfo, CarColor));
                            break;
                        case "H":
                            //ProcessForOutNewHC(CarInfo, CarColor);
                            await Task.Run(() => ProcessForOutNewHC(CarInfo, CarColor));
                            break;
                        case "F":
                            // ProcessForOutFK(CarInfo, CarColor);
                            await Task.Run(() => ProcessForOutFK(CarInfo, CarColor));
                            break;
                        case "FD":

                        case "GC":
                            //ProcessForOutFD(CarInfo, CarColor);
                            await Task.Run(() => ProcessForOutFD(CarInfo, CarColor));
                            break;
                        case "CN":
                            //ProcessForOutCN(CarInfo, CarColor);
                            await Task.Run(() => ProcessForOutCN(CarInfo, CarColor));
                            break;
                    }
                }
                else
                {
                    GolCom.carOutResult.carPlateNo = CarNo + "没有注册";
                    GolCom.carOutResult.carPlateColor = CarNo;
                    GolCom.carOutResult.carAppendInfo = CarNo + ":没有注册审核禁止出厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                    exceptionInfo.Reason = CarNo + "出厂车辆没有注册审核";
                    SetException(exceptionInfo);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "车辆没有注册";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                }
                try
                {
                    //删除图片
                    Deletefilelist(Dir);

                }
                catch (Exception ex)
                {
                    log.Error(CarNo + "处理异常"+ $"程序异常:\nException:{ex}\nStackTrace:{ex.StackTrace}");

                }
            }
            else
            {
                GolCom.carOutResult.carPlateNo = CarNo + "黑名单";
                GolCom.carOutResult.carPlateColor = CarNo;
                GolCom.carOutResult.carAppendInfo = CarNo + ":黑名单车辆禁止出厂" + DateTime.Now.ToString();
                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "黑名单车辆";
                showInfo.CARNO = CarNo;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = "";
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("1", showInfo);
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = CarNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                exceptionInfo.Reason = CarNo + "黑名单车辆禁止出厂";
                SetException(exceptionInfo);
            }

        }

        private void ProcessForOutFD(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string carNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            if (AuthorizationMian != null)
            {
                // 先获取 车辆过磅信息
                //var dataPond = GetHCWgtInfo(carInfo.CARS_NO);

                //if (AuthorizationMian.AUTHORIZAITONTYPE == 0)
                //{
                //    var data = CheckBusinessType(carInfo.CARS_NO);
                //    if (AuthorizationMian.BUSSINESSTYPE == 0)
                //    {

                //        if (DoorInfo.PAST_NAME == "九号门")
                //        {
                //            if (data == null || data?.billStatus == null || data?.billStatus == 0 || data?.billStatus == 1)
                //            {
                //                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":业务没有完成" + DateTime.Now.ToString();
                //                CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                //                exceptionInfo2.CarNo = carInfo.CARS_NO;
                //                exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                //                exceptionInfo2.Reason = carInfo.CARS_NO + "业务没有完成禁止出厂";
                //                SetException(exceptionInfo2);

                //                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                showInfo.REASON = "业务没有完成";
                //                showInfo.CARNO = carInfo.CARS_NO;
                //                showInfo.CARINOUTENABLE = "禁止通行";
                //                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                showInfo.CARINOUTTIME = DateTime.Now;
                //                SetShonInfoMsg("1", showInfo);
                //                return;
                //            }
                //            GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //            GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //            if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                //            {
                //                var imgRst = CaptureInPhoto("1");
                //                OpenDoor("1", carInfo.CARS_NO);
                //                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                //                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                showInfo.REASON = "";
                //                showInfo.CARNO = carInfo.CARS_NO;
                //                showInfo.CARINOUTENABLE = "允许通行";
                //                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                showInfo.CARINOUTTIME = DateTime.Now;
                //                SetShonInfoMsg("1", showInfo);

                //            }
                //            ProcessDisableDoorAutrization(AuthorizationMian);
                //        }
                //        else
                //        {
                //            GolCom.carOutResult.carPlateNo = carNo;
                //            GolCom.carOutResult.carPlateColor = carNo;
                //            if (CheckOutRecordForSecondRec(carNo))
                //            {
                //                AuthContition contition2 = new AuthContition();
                //                contition2.CarNo = carNo;
                //                contition2.PastId = DoorInfo.ID;
                //                contition2.MainId = AuthorizationMian.ID;
                //                IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                //                if (details2 != null && details2.Count > 0)
                //                {
                //                    var imgRst = CaptureInPhoto("1");//抓拍照片
                //                    OpenDoor("1", carNo);//开道闸

                //                    ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null, carInfo);
                //                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                    showInfo.REASON = "";
                //                    showInfo.CARNO = carInfo.CARS_NO;
                //                    showInfo.CARINOUTENABLE = "允许通行";
                //                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                    showInfo.CARINOUTTIME = DateTime.Now;
                //                    SetShonInfoMsg("1", showInfo);
                //                }
                //                else
                //                {
                //                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                //                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                    GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                //                    CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                //                    exceptionInfo2.CarNo = carInfo.CARS_NO;
                //                    exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                //                    exceptionInfo2.Reason = carInfo.CARS_NO + "本门岗没有授权";
                //                    SetException(exceptionInfo2);

                //                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                    showInfo.REASON = "没有授权";
                //                    showInfo.CARNO = carInfo.CARS_NO;
                //                    showInfo.CARINOUTENABLE = "禁止通行";
                //                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                    showInfo.CARINOUTTIME = DateTime.Now;
                //                    SetShonInfoMsg("1", showInfo);
                //                }
                //            }
                //        }
                //    }
                //    if(AuthorizationMian.BUSSINESSTYPE == 1) // 销售业务
                //    {
                //        switch (data.billStatus)//0、未计量1、开始计量2、完成计量3、作废
                //        {
                //            // 副产品  物料
                //            case 0:
                //                {
                //                    if (DoorInfo.PAST_NAME == "九号门")
                //                    {
                //                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":业务没有开始禁止出厂" + DateTime.Now.ToString();
                //                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                //                        exceptionInfo3.CarNo = carInfo.CARS_NO;
                //                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                //                        exceptionInfo3.Reason = carInfo.CARS_NO + "业务没有开始禁止出厂";
                //                        SetException(exceptionInfo3);

                //                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                        showInfo.REASON = "业务没有开始";
                //                        showInfo.CARNO = carInfo.CARS_NO;
                //                        showInfo.CARINOUTENABLE = "禁止通行";
                //                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                        showInfo.CARINOUTTIME = DateTime.Now;
                //                        SetShonInfoMsg("1", showInfo);
                //                        return;
                //                    }
                //                    else
                //                    {
                //                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                        if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                //                        {
                //                            var imgRst = CaptureInPhoto("1");
                //                            OpenDoor("1", carInfo.CARS_NO);
                //                            ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                //                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                            showInfo.REASON = "";
                //                            showInfo.CARNO = carInfo.CARS_NO;
                //                            showInfo.CARINOUTENABLE = "允许通行";
                //                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                            showInfo.CARINOUTTIME = DateTime.Now;
                //                            SetShonInfoMsg("1", showInfo);
                //                        }
                //                        if (DoorInfo.PAST_NAME == "九号门")
                //                        {
                //                            ProcessDisableDoorAutrization(AuthorizationMian);
                //                        }
                //                    }
                //                    break;
                //                }
                //            case 1:
                //                {
                //                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                    GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":业务没有完成" + DateTime.Now.ToString();
                //                    CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                //                    exceptionInfo3.CarNo = carInfo.CARS_NO;
                //                    exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                //                    exceptionInfo3.Reason = carInfo.CARS_NO + "业务没有完成禁止出厂";
                //                    SetException(exceptionInfo3);

                //                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                    showInfo.REASON = "业务没有完成";
                //                    showInfo.CARNO = carInfo.CARS_NO;
                //                    showInfo.CARINOUTENABLE = "禁止通行";
                //                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                    showInfo.CARINOUTTIME = DateTime.Now;
                //                    SetShonInfoMsg("1", showInfo);
                //                    break;
                //                }
                //            case 2:
                //                {
                //                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                    if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                //                    {
                //                        var imgRst = CaptureInPhoto("1");
                //                        OpenDoor("1", carInfo.CARS_NO);
                //                        ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);


                //                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                        showInfo.REASON = "";
                //                        showInfo.CARNO = carInfo.CARS_NO;
                //                        showInfo.CARINOUTENABLE = "允许通行";
                //                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                        showInfo.CARINOUTTIME = DateTime.Now;
                //                        SetShonInfoMsg("1", showInfo);

                //                    }
                //                    DRIVER_MSG_POOL msgInfo = new DRIVER_MSG_POOL();
                //                    msgInfo.CAR_NO = carInfo.CARS_NO;
                //                    msgInfo.CREATEUSERID = "超级管理员";
                //                    msgInfo.DATA_TYPE = 0;
                //                    msgInfo.MSG_BODY = "此次业务已完成！";
                //                    msgInfo.STATUS = 0;
                //                    msgInfo.UPDATEUSERID = "超级管理员";
                //                    msgPoolService.Affairs_Insert(msgInfo);
                //                    CAR_DISPATCH_ORIGINAL retDispatch = origialService.Affairs_QueryForObjectByCarNo(carInfo.CARS_NO);
                //                    if (retDispatch == null)
                //                    {
                //                        if (DoorInfo.PAST_NAME == "九号门")
                //                        {
                //                            ProcessDisableDoorAutrization(AuthorizationMian);
                //                        }
                //                    }
                //                    break;
                //                }
                //            case 3:
                //                {
                //                    if (!string.IsNullOrEmpty(data.materialNo) && data.materialNo.Length > 2 && data.materialNo.Substring(0, 2) == "02")
                //                    {
                //                        // 销售的副产品
                //                        // 如果 生成的计划的 有未完成的历史记录
                //                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":副产品计量业务已作废禁止出厂" + DateTime.Now.ToString();
                //                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                //                        exceptionInfo3.CarNo = carInfo.CARS_NO;
                //                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                //                        exceptionInfo3.Reason = carInfo.CARS_NO + "副产品计量业务作废禁止出厂";
                //                        SetException(exceptionInfo3);

                //                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                        showInfo.REASON = "副产品计量业务已作废禁止出厂";
                //                        showInfo.CARNO = carInfo.CARS_NO;
                //                        showInfo.CARINOUTENABLE = "禁止通行";
                //                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                        showInfo.CARINOUTTIME = DateTime.Now;
                //                        SetShonInfoMsg("1", showInfo);

                //                    }
                //                    else
                //                    {
                //                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                //                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                        if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                //                        {
                //                            if (DoorInfo.PAST_NAME == "九号门")
                //                            {

                //                                var imgRst = CaptureInPhoto("1");
                //                                //Thread.Sleep(3000);
                //                                OpenDoor("1", carInfo.CARS_NO);
                //                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                //                            }
                //                            else
                //                            {
                //                                var imgRst = CaptureInPhoto("1");
                //                                OpenDoor("1", carInfo.CARS_NO);
                //                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);
                //                            }
                //                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                            showInfo.REASON = " ";
                //                            showInfo.CARNO = carInfo.CARS_NO;
                //                            showInfo.CARINOUTENABLE = "允许通行";
                //                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                            showInfo.CARINOUTTIME = DateTime.Now;
                //                            SetShonInfoMsg("1", showInfo);
                //                        }
                //                        if (DoorInfo.PAST_NAME == "九号门")
                //                        {
                //                            ProcessDisableDoorAutrization(AuthorizationMian);
                //                        }
                //                    }
                //                    break;
                //                }
                //        }
                //    }
                //    else
                //    {
                //        #region 原逻辑
                //        GolCom.carOutResult.carPlateNo = carNo;
                //        GolCom.carOutResult.carPlateColor = carNo;
                //        if (CheckOutRecordForSecondRec(carNo))
                //        {
                //            AuthContition contition2 = new AuthContition();
                //            contition2.CarNo = carNo;
                //            contition2.PastId = DoorInfo.ID;
                //            contition2.MainId = AuthorizationMian.ID;
                //            IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                //            if (details2 != null && details2.Count > 0)
                //            {
                //                var imgRst = CaptureInPhoto("1");//抓拍照片
                //                OpenDoor("1", carNo);//开道闸

                //                ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null, carInfo);
                //                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                showInfo.REASON = "";
                //                showInfo.CARNO = carInfo.CARS_NO;
                //                showInfo.CARINOUTENABLE = "允许通行";
                //                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                showInfo.CARINOUTTIME = DateTime.Now;
                //                SetShonInfoMsg("1", showInfo);
                //            }
                //            else
                //            {
                //                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                //                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                //                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                //                CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                //                exceptionInfo2.CarNo = carInfo.CARS_NO;
                //                exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                //                exceptionInfo2.Reason = carInfo.CARS_NO + "本门岗没有授权";
                //                SetException(exceptionInfo2);

                //                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //                showInfo.REASON = "没有授权";
                //                showInfo.CARNO = carInfo.CARS_NO;
                //                showInfo.CARINOUTENABLE = "禁止通行";
                //                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //                showInfo.CARINOUTTIME = DateTime.Now;
                //                SetShonInfoMsg("1", showInfo);
                //            }
                //        }


                //    }
                //}
                //        #endregion
                #region 原逻辑
                GolCom.carOutResult.carPlateNo = carNo;
                GolCom.carOutResult.carPlateColor = carNo;
                if (CheckOutRecordForSecondRec(carNo))
                {
                    AuthContition contition2 = new AuthContition();
                    contition2.CarNo = carNo;
                    contition2.PastId = DoorInfo.ID;
                    contition2.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                    if (details2 != null && details2.Count > 0)
                    {
                        var imgRst = CaptureInPhoto("1");//抓拍照片
                        OpenDoor("1", carNo);//开道闸

                        ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null, carInfo);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                    else
                    {
                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                        exceptionInfo2.CarNo = carInfo.CARS_NO;
                        exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                        exceptionInfo2.Reason = carInfo.CARS_NO + "本门岗没有授权";
                        SetException(exceptionInfo2);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "没有授权";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                }
                #endregion

            }
            else
            {

                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                exceptionInfo2.CarNo = carInfo.CARS_NO;
                exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                exceptionInfo2.Reason = carInfo.CARS_NO + "本门岗没有授权";
                SetException(exceptionInfo2);

                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权";
                showInfo.CARNO = carInfo.CARS_NO;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("1", showInfo);
                //}

                //}
            }
        }

        private void ProcessForOutCN(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string carNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            if (AuthorizationMian != null)
            {
                AuthContition contition2 = new AuthContition();
                contition2.CarNo = carNo;
                contition2.PastId = DoorInfo.ID;
                contition2.MainId = AuthorizationMian.ID;
                IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                if (details2 != null && details2.Count > 0)
                {
                    var dataPond = GetWgtInfo(carInfo.CARS_NO);
                    GolCom.carOutResult.carPlateNo = carNo;
                    GolCom.carOutResult.carPlateColor = carNo;
                    if (CheckOutRecordForSecondRec(carNo))
                    {
                        var imgRst = CaptureInPhoto("1");
                        OpenDoor("1", carNo);
                        ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                }
                else
                {
                    GolCom.carOutResult.carPlateNo = carNo + "没有授权";
                    GolCom.carOutResult.carPlateColor = carNo;
                    GolCom.carOutResult.carAppendInfo = carNo + ":没有授权禁止出厂" + DateTime.Now.ToString();
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权禁止出厂";
                    showInfo.CARNO = carNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = carNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                    exceptionInfo.Reason = carNo + "没有授权禁止出厂";
                    SetException(exceptionInfo);
                }

            }
            else
            {
                GolCom.carOutResult.carPlateNo = carNo + "没有授权";
                GolCom.carOutResult.carPlateColor = carNo;
                GolCom.carOutResult.carAppendInfo = carNo + ":没有授权禁止出厂" + DateTime.Now.ToString();
                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权禁止出厂";
                showInfo.CARNO = carNo;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = "";
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("1", showInfo);
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = carNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                exceptionInfo.Reason = carNo + "没有授权禁止出厂";
                SetException(exceptionInfo);

                //GolCom.carOutResult.carPlateNo = carNo;
                //GolCom.carOutResult.carPlateColor = carNo;               
                //if (CheckOutRecordForSecondRec(carNo))
                //{
                //    OpenDoor( "1", carNo);
                //     var imgRst = CaptureInPhoto("1");
                //    ProcessRecordForOutCarBaseMessage(carInfo, AreaInfo, DoorInfo, carNo, carColor, imgRst);

                //    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                //    showInfo.REASON = "";
                //    showInfo.CARNO = carInfo.CARS_NO;
                //    showInfo.CARINOUTENABLE = "允许通行";
                //    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                //    showInfo.CARINOUTTIME = DateTime.Now;
                //    SetShonInfoMsg("1", showInfo);
                //}
            }
        }

        private void ProcessForOutFK(CAR_BASE_MANAGE carInfo, string carColor)
        {
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carInfo.CARS_NO);
            if (AuthorizationMian != null && AuthorizationMian.AUTHORIZATIONENDTIME > DateTime.Now)
            {
                AuthContition contition = new AuthContition();
                contition.CarNo = carInfo.CARS_NO;
                contition.PastId = DoorInfo.ID;
                contition.MainId = AuthorizationMian.ID;
                IList<CAR_AUTHORIZATION_DETAIL> details = DETAIL_Service.Affairs_QueryForObjectByContiton(contition);
                if (details != null && details.Count > 0)
                {
                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;

                    if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                    {
                        OpenDoor("1", carInfo.CARS_NO);
                        // List<string> imgUrl = CaptureInPhoto(capuureInfo);
                        //ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgUrl, out LedMessage);
                        ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, null, null, carInfo);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                }
                else
                {
                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                    GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                    exceptionInfo2.CarNo = carInfo.CARS_NO;
                    exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                    exceptionInfo2.Reason = carInfo.CARS_NO + "本门岗没有授权";
                    SetException(exceptionInfo2);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权";
                    showInfo.CARNO = carInfo.CARS_NO;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                }
            }
            else
            {
                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO + "没有授权";
                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":没有授权禁止出厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = carInfo.CARS_NO;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                exceptionInfo.Reason = carInfo.CARS_NO + "访客车辆没有授权或授权已过期";
                SetException(exceptionInfo);

                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权";
                showInfo.CARNO = carInfo.CARS_NO;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("1", showInfo);
            }
        }

        /// <summary>
        /// 货车出厂逻辑
        /// </summary>
        /// <param name="carInfo"></param>
        /// <param name="carColor"></param>
        private void ProcessForOutNewHC(CAR_BASE_MANAGE carInfo, string carColor)
        {
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryTopForObjectByCarNo(carInfo.CARS_NO);
            if (AuthorizationMian != null)
            {

                // 先获取 车辆过磅信息
                var dataPond = GetHCWgtInfo(carInfo.CARS_NO);

                if (AuthorizationMian.AUTHORIZAITONTYPE == 0)
                {
                    var data = CheckBusinessType(carInfo.CARS_NO);

                    if (AuthorizationMian.BUSSINESSTYPE == 0)
                    {
                        //  无论哪个门岗都需要查看 是否完成计量后出厂
                        if (DoorInfo.PAST_NAME == "九号门" || (DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                        {
                            if (data == null || data?.billStatus == null || data?.billStatus == 0 || data?.billStatus == 1)
                            {
                                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":业务没有完成" + DateTime.Now.ToString();
                                CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                                exceptionInfo2.CarNo = carInfo.CARS_NO;
                                exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                                exceptionInfo2.Reason = carInfo.CARS_NO + "业务没有完成禁止出厂";
                                SetException(exceptionInfo2);

                                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                showInfo.REASON = "业务没有完成";
                                showInfo.CARNO = carInfo.CARS_NO;
                                showInfo.CARINOUTENABLE = "禁止通行";
                                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                showInfo.CARINOUTTIME = DateTime.Now;
                                SetShonInfoMsg("1", showInfo);
                                return;
                            }
                            GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                            GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                            if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                            {
                                var imgRst = CaptureInPhoto("1");
                                OpenDoor("1", carInfo.CARS_NO);
                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                showInfo.REASON = "";
                                showInfo.CARNO = carInfo.CARS_NO;
                                showInfo.CARINOUTENABLE = "允许通行";
                                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                showInfo.CARINOUTTIME = DateTime.Now;
                                SetShonInfoMsg("1", showInfo);
                            }
                            ProcessDisableDoorAutrization(AuthorizationMian);
                        }
                        else
                        {
                            // 判断 如果时 废钢采购，其他门岗也不让出
                            if (data.materialNo == "0701000001") // 废钢采购的物料编号
                            {
                                if (data.billStatus == 1)
                                {
                                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                    GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":废钢业务没有完成" + DateTime.Now.ToString();
                                    CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                                    exceptionInfo2.CarNo = carInfo.CARS_NO;
                                    exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                                    exceptionInfo2.Reason = carInfo.CARS_NO + "废钢业务没有完成禁止出厂";
                                    SetException(exceptionInfo2);

                                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                    showInfo.REASON = "废钢业务没有完成";
                                    showInfo.CARNO = carInfo.CARS_NO;
                                    showInfo.CARINOUTENABLE = "禁止通行";
                                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                    showInfo.CARINOUTTIME = DateTime.Now;
                                    SetShonInfoMsg("1", showInfo);
                                    return;
                                }
                            }
                            GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                            GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                            if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                            {
                                var imgRst = CaptureInPhoto("1");
                                OpenDoor("1", carInfo.CARS_NO);
                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                showInfo.REASON = "";
                                showInfo.CARNO = carInfo.CARS_NO;
                                showInfo.CARINOUTENABLE = "允许通行";
                                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                showInfo.CARINOUTTIME = DateTime.Now;
                                SetShonInfoMsg("1", showInfo);
                            }
                        }
                    }
                    if (AuthorizationMian.BUSSINESSTYPE == 1) // 销售业务
                    {
                        switch (data.billStatus)//0、未计量1、开始计量2、完成计量3、作废
                        {
                            // 副产品  物料
                            case 0:
                                {
                                    if (DoorInfo.PAST_NAME == "九号门"||(DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                                    {
                                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":副产品业务没有开始禁止出厂" + DateTime.Now.ToString();
                                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                                        exceptionInfo3.CarNo = carInfo.CARS_NO;
                                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                                        exceptionInfo3.Reason = carInfo.CARS_NO + "副产品业务没有开始禁止出厂";
                                        SetException(exceptionInfo3);

                                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                        showInfo.REASON = "副产品业务没有开始";
                                        showInfo.CARNO = carInfo.CARS_NO;
                                        showInfo.CARINOUTENABLE = "禁止通行";
                                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                        showInfo.CARINOUTTIME = DateTime.Now;
                                        SetShonInfoMsg("1", showInfo);
                                        return;
                                    }
                                    if (!string.IsNullOrEmpty(data.materialNo) && data.materialNo.Length > 2 && data.materialNo.Substring(0, 2) == "02")
                                    {
                                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":副产品业务没有开始禁止出厂" + DateTime.Now.ToString();
                                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                                        exceptionInfo3.CarNo = carInfo.CARS_NO;
                                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                                        exceptionInfo3.Reason = carInfo.CARS_NO + "副产品业务没有开始禁止出厂";
                                        SetException(exceptionInfo3);

                                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                        showInfo.REASON = "副产品业务没有开始";
                                        showInfo.CARNO = carInfo.CARS_NO;
                                        showInfo.CARINOUTENABLE = "禁止通行";
                                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                        showInfo.CARINOUTTIME = DateTime.Now;
                                        SetShonInfoMsg("1", showInfo);
                                    }
                                    else
                                    {
                                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                        if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                                        {
                                            var imgRst = CaptureInPhoto("1");
                                            OpenDoor("1", carInfo.CARS_NO);
                                            ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                            showInfo.REASON = "";
                                            showInfo.CARNO = carInfo.CARS_NO;
                                            showInfo.CARINOUTENABLE = "允许通行";
                                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                            showInfo.CARINOUTTIME = DateTime.Now;
                                            SetShonInfoMsg("1", showInfo);
                                        }
                                        if (DoorInfo.PAST_NAME == "九号门" || (DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                                        {
                                            ProcessDisableDoorAutrization(AuthorizationMian);
                                        }
                                    }
                                    break;
                                }
                            case 1:
                                {
                                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                    GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":业务没有完成" + DateTime.Now.ToString();
                                    CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                                    exceptionInfo3.CarNo = carInfo.CARS_NO;
                                    exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                                    exceptionInfo3.Reason = carInfo.CARS_NO + "业务没有完成禁止出厂";
                                    SetException(exceptionInfo3);

                                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                    showInfo.REASON = "业务没有完成";
                                    showInfo.CARNO = carInfo.CARS_NO;
                                    showInfo.CARINOUTENABLE = "禁止通行";
                                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                    showInfo.CARINOUTTIME = DateTime.Now;
                                    SetShonInfoMsg("1", showInfo);
                                    break;
                                }
                            case 2:
                                {
                                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                    if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                                    {
                                        var imgRst = CaptureInPhoto("1");
                                        OpenDoor("1", carInfo.CARS_NO);
                                        ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);


                                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                        showInfo.REASON = "";
                                        showInfo.CARNO = carInfo.CARS_NO;
                                        showInfo.CARINOUTENABLE = "允许通行";
                                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                        showInfo.CARINOUTTIME = DateTime.Now;
                                        SetShonInfoMsg("1", showInfo);

                                    }
                                    DRIVER_MSG_POOL msgInfo = new DRIVER_MSG_POOL();
                                    msgInfo.CAR_NO = carInfo.CARS_NO;
                                    msgInfo.CREATEUSERID = "超级管理员";
                                    msgInfo.DATA_TYPE = 0;
                                    msgInfo.MSG_BODY = "此次业务已完成！";
                                    msgInfo.STATUS = 0;
                                    msgInfo.UPDATEUSERID = "超级管理员";
                                    msgPoolService.Affairs_Insert(msgInfo);
                                    CAR_DISPATCH_ORIGINAL retDispatch = origialService.Affairs_QueryForObjectByCarNo(carInfo.CARS_NO);
                                    if (retDispatch == null)
                                    {
                                        if (DoorInfo.PAST_NAME == "九号门" || (DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                                        {
                                            ProcessDisableDoorAutrization(AuthorizationMian);
                                        }
                                    }
                                    break;
                                }
                            case 3:
                                {
                                    if (!string.IsNullOrEmpty(data.materialNo) && data.materialNo.Length > 2 && data.materialNo.Substring(0, 2) == "02")
                                    {
                                        // 销售的副产品
                                        // 如果 生成的计划的 有未完成的历史记录
                                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                        GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":副产品计量业务已作废禁止出厂" + DateTime.Now.ToString();
                                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                                        exceptionInfo3.CarNo = carInfo.CARS_NO;
                                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "出口";
                                        exceptionInfo3.Reason = carInfo.CARS_NO + "副产品计量业务作废禁止出厂";
                                        SetException(exceptionInfo3);

                                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                        showInfo.REASON = "副产品计量业务已作废禁止出厂";
                                        showInfo.CARNO = carInfo.CARS_NO;
                                        showInfo.CARINOUTENABLE = "禁止通行";
                                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                        showInfo.CARINOUTTIME = DateTime.Now;
                                        SetShonInfoMsg("1", showInfo);

                                    }
                                    else
                                    {
                                        GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                                        GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                                        if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                                        {
                                            if (DoorInfo.PAST_NAME == "九号门" || (DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                                            {

                                                var imgRst = CaptureInPhoto("1");
                                                //Thread.Sleep(3000);
                                                OpenDoor("1", carInfo.CARS_NO);
                                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);

                                            }
                                            else
                                            {
                                                var imgRst = CaptureInPhoto("1");
                                                OpenDoor("1", carInfo.CARS_NO);
                                                ProcessRecordHcForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataPond, carInfo);
                                            }




                                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                            showInfo.REASON = " ";
                                            showInfo.CARNO = carInfo.CARS_NO;
                                            showInfo.CARINOUTENABLE = "允许通行";
                                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                            showInfo.CARINOUTTIME = DateTime.Now;
                                            SetShonInfoMsg("1", showInfo);
                                        }
                                        if (DoorInfo.PAST_NAME == "九号门" || (DoorInfo.PAST_NAME == "八号门" && IsExactlyThreeGates(AuthorizationMian.PASTAUTHORIZATION)))
                                        {
                                            ProcessDisableDoorAutrization(AuthorizationMian);
                                        }
                                    }
                                    break;
                                }
                        }
                    }
                }
                else // 货车长期权限，非计量业务 不需要获取重量等数据
                {
                    GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                    GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                    if (CheckOutRecordForSecondRec(carInfo.CARS_NO))
                    {
                        if (DoorInfo.PAST_NAME == "九号门")
                        {
                            var imgRst = CaptureInPhoto("1");
                            OpenDoor("1", carInfo.CARS_NO);
                            ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null, carInfo);
                        }
                        else
                        {
                            var imgRst = CaptureInPhoto("1");
                            OpenDoor("1", carInfo.CARS_NO);
                            ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null, carInfo);
                        }
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = " ";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                    if (DateTime.Now > AuthorizationMian.AUTHORIZATIONENDTIME)
                    {
                        ProcessDisableDoorAutrization(AuthorizationMian);
                    }
                }
            }
            else
            {
                GolCom.carOutResult.carPlateNo = carInfo.CARS_NO;
                GolCom.carOutResult.carPlateColor = carInfo.CARS_NO;
                GolCom.carOutResult.carAppendInfo = carInfo.CARS_NO + ":没有授权禁止出厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = carInfo.CARS_NO;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                exceptionInfo.Reason = carInfo.CARS_NO + "没有授权禁止出厂";
                SetException(exceptionInfo);

                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权禁止出厂";
                showInfo.CARNO = carInfo.CARS_NO;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("1", showInfo);
            }
        }

        private void ProcessDisableDoorAutrization(CAR_AUTHORIZATION_MAIN authorizationMian)
        {
            authorizationMian.AUTHORIZATIONSTATUS = 2;
            authorizationMian.UPDATETIME = DateTime.Now.AddMinutes(5);
            object rs = AUTHORIZATION_MAIN_Service.Affairs_Update(authorizationMian);
        }

        private void ProcessForOutJC(CAR_BASE_MANAGE carInfo, string carColor)
        {
            log.Info($"{carInfo.CARS_NO} 车牌是轿车 out，时间 {DateTime.Now}");
            var hourInt = System.DateTime.Now.Hour;
            if (DoorInfo.PAST_NAME.Contains("五号门"))
            {
                string CarNo = carInfo.CARS_NO;
                CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
                if (AuthorizationMian != null)
                {
                    OpenDoor("1", CarNo);
                    ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, null, null, carInfo);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "允许通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                    GolCom.carOutResult.carPlateNo = CarNo;
                    GolCom.carOutResult.carPlateColor = CarNo;
                }
                else
                {
                    GolCom.carOutResult.carPlateNo = CarNo + "没有授权";
                    GolCom.carOutResult.carPlateColor = CarNo;
                    GolCom.carOutResult.carAppendInfo = CarNo + ":没有授权禁止出厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                    exceptionInfo.Reason = CarNo + "出口车辆没有授权";
                    SetException(exceptionInfo);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                }
            }
            else
            {
                string CarNo = carInfo.CARS_NO;
                CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
                if (AuthorizationMian != null)
                {
                    AuthContition contition = new AuthContition();
                    contition.CarNo = CarNo;
                    contition.PastId = DoorInfo.ID;
                    contition.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details = DETAIL_Service.Affairs_QueryForObjectByContiton(contition);
                    if (details != null && details.Count > 0)
                    {
                        GolCom.carOutResult.carPlateNo = CarNo;
                        GolCom.carOutResult.carPlateColor = CarNo;
                        if (CheckOutRecordForSecondRec(CarNo))
                        {
                            OpenDoor("1", CarNo);
                            // List<string> imgUrl = CaptureInPhoto(capuureInfo);
                            //ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgUrl, out LedMessage);
                            ProcessRecordForOut(AuthorizationMian, AreaInfo, DoorInfo, carColor, null, null, carInfo);


                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                            showInfo.REASON = "";
                            showInfo.CARNO = CarNo;
                            showInfo.CARINOUTENABLE = "允许通行";
                            showInfo.CAREMMISION = "";
                            showInfo.CARINOUTTIME = DateTime.Now;
                            SetShonInfoMsg("1", showInfo);
                        }
                    }
                    else
                    {
                        GolCom.carOutResult.carPlateNo = CarNo + "没有授权";
                        GolCom.carOutResult.carPlateColor = CarNo;
                        GolCom.carOutResult.carAppendInfo = CarNo + ":本门岗没有授权禁止出厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                        exceptionInfo2.CarNo = CarNo;
                        exceptionInfo2.Channel = DoorInfo.PAST_NAME + "出口";
                        exceptionInfo2.Reason = CarNo + "本门岗没有授权";
                        SetException(exceptionInfo2);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "没有授权";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = "";
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("1", showInfo);
                    }
                }
                else
                {
                    GolCom.carOutResult.carPlateNo = CarNo + "没有授权";
                    GolCom.carOutResult.carPlateColor = CarNo;
                    GolCom.carOutResult.carAppendInfo = CarNo + ":没有授权禁止出厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "出口";
                    exceptionInfo.Reason = CarNo + "出口车辆没有授权";
                    SetException(exceptionInfo);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("1", showInfo);
                }
            }

        }


        //车辆进厂识别与处理
        private async void ProcessInCarNo(string CarNo, string CarColor)
        {
            string Dir = "D:\\抓拍图片";
            CarBaseQueryCondition condition = new CarBaseQueryCondition();
            condition.carNo = CarNo;
            if (CarNo.Length == 7)
            {
                condition.carColor = (CarColor == "蓝" ? "1" : "2");
            }
            else
            {
                condition.carColor = "";
            }
            CAR_BASE_MANAGE CarInfo = CarBase_Service.Affairs_QueryByCondition(condition);
            if (CarInfo == null)
            {
                CarInfo = CarBase_Service.Affairs_QueryByCondition_S(condition);
            }
            if (CheckBlackCar(CarNo))
            {
                if (CarInfo != null)
                {
                    switch (CarInfo.TYPE_OF)
                    {
                        case "J":
                            await Task.Run(() => ProcessForInJC(CarInfo, CarColor));
                            break;
                        case "H":
                            //货车进厂
                            await Task.Run(() => ProcessForNewInHC(CarInfo, CarColor));
                            break;
                        case "F":
                            await Task.Run(() => ProcessForInFK(CarInfo, CarColor));
                            break;
                        case "FD":
                            await Task.Run(() => ProcessForInFD(CarInfo, CarColor));
                            break;
                        case "CN":
                            await Task.Run(() => ProcessForInCN(CarInfo, CarColor));
                            break;
                        case "GC":
                            await Task.Run(() => ProcessForInGC(CarInfo, CarColor));
                            break;
                    }
                }
                else
                {
                    GolCom.carInResult.carPlateNo = CarNo + "没有注册";
                    GolCom.carInResult.carPlateColor = CarNo;
                    GolCom.carInResult.carAppendInfo = CarNo + ":没有注册审核，禁止入厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo.Reason = CarNo + "入厂车辆没有注册审核";
                    SetException(exceptionInfo);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有注册审核";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
                try
                {
                    Deletefilelist(Dir);

                }
                catch (Exception ex)
                {
                    log.Error(CarNo + "处理异常"+$"程序异常:\nException:{ex}\nStackTrace:{ex.StackTrace}");

                }
            }
            else
            {
                GolCom.carInResult.carPlateNo = CarNo + "黑名单";
                GolCom.carInResult.carPlateColor = CarNo;
                GolCom.carInResult.carAppendInfo = CarNo + ":黑名单车辆禁止入厂" + DateTime.Now.ToString();
                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "黑名单车辆";
                showInfo.CARNO = CarNo;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = "";
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("0", showInfo);
            }
        }


        private void ProcessForInCN(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string carNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            if (AuthorizationMian != null)
            {
                var dataInfo = CheckBusinessType(carNo);
                GolCom.carInResult.carPlateNo = carNo;
                GolCom.carInResult.carPlateColor = carColor;
                if (CheckInRecordForSecondRec(carNo))
                {
                    AuthContition contition2 = new AuthContition();
                    contition2.CarNo = carNo;
                    contition2.PastId = DoorInfo.ID;
                    contition2.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                    if (details2 != null && details2.Count > 0)
                    {
                        var imgRst = new List<ImageInfo>();
                        imgRst = CaptureInPhoto("0");
                        OpenDoor("0", carNo);

                        ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, dataInfo, true);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                    else
                    {
                        GolCom.carInResult.carPlateNo = carNo;
                        GolCom.carInResult.carPlateColor = carNo;
                        GolCom.carInResult.carAppendInfo = carNo + "没有授权禁止入厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo5 = new CM_CarExceptionInfo();
                        exceptionInfo5.CarNo = carNo;
                        exceptionInfo5.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo5.Reason = carNo + "没有授权禁止入厂";
                        SetException(exceptionInfo5);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "没有授权禁止入厂";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                }
            }
            else
            {
                GolCom.carInResult.carPlateNo = carNo;
                GolCom.carInResult.carPlateColor = carNo;
                GolCom.carInResult.carAppendInfo = carNo + "没有授权禁止入厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo5 = new CM_CarExceptionInfo();
                exceptionInfo5.CarNo = carNo;
                exceptionInfo5.Channel = DoorInfo.PAST_NAME + "入口";
                exceptionInfo5.Reason = carNo + "没有授权禁止入厂";
                SetException(exceptionInfo5);
                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权禁止入厂";
                showInfo.CARNO = carInfo.CARS_NO;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("0", showInfo);
            }
        }

        private void ProcessForInGC(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string carNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            if (AuthorizationMian != null)
            {
                if (DateTime.Now > AuthorizationMian.AUTHORIZATIONENDTIME)
                {
                    GolCom.carInResult.carPlateNo = carNo + "车辆授权已过期";
                    GolCom.carInResult.carPlateColor = carNo;
                    GolCom.carInResult.carAppendInfo = carNo + ":车辆授权已过期" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = carNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo.Reason = carNo + "车辆授权已过期";
                    SetException(exceptionInfo);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "";
                    showInfo.CARNO = carInfo.CARS_NO;
                    showInfo.CARINOUTENABLE = "允许通行";
                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
                else
                {
                    GolCom.carInResult.carPlateNo = carNo;
                    GolCom.carInResult.carPlateColor = carNo;
                    if (CheckInRecordForSecondRec(carNo))
                    {
                        AuthContition contition2 = new AuthContition();
                        contition2.CarNo = carNo;
                        contition2.PastId = DoorInfo.ID;
                        contition2.MainId = AuthorizationMian.ID;
                        IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                        if (details2 != null && details2.Count > 0)
                        {
                            var imgRst = CaptureInPhoto("0");
                            OpenDoor("0", carNo);
                            ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null);
                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                            showInfo.REASON = "";
                            showInfo.CARNO = carInfo.CARS_NO;
                            showInfo.CARINOUTENABLE = "允许通行";
                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                            showInfo.CARINOUTTIME = DateTime.Now;
                            SetShonInfoMsg("0", showInfo);
                        }
                        else
                        {
                            GolCom.carInResult.carPlateNo = carNo + "没有授权";
                            GolCom.carInResult.carPlateColor = carNo;
                            GolCom.carInResult.carAppendInfo = carNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                            CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                            exceptionInfo.CarNo = carNo;
                            exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                            exceptionInfo.Reason = carNo + "车辆没有授权";
                            SetException(exceptionInfo);

                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                            showInfo.REASON = "车辆没有授权";
                            showInfo.CARNO = carInfo.CARS_NO;
                            showInfo.CARINOUTENABLE = "禁止通行";
                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                            showInfo.CARINOUTTIME = DateTime.Now;
                            SetShonInfoMsg("0", showInfo);
                        }
                    }
                }
            }
            else
            {

                GolCom.carInResult.carPlateNo = carNo + "没有授权";
                GolCom.carInResult.carPlateColor = carNo;
                GolCom.carInResult.carAppendInfo = carNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = carNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                exceptionInfo.Reason = carNo + "车辆没有授权";
                SetException(exceptionInfo);

                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "车辆没有授权";
                showInfo.CARNO = carInfo.CARS_NO;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("0", showInfo);
            }
        }


        private void ProcessForInFD(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string carNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(carNo);
            if (AuthorizationMian != null)
            {
                GolCom.carInResult.carPlateNo = carNo;
                GolCom.carInResult.carPlateColor = carNo;
                if (CheckInRecordForSecondRec(carNo))
                {
                    AuthContition contition2 = new AuthContition();
                    contition2.CarNo = carNo;
                    contition2.PastId = DoorInfo.ID;
                    contition2.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                    if (details2 != null && details2.Count > 0)
                    {
                        var imgRst = CaptureInPhoto("0");
                        OpenDoor("0", carNo);
                        ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, carColor, imgRst, null);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                    else
                    {
                        GolCom.carInResult.carPlateNo = carNo + "没有授权";
                        GolCom.carInResult.carPlateColor = carNo;
                        GolCom.carInResult.carAppendInfo = carNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                        exceptionInfo.CarNo = carNo;
                        exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo.Reason = carNo + "车辆没有授权";
                        SetException(exceptionInfo);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "车辆没有授权";
                        showInfo.CARNO = carInfo.CARS_NO;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                }
                else
                {
                    GolCom.carInResult.carPlateNo = carNo + "没有授权";
                    GolCom.carInResult.carPlateColor = carNo;
                    GolCom.carInResult.carAppendInfo = carNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = carNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo.Reason = carNo + "车辆没有授权";
                    SetException(exceptionInfo);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "车辆没有授权";
                    showInfo.CARNO = carInfo.CARS_NO;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
            }
            else
            {
                GolCom.carInResult.carPlateNo = carNo;
                GolCom.carInResult.carPlateColor = carNo;
                if (CheckOutRecordForSecondRec(carNo))
                {
                    var imgRst = CaptureInPhoto("0");
                    OpenDoor("0", carNo);
                    ProcessRecordForInCarBaseMessage(carInfo, AreaInfo, DoorInfo, carNo, carColor, imgRst);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "";
                    showInfo.CARNO = carInfo.CARS_NO;
                    showInfo.CARINOUTENABLE = "允许通行";
                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
            }
        }

        private void ProcessForInFK(CAR_BASE_MANAGE carInfo, string carColor)
        {
            string CarNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
            if (AuthorizationMian != null && AuthorizationMian.AUTHORIZATIONENDTIME > DateTime.Now)
            {
                AuthContition contition = new AuthContition();
                contition.CarNo = CarNo;
                contition.PastId = DoorInfo.ID;
                contition.MainId = AuthorizationMian.ID;
                IList<CAR_AUTHORIZATION_DETAIL> details = DETAIL_Service.Affairs_QueryForObjectByContiton(contition);
                if (details != null && details.Count > 0)
                {
                    GolCom.carInResult.carPlateNo = CarNo;
                    GolCom.carInResult.carPlateColor = CarNo;
                    if (CheckInRecordForSecondRec(CarNo))
                    {
                        OpenDoor("0", CarNo);
                        //var imgRst = CaptureInPhoto("0");                       
                        ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, carColor, null, null);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                }
                else
                {
                    GolCom.carInResult.carPlateNo = CarNo + "没有授权";
                    GolCom.carInResult.carPlateColor = CarNo;
                    GolCom.carInResult.carAppendInfo = CarNo + ":本门岗没有授权禁止入厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                    exceptionInfo2.CarNo = CarNo;
                    exceptionInfo2.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo2.Reason = CarNo + "入厂车辆本门岗没有授权";
                    SetException(exceptionInfo2);

                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "本门岗没有授权信息";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
            }
            else
            {
                GolCom.carInResult.carPlateNo = CarNo + "没有授权";
                GolCom.carInResult.carPlateColor = CarNo;
                GolCom.carInResult.carAppendInfo = CarNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = CarNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                exceptionInfo.Reason = CarNo + "访客车辆没有授权或授权已过期";
                SetException(exceptionInfo);


                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权";
                showInfo.CARNO = CarNo;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("0", showInfo);
            }
        }

        private void ProcessForNewInHC(CAR_BASE_MANAGE carInfo, string CarColor)
        {

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            log.Info($"HC逻辑处理开始计时，时间 {DateTime.Now}");

            string CarNo = carInfo.CARS_NO;
            CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
            if (AuthorizationMian != null)
            {
                if (DoorInfo.PAST_NAME != "八号门")
                {
                    if (carInfo.VEHICLE_EMISSIONS_SYSTEM != "国六" && carInfo.VEHICLE_EMISSIONS_SYSTEM != "新能源")
                    {
                        GolCom.carInResult.carPlateNo = CarNo;
                        GolCom.carInResult.carPlateColor = CarNo;
                        GolCom.carInResult.carAppendInfo = CarNo + "排放标准未达标，车辆排放标准为：" + carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        CM_CarExceptionInfo exceptionInfo5 = new CM_CarExceptionInfo();
                        exceptionInfo5.CarNo = CarNo;
                        exceptionInfo5.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo5.Reason = CarNo + "排放标准未达标，不允许入厂,排放标准为" + carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        SetException(exceptionInfo5);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "排放不达标";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);

                        return;
                    }
                }
                if (AuthorizationMian.AUTHORIZAITONTYPE == 0) // 临时权限，计量生成的权限
                {
                    var dataInfo = CheckBusinessType(CarNo);
                    AuthContition contition2 = new AuthContition();
                    contition2.CarNo = CarNo;
                    contition2.PastId = DoorInfo.ID;
                    contition2.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details2 = DETAIL_Service.Affairs_QueryForObjectByContiton(contition2);
                    if (details2.Count > 0)
                    {
                        GolCom.carInResult.carPlateNo = CarNo;
                        GolCom.carInResult.carPlateColor = CarNo;

                        if (CheckInRecordForSecondRec(CarNo))
                        {
                            var imgRst = new List<ImageInfo>();
                            imgRst = CaptureInPhoto("0");
                            OpenDoor("0", CarNo);

                            ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, CarColor, (List<ImageInfo>)imgRst, dataInfo);
                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                            showInfo.REASON = "";
                            showInfo.CARNO = CarNo;
                            showInfo.CARINOUTENABLE = "允许通行";
                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                            showInfo.CARINOUTTIME = DateTime.Now;
                            SetShonInfoMsg("0", showInfo);
                        }
                    }
                    else
                    {
                        GolCom.carInResult.carPlateNo = CarNo;
                        GolCom.carInResult.carPlateColor = CarNo;
                        GolCom.carInResult.carAppendInfo = CarNo + ":本门岗没有授权禁止入厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo4 = new CM_CarExceptionInfo();
                        exceptionInfo4.CarNo = CarNo;
                        exceptionInfo4.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo4.Reason = CarNo + "没有授权禁止入厂";
                        SetException(exceptionInfo4);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "本门岗没有授权";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }

                }
                else // 长期权限
                {
                    CarBusInfo busInfo = new CarBusInfo();
                    busInfo.materialNo = AuthorizationMian.METERIALNAME;
                    if (DateTime.Now > AuthorizationMian.AUTHORIZATIONENDTIME)
                    {
                        GolCom.carInResult.carPlateNo = CarNo;
                        GolCom.carInResult.carPlateColor = CarNo;
                        GolCom.carInResult.carAppendInfo = CarNo + ":临时授权已过期" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo3 = new CM_CarExceptionInfo();
                        exceptionInfo3.CarNo = CarNo;
                        exceptionInfo3.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo3.Reason = CarNo + "临时授权已过期";
                        SetException(exceptionInfo3);

                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "授权已过期";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                    else
                    {
                        AuthContition contition = new AuthContition();
                        contition.CarNo = CarNo;
                        contition.PastId = DoorInfo.ID;
                        contition.MainId = AuthorizationMian.ID;
                        IList<CAR_AUTHORIZATION_DETAIL> details = DETAIL_Service.Affairs_QueryForObjectByContiton(contition);
                        if (details.Count > 0)
                        {
                            GolCom.carInResult.carPlateNo = CarNo;
                            GolCom.carInResult.carPlateColor = CarNo;
                            if (CheckInRecordForSecondRec(CarNo))
                            {
                                var imgRst = new List<ImageInfo>();
                                if (DoorInfo.PAST_NAME == "九号门")
                                {
                                    imgRst = CaptureInPhoto("0");
                                    OpenDoor("0", CarNo);
                                }
                                else
                                {
                                    imgRst = CaptureInPhoto("0");
                                    OpenDoor("0", CarNo);
                                }
                                ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, CarColor, imgRst, busInfo);


                                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                                showInfo.REASON = "";
                                showInfo.CARNO = CarNo;
                                showInfo.CARINOUTENABLE = "允许通行";
                                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                                showInfo.CARINOUTTIME = DateTime.Now;
                                SetShonInfoMsg("0", showInfo);
                            }
                        }
                        else
                        {
                            GolCom.carInResult.carPlateNo = CarNo;
                            GolCom.carInResult.carPlateColor = CarNo;
                            GolCom.carInResult.carAppendInfo = CarNo + ":本门岗没有授权禁止入厂" + DateTime.Now.ToString();
                            CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                            exceptionInfo2.CarNo = CarNo;
                            exceptionInfo2.Channel = DoorInfo.PAST_NAME + "入口";
                            exceptionInfo2.Reason = CarNo + "没有授权禁止入厂";
                            SetException(exceptionInfo2);

                            DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                            showInfo.REASON = "本门岗没有授权";
                            showInfo.CARNO = CarNo;
                            showInfo.CARINOUTENABLE = "禁止通行";
                            showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                            showInfo.CARINOUTTIME = DateTime.Now;
                            SetShonInfoMsg("0", showInfo);
                        }
                    }
                }
            }
            else
            {
                GolCom.carInResult.carPlateNo = CarNo;
                GolCom.carInResult.carPlateColor = CarNo;
                GolCom.carInResult.carAppendInfo = CarNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = CarNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                exceptionInfo.Reason = CarNo + "没有授权禁止入厂";
                SetException(exceptionInfo);

                DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                showInfo.REASON = "没有授权信息";
                showInfo.CARNO = CarNo;
                showInfo.CARINOUTENABLE = "禁止通行";
                showInfo.CAREMMISION = carInfo.VEHICLE_EMISSIONS_SYSTEM;
                showInfo.CARINOUTTIME = DateTime.Now;
                SetShonInfoMsg("0", showInfo);
            }

            stopWatch.Stop();
            string temp3 = stopWatch.ElapsedMilliseconds.ToString();
            log.Info($"HC逻辑处理 车牌识别逻辑消耗 {temp3}，时间 {DateTime.Now}");
        }

        private void ProcessForInJC(CAR_BASE_MANAGE carInfo, string CarColor)
        {
            log.Info($"{carInfo.CARS_NO} 车牌是轿车 in，时间 {DateTime.Now}");
            if (DoorInfo.PAST_NAME.Contains("五号门"))
            {
                string CarNo = carInfo.CARS_NO;
                CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
                if (AuthorizationMian != null)
                {
                    OpenDoor("0", CarNo);
                    GolCom.carInResult.carPlateNo = CarNo;
                    GolCom.carInResult.carPlateColor = CarNo;
                    ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, CarColor, null, null);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "允许通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
                else
                {
                    GolCom.carInResult.carPlateNo = CarNo + "没有授权";
                    GolCom.carInResult.carPlateColor = CarNo;
                    GolCom.carInResult.carAppendInfo = CarNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo.Reason = CarNo + "入厂车辆没有授权";
                    SetException(exceptionInfo);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权信息";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
            }
            else
            {
                string CarNo = carInfo.CARS_NO;
                CAR_AUTHORIZATION_MAIN AuthorizationMian = AUTHORIZATION_MAIN_Service.Affairs_QueryForObjectByCarNo(CarNo);
                if (AuthorizationMian != null)
                {
                    AuthContition contition = new AuthContition();
                    contition.CarNo = CarNo;
                    contition.PastId = DoorInfo.ID;
                    contition.MainId = AuthorizationMian.ID;
                    IList<CAR_AUTHORIZATION_DETAIL> details = DETAIL_Service.Affairs_QueryForObjectByContiton(contition);
                    if (details != null && details.Count > 0)
                    {
                        OpenDoor("0", CarNo);
                        GolCom.carInResult.carPlateNo = CarNo;
                        GolCom.carInResult.carPlateColor = CarNo;
                        bool inFlag = CheckInRecordForSecondRec(CarNo);
                        if (!inFlag)
                        {
                            return;
                        }
                        //List<string> imgUrl = CaptureInPhoto(capuureInfo);
                        //ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, CarColor, imgUrl, out LedMessage);
                        ProcessRecordForIn(AuthorizationMian, AreaInfo, DoorInfo, CarColor, null, null);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "允许通行";
                        showInfo.CAREMMISION = "";
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                    else
                    {
                        GolCom.carInResult.carPlateNo = CarNo + "没有授权";
                        GolCom.carInResult.carPlateColor = CarNo;
                        GolCom.carInResult.carAppendInfo = CarNo + ":本门岗没有授权禁止入厂" + DateTime.Now.ToString();
                        CM_CarExceptionInfo exceptionInfo2 = new CM_CarExceptionInfo();
                        exceptionInfo2.CarNo = CarNo;
                        exceptionInfo2.Channel = DoorInfo.PAST_NAME + "入口";
                        exceptionInfo2.Reason = CarNo + "入厂车辆本门岗没有授权";
                        SetException(exceptionInfo2);
                        DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                        showInfo.REASON = "当门岗没有授权";
                        showInfo.CARNO = CarNo;
                        showInfo.CARINOUTENABLE = "禁止通行";
                        showInfo.CAREMMISION = "";
                        showInfo.CARINOUTTIME = DateTime.Now;
                        SetShonInfoMsg("0", showInfo);
                    }
                }
                else
                {
                    GolCom.carInResult.carPlateNo = CarNo + "没有授权";
                    GolCom.carInResult.carPlateColor = CarNo;
                    GolCom.carInResult.carAppendInfo = CarNo + ":没有授权禁止入厂" + DateTime.Now.ToString();
                    CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                    exceptionInfo.CarNo = CarNo;
                    exceptionInfo.Channel = DoorInfo.PAST_NAME + "入口";
                    exceptionInfo.Reason = CarNo + "入厂车辆没有授权";
                    SetException(exceptionInfo);
                    DOOR_SHOWINFO showInfo = new DOOR_SHOWINFO();
                    showInfo.REASON = "没有授权信息";
                    showInfo.CARNO = CarNo;
                    showInfo.CARINOUTENABLE = "禁止通行";
                    showInfo.CAREMMISION = "";
                    showInfo.CARINOUTTIME = DateTime.Now;
                    SetShonInfoMsg("0", showInfo);
                }
            }

        }

        private bool CheckBlackCar(string CarNo)
        {
            BLACK_LIST blackCar = blackService.Affairs_QueryByCarNO(CarNo);
            if (blackCar != null)
            {
                CM_CarExceptionInfo exceptionInfo = new CM_CarExceptionInfo();
                exceptionInfo.CarNo = CarNo;
                exceptionInfo.Channel = DoorInfo.PAST_NAME;
                exceptionInfo.Reason = CarNo + "黑名单车辆禁止出入厂";
                SetException(exceptionInfo);
                return false;
            }
            return true;
        }

        bool isInFirst = false;
        bool isOutFirst = false;
        public object lockIn = new object();

        public bool IsFishedMeasure(string CarNo)
        {
            bool Fished = false;
            PM_Bill_Cars item = Bill_Cars_Service.Affairs_QueryObjectByCarNo(CarNo);
            if (item == null)
            {
                return true;
            }
            if (item.BasicType == 2)
            {
                return true;
            }
            return false;
        }

        private void ProcessDisableAuthorization(CAR_AUTHORIZATION_MAIN authorizationMian, DOOR_BASE_MANAGE doorInfo)
        {
            CM_WZCarsInfo carsInfo = WZCarsInfo_Service.Affairs_QueryByCarNo(authorizationMian.AUTHORIZATIONCARNO);
            CM_WZCarsInfo carsInfo2 = WZCarsInfo_Service.Affairs_QueryByCarNoNew(authorizationMian.AUTHORIZATIONCARNO);
            PM_Bill_Cars bill_Cars = Bill_Cars_Service.Affairs_QueryObjectByCarNo(authorizationMian.AUTHORIZATIONCARNO);
            if (carsInfo != null)
            {
                if (doorInfo.PAST_NAME == "八号门" && bill_Cars == null && authorizationMian.AUTHORIZAITONTYPE == 0)
                {
                    authorizationMian.AUTHORIZATIONSTATUS = 2;
                    authorizationMian.UPDATETIME = DateTime.Now.AddMinutes(5.0);
                    object rs2 = AUTHORIZATION_MAIN_Service.Affairs_Update(authorizationMian);
                }
            }
            else
            {
                if (carsInfo2 != null || (!(doorInfo.PAST_NAME == "二号门") && !(doorInfo.PAST_NAME == "三号门") && !(doorInfo.PAST_NAME == "九号门") && !(doorInfo.PAST_NAME == "八号门")))
                {
                    return;
                }
                if (bill_Cars == null)
                {
                    if (authorizationMian.AUTHORIZAITONTYPE == 0)
                    {
                        authorizationMian.AUTHORIZATIONSTATUS = 2;
                        authorizationMian.UPDATETIME = DateTime.Now.AddMinutes(5.0);
                        object rs3 = AUTHORIZATION_MAIN_Service.Affairs_Update(authorizationMian);
                    }
                }
                else if (bill_Cars.FromDeptName == "副产品仓库" && bill_Cars.BillStatus == 0)
                {
                    authorizationMian.AUTHORIZATIONSTATUS = 2;
                    authorizationMian.UPDATETIME = DateTime.Now.AddMinutes(5.0);
                    object rs = AUTHORIZATION_MAIN_Service.Affairs_Update(authorizationMian);
                    CAR_AUTHORIZATION_MAIN _AUTHORIZATION_MAIN = new CAR_AUTHORIZATION_MAIN();
                    _AUTHORIZATION_MAIN.AUTHORIZAITONTYPE = 0;
                    _AUTHORIZATION_MAIN.AUTHORIZATIONCARNO = bill_Cars.CarsNo;
                    _AUTHORIZATION_MAIN.AUTHORIZATIONENDTIME = DateTime.Now.AddDays(2.0);
                    _AUTHORIZATION_MAIN.AUTHORIZATIONSTARTTIME = DateTime.Now;
                    _AUTHORIZATION_MAIN.AUTHORIZATIONNO = "H" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    _AUTHORIZATION_MAIN.AUTHORIZATIONSTATUS = 1;
                    if (bill_Cars.BillStatus == 1)
                    {
                        _AUTHORIZATION_MAIN.BUSSINESSTYPE = 0;
                    }
                    if (bill_Cars.BillStatus == 3)
                    {
                        _AUTHORIZATION_MAIN.BUSSINESSTYPE = 1;
                    }
                    _AUTHORIZATION_MAIN.BUSSINESSTYPE = 0;
                    _AUTHORIZATION_MAIN.CARTYPE = "重型半挂牵引车";
                    _AUTHORIZATION_MAIN.CREATEUSERID = "推送平台生成";
                    _AUTHORIZATION_MAIN.INOUTSTATUS = 0;
                    _AUTHORIZATION_MAIN.INTISACTIVE = 1;
                    _AUTHORIZATION_MAIN.INTISDELETE = 0;
                    _AUTHORIZATION_MAIN.METERIALNAME = "高炉水渣";
                    _AUTHORIZATION_MAIN.PASTAUTHORIZATION = "二号门|九号门|六号门|三号门|七号门|五号门|八号门";
                    _AUTHORIZATION_MAIN.REASONS = "进厂送/提货";
                    object Inrs = AUTHORIZATION_MAIN_Service.Affairs_Insert(_AUTHORIZATION_MAIN);
                }
            }
        }

        private void SetException(CM_CarExceptionInfo info)
        {
            ExceptionInfoService.Affairs_InsertEntity(info);
        }
        public  bool IsExactlyThreeGates(string input)
        {
            // 期望的门岗集合
            var expected = new HashSet<string> { "二号门", "八号门", "三号门" };

            // 按 '|' 分割，并去除每个部分的首尾空白（防止意外空格）
            var parts = input.Split('|')
                             .Select(p => p.Trim())
                             .ToArray();

            // 长度必须为3，避免重复或多余
            if (parts.Length != expected.Count)
                return false;

            // 将分割结果放入集合并比较
            var actual = new HashSet<string>(parts);
            return actual.SetEquals(expected);
        }

        public bool CheckOutRecordForSecondRec(string CarNo)
        {
            bool NeedInsert = false;
            CarQueryCondition condition = new CarQueryCondition();
            condition.DoorName = DoorInfo.PAST_NAME + "出口";
            DOOR_CARS_OUTRECORD outRecord = OUTRECORD_Service.Affairs_QueryTopByCondition(condition);
            double timeSpan = ((outRecord == null) ? 0.0 : (DateTime.Now - outRecord.OUT_TIME).TotalMinutes);
            if (outRecord == null)
            {
                NeedInsert = true;
            }
            else if (timeSpan < 5 && outRecord.CARS_NO == CarNo)
            {
                NeedInsert = false;
            }
            else
            {
                NeedInsert = true;
            }
            return NeedInsert;
            //return true;
        }
        /// <summary>
        /// 检查是否需要为指定车牌号插入第二条入场记录
        /// 主要用于防止同一车辆在短时间内重复录入
        /// </summary>
        /// <param name="CarNo">要检查的车牌号</param>
        /// <returns>
        /// true: 需要插入新记录
        /// false: 不需要插入新记录（短时间内同一车辆重复入场）
        /// </returns>
        public bool CheckInRecordForSecondRec(string CarNo)
        {
            bool NeedInsert = false; // 标记是否需要插入新记录

            // 构造通道名称（注释掉的代码显示了另一种可能的命名方式）
            //string channelName = DoorInfo.PAST_NAME + "入口";
            string channelName = "五号门" + "入口"; // 当前使用的通道名称

            // 创建查询条件对象
            CarQueryCondition condition = new CarQueryCondition();
            condition.DoorName = channelName; // 设置查询的通道名称

            // 查询该通道下最近的入场记录
            DOOR_CARS_INRECORD inRecord = INRECORD_Service.Affairs_QueryTopByCondition(condition);

            // 计算当前时间与最近入场记录的时间差（分钟）
            // 如果没有记录，时间差设为0
            double timeSpan = ((inRecord == null) ? 0.0 : (DateTime.Now - inRecord.IN_TIME).TotalMinutes);

            // 判断逻辑：
            if (inRecord == null)
            {
                // 情况1：没有任何入场记录，需要插入
                NeedInsert = true;
            }
            else if (timeSpan < 5 && inRecord.CARS_NO == CarNo)
            {
                // 情况2：5分钟内有同一车辆的入场记录，不需要重复插入
                NeedInsert = false;
            }
            else
            {
                // 情况3：其他情况（超过5分钟或不同车辆），需要插入新记录
                NeedInsert = true;
            }

            return NeedInsert; // 返回判断结果
                               // 注释掉的 return true 可能是用于测试的代码
        }

        private bool CheckIsLimitCar(string CarNo)
        {
            DOOR_CARS_INRECORD Record = INRECORD_Service.Affairs_QueryTopByCarNo(CarNo);
            if (Record != null)
            {
                CarQueryCondition carQueryCondition = new CarQueryCondition();
                carQueryCondition.CarNo = CarNo;
                carQueryCondition.dtIn = Record.IN_TIME;
                carQueryCondition.DoorName = Record.IN_CHANNEL_NAME;
                DOOR_CARS_RECORD_FINISHED recordFinish = RECORD_FINISHED_Service.Affairs_QueryBYCondition(carQueryCondition);
                if (recordFinish != null)
                {
                    return true;
                }
                return false;
            }
            return true;
        }

        private void ProcessRecordForOutCarBaseMessage(CAR_BASE_MANAGE carInfo, DOOR_AREA_MSG areaInfo, DOOR_BASE_MANAGE doorInfo, string recCarNo, string plateColor, List<ImageInfo> imgInfos)
        {
            DOOR_CARS_OUTRECORD OutRecord = new DOOR_CARS_OUTRECORD();
            OutRecord.AREA_ID = AreaInfo.Id.ToString();
            OutRecord.CARS_NO = carInfo.CARS_NO;
            if (DoorInfo.PAST_NAME == "八号门")
            {
                OutRecord.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
            }
            else
            {
                OutRecord.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
            }
            OutRecord.CREATEUSERID = "系统管理员";
            OutRecord.INTISACTIVE = 1;
            OutRecord.INTISDELETE = 1;
            OutRecord.OUT_CARS_DETAILTYPE = carInfo.CARS_TYPE;
            OutRecord.OUT_CARS_NO = carInfo.CARS_NO;
            OutRecord.OUT_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl);
            OutRecord.OUT_CARS_PICPATHNEW = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl); ;
            OutRecord.OUT_CARS_PLATECOLOR = plateColor;
            OutRecord.OUT_CHANNEL_ID = "";
            OutRecord.OUT_CHANNEL_NAME = DoorInfo.PAST_NAME + "出口";
            OutRecord.OUT_CHANNEL_NO = "";
            OutRecord.OUT_CONTROLLER_ID = "";
            OutRecord.OUT_MEDIUM = 1;
            OutRecord.OUT_RECORD_STATUS = "1";
            OutRecord.UPDATEUSERID = "系统管理员";
            object OuRecord = OUTRECORD_Service.Affairs_Insert(OutRecord);
            ProcessRecordForFishedBase(carInfo, OutRecord);
        }
        private void ProcessRecordForInCarBaseMessage(CAR_BASE_MANAGE carInfo, DOOR_AREA_MSG areaInfo, DOOR_BASE_MANAGE doorInfo, string recCarNo, string plateColor, List<ImageInfo> imgInfos)
        {
            DOOR_CARS_INRECORD InRecord = new DOOR_CARS_INRECORD();
            InRecord.AREA_ID = AreaInfo.Id.ToString();
            InRecord.CARS_NO = carInfo.CARS_NO;
            InRecord.IN_RECORD_STATUS = 1;
            if (!(DoorInfo.PAST_NAME == "八号门"))
            {
                InRecord.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
            }
            else
            {
                InRecord.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
            }
            InRecord.CREATEUSERID = "系统管理员";
            InRecord.INTISACTIVE = 1;
            InRecord.INTISDELETE = 1;
            InRecord.IN_CARS_DETAILTYPE = carInfo.CARS_TYPE;
            InRecord.IN_CARS_NO = carInfo.CARS_NO;
            InRecord.IN_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl);
            InRecord.IN_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl);
            InRecord.IN_CARS_PLATECOLOR = plateColor;
            InRecord.IN_CHANNEL_NAME = DoorInfo.PAST_NAME + "入口";
            InRecord.IN_CHANNEL_NO = "";
            InRecord.IN_CONTROLLER_ID = 1;
            InRecord.IN_MEDIUM = 1;
            InRecord.UPDATEUSERID = "系统管理员";
            object rsInRecord = INRECORD_Service.Affairs_Insert(InRecord);
        }


        public void ProcessRecordForFished(CAR_AUTHORIZATION_MAIN AuthorizationMain,
            DOOR_CARS_OUTRECORD outRecord,
            CAR_BASE_MANAGE carInfo,
            PM_Pond_Bill_Cars dataPond)
        {
            try
            {
                DOOR_CARS_INRECORD InRecord = INRECORD_Service.Affairs_QueryObjectAuMainId(AuthorizationMain.AUTHORIZATIONCARNO);
                if (InRecord != null && InRecord.ISMATCH == 0)
                {
                    DOOR_CARS_RECORD_FINISHED fINISHED = new DOOR_CARS_RECORD_FINISHED();
                    fINISHED.AUTHORIZATION_ID = AuthorizationMain.ID.ToString();
                    fINISHED.CARS_NO = InRecord.CARS_NO;
                    if (DoorInfo.PAST_NAME == "八号门")
                    {
                        fINISHED.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
                    }
                    else
                    {
                        fINISHED.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
                    }
                    fINISHED.INTISACTIVE = 1;
                    fINISHED.INTISDELETE = 1;
                    fINISHED.IN_AREA_ID = InRecord.AREA_ID;
                    fINISHED.IN_CARS_NO = InRecord.IN_CARS_NO;
                    fINISHED.IN_CARS_PICPATH = InRecord.IN_CARS_PICPATH;
                    fINISHED.IN_CARS_PICPATH_NEW = InRecord.IN_CARS_PICPATHNEW;
                    fINISHED.IN_CARS_PLATECOLOR = InRecord.IN_CARS_PLATECOLOR;
                    fINISHED.IN_CHANNEL_ID = "";
                    fINISHED.IN_CHANNEL_NAME = InRecord.IN_CHANNEL_NAME;
                    fINISHED.IN_CHANNEL_NO = InRecord.IN_CHANNEL_NO;
                    fINISHED.IN_CONTROLLER_ID = InRecord.IN_CONTROLLER_ID.ToString();
                    fINISHED.IN_MEDIUM = InRecord.IN_MEDIUM;
                    fINISHED.IN_TIME = InRecord.IN_TIME;
                    fINISHED.OUT_AREA_ID = outRecord.AREA_ID;
                    fINISHED.OUT_CARS_NO = outRecord.OUT_CARS_NO;
                    fINISHED.OUT_CARS_PICPATH = outRecord.OUT_CARS_PICPATH;
                    fINISHED.OUT_CARS_PICPATH_NEW = outRecord.OUT_CARS_PICPATHNEW;
                    fINISHED.OUT_CHANNEL_ID = outRecord.OUT_CHANNEL_ID;
                    fINISHED.OUT_CARS_PLATECOLOR = outRecord.OUT_CARS_PLATECOLOR;
                    fINISHED.OUT_CHANNEL_NAME = outRecord.OUT_CHANNEL_NAME;
                    fINISHED.OUT_CHANNEL_NO = outRecord.OUT_CHANNEL_NO;
                    fINISHED.OUT_CONTROLLER_ID = outRecord.OUT_CONTROLLER_ID;
                    fINISHED.OUT_TIME = outRecord.OUT_TIME;
                    fINISHED.RECORD_STATUS = "3";
                    fINISHED.CREATEUSERID = "自动新增";
                    fINISHED.UPDATEUSERID = "自动新增";
                    fINISHED.MG_NO = InRecord.MG_NO;
                    fINISHED.DZ_NO = InRecord.DZ_NO;
                    fINISHED.OUT_DZ_NO = DoorInfo.OUT_DZ;
                    if (carInfo.TYPE_OF == "H")
                    {
                        if (AuthorizationMain.AUTHORIZAITONTYPE == 0) // 临时，为计量权限
                        {
                            if (dataPond != null)
                            {
                                if (AuthorizationMain.BUSSINESSTYPE == 0) //采购
                                {
                                    fINISHED.IN_MATERIAL = LEVELONEQueryForObjectByMaterielName(AuthorizationMain.METERIALNAME);
                                    fINISHED.IN_WEIGHT = dataPond.NetWeight?.ToString();
                                }
                                else
                                {
                                    fINISHED.OUT_MATERIAL = LEVELONEQueryForObjectByMaterielName(AuthorizationMain.METERIALNAME);
                                    fINISHED.OUT_WEIGHT = dataPond?.NetWeight?.ToString();
                                }
                            }

                        }
                        else // 长期权限 ，属于访客货车业务，不过磅只有物料进厂
                        {
                            fINISHED.IN_MATERIAL = LEVELONEQueryForObjectByMaterielName(AuthorizationMain.METERIALNAME);
                        }

                    }
                    else if (carInfo.TYPE_OF == "CN")
                    {
                        if (dataPond != null)
                        {
                            if (AuthorizationMain.AUTHORIZAITONTYPE == 0) // 厂内车辆 临时权限，即厂内车辆拉 采购或销售业务
                            {
                                if (AuthorizationMain.METERIALNAME != dataPond.MaterielName) // 这是厂内车辆的权限为采购或销售的权限，该权限不作废，授权物料非本次计量物料
                                {
                                    if (dataPond.NetDateTime > InRecord.IN_TIME)
                                    {
                                        fINISHED.IN_MATERIAL = LEVELONEQueryForObjectByMaterielName(dataPond.MaterielName);
                                        fINISHED.IN_WEIGHT = dataPond.NetWeight?.ToString();
                                    }
                                }
                                else
                                {
                                    if (AuthorizationMain.BUSSINESSTYPE == 0) //采购
                                    {
                                        fINISHED.IN_MATERIAL = LEVELONEQueryForObjectByMaterielName(AuthorizationMain.METERIALNAME);
                                        fINISHED.IN_WEIGHT = dataPond.NetWeight?.ToString();
                                    }
                                    else
                                    {
                                        fINISHED.OUT_MATERIAL = LEVELONEQueryForObjectByMaterielName(AuthorizationMain.METERIALNAME);
                                        fINISHED.OUT_WEIGHT = dataPond.NetWeight?.ToString();
                                    }
                                }
                            }
                            else
                            {
                                if (dataPond.NetDateTime > InRecord.IN_TIME)
                                {
                                    fINISHED.IN_MATERIAL = LEVELONEQueryForObjectByMaterielName(dataPond.MaterielName);
                                    fINISHED.IN_WEIGHT = dataPond.NetWeight?.ToString();
                                }
                            }
                        }

                    }
                    RECORD_FINISHED_Service.Affairs_Insert(fINISHED);
                }
            }
            catch (Exception ex)
            {
                log.Error("完整记录生成错误" + ex.Message);
            }

        }

        /// <summary>
        /// 根据2级物料I_MainId查询1级物料返回显示田径
        /// </summary>
        /// <param name="METERIALNAME">物料名称</param>
        private string LEVELONEQueryForObjectByMaterielName(string METERIALNAME)
        {
            var MaterielName = ErpMaterielInfoHis_Service.Affairs_QueryForObjectByMaterielName(METERIALNAME);
            if (MaterielName != null)
            {
                //var lEVELONE = MATERIELLEVELONE_Service.Affairs_QueryForObjectById(lEVELTWO.I_MainId.ToString());
                return MaterielName.C_UpMaterielName;
            }
            else
            {
                return null;
            }
        }



        public void ProcessRecordForFishedBase(CAR_BASE_MANAGE AuthorizationMain, DOOR_CARS_OUTRECORD outRecord)
        {
            DOOR_CARS_INRECORD InRecord = INRECORD_Service.Affairs_QueryObjectAuMainId(AuthorizationMain.CARS_NO);
            DOOR_CARS_RECORD_FINISHED fINISHED = new DOOR_CARS_RECORD_FINISHED();
            if (InRecord != null)
            {
                fINISHED.AUTHORIZATION_ID = "";
                fINISHED.CARS_NO = InRecord.CARS_NO;
                if (DoorInfo.PAST_NAME == "八号门")
                {
                    fINISHED.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
                }
                else
                {
                    fINISHED.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
                }
                fINISHED.INTISACTIVE = 1;
                fINISHED.INTISDELETE = 1;
                fINISHED.IN_AREA_ID = InRecord.AREA_ID;
                fINISHED.IN_CARS_NO = InRecord.IN_CARS_NO;
                fINISHED.IN_CARS_PICPATH = InRecord.IN_CARS_PICPATH;
                fINISHED.IN_CARS_PLATECOLOR = InRecord.IN_CARS_PLATECOLOR;
                fINISHED.IN_CHANNEL_ID = "";
                fINISHED.IN_CHANNEL_NAME = InRecord.IN_CHANNEL_NAME;
                fINISHED.IN_CHANNEL_NO = InRecord.IN_CHANNEL_NO;
                fINISHED.IN_CONTROLLER_ID = InRecord.IN_CONTROLLER_ID.ToString();
                fINISHED.IN_MEDIUM = InRecord.IN_MEDIUM;
                fINISHED.IN_TIME = InRecord.IN_TIME;
                fINISHED.OUT_AREA_ID = outRecord.AREA_ID;
                fINISHED.OUT_CARS_NO = outRecord.OUT_CARS_NO;
                fINISHED.OUT_CARS_PICPATH = outRecord.OUT_CARS_PICPATH;
                fINISHED.OUT_CHANNEL_ID = outRecord.OUT_CHANNEL_ID;
                fINISHED.OUT_CARS_PLATECOLOR = outRecord.OUT_CARS_PLATECOLOR;
                fINISHED.OUT_CHANNEL_NAME = outRecord.OUT_CHANNEL_NAME;
                fINISHED.OUT_CHANNEL_NO = outRecord.OUT_CHANNEL_NO;
                fINISHED.OUT_CONTROLLER_ID = outRecord.OUT_CONTROLLER_ID;
                fINISHED.OUT_TIME = outRecord.OUT_TIME;
                fINISHED.RECORD_STATUS = "3";
                fINISHED.CREATEUSERID = "自动新增";
                fINISHED.UPDATEUSERID = "自动新增";
                RECORD_FINISHED_Service.Affairs_Insert(fINISHED);
            }
        }


        //车辆出厂记录 
        public void ProcessRecordForOut(CAR_AUTHORIZATION_MAIN Authorization,
            DOOR_AREA_MSG AreaInfo,
            DOOR_BASE_MANAGE DoorInfo,
            string PlateColor,
            List<ImageInfo> imgInfos,
            PM_Pond_Bill_Cars pondInfo,
            CAR_BASE_MANAGE carInfo)
        {
            try
            {
                DOOR_CARS_OUTRECORD OutRecord = new DOOR_CARS_OUTRECORD();
                OutRecord.AREA_ID = AreaInfo.Id.ToString();
                OutRecord.AUTHORIZATION_ID = Authorization.ID.ToString();
                OutRecord.CARS_NO = Authorization.AUTHORIZATIONCARNO;
                OutRecord.CREATEUSERID = "admin";
                OutRecord.INTISACTIVE = 1;
                OutRecord.INTISDELETE = 1;
                OutRecord.OUT_CARS_DETAILTYPE = Authorization.CARTYPE;
                OutRecord.OUT_CARS_NO = Authorization.AUTHORIZATIONCARNO;
                OutRecord.OUT_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl);
                OutRecord.OUT_CARS_PICPATHNEW = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl);
                OutRecord.OUT_CARS_PLATECOLOR = PlateColor;
                OutRecord.OUT_CHANNEL_ID = "";
                OutRecord.OUT_CHANNEL_NAME = DoorInfo.PAST_NAME + "出口";
                OutRecord.OUT_CHANNEL_NO = "";
                OutRecord.OUT_CONTROLLER_ID = "";
                OutRecord.OUT_MEDIUM = 1;
                OutRecord.OUT_RECORD_STATUS = "1";
                OutRecord.UPDATEUSERID = "admin";
                OutRecord.MG_NO = DoorInfo.PAST_NUM;
                OutRecord.DZ_NO = DoorInfo.IN_DZ;
                if (DoorInfo.PAST_NAME == "八号门")
                {
                    OutRecord.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
                }
                else
                {
                    OutRecord.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
                }
                object OuRecord = OUTRECORD_Service.Affairs_Insert(OutRecord);
                ProcessRecordForFished(Authorization, OutRecord, carInfo, pondInfo);
            }
            catch (Exception)
            {

            }

        }
        //车辆进厂记录
        public void ProcessRecordForIn(CAR_AUTHORIZATION_MAIN authorization, DOOR_AREA_MSG AreaInfo, DOOR_BASE_MANAGE DoorInfo, string PlateColor, List<ImageInfo> imgInfos, CarBusInfo busInfo, bool IsInSideCar = false)
        {
            try
            {
                DOOR_CARS_INRECORD InRecord = new DOOR_CARS_INRECORD();
                InRecord.AREA_ID = AreaInfo.Id.ToString();
                InRecord.AUTHORIZATION_ID = authorization.ID.ToString();
                InRecord.CARS_NO = authorization.AUTHORIZATIONCARNO;
                InRecord.IN_RECORD_STATUS = 1;
                if (!(DoorInfo.PAST_NAME == "八号门"))
                {
                    InRecord.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
                }
                else
                {
                    InRecord.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
                }
                InRecord.CREATEUSERID = "admin";
                InRecord.INTISACTIVE = 1;
                InRecord.INTISDELETE = 1;
                InRecord.IN_CARS_DETAILTYPE = authorization.CARTYPE;
                InRecord.IN_CARS_NO = authorization.AUTHORIZATIONCARNO;
                InRecord.IN_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl);
                InRecord.IN_CARS_PICPATHNEW = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl);
                InRecord.IN_CARS_PLATECOLOR = PlateColor;
                InRecord.IN_CHANNEL_NAME = DoorInfo.PAST_NAME + "入口";
                InRecord.IN_CHANNEL_NO = "";
                InRecord.IN_CONTROLLER_ID = 1;
                InRecord.MG_NO = DoorInfo.PAST_NUM;
                InRecord.DZ_NO = DoorInfo.IN_DZ;
                InRecord.MATERIAL = IsInSideCar ? busInfo.materiname : authorization.METERIALNAME;
                object rsInRecord = INRECORD_Service.Affairs_Insert(InRecord);
            }
            catch (Exception)
            {

            }

        }

        /// <summary>
        /// 获取车辆的重量信息 , 之前最近一条进厂记录，现在进厂时间 ，当前时间 ，车号
        /// </summary>
        /// <param name="carNo"></param>
        public PM_Pond_Bill_Cars GetWgtInfo(string carNo)
        {

            var data = pondBillService.Affairs_QueryByCarNo(carNo);
            return data;

        }


        public IList<PM_Pond_Bill_Cars> GetHCWgtInfo(string carNo)
        {
            //先查询进厂时间
            DOOR_CARS_INRECORD Record = INRECORD_Service.Affairs_QueryTopByCarNo(carNo);
            if (Record == null || Record?.IN_TIME == null)
            {
                return null;
            }
            // 对于货车且进厂时间存在的情况，执行查询
            return pondBillService.Affairs_QueryByCarNoAndDate(carNo, Record.IN_TIME);
        }


        private void OpenDoor(string channelType, string CarNo)
        {
            try
            {
                LoginInfoCarRec listOpen = carLoginList.Where((LoginInfoCarRec x) => x.ChannelType == channelType).FirstOrDefault();
                if (listOpen != null)
                {
                    ControlGateDoor(listOpen);
                    log.Info($"{CarNo} 车牌道闸 {channelType} 已开，时间 {DateTime.Now}");
                    InserOpenInfo(CarNo, listOpen.LoginIp, channelType);
                }
            }
            catch (Exception ex2)
            {
                log.Error(ex2.Message.ToString());
            }
        }


        public void InserOpenInfo(string carNo, string deviceIp, string channelType)
        {
            DOOR_OpenInfo openInfo = new DOOR_OpenInfo();
            openInfo.CarNo = carNo;
            openInfo.RecIp = deviceIp;
            if (channelType == "0")
            {
                openInfo.InOutDoor = DoorInfo.PAST_NAME + "入口";
            }
            else
            {
                openInfo.InOutDoor = DoorInfo.PAST_NAME + "出口";
            }
            openInfo_Service.Affairs_Insert(openInfo); // 插入抬杆记录
        }

        //道闸控制
        private bool ControlGateDoor(LoginInfoCarRec loginInfoCarRec)
        {
            LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_DVR_BARRIERGATE_CFG openInfo = default(LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_DVR_BARRIERGATE_CFG);
            openInfo.dwSize = 24u;
            openInfo.byBarrierGateCtrl = 1;
            openInfo.byLaneNo = 1;
            openInfo.dwChannel = 1u;
            uint dwSize1 = (uint)Marshal.SizeOf((object)openInfo);
            IntPtr ptrAcsParam = Marshal.AllocHGlobal((int)dwSize1);
            Marshal.StructureToPtr((object)openInfo, ptrAcsParam, fDeleteOld: false);
            bool rsOpen = LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_DVR_RemoteControl(loginInfoCarRec.mUserId, 3128u, ptrAcsParam, dwSize1);
            if (!rsOpen)
            {
                var data = CHCNetSDK.NET_DVR_GetLastError();
                log.Error("控制道闸失败错误码:" + data);
                bool openAgin = LTN.CS.BLHardSDK.Tool.CHCNetSDK.NET_DVR_RemoteControl(loginInfoCarRec.mUserId, 3128u, ptrAcsParam, dwSize1);
            }
            return rsOpen;
            // return true;
        }

        //图片抓拍
        private List<ImageInfo> CaptureInPhoto(string channelType)
        {
            IVideoOperate VideoOpreate = new VideoOperateImpl();
            if (Directory.Exists("D:\\抓拍图片"))
            {
                dir = "D:\\抓拍图片";
            }
            else
            {
                DirectoryInfo d = Directory.CreateDirectory("D:\\抓拍图片");
                dir = "D:\\抓拍图片";
            }
            List<ImageInfo> dirUrl = new List<ImageInfo>();
            if (channelType == "0")// 进口
            {
                var headIn = captureLoginList.Where(x => x.channelType == "0" && x.controllerName == "车头抓拍").ToList();
                var bodyIn = captureLoginList.Where(x => x.channelType == "0" && x.controllerName == "车厢抓拍").ToList();
                try
                {
                    //车头
                    foreach (var item in headIn)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "Inhead" + Guid.NewGuid().ToString() + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                        //保存图片
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            //上传图片
                            string Json = UploadImage(Url, ImagPath);
                            if (Json != "")
                            {
                                MessageJson message = JsonConvert.DeserializeObject<MessageJson>(Json);
                                if (message.code == "200")
                                {
                                    ImagPath = message.data;
                                }
                                else
                                {
                                    log.Error("上传失败");
                                    ImagPath = "上传失败";
                                }
                            }
                            captureInPhotoStatus = CaptureInPhotoStatus.Success;
                        }
                        else
                        {
                            if (captureInPhotoStatus == CaptureInPhotoStatus.Success)
                            {
                                //抓拍失败发送邮件
                                StatusSendEmail(item.loginIp, "抓拍失败", "抓拍");
                            }

                        }

                        info.imgUrl = ImagPath;
                        info.imageType = "0";
                        dirUrl.Add(info);
                    }
                    //车厢
                    foreach (var item in bodyIn)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "Inbody" + Guid.NewGuid().ToString() + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            string Json = UploadImage(Url, ImagPath);
                            if (Json != "")
                            {
                                MessageJson message = JsonConvert.DeserializeObject<MessageJson>(Json);
                                if (message.code == "200")
                                {
                                    ImagPath = message.data;
                                }
                                else
                                {
                                    log.Error("上传失败");
                                    ImagPath = "上传失败";
                                }
                            }
                            captureInPhotoStatus = CaptureInPhotoStatus.Success;
                        }
                        else
                        {
                            if (captureInPhotoStatus == CaptureInPhotoStatus.Success)
                            {
                                //抓拍失败发送邮件
                                StatusSendEmail(item.loginIp, "抓拍失败", "抓拍");
                            }
                            ImagPath = "抓拍失败";

                        }
                        info.imgUrl = ImagPath;
                        info.imageType = "1";
                        dirUrl.Add(info);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("进口抓拍失败" + ex.Message);
                }

            }
            else // 出口
            {
                var headOut = captureLoginList.Where(x => x.channelType == "1" && x.controllerName == "车头抓拍").ToList();
                var bodyOut = captureLoginList.Where(x => x.channelType == "1" && x.controllerName == "车厢抓拍").ToList();
                try
                {
                    //车头
                    foreach (var item in headOut)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "Outhead" + Guid.NewGuid().ToString() + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            string Json = UploadImage(Url, ImagPath);
                            if (Json != "")
                            {
                                MessageJson message = JsonConvert.DeserializeObject<MessageJson>(Json);
                                if (message.code == "200")
                                {
                                    ImagPath = message.data;
                                }
                                else
                                {
                                    log.Error("上传失败");
                                    ImagPath = "上传失败";
                                }
                            }
                            captureInPhotoStatus = CaptureInPhotoStatus.Success;
                        }
                        else
                        {
                            if (captureInPhotoStatus == CaptureInPhotoStatus.Success)
                            {
                                //抓拍失败发送邮件
                                StatusSendEmail(item.loginIp, "抓拍失败", "抓拍");
                            }
                        }

                        info.imgUrl = ImagPath;
                        info.imageType = "0";
                        dirUrl.Add(info);
                    }
                    //车厢
                    foreach (var item in bodyOut)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "Outbody" + Guid.NewGuid().ToString() + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            string Json = UploadImage(Url, ImagPath);
                            if (Json != "")
                            {
                                MessageJson message = JsonConvert.DeserializeObject<MessageJson>(Json);
                                if (message.code == "200")
                                {
                                    ImagPath = message.data;
                                }
                                else
                                {
                                    log.Error("上传失败");
                                    ImagPath = "上传失败";
                                }
                            }
                            captureInPhotoStatus = CaptureInPhotoStatus.Success;
                        }
                        else
                        {
                            if (captureInPhotoStatus == CaptureInPhotoStatus.Success)
                            {
                                //抓拍失败发送邮件
                                StatusSendEmail(item.loginIp, "抓拍失败", "抓拍");
                            }
                            ImagPath = "抓拍失败";
                        }
                        info.imgUrl = ImagPath;
                        info.imageType = "1";
                        dirUrl.Add(info);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("出口抓拍失败" + ex.Message);
                }
            }
            return dirUrl;
        }

        /// <summary>
        ///  临时测试本地相机车牌照片1
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        private void CaptureCarTempPhoto_New(CHCNetSDK.NET_ITS_PLATE_RESULT struAlarmInfoV30,string plateNumber,string Channel)
        {
            if (Directory.Exists("D:\\本地车牌相机抓拍图片"))
            {
                dir = "D:\\本地车牌相机抓拍图片";
            }
            else
            {
                DirectoryInfo d = Directory.CreateDirectory("D:\\本地车牌相机抓拍图片");
                dir = "D:\\本地车牌相机抓拍图片";
            }
            //保存抓拍图片
            for (int i = 0; i < struAlarmInfoV30.dwPicNum; i++)
            {
                //string ImagPath = "D:\\本地车牌相机抓拍图片\\" + "tempcarcapture" + "--" + Channel  + "--" + plateNumber + "--" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                if (struAlarmInfoV30.struPicInfo[i].dwDataLen != 0)
                {
                    //var dt = DEVICE_Service.Affairs_DBTime();
                    //var d = DateTime.Now();
                    //string str = ".\\picture\\ITS_UserID_[" + pAlarmer.lUserID + "]_Pictype_" + struAlarmInfoV30.struPicInfo[i].byType
                    //    + "_PicNum[" + (i + 1) + "]_" + iFileNumber + ".jpg";
                    string ImagPath = "D:\\本地车牌相机抓拍图片\\" + "tempcarcapture" + struAlarmInfoV30.struPicInfo[i].byType+"--"+ "PicNum[" + (i + 1) + "]" + "--" + Channel + "--" + plateNumber + "--" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                    FileStream fs = new FileStream(ImagPath, FileMode.Create);
                    int iLen = (int)struAlarmInfoV30.struPicInfo[i].dwDataLen;
                    byte[] by = new byte[iLen];
                    Marshal.Copy(struAlarmInfoV30.struPicInfo[i].pBuffer, by, 0, iLen);
                    fs.Write(by, 0, iLen);
                    fs.Close();
                    //iFileNumber++;
                }
            }


        }


        /// <summary>
        /// 临时测试本地相机车牌照片
        /// </summary>
        /// <param name="channelType"></param>
        /// <returns></returns>
        private void CaptureCarTempPhoto(string channelType,string carNo)
        {
            IVideoOperate VideoOpreate = new VideoOperateImpl();
            if (Directory.Exists("D:\\本地车牌相机抓拍图片"))
            {
                dir = "D:\\本地车牌相机抓拍图片";
            }
            else
            {
                DirectoryInfo d = Directory.CreateDirectory("D:\\本地车牌相机抓拍图片");
                dir = "D:\\本地车牌相机抓拍图片";
            }
            //List<ImageInfo> dirUrl = new List<ImageInfo>();
            if (channelType == "0")// 进口
            {
                //var headIn = captureLoginList.Where(x => x.channelType == "0" && x.controllerName == "车头抓拍").ToList();
                //var bodyIn = captureLoginList.Where(x => x.channelType == "0" && x.controllerName == "车厢抓拍").ToList();
                var  tempcarcaptureIN = carLoginList.Where(x => x.ChannelType == "0" ).ToList();
                try
                {
                    //车头
                    foreach (var item in tempcarcaptureIN)
                    {
                        string ImagPath = "D:\\本地车牌相机抓拍图片\\" + "tempcarcaptureIN" + "--"+carNo  +"--" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
                        //保存图片
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            log.Error("进口抓拍成功");
                        }
                        else
                        {
                            log.Error("进口抓拍失败");
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error("进口抓拍异常" + ex.Message);
                }

            }
            else // 出口
            {
                //var headOut = captureLoginList.Where(x => x.channelType == "1" && x.controllerName == "车头抓拍").ToList();
                //var bodyOut = captureLoginList.Where(x => x.channelType == "1" && x.controllerName == "车厢抓拍").ToList();
                var tempcarcaptureOUT = carLoginList.Where(x => x.ChannelType == "1").ToList();
                try
                {
                    //车头
                    foreach (var item in tempcarcaptureOUT)
                    {
                        string ImagPath = "D:\\本地车牌相机抓拍图片\\" + "tempcarcaptureOUT" + "--" + carNo + "--" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
                        if (VideoOpreate.JPEGCapturePictureWithOutLogin(1, ImagPath, item.mUserId, out string failMsg))
                        {
                            log.Error("出口抓拍成功");
                        }
                        else
                        {
                            log.Error("出口抓拍失败");
                        }
                    }

                }
                catch (Exception ex)
                {
                    log.Error("出口抓拍异常" + ex.Message);
                }
            }
            //return dirUrl;
        }
        // 图片上传//旧上传
        //public string UploadImage(string uploadUrl, string imgPath, string fileparameter = "file")
        //{
        //    const int MAX_RETRY = 2;
        //    const int RETRY_DELAY_MS = 1000;
        //    int retryCount = 0;

        //    // 检查文件是否存在
        //    if (!File.Exists(imgPath))
        //    {
        //        log.Error($"文件不存在: {imgPath}");
        //        return "文件不存在";
        //    }

        //    // 检查文件大小
        //    FileInfo fileInfo = new FileInfo(imgPath);
        //    if (fileInfo.Length == 0)
        //    {
        //        log.Error($"文件大小为0，无法上传: {imgPath}");
        //        return "文件大小为0，无法上传";
        //    }

        //    while (retryCount < MAX_RETRY)
        //    {
        //        try
        //        {
        //            HttpWebRequest request = WebRequest.Create(uploadUrl) as HttpWebRequest;
        //            request.AllowAutoRedirect = true;
        //            request.Method = "POST";
        //            string boundary = DateTime.Now.Ticks.ToString("X"); // 生成边界标识
        //            request.ContentType = "multipart/form-data;charset=utf-8;boundary=" + boundary;

        //            // 3. 准备边界字节数据
        //            byte[] itemBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
        //            byte[] endBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");

        //            // 4. 修复文件名提取（处理Windows路径）
        //            string fileName = Path.GetFileName(imgPath);

        //            // 5. 构建请求头
        //            StringBuilder sbHeader = new StringBuilder($"Content-Disposition:form-data;name=\"{fileparameter}\";filename=\"{fileName}\"\r\nContent-Type:application/octet-stream\r\n\r\n");
        //            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(sbHeader.ToString());

        //            // 6. 读取文件内容
        //            using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
        //            {
        //                byte[] bArr = new byte[fs.Length];
        //                fs.Read(bArr, 0, bArr.Length);

        //                // 7. 构建请求体
        //                using (Stream postStream = request.GetRequestStream())
        //                {
        //                    postStream.Write(itemBoundaryBytes, 0, itemBoundaryBytes.Length);
        //                    postStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);
        //                    postStream.Write(bArr, 0, bArr.Length);
        //                    postStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
        //                }
        //            }

        //            // 8. 获取响应
        //            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
        //            using (Stream instream = response.GetResponseStream())
        //            using (StreamReader sr = new StreamReader(instream, Encoding.UTF8))
        //            {

        //                return sr.ReadToEnd();
        //            }
        //        }
        //        catch (WebException webEx)
        //        {
        //            retryCount++;
        //            if (retryCount >= MAX_RETRY)
        //            {
        //                log.Error($"图片上传失败（最终尝试）: {webEx.Message}");
        //                return $"上传失败: {webEx.Message}";
        //            }

        //            log.Warn($"上传失败，正在重试({retryCount}/{MAX_RETRY})：{webEx.Message}");
        //            Thread.Sleep(RETRY_DELAY_MS);
        //        }
        //        catch (Exception ex)
        //        {

        //            log.Error($"非网络错误导致上传失败: {ex.Message}----{imgPath}");
        //            return $"上传失败: {ex.Message}";
        //        }
        //    }
        //    return "未知错误";
        //}

        //public string UploadImage(string uploadUrl, string imgPath, string fileparameter = "file")
        //{
        //    const int MAX_RETRY = 2;
        //    const int RETRY_DELAY_MS = 1000;
        //    int retryCount = 0;

        //    if (!File.Exists(imgPath))
        //    {
        //        log.Error($"文件不存在: {imgPath}");
        //        return "{\"error\": \"文件不存在\"}";
        //    }

        //    FileInfo fileInfo = new FileInfo(imgPath);
        //    if (fileInfo.Length == 0)
        //    {
        //        log.Error($"文件大小为0，无法上传: {imgPath}");
        //        return "{\"error\": \"文件大小为0，无法上传\"}";
        //    }

        //    // 对参数名进行编码处理
        //    string encodedFileParameter = Uri.EscapeDataString(fileparameter);

        //    while (retryCount <= MAX_RETRY)
        //    {
        //        try
        //        {
        //            HttpWebRequest request = WebRequest.Create(uploadUrl) as HttpWebRequest;
        //            request.AllowAutoRedirect = true;
        //            request.Method = "POST";
        //            string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
        //            request.ContentType = "multipart/form-data; boundary=" + boundary;

        //            // 对文件名进行编码，避免特殊字符问题
        //            string fileName = Path.GetFileName(imgPath);
        //            string encodedFileName = Uri.EscapeDataString(fileName);


        //            using (MemoryStream memoryStream = new MemoryStream())
        //            using (FileStream fileStream = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
        //            {
        //                // 构建multipart表单数据
        //                string header = $"--{boundary}\r\n" +
        //                               $"Content-Disposition: form-data; name=\"{encodedFileParameter}\"; filename=\"{encodedFileName}\"\r\n" +
        //                               "Content-Type: application/octet-stream\r\n\r\n";

        //                byte[] headerBytes = Encoding.UTF8.GetBytes(header);
        //                memoryStream.Write(headerBytes, 0, headerBytes.Length);

        //                // 写入文件内容
        //                byte[] buffer = new byte[4096];
        //                int bytesRead;
        //                while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
        //                {
        //                    memoryStream.Write(buffer, 0, bytesRead);
        //                }

        //                // 写入结束边界
        //                string footer = $"\r\n--{boundary}--\r\n";
        //                byte[] footerBytes = Encoding.UTF8.GetBytes(footer);
        //                memoryStream.Write(footerBytes, 0, footerBytes.Length);

        //                // 设置请求内容长度
        //                request.ContentLength = memoryStream.Length;

        //                // 发送请求
        //                using (Stream requestStream = request.GetRequestStream())
        //                {
        //                    memoryStream.Position = 0;
        //                    memoryStream.CopyTo(requestStream);
        //                }
        //            }

        //            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
        //            using (Stream instream = response.GetResponseStream())
        //            using (StreamReader sr = new StreamReader(instream, Encoding.UTF8))
        //            {
        //                string responseText = sr.ReadToEnd();

        //                // 记录服务器响应以便调试
        //                log.Info($"服务器响应: {responseText}");

        //                // 检查响应是否为有效的JSON
        //                try
        //                {
        //                    // 尝试解析JSON来验证有效性
        //                    JToken.Parse(responseText);
        //                    return responseText;
        //                }
        //                catch (JsonException)
        //                {
        //                    // 如果不是有效JSON，记录警告但仍然返回响应
        //                    log.Warn($"服务器响应不是有效的JSON: {responseText}");
        //                    return responseText;
        //                }
        //            }
        //        }
        //        catch (WebException webEx)
        //        {
        //            retryCount++;
        //            if (retryCount > MAX_RETRY)
        //            {
        //                log.Error($"图片上传失败（最终尝试）: {webEx.Message}");

        //                // 尝试读取错误响应
        //                string errorResponse = "无错误响应内容";
        //                if (webEx.Response != null)
        //                {
        //                    using (Stream errStream = webEx.Response.GetResponseStream())
        //                    using (StreamReader sr = new StreamReader(errStream, Encoding.UTF8))
        //                    {
        //                        errorResponse = sr.ReadToEnd();
        //                        log.Error($"错误响应: {errorResponse}");
        //                    }
        //                }

        //                // 使用JSON编码确保特殊字符正确处理
        //                return JsonConvert.SerializeObject(new
        //                {
        //                    error = $"上传失败: {webEx.Message}",
        //                    response = errorResponse
        //                });
        //            }

        //            log.Warn($"上传失败，正在重试({retryCount}/{MAX_RETRY})：{webEx.Message}");
        //            Thread.Sleep(RETRY_DELAY_MS);
        //        }
        //        catch (Exception ex)
        //        {
        //            log.Error($"非网络错误导致上传失败: {ex.Message}----{imgPath}");
        //            return JsonConvert.SerializeObject(new { error = $"上传失败: {ex.Message}" });
        //        }
        //    }

        //    return "{\"error\": \"未知错误\"}";
        //}

        //新上传2025/12/05
        public string UploadImage(string uploadUrl, string imgPath, string fileParameter = "file")
        {
            const int MAX_RETRY = 3;
            const int RETRY_DELAY_MS = 1000;
            const int BUFFER_SIZE = 81920; // 80KB buffer
            const int TIMEOUT_SECONDS = 30;

            int retryCount = 0;

            if (!File.Exists(imgPath))
            {
                log.Error($"文件不存在: {imgPath}");
                return "{\"error\": \"文件不存在\"}";
            }

            FileInfo fileInfo = new FileInfo(imgPath);
            if (fileInfo.Length == 0)
            {
                log.Error($"文件大小为0，无法上传: {imgPath}");
                return "{\"error\": \"文件大小为0，无法上传\"}";
            }

            // 优化1：设置ServicePointManager配置（全局）
            ServicePointManager.Expect100Continue = false;
            ServicePointManager.DefaultConnectionLimit = 100;
            ServicePointManager.UseNagleAlgorithm = false;

            while (retryCount < MAX_RETRY)
            {
                try
                {
                    log.Info($"开始上传文件: {Path.GetFileName(imgPath)}, 大小: {fileInfo.Length} bytes, 尝试次数: {retryCount + 1}/{MAX_RETRY}");

                    // 优化2：使用HttpWebRequest并配置超时和缓冲区
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uploadUrl);
                    request.Method = "POST";
                    request.Timeout = TIMEOUT_SECONDS * 1000;
                    request.ReadWriteTimeout = TIMEOUT_SECONDS * 1000;
                    request.KeepAlive = true;
                    request.Proxy = null; // 禁用代理
                    request.AllowAutoRedirect = true;

                    string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x");
                    request.ContentType = "multipart/form-data; boundary=" + boundary;

                    // 优化3：使用异步读取和流式写入，避免大内存占用
                    using (FileStream fileStream = new FileStream(imgPath, FileMode.Open, FileAccess.Read, FileShare.Read, BUFFER_SIZE))
                    {
                        // 计算总长度
                        string header = $"--{boundary}\r\n" +
                                      $"Content-Disposition: form-data; name=\"{Uri.EscapeDataString(fileParameter)}\"; " +
                                      $"filename=\"{Uri.EscapeDataString(Path.GetFileName(imgPath))}\"\r\n" +
                                      "Content-Type: application/octet-stream\r\n\r\n";
                        string footer = $"\r\n--{boundary}--\r\n";

                        byte[] headerBytes = Encoding.UTF8.GetBytes(header);
                        byte[] footerBytes = Encoding.UTF8.GetBytes(footer);

                        long totalLength = headerBytes.Length + fileStream.Length + footerBytes.Length;
                        request.ContentLength = totalLength;

                        // 优化4：分块写入请求流
                        using (Stream requestStream = request.GetRequestStream())
                        {
                            // 写入头部
                            requestStream.Write(headerBytes, 0, headerBytes.Length);

                            // 分块写入文件内容
                            byte[] buffer = new byte[BUFFER_SIZE];
                            int bytesRead;
                            long totalBytesWritten = 0;

                            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                requestStream.Write(buffer, 0, bytesRead);
                                totalBytesWritten += bytesRead;

                                // 可选：记录进度
                                if (log.IsInfoEnabled)
                                {
                                    if (totalBytesWritten % (1024 * 1024) == 0) // 每1MB记录一次
                                    {
                                        log.Info($"上传进度: {totalBytesWritten}/{fileStream.Length} bytes");
                                    }
                                }
                            }

                            // 写入尾部
                            requestStream.Write(footerBytes, 0, footerBytes.Length);
                        }
                    }

                    // 优化5：获取响应
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    using (Stream responseStream = response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(responseStream, Encoding.UTF8))
                    {
                        string responseText = reader.ReadToEnd();

                        // 验证响应
                        if (string.IsNullOrWhiteSpace(responseText))
                        {
                            log.Warn("服务器返回空响应");
                            return "{\"error\": \"服务器返回空响应\"}";
                        }

                        try
                        {
                            // 验证JSON格式
                            JToken.Parse(responseText);
                            log.Info($"上传成功，服务器响应: {responseText.Substring(0, Math.Min(responseText.Length, 200))}...");
                            return responseText;
                        }
                        catch (JsonException)
                        {
                            log.Warn($"服务器响应不是有效的JSON: {responseText}");
                            return responseText;
                        }
                    }
                }
                catch (WebException webEx)
                {
                    retryCount++;

                    // 读取错误响应（如果有）
                    string errorResponse = "无错误响应内容";
                    try
                    {
                        if (webEx.Response != null)
                        {
                            using (Stream errStream = webEx.Response.GetResponseStream())
                            using (StreamReader sr = new StreamReader(errStream, Encoding.UTF8))
                            {
                                errorResponse = sr.ReadToEnd();
                                log.Error($"错误响应: {errorResponse}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error($"读取错误响应失败: {ex.Message}");
                    }

                    if (retryCount >= MAX_RETRY)
                    {
                        log.Error($"图片上传最终失败: {webEx.Message}, 错误类型: {webEx.Status}");

                        // 根据错误类型返回不同的信息
                        string errorMessage = GetErrorMessage(webEx);
                        return JsonConvert.SerializeObject(new
                        {
                            error = errorMessage,
                            response = errorResponse,
                            status = webEx.Status.ToString(),
                            retryCount = retryCount
                        });
                    }

                    // 指数退避
                    int delay = RETRY_DELAY_MS * (int)Math.Pow(2, retryCount - 1);
                    log.Warn($"上传失败，{delay}ms后重试({retryCount}/{MAX_RETRY})：{webEx.Message}");
                    Thread.Sleep(delay);
                }
                catch (Exception ex)
                {
                    log.Error($"非网络错误导致上传失败: {ex.Message}----{imgPath}");
                    return JsonConvert.SerializeObject(new
                    {
                        error = $"上传失败: {ex.Message}",
                        exceptionType = ex.GetType().Name
                    });
                }
            }

            return JsonConvert.SerializeObject(new
            {
                error = "达到最大重试次数，上传失败",
                maxRetries = MAX_RETRY
            });
        }

        // 获取详细的错误信息
        private string GetErrorMessage(WebException webEx)
        {
            switch (webEx.Status)
            {
                case WebExceptionStatus.ConnectFailure:
                    return "连接服务器失败";
                case WebExceptionStatus.Timeout:
                    return "请求超时";
                case WebExceptionStatus.ConnectionClosed:
                    return "连接被关闭";
                case WebExceptionStatus.SendFailure:
                    return "发送数据失败";
                case WebExceptionStatus.ReceiveFailure:
                    return "接收数据失败";
                case WebExceptionStatus.TrustFailure:
                    return "SSL/TLS信任失败";
                case WebExceptionStatus.ProtocolError:
                    var httpResponse = webEx.Response as HttpWebResponse;
                    if (httpResponse != null)
                    {
                        return $"HTTP错误 {(int)httpResponse.StatusCode}: {httpResponse.StatusDescription}";
                    }
                    return "HTTP协议错误";
                default:
                    return $"网络错误: {webEx.Message}";
            }
        }

        //删除抓拍图片
        public void Deletefilelist(string dir)
        {
            DirectoryInfo d = new DirectoryInfo(dir);
            if (d.GetFiles().Length != 0)
            {
                FileInfo[] files = d.GetFiles();
                foreach (FileInfo fi in files)
                {
                    if (DateTime.Now - fi.CreationTime > TimeSpan.FromHours(1))
                    {
                        fi.Delete();
                    }
                }
            }
        }

        /// <summary>
        /// 修改状态栏
        /// </summary>
        private void setStatus()
        {
            barStaticItemleft.Caption = String.Format("欢迎使用 {0} ", "东方特钢门禁控制终端");
            barStaticItemRight.Caption = String.Format("当前系统版本号：{0}  {1}", Application.ProductVersion, DateTime.Now.ToLongDateString());
            //barStaticItem1.Caption = string.Format("当前系统版本号：{0}", Application.ProductVersion);
        }
        /// <summary>
        /// 打印按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void print_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (xtraTabbedMdiManager1.SelectedPage != null)
            {
                Form selectForm = xtraTabbedMdiManager1.SelectedPage.MdiChild;
                if (selectForm.GetType().IsSubclassOf(typeof(CoreForm)))
                {
                    ((CoreForm)selectForm).PrintTable();
                }
            }
        }
        /// <summary>
        /// 导出按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void export_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (xtraTabbedMdiManager1.SelectedPage != null)
            {
                Form selectForm = xtraTabbedMdiManager1.SelectedPage.MdiChild;
                if (selectForm.GetType().IsSubclassOf(typeof(CoreForm)))
                {
                    ((CoreForm)selectForm).ExportTable();
                }
            }
        }

        /// <summary>
        /// 选中页切换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mainRibbon_SelectedPageChanged(object sender, EventArgs e)
        {
            Action readPage = () =>
            {
                if (mainRibbon != null && mainRibbon.SelectedPage != null)
                    MySessionHelper.SelectPageName = mainRibbon.SelectedPage.Name;
            };
            Invoke(readPage);
        }
        /// <summary>
        /// 初始化皮肤
        /// </summary>
        void InitSkins()
        {
            try
            {
                SkinHelper.InitSkinGallery(skinGalleryBarItem, true);
                string defaultSkin = "DevExpress Style";
                if (!string.IsNullOrEmpty(MySessionHelper.CustomSkin))
                {
                    defaultSkin = MySessionHelper.CustomSkin;
                }
                UserLookAndFeel.Default.SetSkinStyle(defaultSkin);
            }
            catch (Exception ex)
            {
                UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");
            }
            skinGalleryBarItem.GalleryItemCheckedChanged += (object sender, GalleryItemEventArgs e) =>
            {
                if (MySessionHelper.LogUser != null && MySessionHelper.LogUser.IntId != null)
                {
                    //BM_User bm_user = new BM_User() { IntId = MySessionHelper.LogUser.IntId.Value, UserName = MySessionHelper.LogUser.UserName, UserNickName = MySessionHelper.LogUser.UserNickName };
                    //bm_user.CustomSkin = Convert.ToString(e.Item.Tag);
                    //UserService.Affairs_UpdateUserSkin(bm_user);
                }
            };
        }
        /// <summary>
        /// 关于按钮触发事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void OnAboutItemClick(object sender, ItemClickEventArgs e)
        {
            using (MyFrmAbout dlg = new MyFrmAbout(
                String.Format(MyProjectConfiguration.CopyRight + "版权所有{0} 违法必究", Environment.NewLine)))
            {
                dlg.ShowDialog();
            }
        }
        /// <summary>
        /// 系统退出功能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            Application.Exit();
        }
        /// <summary>
        /// 系统锁定功能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {

        }
        /// <summary>
        /// 刷新菜单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {
            // RefreshMenu();
            RefreshSelectForm();
        }
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                Form showform = MySpringHelper.ApplicationContext.GetObject("BM_021") as Form;
                DialogResult rs = showform.ShowDialog();
                if (rs == System.Windows.Forms.DialogResult.OK || rs == System.Windows.Forms.DialogResult.Cancel)
                {

                }
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }

        }
        /// <summary>
        /// 选中菜单页变更事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void xtraTabbedMdiManager1_SelectedPageChanged(object sender, EventArgs e)
        {
            try
            {
                if (xtraTabbedMdiManager1.SelectedPage != null)
                {
                    CoreForm mdiTabPage = xtraTabbedMdiManager1.SelectedPage.MdiChild as CoreForm;
                    if (mdiTabPage != null)
                    {
                        bool isHasForm = string.IsNullOrEmpty(mdiTabPage.ReQueryUIID) ? false : MySpringHelper.ApplicationContext.ContainsObject(mdiTabPage.ReQueryUIID);
                        if (isHasForm)
                        {
                            BaseUI_ReQuery showform = MySpringHelper.ApplicationContext.GetObject(mdiTabPage.ReQueryUIID) as BaseUI_ReQuery;
                            this.pnl__Requery.Controls.Clear();
                            this.pnl__Requery.Controls.Add(showform);
                            // 
                            // baseUI_ReQuery1
                            // 
                            showform.Dock = DockStyle.Fill;
                            showform.Location = new Point(0, 0);
                            showform.Name = "baseUI_ReQuery1";
                            //showform.Size = new System.Drawing.Size(240, 600);
                            showform.TabIndex = 0;
                            mdiTabPage.baseUI = showform;
                        }
                        else
                        {
                            this.pnl__Requery.Controls.Clear();
                            mdiTabPage.baseUI = null;
                        }
                    }
                }
                else
                {
                    this.pnl__Requery.Controls.Clear();
                }
            }
            catch (Exception ex)
            {
            }
        }
        /// <summary>
        /// 关闭窗口事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (List_Timers != null)
                {
                    foreach (System.Threading.Timer timer in List_Timers)
                    {
                        if (timer != null)
                        {
                            timer.Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }


        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {

            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        /// <summary>
        /// 添加皮肤选项
        /// </summary>
        private void AddSkinItem(RibbonPage pageTemp)
        {
            string itemName = "皮肤";
            RibbonPageGroup rpg = new RibbonPageGroup() { Name = itemName + DateTime.Now.Ticks, Text = itemName, KeyTip = itemName };
            RibbonGalleryBarItem ribbonGalleryBarItem1 = new RibbonGalleryBarItem();
            ribbonGalleryBarItem1.Caption = "ribbonGalleryBarItem1";
            ribbonGalleryBarItem1.Id = 77;
            ribbonGalleryBarItem1.Name = "ribbonGalleryBarItem1";
            rpg.ItemLinks.Add(ribbonGalleryBarItem1);
            pageTemp.Groups.Add(rpg);
            this.mainRibbon.Items.Add(ribbonGalleryBarItem1);
            SkinHelper.InitSkinGallery(ribbonGalleryBarItem1, true);
        }


        /// <summary>
        /// 刷新当前页
        /// </summary>
        private void RefreshSelectForm()
        {
            if (xtraTabbedMdiManager1.SelectedPage != null)
            {
                Form selectForm = xtraTabbedMdiManager1.SelectedPage.MdiChild;
                if (selectForm.GetType().IsSubclassOf(typeof(CoreForm)))
                {
                    ((CoreForm)selectForm).ReLoadForm();
                }

            }

        }

        private void MainForm_Activated(object sender, EventArgs e)
        {

        }

        public LTN.CS.BLForm.CM.VideoForm videoForm { get; set; }
        private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (videoForm == null)
            {
                videoForm = new LTN.CS.BLForm.CM.VideoForm(INRECORD_Service, OUTRECORD_Service, CarBase_Service);
                videoForm.MdiParent = this;
                videoForm.Show();
            }
            //VideoForm form1 = new VideoForm(INRECORD_Service, OUTRECORD_Service, CarBase_Service);
            //form1.MdiParent = this;
            //form1.Show();
        }


        #region 货车出厂逻辑
        public void ProcessRecordHcForOut(CAR_AUTHORIZATION_MAIN Authorization,
            DOOR_AREA_MSG AreaInfo,
            DOOR_BASE_MANAGE DoorInfo,
            string PlateColor,
            List<ImageInfo> imgInfos,
            IList<PM_Pond_Bill_Cars> pondInfo,
            CAR_BASE_MANAGE carInfo)
        {
            try
            {
                DOOR_CARS_OUTRECORD OutRecord = new DOOR_CARS_OUTRECORD();
                OutRecord.AREA_ID = AreaInfo.Id.ToString();
                OutRecord.AUTHORIZATION_ID = Authorization.ID.ToString();
                OutRecord.CARS_NO = Authorization.AUTHORIZATIONCARNO;
                OutRecord.CREATEUSERID = "admin";
                OutRecord.INTISACTIVE = 1;
                OutRecord.INTISDELETE = 1;
                OutRecord.OUT_CARS_DETAILTYPE = Authorization.CARTYPE;
                OutRecord.OUT_CARS_NO = Authorization.AUTHORIZATIONCARNO;
                OutRecord.OUT_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl);
                OutRecord.OUT_CARS_PICPATHNEW = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl);
                OutRecord.OUT_CARS_PLATECOLOR = PlateColor;
                OutRecord.OUT_CHANNEL_ID = "";
                OutRecord.OUT_CHANNEL_NAME = DoorInfo.PAST_NAME + "出口";
                OutRecord.OUT_CHANNEL_NO = "";
                OutRecord.OUT_CONTROLLER_ID = "";
                OutRecord.OUT_MEDIUM = 1;
                OutRecord.OUT_RECORD_STATUS = "1";
                OutRecord.UPDATEUSERID = "admin";
                OutRecord.MG_NO = DoorInfo.PAST_NUM;
                OutRecord.DZ_NO = DoorInfo.IN_DZ;
                if (DoorInfo.PAST_NAME == "八号门")
                {
                    OutRecord.COMPANYID = "86b101c9-74e4-414c-83ff-86552536980d";
                }
                else
                {
                    OutRecord.COMPANYID = "82951552-8892-4f74-8827-f988aaf292e7";
                }
                OutRecord.MATERIAL = string.IsNullOrEmpty(Authorization.METERIALNAME) ? "空车" : Authorization.METERIALNAME;
                object OuRecord = OUTRECORD_Service.Affairs_Insert(OutRecord);
                ProcessRecordHcForFished(Authorization, OutRecord, carInfo, pondInfo);
            }
            catch (Exception)
            {

            }

        }



        private void ProcessRecordHcForFished(CAR_AUTHORIZATION_MAIN authorizationMain,
                                     DOOR_CARS_OUTRECORD outRecord,
                                     CAR_BASE_MANAGE carInfo,
                                     IList<PM_Pond_Bill_Cars> dataPond)
        {
            try
            {
                // 1. 查询入厂记录
                var inRecord = INRECORD_Service.Affairs_QueryObjectAuMainId(authorizationMain.AUTHORIZATIONCARNO);
                if (inRecord == null || inRecord.ISMATCH != 0) return;

                // 2. 创建完成记录对象
                var finishedRecord = new DOOR_CARS_RECORD_FINISHED
                {
                    AUTHORIZATION_ID = authorizationMain.ID.ToString(),
                    CARS_NO = inRecord.CARS_NO,
                    COMPANYID = DoorInfo.PAST_NAME == "八号门"
                        ? "86b101c9-74e4-414c-83ff-86552536980d"
                        : "82951552-8892-4f74-8827-f988aaf292e7",
                    INTISACTIVE = 1,
                    INTISDELETE = 1,
                    // 入厂信息
                    IN_AREA_ID = inRecord.AREA_ID,
                    IN_CARS_NO = inRecord.IN_CARS_NO,
                    IN_CARS_PICPATH = inRecord.IN_CARS_PICPATH,
                    IN_CARS_PICPATH_NEW = inRecord.IN_CARS_PICPATHNEW,
                    IN_CARS_PLATECOLOR = inRecord.IN_CARS_PLATECOLOR,
                    IN_CHANNEL_ID = "",
                    IN_CHANNEL_NAME = inRecord.IN_CHANNEL_NAME,
                    IN_CHANNEL_NO = inRecord.IN_CHANNEL_NO,
                    IN_CONTROLLER_ID = inRecord.IN_CONTROLLER_ID.ToString(),
                    IN_MEDIUM = inRecord.IN_MEDIUM,
                    IN_TIME = inRecord.IN_TIME,
                    // 出厂信息
                    OUT_AREA_ID = outRecord.AREA_ID,
                    OUT_CARS_NO = outRecord.OUT_CARS_NO,
                    OUT_CARS_PICPATH = outRecord.OUT_CARS_PICPATH,
                    OUT_CARS_PICPATH_NEW = outRecord.OUT_CARS_PICPATHNEW,
                    OUT_CHANNEL_ID = outRecord.OUT_CHANNEL_ID,
                    OUT_CARS_PLATECOLOR = outRecord.OUT_CARS_PLATECOLOR,
                    OUT_CHANNEL_NAME = outRecord.OUT_CHANNEL_NAME,
                    OUT_CHANNEL_NO = outRecord.OUT_CHANNEL_NO,
                    OUT_CONTROLLER_ID = outRecord.OUT_CONTROLLER_ID,
                    OUT_TIME = outRecord.OUT_TIME,
                    // 状态与管理信息
                    RECORD_STATUS = "3",
                    CREATEUSERID = "自动新增",
                    UPDATEUSERID = "自动新增",
                    MG_NO = inRecord.MG_NO,
                    DZ_NO = inRecord.DZ_NO,
                    OUT_DZ_NO = DoorInfo.OUT_DZ,
                    // 初始化物料和重量
                    IN_MATERIAL = string.Empty,
                    IN_WEIGHT = string.Empty,
                    OUT_MATERIAL = string.Empty,
                    OUT_WEIGHT = string.Empty,
                    // 二级物料
                    MATERIALLEVEL = outRecord.MATERIAL
                };

                //log.Error(carInfo.CARS_NO + "没有PM_Pond_Bill_Cars数据" + DateTime.Now);
                // 3. 处理物料数据
                if (dataPond?.Count > 0)
                {
                    ProcessMaterialData(authorizationMain, carInfo, inRecord, dataPond, finishedRecord);
                }
                else
                {
                    log.Error(carInfo.CARS_NO + " 没有PM_Pond_Bill_Cars数据" + DateTime.Now);
                }


                // 4. 插入完成记录
                RECORD_FINISHED_Service.Affairs_Insert(finishedRecord);
            }
            catch (Exception ex)
            {
                log.Error($"完整记录生成错误: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 处理物料数据逻辑
        /// </summary>
        private void ProcessMaterialData(CAR_AUTHORIZATION_MAIN authMain,
                                        CAR_BASE_MANAGE carInfo,
                                        DOOR_CARS_INRECORD inRecord,
                                        IList<PM_Pond_Bill_Cars> dataPond,
                                        DOOR_CARS_RECORD_FINISHED finishedRecord)
        {
            var inMaterial = new StringBuilder();
            var inWeight = new StringBuilder();
            var outMaterial = new StringBuilder();
            var outWeight = new StringBuilder();
            //var MATERIALLEVEL = new StringBuilder();

            foreach (var item in dataPond)
            {
                switch (carInfo.TYPE_OF)
                {
                    case "H": // 货车业务
                        ProcessTruckMaterial(authMain, item, inMaterial, inWeight, outMaterial, outWeight);
                        break;

                    case "CN": // 厂内车辆
                        ProcessFactoryMaterial(authMain, inRecord, item, inMaterial, inWeight, outMaterial, outWeight);
                        break;
                }

            }

            // 设置拼接后的物料和重量
            finishedRecord.IN_MATERIAL = inMaterial.ToString();
            finishedRecord.IN_WEIGHT = inWeight.ToString();
            finishedRecord.OUT_MATERIAL = outMaterial.ToString();
            finishedRecord.OUT_WEIGHT = outWeight.ToString();
            finishedRecord.SPECIFIC_MATERIAL = authMain.METERIALNAME;
            inMaterial.Clear();
            inWeight.Clear();
            outMaterial.Clear();
            outWeight.Clear();
            //MATERIALLEVEL.Clear();
        }

        /// <summary>
        /// 处理货车物料逻辑
        /// </summary>
        private void ProcessTruckMaterial(CAR_AUTHORIZATION_MAIN authMain,
                                        PM_Pond_Bill_Cars item,
                                        StringBuilder inMaterial,
                                        StringBuilder inWeight,
                                        StringBuilder outMaterial,
                                        StringBuilder outWeight)
        {
            authMain.METERIALNAME = LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME);
            if (authMain.AUTHORIZAITONTYPE == 0) // 临时权限（计量）
            {
                if (authMain.BUSSINESSTYPE == 0) // 采购
                {
                    //AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME), item.NetWeight);
                    AppendMaterial(inMaterial, authMain.METERIALNAME);
                    AppendWeight(inWeight, item.NetWeight);
                }
                else // 销售
                {
                    //AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME), item.NetWeight);
                    AppendMaterial(outMaterial, authMain.METERIALNAME);
                    AppendWeight(outWeight, item.NetWeight);
                }
            }
            else // 长期权限（访客货车）
            {
                AppendMaterial(inMaterial, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME));
            }
        }

        /// <summary>
        /// 处理厂内车辆物料逻辑
        /// </summary>
        private void ProcessFactoryMaterial(CAR_AUTHORIZATION_MAIN authMain,
                                          DOOR_CARS_INRECORD inRecord,
                                          PM_Pond_Bill_Cars item,
                                          StringBuilder inMaterial,
                                          StringBuilder inWeight,
                                          StringBuilder outMaterial,
                                          StringBuilder outWeight)
        {
            if (authMain.AUTHORIZAITONTYPE == 0) // 临时权限
            {
                if (authMain.METERIALNAME != item.MaterielName)
                {
                    if (inRecord != null && item.NetDateTime > inRecord.IN_TIME)
                    {
                        //AppendMaterial(inMaterial, LEVELONEQueryForObjectByMaterielName(item.MaterielName));
                        //AppendWeight(inWeight, item.NetWeight);
                        AppendMaterialAndCalculateWeight2(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(item.MaterielName), item.NetWeight);
                    }
                }
                else
                {
                    if (authMain.BUSSINESSTYPE == 0) // 采购
                    {
                        //AppendMaterial(inMaterial, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME));
                        //AppendWeight(inWeight, item.NetWeight);
                        AppendMaterialAndCalculateWeight2(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME), item.NetWeight);
                    }
                    else // 销售
                    {
                        //AppendMaterial(outMaterial, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME));
                        //AppendWeight(outWeight, item.NetWeight);
                        AppendMaterialAndCalculateWeight2(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(authMain.METERIALNAME), item.NetWeight);
                    }
                }
            }
            else // 长期权限
            {
                if (inRecord != null && item.NetDateTime > inRecord.IN_TIME)
                {
                    AppendMaterial(inMaterial, LEVELONEQueryForObjectByMaterielName(item.MaterielName));
                    AppendWeight(inWeight, item.NetWeight);
                }
            }

        }

        /// <summary>
        /// 安全追加物料名称
        /// </summary>
        private void AppendMaterial(StringBuilder sb, string material)
        {
            // 检查 StringBuilder 是否为 null
            if (sb.Length == 0)
            {
                sb.Append(material);
                return;
            }

            if (string.IsNullOrEmpty(material)) return;

            // 检查材质是否已经存在（按分号分割检查）
            string currentContent = sb.ToString();
            string[] existingMaterials = currentContent.Split(';');

            if (existingMaterials.Any(m => m.Equals(material, StringComparison.OrdinalIgnoreCase)))
                return; // 如果材质已存在，直接返回

            if (sb.Length > 0)
                sb.Append(";");
            sb.Append(material);
        }

        /// <summary>
        /// 安全追加重量
        /// </summary>
        //private void AppendWeight(StringBuilder sb, decimal? weight)
        //{
        //    if (!weight.HasValue) return;

        //    if (sb.Length > 0) sb.Append(";");
        //    sb.Append(weight.Value.ToString(CultureInfo.InvariantCulture));
        //}

        /// <summary>
        /// 安全追加重量（累加模式，无分号）
        /// </summary>
        private void AppendWeight(StringBuilder sb, decimal? weight)
        {
            if (!weight.HasValue) return;

            decimal currentWeight = 0m;

            // 尝试解析当前内容为重量值
            if (sb.Length > 0)
            {
                decimal.TryParse(sb.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out currentWeight);
            }

            // 累加重量
            decimal totalWeight = currentWeight + weight.Value;

            // 清空并重新添加
            sb.Clear();
            sb.Append(totalWeight.ToString("0.0000", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 计算分号分隔的总重量(累加模式，有分号）
        /// </summary>
        private void CalculateTotalWeight(StringBuilder sb, decimal? weight)
        {
            //if (sb.Length == 0) return 0m;

            // 将weight添加到StringBuilder中（如果weight有值）
            if (weight.HasValue)
            {
                if (sb.Length > 0)
                {
                    sb.Append(';' + weight.Value.ToString("0.0000", CultureInfo.InvariantCulture));
                }
                else
                {
                    sb.Append(weight.Value.ToString("0.0000", CultureInfo.InvariantCulture));
                }

            }

        }



        #endregion
        //货车进出场表DOOR_CARS_RECORD_FINISHED补录,没有进出场数据的查询后补录
        private void DOOR_CARS_RECORD_FINISHED02025926()
        {
            try
            {
                int count = 0;
                //string METERIALNAME = "";
                //1.查9月16日以后没进出物料数据的
                var FINISHED = RECORD_FINISHED_Service.Affairs_QueryForObjectByLEVELONE("");
                if (FINISHED == null)
                {
                    return;
                }
                var inMaterial = new StringBuilder();
                var inWeight = new StringBuilder();
                var outMaterial = new StringBuilder();
                var outWeight = new StringBuilder();
                var MATERIALLEVEL = new StringBuilder();
                //查询PM_Pond_Bill_Car表取物料重量
                foreach (var item in FINISHED)
                {
                    CAR_BASE_MANAGE CarInfo = CarBase_Service.Affairs_QueryByCarNo(item.CARS_NO);
                    PmPondBillContition condition = new PmPondBillContition();
                    condition.CarNo = item.CARS_NO;
                    condition.InTime = item.IN_TIME;
                    condition.OutTime = item.OUT_TIME;

                    var PM_Pond_Bill_Car = pondBillService.Affairs_QueryByNetDateTime(condition);
                    //var pm = pondBillService.Affairs_QueryByCarNo("苏NHE095");
                    if (CarInfo == null) continue;
                    //如果没有过磅记录删掉数据里的重量和物料
                    if (PM_Pond_Bill_Car == null || PM_Pond_Bill_Car?.Count == 0)
                    {
                        //if (item.IN_MATERIAL != null || item.IN_WEIGHT != null
                        //    || item.OUT_MATERIAL != null || item.OUT_WEIGHT != null)
                        //{
                        //    item.IN_MATERIAL = inMaterial.ToString();
                        //    item.IN_WEIGHT = inWeight.ToString();
                        //    item.OUT_MATERIAL = outMaterial.ToString();
                        //    item.OUT_WEIGHT = outWeight.ToString();
                        //    item.SPECIFIC_MATERIAL = "";
                        //    item.MATERIALLEVEL = MATERIALLEVEL.ToString();
                        //    int sql2 = (int)RECORD_FINISHED_Service.Affairs_Update(item);
                        //    continue;
                        //}
                        //else
                        //{
                        //    continue;
                        //}
                        continue;
                    }
                    var Main = AUTHORIZATION_MAIN_Service.Affairs_QueryTopForObjectById(item.AUTHORIZATION_ID);
                    var QueryParamsCondition = new QueryParamsCondition();

                    if (!(item.AUTHORIZATION_ID == null || item.AUTHORIZATION_ID == ""))
                    {
                        QueryParamsCondition.Id = item.AUTHORIZATION_ID.ToString();
                        QueryParamsCondition.InTime = item.IN_TIME.ToString();
                        QueryParamsCondition.OutTime = item.OUT_TIME.ToString();
                        var inRecord = INRECORD_Service.Affairs_QueryById(QueryParamsCondition);

                        if (Main != null && PM_Pond_Bill_Car.Count > 0 && PM_Pond_Bill_Car[0]?.NetWeight != null)
                        {
                            foreach (var value in PM_Pond_Bill_Car)
                            {
                                //如果物料是null查main表
                                if (value.MaterielName == null)
                                {
                                    var AuthContition2 = new AuthContition2();
                                    AuthContition2.BillTime = (DateTime)value.NetDateTime;
                                    AuthContition2.CarNo = item.CARS_NO;
                                    var main2 = AUTHORIZATION_MAIN_Service.Affairs_QueryForTopObjectByQueryCarNoAndTime(AuthContition2);
                                    if (main2 == null || main2?.METERIALNAME == null)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        value.MaterielName = main2.METERIALNAME;
                                    }
                                }

                                var BUSINESS = BUSINESSInfoService.Affairs_QueryById(value.I_BBusinessId);
                                //string H = LEVELONEQueryForObjectByMaterielName(value.MaterielName);
                                //if (H != "H型钢" || H != "单拼T型钢")
                                //{
                                //    continue;
                                //}


                                switch (CarInfo.TYPE_OF)
                                {
                                    case "H": // 货车业务
                                        if (Main.AUTHORIZAITONTYPE == 0) // 临时权限（计量）
                                        {
                                            if ((bool)(BUSINESS?.C_BusinessName.Contains("采购")))
                                            {
                                                AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                            }
                                            else if ((bool)(BUSINESS?.C_BusinessName.Contains("销售")))
                                            {
                                                AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                            }
                                            else if (BUSINESS.I_IntId == 11 || BUSINESS.I_IntId == 12 || BUSINESS.I_IntId == 15)
                                            {
                                                AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                value.MaterielName = "移库Y-" + value.MaterielName;
                                            }
                                            else
                                            {
                                                if (Main.BUSSINESSTYPE == 0) // 采购
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else // 销售
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                            }
                                        }
                                        if (Main.AUTHORIZAITONTYPE != 0) //else // 长期权限（访客货车）
                                        {
                                            AppendMaterial(MATERIALLEVEL, Main.METERIALNAME);
                                            AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);


                                        }
                                        item.IN_MATERIAL = inMaterial.ToString();
                                        item.IN_WEIGHT = inWeight.ToString();
                                        item.OUT_MATERIAL = outMaterial.ToString();
                                        item.OUT_WEIGHT = outWeight.ToString();
                                        item.SPECIFIC_MATERIAL = value.MaterielName;

                                        item.MATERIALLEVEL = MATERIALLEVEL.ToString();
                                        int sql2 = (int)RECORD_FINISHED_Service.Affairs_Update(item);
                                        count++;
                                        break;



                                    case "CN": // 厂内车辆
                                        if (Main.AUTHORIZAITONTYPE == 0) // 临时权限
                                        {
                                            if (Main.METERIALNAME != value.MaterielName)
                                            {
                                                if (inRecord != null && value.NetDateTime > inRecord?.IN_TIME)
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else if ((bool)(BUSINESS?.C_BusinessName.Contains("采购")))
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else if ((bool)(BUSINESS?.C_BusinessName.Contains("销售")))
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else if (BUSINESS.I_IntId == 11 || BUSINESS.I_IntId == 12 || BUSINESS.I_IntId == 15)
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                    value.MaterielName = "移库Y-" + value.MaterielName;
                                                }
                                            }
                                            else
                                            {
                                                if ((bool)(BUSINESS?.C_BusinessName.Contains("采购")))
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else if ((bool)(BUSINESS?.C_BusinessName.Contains("销售")))
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                }
                                                else if (BUSINESS.I_IntId == 11 || BUSINESS.I_IntId == 12 || BUSINESS.I_IntId == 15)
                                                {
                                                    AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                    AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                    value.MaterielName = "移库Y-" + value.MaterielName;
                                                }
                                                else
                                                {
                                                    if (Main.BUSSINESSTYPE == 0) // 采购
                                                    {
                                                        AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                        AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                    }
                                                    else // 销售
                                                    {
                                                        AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                        AppendMaterialAndCalculateWeight(outMaterial, outWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                                    }
                                                }
                                            }
                                        }
                                        else // 长期权限
                                        {
                                            if (inRecord != null && value.NetDateTime > inRecord.IN_TIME)
                                            {
                                                AppendMaterial(MATERIALLEVEL, value.MaterielName);
                                                AppendMaterialAndCalculateWeight(inMaterial, inWeight, LEVELONEQueryForObjectByMaterielName(value.MaterielName), value.NetWeight);
                                            }
                                        }
                                        item.IN_MATERIAL = inMaterial.ToString();
                                        item.IN_WEIGHT = inWeight.ToString();
                                        item.OUT_MATERIAL = outMaterial.ToString();
                                        item.OUT_WEIGHT = outWeight.ToString();
                                        if (item.IN_MATERIAL == "" && item.OUT_MATERIAL == "")
                                        {
                                            item.SPECIFIC_MATERIAL = Main.METERIALNAME;
                                        }
                                        else
                                        {
                                            item.SPECIFIC_MATERIAL = value.MaterielName;
                                        }
                                        //item.SPECIFIC_MATERIAL = value.MaterielName;
                                        item.MATERIALLEVEL = MATERIALLEVEL.ToString();
                                        int sql = (int)RECORD_FINISHED_Service.Affairs_Update(item);
                                        count++;
                                        break;
                                }
                            }
                            inMaterial.Clear();
                            inWeight.Clear();
                            outMaterial.Clear();
                            outWeight.Clear();
                            MATERIALLEVEL.Clear();
                        }
                    }




                }
                MyMessageDxUtil.ShowWarning(count + "个数据被修改!");
            }
            catch (Exception ex) { }
        }


        //private string SelectSumIN_WEIGHT()
        //{
        //    string MATERIAL = "钢渣";
        //    decimal totalWeight = 0M;
        //    var FINISHED = RECORD_FINISHED_Service.Affairs_QueryForObjectBySum(MATERIAL);

        //    foreach (var item in FINISHED)
        //    {
        //        if (!string.IsNullOrEmpty(item.IN_MATERIAL) && !string.IsNullOrEmpty(item.IN_WEIGHT))
        //        {
        //            // 拆分物料和重量
        //            var materials = item.IN_MATERIAL.Split(';');
        //            var weights = item.IN_WEIGHT.Split(';');

        //            // 查找煤类的位置
        //            for (int i = 0; i < materials.Length; i++)
        //            {
        //                if (i < weights.Length && materials[i].Contains(MATERIAL))
        //                {
        //                    if (decimal.TryParse(weights[i].Trim(), out decimal weightValue))
        //                    {
        //                        totalWeight += weightValue;
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    return totalWeight.ToString("F2");
        //}


        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        //修改DOOR_CARS_RECORD_FINISHED表9月1日以后物料数据一次性方法，物料改成一级物料
        private int LEVELONE()
        {
            object sql = 0;
            var FINISHED = RECORD_FINISHED_Service.Affairs_QueryForObjectByLEVELONE("");

            for (int i = 0; i < FINISHED.Count; i++)
            {
                // 检查IN_MATERIAL是否包含分号（多个物料）
                if (FINISHED[i].OUT_MATERIAL.Contains(";"))
                {
                    // 分割成物料数组
                    string[] materialArray = FINISHED[i].OUT_MATERIAL.Split(';');
                    List<string> materialNameList = new List<string>();

                    //如果2个物料名称相同
                    if (materialArray[0].Equals(materialArray[1]))
                    {

                        string MATERIALNAME = LEVELONEQueryForObjectByMaterielName(materialArray[0]);
                        if (MATERIALNAME != null)
                        {
                            FINISHED[i].OUT_MATERIAL = MATERIALNAME;
                            sql = RECORD_FINISHED_Service.Affairs_Update(FINISHED[i]);
                        }
                    }
                    else
                    {
                        // 遍历每个物料进行查询
                        for (int j = 0; j < materialArray.Length; j++)
                        {
                            string materialCode = materialArray[j].Trim();
                            if (!string.IsNullOrEmpty(materialCode))
                            {
                                string materialName = LEVELONEQueryForObjectByMaterielName(materialCode);
                                // 如果查询到名称则使用名称，否则使用原编码
                                materialNameList.Add(materialName ?? materialCode);
                            }
                        }

                        // 将查询结果用分号连接
                        string combinedMaterialName = string.Join(";", materialNameList);
                        FINISHED[i].OUT_MATERIAL = combinedMaterialName;
                        sql = RECORD_FINISHED_Service.Affairs_Update(FINISHED[i]);
                    }

                }
                //else
                //{
                //    // 单个物料的处理（保持原有逻辑）
                //    string MATERIALNAME = LEVELONEQueryForObjectByMaterielName(FINISHED[i].IN_MATERIAL);
                //    if (MATERIALNAME != null)
                //    {
                //        FINISHED[i].IN_MATERIAL = MATERIALNAME;
                //        sql = RECORD_FINISHED_Service.Affairs_Update(FINISHED[i]);
                //    }
                //}
            }
            return (int)sql;
        }

        //合并物料与重量方法
        private void AppendMaterialAndCalculateWeight(StringBuilder materialSb, StringBuilder weightSb, string material, decimal? weight)
        {
            // 检查物料和重量参数
            if (string.IsNullOrEmpty(material)) return;

            // 检查物料是否已经存在（按分号分割检查）
            string currentMaterials = materialSb.ToString();
            string[] existingMaterials = currentMaterials.Split(';');

            // 检查重量数组（与物料对应）
            string currentWeights = weightSb.ToString();
            string[] existingWeights = currentWeights.Split(';');

            // 查找物料是否已存在
            int existingIndex = -1;
            for (int i = 0; i < existingMaterials.Length; i++)
            {
                if (existingMaterials[i].Equals(material, StringComparison.OrdinalIgnoreCase))
                {
                    existingIndex = i;
                    break;
                }
            }

            if (existingIndex >= 0)
            {
                // 物料已存在，累加重量
                if (weight.HasValue)
                {
                    // 解析现有重量
                    if (decimal.TryParse(existingWeights[existingIndex], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal existingWeight))
                    {
                        decimal newWeight = existingWeight + weight.Value;
                        existingWeights[existingIndex] = newWeight.ToString("0.00", CultureInfo.InvariantCulture);

                        // 重新构建重量StringBuilder
                        weightSb.Clear();
                        weightSb.Append(string.Join(";", existingWeights));
                    }
                }
            }
            else
            {
                // 物料不存在，添加新物料和重量
                if (materialSb.Length > 0)
                    materialSb.Append(';');
                materialSb.Append(material);

                if (weightSb.Length > 0)
                    weightSb.Append(';');

                string weightValue = weight.HasValue ? weight.Value.ToString("0.00", CultureInfo.InvariantCulture) : "0.00";
                weightSb.Append(weightValue);
            }
        }

        //针对只有进场和出场记录的数据补录进出场记录开发
        //private void INorOUTCar()
        //{
        //    try
        //    {


        //        // 1. 查询入厂记录
        //        var authorizationMain = AUTHORIZATION_MAIN_Service.Affairs_QueryTopForObjectByCarNo("苏DJE553");//车号
        //        var inRecord = INRECORD_Service.Affairs_QueryById2(4183979);
        //        var outRecord = OUTRECORD_Service.Affairs_QueryTopById(4106688);
        //        if (inRecord == null || inRecord.ISMATCH != 0) return;

        //        // 2. 创建完成记录对象
        //        var finishedRecord = new DOOR_CARS_RECORD_FINISHED
        //        {
        //            AUTHORIZATION_ID = authorizationMain.ID.ToString(),
        //            CARS_NO = inRecord.CARS_NO,
        //            COMPANYID = outRecord.OUT_CHANNEL_NAME == "八号门出口"
        //                ? "86b101c9-74e4-414c-83ff-86552536980d"
        //                : "82951552-8892-4f74-8827-f988aaf292e7",
        //            INTISACTIVE = 1,
        //            INTISDELETE = 1,
        //            // 入厂信息
        //            IN_AREA_ID = inRecord.AREA_ID,
        //            IN_CARS_NO = inRecord.IN_CARS_NO,
        //            IN_CARS_PICPATH = inRecord.IN_CARS_PICPATH,
        //            IN_CARS_PICPATH_NEW = inRecord.IN_CARS_PICPATHNEW,
        //            IN_CARS_PLATECOLOR = inRecord.IN_CARS_PLATECOLOR,
        //            IN_CHANNEL_ID = "",
        //            IN_CHANNEL_NAME = inRecord.IN_CHANNEL_NAME,
        //            IN_CHANNEL_NO = inRecord.IN_CHANNEL_NO,
        //            IN_CONTROLLER_ID = inRecord.IN_CONTROLLER_ID.ToString(),
        //            IN_MEDIUM = inRecord.IN_MEDIUM,
        //            IN_TIME = inRecord.IN_TIME,
        //            // 出厂信息
        //            OUT_AREA_ID = outRecord.AREA_ID,
        //            OUT_CARS_NO = outRecord.OUT_CARS_NO,
        //            OUT_CARS_PICPATH = outRecord.OUT_CARS_PICPATH,
        //            OUT_CARS_PICPATH_NEW = outRecord.OUT_CARS_PICPATHNEW,
        //            OUT_CHANNEL_ID = outRecord.OUT_CHANNEL_ID,
        //            OUT_CARS_PLATECOLOR = outRecord.OUT_CARS_PLATECOLOR,
        //            OUT_CHANNEL_NAME = outRecord.OUT_CHANNEL_NAME,
        //            OUT_CHANNEL_NO = outRecord.OUT_CHANNEL_NO,
        //            OUT_CONTROLLER_ID = outRecord.OUT_CONTROLLER_ID,
        //            OUT_TIME = outRecord.OUT_TIME,
        //            // 状态与管理信息
        //            RECORD_STATUS = "3",
        //            CREATEUSERID = "自动新增",
        //            UPDATEUSERID = "自动新增",
        //            MG_NO = inRecord.MG_NO,
        //            DZ_NO = inRecord.DZ_NO,
        //            OUT_DZ_NO = outRecord.DZ_NO,
        //            // 初始化物料和重量
        //            IN_MATERIAL = string.Empty,
        //            IN_WEIGHT = string.Empty,
        //            OUT_MATERIAL = string.Empty,
        //            OUT_WEIGHT = string.Empty,
        //            // 二级物料
        //            MATERIALLEVEL = outRecord.MATERIAL
        //        };




        //        // 4. 插入完成记录
        //        int i = (int)RECORD_FINISHED_Service.Affairs_Insert(finishedRecord);
        //        int j = 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error($"完整记录生成错误: {ex.Message}\n{ex.StackTrace}");
        //    }
        //}

        private void AppendMaterialAndCalculateWeight2(StringBuilder materialSb, StringBuilder weightSb, string material, decimal? weight)
        {
            materialSb.Clear();
            weightSb.Clear();
            materialSb.Append(material);
            weightSb.Append(weight);
        }



    }
}