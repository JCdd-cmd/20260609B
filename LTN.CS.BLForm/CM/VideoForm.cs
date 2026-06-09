using Common.Logging;
using DevExpress.XtraEditors;
using FastDFS.Client;
using FastDFS.Client.Common;
using LTN.CS.Base;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLForm.Common;
using LTN.CS.BLHardSDK.SDKInterface;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLForm.CM
{
    public partial class VideoForm : CoreForm
    {
        bool stratinflag = true;
        bool stratoutflag = true;
        Thread cstTreadin;
        Thread cstTreadout;
        public delegate void Settext(TextEdit txt, TextEdit time, string text); //首先声明一个委托
        public delegate void SettextNew(Label txt, string text);
        public List<LoginInfoCarRec> mUserIdList = new List<LoginInfoCarRec>();
        public List<int> mlRealHandleList = new List<int>();
        public string Url = "http://192.168.100.17:8080/carInterface/uploadImageForFastDfs";
        private ILog log = null;
        public delegate void SendMainForm(Object str);

        public static SendMainForm sendMain;
        private void SettxtBox(TextEdit txt, TextEdit time, string tex)  //写一个方法
        {
            if (txt.InvokeRequired)
            {
                Settext set = new Settext(SettxtBox);
                txt.Invoke(set, new object[] { txt, time, tex });
            }
            else
            {
                txt.Text = tex.Substring(0, 12);
                time.Text = tex.Substring(12, 25);
            }
        }

        private void SettxtBoxOne(Label txt,  string tex)  //写一个方法
        {
            if (txt.InvokeRequired)
            {
                SettextNew set = new SettextNew(SettxtBoxOne);
                txt.Invoke(set, new object[] { txt, tex });
            }
            else
            {
                txt.Text = tex;
            }
        }

        public void startin()
        {
            while (stratinflag)
            {
                try
                {
                    Thread.Sleep(30);
                    SettxtBox(textEdit3, textEdit4, GolCom.carInResult.carPlateNo.PadLeft(12, ' ') + GolCom.carInResult.opratetime.ToString().PadRight(25, ' '));
                    SettxtBoxOne(label3, GolCom.carInResult.carPlateColor);
                    SettxtBoxOne(label5, GolCom.carInResult.carAppendInfo);
                }
                catch (Exception)
                {
                }
            }
        }

        public void startout()
        {
            while (stratoutflag)
            {
                try
                {
                    Thread.Sleep(30);
                    SettxtBox(textEdit1, textEdit2, GolCom.carOutResult.carPlateNo.PadLeft(12, ' ') + GolCom.carOutResult.opratetime.ToString().PadRight(25, ' '));
                    SettxtBoxOne(label4, GolCom.carOutResult.carPlateColor);
                    SettxtBoxOne(label6, GolCom.carOutResult.carAppendInfo);
                }
                catch (Exception)
                {
                }
            }
        }
        public VideoForm()
        {
            InitializeComponent();
           // Control.CheckForIllegalCrossThreadCalls = false;
        }

        public IDOOR_CARS_INRECORD_Service InService { get; set; }
        public IDOOR_CARS_OUTRECORD_Service OutService { get; set; }
        public ICAR_BASE_MANAGE_Service CarService { get; set; }
        public VideoForm(IDOOR_CARS_INRECORD_Service INRECORD_Service, IDOOR_CARS_OUTRECORD_Service OUTRECORD_Service, ICAR_BASE_MANAGE_Service CarBase_Service)
        {
            InitializeComponent();
            this.InService = INRECORD_Service;
            this.OutService = OUTRECORD_Service;
            this.CarService = CarBase_Service;
            log = LogManager.GetLogger(this.GetType());
            //Control.CheckForIllegalCrossThreadCalls = false;
        }



        private void VideoForm_Load(object sender, EventArgs e)
        {
            bool initHandle = CHCNetSDK.NET_DVR_Init();
            if (Directory.Exists("D:\\抓拍图片"))
            {
                dir = "D:\\抓拍图片";
            }
            else
            {
                DirectoryInfo d = Directory.CreateDirectory("D:\\抓拍图片");
                dir = "D:\\抓拍图片";
            }
            CHCNetSDK.NET_DVR_SetLogToFile(3, dir,false);
            VideoConnect();
            cstTreadin = new Thread(new ThreadStart(startin));
            cstTreadin.IsBackground = true;
            cstTreadin.Start();
            cstTreadout = new Thread(new ThreadStart(startout));
            cstTreadout.IsBackground = true;
            cstTreadout.Start();
        }
       public void StopViewAndLoginOut()
        {
            if (mlRealHandleList.Count>0)
            {
                for (int i = 0; i < mlRealHandleList.Count; i++)
                {
                   CHCNetSDK.NET_DVR_StopRealPlay(mlRealHandleList[i]);
                }
            }
            if (mUserIdList.Count>0)
            {
                for (int i = 0; i < mUserIdList.Count; i++)
                {
                    CHCNetSDK.NET_DVR_Logout(mUserIdList[i].mUserId);
                }
            }
        }
        private void VideoForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            stratinflag = false;
            stratoutflag = false;
            if (cstTreadin != null)
            {
                cstTreadin.Abort();
                cstTreadin.Join();
            }
            if (cstTreadout != null)
            {
                cstTreadout.Abort();
                cstTreadout.Join();
            }
            if (sendMain!=null)
            {
                sendMain(null);
            }
            StopViewAndLoginOut();
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            if (tableLayoutPanel1.RowStyles[0].Height == 5000)
            {
                tableLayoutPanel1.RowStyles[0].Height = 40;
                tableLayoutPanel1.ColumnStyles[0].Width = 50;
            }
            else
            {
                tableLayoutPanel1.RowStyles[0].Height = 5000;
                tableLayoutPanel1.ColumnStyles[0].Width = 5000;
            }
        }

        private void panel2_DoubleClick(object sender, EventArgs e)
        {
            if (tableLayoutPanel1.RowStyles[0].Height == 5000)
            {
                tableLayoutPanel1.RowStyles[0].Height = 40;
                tableLayoutPanel1.ColumnStyles[1].Width = 50;

            }
            else
            {
                tableLayoutPanel1.RowStyles[0].Height = 5000;
                tableLayoutPanel1.ColumnStyles[1].Width = 5000;
            }
        }

        private void panel3_DoubleClick(object sender, EventArgs e)
        {
            if (tableLayoutPanel1.RowStyles[1].Height == 5000)
            {
                tableLayoutPanel1.RowStyles[1].Height = 40;
                tableLayoutPanel1.ColumnStyles[0].Width = 50;

            }
            else
            {
                tableLayoutPanel1.RowStyles[1].Height = 5000;
                tableLayoutPanel1.ColumnStyles[0].Width = 5000;
            }
        }

        private void panel4_DoubleClick(object sender, EventArgs e)
        {
            if (tableLayoutPanel1.RowStyles[1].Height == 5000)
            {
                tableLayoutPanel1.RowStyles[1].Height = 40;
                tableLayoutPanel1.ColumnStyles[1].Width = 50;
            }
            else
            {
                tableLayoutPanel1.RowStyles[1].Height = 5000;
                tableLayoutPanel1.ColumnStyles[1].Width = 5000;
            }
        }
        public CHCNetSDK.NET_DVR_USER_LOGIN_INFO struLogInfo;
        public CHCNetSDK.LOGINRESULTCALLBACK LoginCallBack = null;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V40 DeviceInfo;
 
        public void ShowViewFor40(string LoginIp, string UserName, string Pwd, Panel Panel)
        {
            struLogInfo = new CHCNetSDK.NET_DVR_USER_LOGIN_INFO();
            //设备IP地址或者域名
            byte[] byIP = System.Text.Encoding.Default.GetBytes(LoginIp);
            struLogInfo.sDeviceAddress = new byte[129];
            byIP.CopyTo(struLogInfo.sDeviceAddress, 0);

            //设备用户名
            byte[] byUserName = System.Text.Encoding.Default.GetBytes(UserName);
            struLogInfo.sUserName = new byte[64];
            byUserName.CopyTo(struLogInfo.sUserName, 0);

            //设备密码
            byte[] byPassword = System.Text.Encoding.Default.GetBytes(Pwd);
            struLogInfo.sPassword = new byte[64];
            byPassword.CopyTo(struLogInfo.sPassword, 0);
            struLogInfo.wPort = ushort.Parse("8000");//设备服务端口号
            struLogInfo.cbLoginResult = LoginCallBack;
            struLogInfo.bUseAsynLogin = false; //是否异步登录：0- 否，1- 是 
            DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V40();
            //登录设备 Login the device
            int  m_lUserID = CHCNetSDK.NET_DVR_Login_V40(ref struLogInfo, ref DeviceInfo);
            if (m_lUserID > 0)
            {
                LoginInfoCarRec CarmerInfo = new LoginInfoCarRec();
                CarmerInfo.LoginIp = LoginIp;
                CarmerInfo.mUserId = m_lUserID;
                mUserIdList.Add(CarmerInfo);
            }
            else
            {
                uint error = CHCNetSDK.NET_DVR_GetLastError();
                log.Error("登录错误:" + error);
            }
          
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo.hPlayWnd = Panel.Handle;//预览窗口
            lpPreviewInfo.lChannel = 1;//预te览的设备通道
            lpPreviewInfo.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo.byProtoType = 0;
            lpPreviewInfo.byPreviewMode = 0;
            IntPtr pUser = new IntPtr();//用户数据
            //打开预览 Start live view 
            int  m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, null/*RealData*/, pUser);
            if (m_lRealHandle>0)
            {
                mlRealHandleList.Add(m_lRealHandle);
                log.Error("预览成功");
            }
            if (m_lRealHandle < 0)
            {
                uint  iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                log.Error("预览错误:" + iLastErr);
            }
        }

        public void VideoConnect()
        {
            if (GolCom.gi_Cars_Guard_Controllerlist != null && GolCom.gi_Cars_Guard_Controllerlist.Count > 0)
            {
                foreach (Control control in this.tableLayoutPanel1.Controls)
                {
                    if (control is Panel)
                    {
                        if (control.Tag.ToString() == "00")
                        {
                            if (GolCom.gi_Cars_Guard_Controllerlist.Where(x => x.CAMERA_TYPE == "0").FirstOrDefault() != null) //rukou 
                            {
                                DOOR_DISCERN_DEVICE deviceIn = new DOOR_DISCERN_DEVICE();
                                deviceIn = GolCom.gi_Cars_Guard_Controllerlist.Where(x => x.CAMERA_TYPE == "0").FirstOrDefault();
                                string LoginIp = deviceIn.CAMERA_IP;
                                string userName = deviceIn.CAMERA_NAME;
                                string pwd = deviceIn.CAMERA_PSW;
                                ShowViewFor40(LoginIp, userName, pwd, panel1);                        
                            }
                        }
                        if (control.Tag.ToString() == "10") //34摄像机，不能登录
                        {
                            if (GolCom.gi_Cars_Guard_Controllerlist.Where(x => x.CAMERA_TYPE == "1").FirstOrDefault() != null)
                            {
                                DOOR_DISCERN_DEVICE deviceIn = new DOOR_DISCERN_DEVICE();
                                deviceIn = GolCom.gi_Cars_Guard_Controllerlist.Where(x => x.CAMERA_TYPE == "1").FirstOrDefault();
                                string LoginIp = deviceIn.CAMERA_IP;
                                string userName = deviceIn.CAMERA_NAME;
                                string pwd = deviceIn.CAMERA_PSW;
                                ShowViewFor40(LoginIp, userName, pwd, panel2);
                            }
                        }                   
                    }
                }
            }
            else
            {
                log.Error("没有找到相机");
            }
        }
        public string LedMessage = "";
        /// <summary>
        /// 入厂手动开闸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            OpenGateForChannel("0");          
            var imgRst = CaptureInPhoto("0");//抓拍           
            if (textEdit5.Text!=string.Empty) //车号不为空
            {
                CAR_BASE_MANAGE CarInfo= CarService.Affairs_QueryByCarNo(textEdit5.Text.Trim());
                ProcessRecordForIn(CarInfo,GolCom.AreaBaseInfo,GolCom.DoorBaseInfo, textEdit5.Text.Trim(), "黄", imgRst);
            }
            else
            {
                ProcessRecordForIn(null, GolCom.AreaBaseInfo, GolCom.DoorBaseInfo, "", "黄", imgRst);
            }
            //存入厂记录
        }
        string dir = "";
        string ImagPath = "";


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
                var headIn =  GolCom.LoginCapture.Where(x => x.channelType == "0" && x.controllerName == "车头抓拍").ToList();
                var bodyIn = GolCom.LoginCapture.Where(x => x.channelType == "0" && x.controllerName == "车厢抓拍").ToList();
                try
                {
                    //车头
                    foreach (var item in headIn)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "InHead" + Guid.NewGuid() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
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
                        }
                        info.imgUrl = ImagPath;
                        info.imageType = "0";
                        dirUrl.Add(info);
                    }
                    //车厢
                    foreach (var item in bodyIn)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "InBody" + Guid.NewGuid() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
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
                        }
                        else
                        {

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
                var headOut = GolCom.LoginCapture.Where(x => x.channelType == "1" && x.controllerName == "车头抓拍").ToList();
                var bodyOut = GolCom.LoginCapture.Where(x => x.channelType == "1" && x.controllerName == "车厢抓拍").ToList();
                try
                {
                    //车头
                    foreach (var item in headOut)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "OutHead" + Guid.NewGuid() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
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
                        }
                        info.imgUrl = ImagPath;
                        info.imageType = "0";
                        dirUrl.Add(info);
                    }
                    //车厢
                    foreach (var item in bodyOut)
                    {
                        ImageInfo info = new ImageInfo();
                        string ImagPath = "D:\\抓拍图片\\" + "OutBody" + Guid.NewGuid() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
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
                        }
                        else
                        {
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




        public string UploadImage(string uploadUrl, string imgPath, string fileparameter = "file")
        {
            HttpWebRequest request = WebRequest.Create(uploadUrl) as HttpWebRequest;
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            string boundary = DateTime.Now.Ticks.ToString("X"); // 随机分隔线
            request.ContentType = "multipart/form-data;charset=utf-8;boundary=" + boundary;
            byte[] itemBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
            byte[] endBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
            int pos = imgPath.LastIndexOf("/");
            string fileName = imgPath.Substring(pos + 1);

            //请求头部信息
            StringBuilder sbHeader = new StringBuilder(string.Format("Content-Disposition:form-data;name=\"" + fileparameter + "\";filename=\"{0}\"\r\nContent-Type:application/octet-stream\r\n\r\n", fileName));
            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(sbHeader.ToString());

            FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read);
            byte[] bArr = new byte[fs.Length];
            fs.Read(bArr, 0, bArr.Length);
            fs.Close();

            Stream postStream = request.GetRequestStream();
            postStream.Write(itemBoundaryBytes, 0, itemBoundaryBytes.Length);
            postStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);
            postStream.Write(bArr, 0, bArr.Length);
            postStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
            postStream.Close();

            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            Stream instream = response.GetResponseStream();
            StreamReader sr = new StreamReader(instream, Encoding.UTF8);
            string content = sr.ReadToEnd();
            return content;
        }


        public void ProcessRecordForOut(CAR_BASE_MANAGE Authorization, DOOR_AREA_MSG AreaInfo, DOOR_BASE_MANAGE DoorInfo, string CarNo, string PlateColor, List<ImageInfo> imageInfos)
        {
            DOOR_CARS_OUTRECORD OutRecord = new DOOR_CARS_OUTRECORD();
            if (Authorization != null)
            {
                OutRecord.OUT_CARS_DETAILTYPE = Authorization.CARS_TYPE;
                if (Authorization.CARS_COLOR == "1")
                {
                    OutRecord.OUT_CARS_PLATECOLOR = "蓝";
                }
                if (Authorization.CARS_COLOR == "2")
                {
                    OutRecord.OUT_CARS_PLATECOLOR = "黄";
                }
            }
            OutRecord.AREA_ID = AreaInfo.Id.ToString();
            OutRecord.CARS_NO = CarNo;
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
            OutRecord.OUT_CARS_NO = CarNo;
            OutRecord.OUT_CARS_PICPATH = imageInfos == null ? "" : (imageInfos.Where(x => x.imageType == "0").FirstOrDefault()==null?"": imageInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl) ;
            OutRecord.OUT_CARS_PICPATHNEW = imageInfos == null ? "" : (imageInfos.Where(x => x.imageType == "1").FirstOrDefault() == null ? "" : imageInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl);
            OutRecord.OUT_CHANNEL_ID = "";
            OutRecord.OUT_CHANNEL_NAME = DoorInfo.PAST_NAME + "出口";
            OutRecord.OUT_CHANNEL_NO = "";
            OutRecord.OUT_CONTROLLER_ID = "";
            OutRecord.OUT_MEDIUM = 1;
            OutRecord.OUT_RECORD_STATUS = "1";
            OutRecord.UPDATEUSERID = "系统管理员";
            object OuRecord = OutService.Affairs_Insert(OutRecord);
        }

        public void ProcessRecordForIn(CAR_BASE_MANAGE CarInfo, DOOR_AREA_MSG AreaInfo, DOOR_BASE_MANAGE DoorInfo, string CarNo, string PlateColor, List<ImageInfo> imgInfos)
        {
            DOOR_CARS_INRECORD InRecord = new DOOR_CARS_INRECORD();
            if (CarInfo != null)
            {            
                InRecord.IN_CARS_DETAILTYPE = CarInfo.CARS_TYPE;
                if (CarInfo.CARS_COLOR == "1")
                {
                   InRecord.IN_CARS_PLATECOLOR = "蓝";
                }
                if (CarInfo.CARS_COLOR == "2")
                {
                    InRecord.IN_CARS_PLATECOLOR = "黄";
                }
            }
            InRecord.AREA_ID = AreaInfo.Id.ToString();
            InRecord.CARS_NO = CarNo;            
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
            InRecord.IN_CARS_NO = CarNo;
            InRecord.IN_CARS_PICPATH = imgInfos == null ? "" : (imgInfos.Where(x => x.imageType == "0").FirstOrDefault()==null?"": imgInfos.Where(x => x.imageType == "0").FirstOrDefault().imgUrl) ;
            InRecord.IN_CARS_PICPATHNEW = imgInfos == null ? "" :( imgInfos.Where(x => x.imageType == "1").FirstOrDefault()==null?"": imgInfos.Where(x => x.imageType == "1").FirstOrDefault().imgUrl) ;
            InRecord.IN_CHANNEL_NAME = DoorInfo.PAST_NAME + "入口";
            InRecord.IN_CHANNEL_NO = "";           
            InRecord.IN_CONTROLLER_ID = 1;
            InRecord.IN_MEDIUM = 1;
            InRecord.ISMATCH = 1;
            InRecord.UPDATEUSERID = "系统管理员";             
            object rsInRecord = InService.Affairs_Insert(InRecord);
        }

        /// <summary>
        /// 出厂手动开闸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            OpenGateForChannel("1");
             var ImgRst = CaptureInPhoto("1");//抓拍
            if (textEdit6.Text != string.Empty) //车号不为空
            {
                CAR_BASE_MANAGE CarInfo = CarService.Affairs_QueryByCarNo(textEdit6.Text.Trim());
                ProcessRecordForOut(CarInfo, GolCom.AreaBaseInfo, GolCom.DoorBaseInfo, textEdit6.Text.Trim(), "黄", ImgRst);
            }
            else
            {
                ProcessRecordForOut(null, GolCom.AreaBaseInfo, GolCom.DoorBaseInfo, "", "黄", ImgRst);
            }
        }

       public  void OpenGateForChannel(string Channel)
        {
            try
            {
                LoginInfoCarRec loginUser = GolCom.LoginCarList.Where(x => x.ChannelType == Channel).FirstOrDefault();
                if (loginUser != null)
                {
                    ControlGateDoor(loginUser);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }          
        }

        private bool ControlGateDoor(LoginInfoCarRec loginInfoCarRec)
        {
            bool flag = false;
            CHCNetSDK.NET_DVR_BARRIERGATE_CFG openInfo = new CHCNetSDK.NET_DVR_BARRIERGATE_CFG();
            openInfo.dwSize = 24;
            openInfo.byBarrierGateCtrl = 1;
            openInfo.byLaneNo = 1;
            openInfo.dwChannel = 1;
            uint dwSize1 = (uint)Marshal.SizeOf(openInfo);
            IntPtr ptrAcsParam = Marshal.AllocHGlobal((int)dwSize1);
            Marshal.StructureToPtr(openInfo, ptrAcsParam, false);
            flag = CHCNetSDK.NET_DVR_RemoteControl(loginInfoCarRec.mUserId, (uint)3128, ptrAcsParam, dwSize1);
            return flag;
        }

        private void textEdit5_EditValueChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 进口远程重启
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            //1 获取非车牌识别的摄像机， 2  登录摄像机 3 调用远程重启功能
            List<LoginInfoForCapture> CaptureInfo = GolCom.LoginCapture.Where(x => x.channelType == "0").ToList();
            if (CaptureInfo != null&& CaptureInfo.Count>0)
            {
                foreach (var item in CaptureInfo)
                {
                    CHCNetSDK.NET_DVR_RebootDVR(item.mUserId);
                }
            }
            MessageBox.Show("相机重启成功");
        }

        /// <summary>
        /// 出口远程重启
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            //1 获取非车牌识别的摄像机， 2  登录摄像机 3 调用远程重启功能
            List<LoginInfoForCapture> CaptureInfo = GolCom.LoginCapture.Where(x => x.channelType == "1").ToList();
            if (CaptureInfo != null && CaptureInfo.Count > 0)
            {
                foreach (var item in CaptureInfo)
                {
                    CHCNetSDK.NET_DVR_RebootDVR(item.mUserId);
                }
               
            }
            MessageBox.Show("相机重启成功");
        }
    }
 }
