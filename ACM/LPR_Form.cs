using ACM.BLL.Implement;
using ACM.BLL.Interface;
using ACM.Entity;
using ACM.Tool;
using HvDevSDK;
using LTN.CS.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ACMS
{
    public partial class LPR_Form :CoreForm
    {

        #region 画面加载与初始化
        private readonly DeviceTalk[] DeviceResult = new DeviceTalk[2];    //2路视频返回识别结果
        private readonly Hv_Base[] HvDevice = new Hv_Base[2];           //2路视频实现操作功能
        private delegate void ThreadDelegate();  //定义委托
        private readonly DeviceInfo[] DeviceInfoList = new DeviceInfo[2];
        private int DeviceCount;
        private string ForceIP_Out;
        private int ForceNum_Out;
        private string ForceIP_In;
        private int ForceNum_In;
        CarPlateRecognitionVO lpr;
        ICarPlateRecognitionDao lprdao;
        ICarCardDao cardao;
        string plateNo;
        public LPR_Form()
        {
            InitializeComponent();

            for (int i = 0; i < 2; i++)
            {
                DeviceResult[i] = new DeviceTalk();
                HvDevice[i] = new Hv_Base(DeviceResult[i]);
            }

            DeviceInfoList[0] = new DeviceInfo();
            DeviceInfoList[0].VideoHandle = pictureBox_VideoStream_Out.Handle; //视频1播放的窗口

            DeviceInfoList[1] = new DeviceInfo();
            DeviceInfoList[1].VideoHandle = pictureBox_VideoStream_In.Handle; //视频2播放的窗口

            DeviceCount = -1;

            ForceIP_Out = "";
            ForceNum_Out = -1;

            ForceIP_In = "";
            ForceNum_In = -1;
        }
        /// <summary>
        /// 窗体加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LPR_Form_Load(object sender, EventArgs e)
        {
            lprdao = new CarPlateRecognitionDaolmpl();
            cardao = new CarCardDaolmpl();

            comboBox_IP_Out.Text = GlobalVariate.CameraOutIP;
            comboBox_IP_In.Text = GlobalVariate.CameraInIP;


            DeviceResult[0].EventResultInfo += new DeviceTalk.ResultInfoDelegate(talk_EventResultInfo_Out);
            //DeviceResult[1].EventResultInfo += new DeviceTalk.ResultInfoDelegate(talk_EventResultInfo_In);

            try
            {
                if (DeviceInfoList[0].IPAddr == null && !string.IsNullOrEmpty(comboBox_IP_Out.Text))//当前视频未连接设备
                {
                    DeviceCount = 0;
                    DeviceInfoList[0].BaseDevice = HvDevice[0];
                    DeviceInfoList[0].IPAddr = comboBox_IP_Out.Text;
                    Thread td = new Thread(Connect_Out) { IsBackground = true };
                    td.Start();
                    ConnStaTime.Enabled = true;
                }

                if (DeviceInfoList[1].IPAddr == null && !string.IsNullOrEmpty(comboBox_IP_In.Text))//当前视频未连接设备
                {
                    DeviceCount = 1;
                    DeviceInfoList[1].BaseDevice = HvDevice[1];
                    DeviceInfoList[1].IPAddr = comboBox_IP_In.Text;
                    Thread td = new Thread(Connect_In) { IsBackground = true };
                    td.Start();
                    ConnStaTime.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }

        }

        /// <summary>
        /// 定时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ConnStaTime_Tick(object sender, EventArgs e)
        {
            if (DeviceInfoList[0].BaseDevice != null)
            {
                ConnSta0.Text = DeviceInfoList[0].BaseDevice.HvGetStatus();
            }
            else
            {
                ConnSta0.Text = "";
            }

            if (DeviceInfoList[1].BaseDevice != null)
            {
                ConnSta1.Text = DeviceInfoList[1].BaseDevice.HvGetStatus();
            }
            else
            {
                ConnSta1.Text = "";
            }
        }

        #endregion

        #region 出口
        /// <summary>
        /// 输出显示所有结果返回事件，包含附加信息  
        /// </summary>
        /// <param name="carResult"></param>
        public void talk_EventResultInfo_Out(HvResult carResult)
        {
            try
            {
                lpr = new CarPlateRecognitionVO();
                string platecolor = carResult.carPlateColor;
                plateNo = carResult.carPlateNo;
                string sourcePic = carResult.PicFile;
                string smallImagefileName = carResult.smallImageFile;

                ThreadDelegate td = () =>
                {

                    lpr.CarPlateNO = plateNo;
                    lpr.PlateColor = platecolor;
                    lpr.Time = DateTime.Now.ToString();

                    switch (platecolor)
                    {
                        case "蓝":
                            label_Result_Out.ForeColor = Color.White;
                            label_Result_Out.BackColor = Color.Blue;
                            break;
                        case "黄":
                            label_Result_Out.ForeColor = Color.Black;
                            label_Result_Out.BackColor = Color.Yellow;
                            break;
                        case "白":
                            label_Result_Out.ForeColor = Color.Black;
                            label_Result_Out.BackColor = Color.White;
                            break;
                        default:
                            break;
                    }
                    label_Result_Out.Text = plateNo;
                    if (picture_Small_Out.Image != null)
                    {
                        picture_Small_Out.Image = null;
                    }
                    if (smallImagefileName != "")
                    {
                        //picture_Small_Out.Image = Image.FromFile(smallImagefileName);
                    }
                    if (picture_Big_Out.Image != null)
                    {
                        picture_Big_Out.Image = null;
                    }
                    if (sourcePic != "")
                    {
                        //picture_Big_Out.Image = Image.FromFile(sourcePic);
                    }
                    if (lpr != null)
                    {
                        CarCardVO carVO = cardao.selectPlateNO_Info(lpr.CarPlateNO);
                        if (carVO != null)
                        {
                            //通过串口发车牌号
                            if (carVO.CarPlateNO != "")
                            {
                                string sendcarno = String.Format("{0}-{1}", carVO.CarPlateNO.Substring(0, 1), carVO.CarPlateNO.Substring(1, carVO.CarPlateNO.Length - 1));
                                sendData(sendcarno);
                            }




                            bool deviceInfo = DeviceInfoList[0].BaseDevice.TriggerSignal();
                            lpr.Attribute = (string.IsNullOrEmpty(GlobalVariate.OutDoorFlag) ? "未设置" : (GlobalVariate.OutDoorFlag));
                            bool result = lprdao.insert_Info(lpr);  //记录保存数据库
                        }
                    }
                };
                if (InvokeRequired)
                    Invoke(td);
                else
                    td();
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, ""); //记录异常
            }

        }

        /// <summary>
        /// 给串口发送数据
        /// </summary>
        /// <param name="sendStr"></param>
         public void sendData(string sendStr)
        {
            //SerialPort sp = new SerialPort();
            //sp.PortName = "COM4";
            //sp.BaudRate = 115200;
            //sp.Parity = Parity.None;
            //sp.DataBits = 8;
            //sp.StopBits = StopBits.One;
            //打开串口
            try
            {
                //if (!sp.IsOpen)
                //    sp.Open();
                //else
                //{
                //    //sp.Close();
                //    //sp.Open();
                //}
                //发送数据

                Encoding gb = System.Text.ASCIIEncoding.ASCII;
        byte[] bytes = gb.GetBytes(sendStr);
        string test = Conversion.StringToUnicode(sendStr);

        GolCom._weightMater3.SendCode(Conversion.GetSendData(test));
                //GolCom._weightMater1.SendCode(Conversion.GetSendData(test));
                //sp.Write(bytes, 0, bytes.Length);
                //sp.Write(sendStr);
                //sp.Close();
                //写本地日志writerLogFile(sendStr, "打牌异常1", "");
            }
            catch (Exception ee)
            {
                //sp.Close();
                //写本地日志writerLogFile(ee.Message + "----" + sendStr, "打牌异常", "");
            }
        }

        /// <summary>
        /// 设备连接
        /// </summary>
        private void Connect_Out()
        {
            try
            {
                bool ConnFlag = false;
                int IndexNum = -1;

                if (DeviceCount != -1)
                {
                    IndexNum = DeviceCount;
                    DeviceCount = -1;
                    string OtherInfo = null;
                    ConnFlag = DeviceInfoList[IndexNum].BaseDevice.ConnectDevice(
                                DeviceInfoList[IndexNum].VideoHandle,
                                DeviceInfoList[IndexNum].IPAddr,
                                ref OtherInfo);

                    if (ConnFlag)
                    {
                        if (comboBox_IP_Out.InvokeRequired)
                        {
                            comboBox_IP_Out.Invoke(new Action(() =>
                            {
                                comboBox_IP_Out.Items.Add(DeviceInfoList[IndexNum].IPAddr);
                            }));
                        }
                    }
                    else
                    {
                        DeviceInfoList[IndexNum].BaseDevice = null;
                        DeviceInfoList[IndexNum].IPAddr = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }

        }

        /// <summary>
        /// 断开连接
        /// </summary>
        private void DisConnect_Out()
        {
            bool ConnFlag_Out = false;
            if (ForceNum_Out != -1)
            {
                ConnFlag_Out = DeviceInfoList[ForceNum_Out].BaseDevice.CloseDevice();

                if (ConnFlag_Out)
                {
                    DeviceInfoList[ForceNum_Out].IPAddr = null;
                    if (comboBox_IP_Out.InvokeRequired)
                    {
                        comboBox_IP_Out.Invoke(new Action(() =>
                        {
                            comboBox_IP_Out.Items.Remove(comboBox_IP_Out.SelectedItem);
                            comboBox_IP_Out.Text = null;
                        }));
                    }
                    ForceIP_Out = "";
                    ForceNum_Out = -1;
                }
                else
                {
                    DeviceInfoList[ForceNum_Out].IPAddr = null;
                }
            }
        }

        /// <summary>
        /// 扫描设备
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_SearchDevice_Out_Click(object sender, EventArgs e)
        {
            string OutIP = GlobalVariate.CameraOutIP;
            comboBox_IP_Out.Items.Clear();
            if (!string.IsNullOrEmpty(OutIP))
            {
                comboBox_IP_Out.Items.Add(OutIP);
                ForceNum_Out = 0;
            }
        }


        /// <summary>
        /// 设备连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_Conn_Out_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(comboBox_IP_Out.Text))
                {
                    if (string.IsNullOrEmpty(DeviceInfoList[0].IPAddr))//当前视频未连接设备
                    {
                        DeviceCount = 0;
                        DeviceInfoList[0].BaseDevice = HvDevice[0];
                        DeviceInfoList[0].IPAddr = comboBox_IP_Out.Text;

                        Thread td = new Thread(Connect_Out) { IsBackground = true };
                        td.Start();
                        ConnStaTime.Enabled = true;
                    }
                }
                else
                    MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {

                Log.WriteLogTxt(ex, "");
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_DisConnect_Out_Click(object sender, EventArgs e)
        {
            if (ForceNum_Out != -1)
            {
                Thread td = new Thread(DisConnect_Out) { IsBackground = true };
                td.Start();
            }
            else
                MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// comboBox_IP_Out数据发生改变时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void comboBox_IP_Out_SelectedIndexChanged(object sender, EventArgs e)
        {
            ForceIP_Out = comboBox_IP_Out.SelectedItem.ToString();
            comboBox_IP_Out.SelectedIndex = 0;
            if (ForceIP_Out == DeviceInfoList[0].IPAddr)
                ForceNum_Out = 0;
            else
                ForceNum_Out = -1;
        }

        /// <summary>
        /// 开闸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_OpenDoor_Out_Click(object sender, EventArgs e)
        {
            try
            {
                if (ForceNum_Out != -1)
                {
                    bool deviceInfo = DeviceInfoList[ForceNum_Out].BaseDevice.TriggerSignal();
                    if (deviceInfo) TimingMessageBox.Show("开闸成功！", "温馨提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }
        #endregion
   
        #region 入口
        /// <summary>
        /// 输出显示所有结果返回事件，包含附加信息  
        /// </summary>
        /// <param name="carResult"></param>
        private void talk_EventResultInfo_In(HvResult carResult)
        {
            try
            {
                lpr = new CarPlateRecognitionVO();
                string platecolor = carResult.carPlateColor;
                string plateNo = carResult.carPlateNo;
                string sourcePic = carResult.PicFile;
                string smallImagefileName = carResult.smallImageFile;


                ThreadDelegate td = () =>
                {

                    lpr.CarPlateNO = plateNo;
                    lpr.PlateColor = platecolor;
                    lpr.Time = DateTime.Now.ToString();
                    switch (platecolor)
                    {
                        case "蓝":
                            label_Result_In.ForeColor = Color.White;
                            label_Result_In.BackColor = Color.Blue;
                            break;
                        case "黄":
                            label_Result_In.ForeColor = Color.Black;
                            label_Result_In.BackColor = Color.Yellow;
                            break;
                        case "白":
                            label_Result_In.ForeColor = Color.Black;
                            label_Result_In.BackColor = Color.White;
                            break;
                        default:
                            break;
                    }
                    label_Result_In.Text = plateNo;

                    if (picture_Small_In.Image != null)
                    {
                        picture_Small_In.Image = null;
                    }
                    if (smallImagefileName != "")
                    {
                        picture_Small_In.Image = Image.FromFile(smallImagefileName);
                    }
                    if (picture_Big_In.Image != null)
                    {
                        picture_Big_In.Image = null;
                    }
                    if (sourcePic != "")
                    {
                        picture_Big_In.Image = Image.FromFile(sourcePic);
                    }
                    if (lpr != null)
                    {
                        CarCardVO carVO = cardao.selectPlateNO_Info(lpr.CarPlateNO);
                        if (carVO != null)
                        {
                            bool deviceInfo = DeviceInfoList[1].BaseDevice.TriggerSignal();
                            lpr.Attribute = (string.IsNullOrEmpty(GlobalVariate.InDoorFlag) ? "未设置" : (GlobalVariate.InDoorFlag));
                            bool result = lprdao.insert_Info(lpr);  //记录保存数据库
                        }
                    }
                };

                if (InvokeRequired)
                    Invoke(td);
                else
                    td();
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, ""); //记录异常
            }

        }


        /// <summary>
        /// 设备连接
        /// </summary>
        private void Connect_In()
        {
            try
            {
                bool ConnFlag = false;
                int IndexNum = -1;

                if (DeviceCount != -1)
                {
                    IndexNum = DeviceCount;
                    DeviceCount = -1;
                    string OtherInfo = null;

                    ConnFlag = DeviceInfoList[IndexNum].BaseDevice.ConnectDevice(
                                DeviceInfoList[IndexNum].VideoHandle,
                                DeviceInfoList[IndexNum].IPAddr,
                                ref OtherInfo);

                    if (ConnFlag)
                    {
                        if (comboBox_IP_In.InvokeRequired)
                        {
                            comboBox_IP_In.Invoke(new Action(() =>
                            {
                                comboBox_IP_In.Items.Add(DeviceInfoList[IndexNum].IPAddr);
                            }));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }

        }


        /// <summary>
        /// 断开连接
        /// </summary>
        private void DisConnect_In(Object OutOrIn)
        {
            bool ConnFlag_In = false;
            if (ForceNum_In != -1)
            {
                ConnFlag_In = DeviceInfoList[ForceNum_In].BaseDevice.CloseDevice();

                if (ConnFlag_In)
                {
                    DeviceInfoList[ForceNum_In].IPAddr = null;
                    if (comboBox_IP_In.InvokeRequired)
                    {
                        comboBox_IP_In.Invoke(new Action(() =>
                        {
                            comboBox_IP_In.Items.Remove(comboBox_IP_In.SelectedItem);
                            comboBox_IP_In.Text = null;
                        }));
                    }
                    ForceIP_In = "";
                    ForceNum_In = -1;
                }
                else
                {
                    DeviceInfoList[ForceNum_In].IPAddr = null;
                }
            }

        }

        /// <summary>
        /// 搜索设备
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_SearchDevice_In_Click(object sender, EventArgs e)
        {
            string InIP = GlobalVariate.CameraInIP;
            comboBox_IP_In.Items.Clear();
            if (!string.IsNullOrEmpty(InIP))
            {
                comboBox_IP_In.Items.Add(InIP);
                ForceNum_In = 0;
            }
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_Conn_In_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(comboBox_IP_In.Text))
                {
                    if (string.IsNullOrEmpty(DeviceInfoList[1].IPAddr))//当前视频未连接设备
                    {
                        DeviceCount = 1;
                        DeviceInfoList[1].BaseDevice = HvDevice[1];
                        DeviceInfoList[1].IPAddr = comboBox_IP_In.Text;

                        Thread td = new Thread(Connect_In) { IsBackground = true };
                        td.Start();
                        ConnStaTime.Enabled = true;
                    }
                }
                else
                    MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {

                Log.WriteLogTxt(ex, "");
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_DisConnect_In_Click(object sender, EventArgs e)
        {

            if (ForceNum_In != -1)
            {
                Thread td = new Thread(DisConnect_In) { IsBackground = true };
                td.Start();
            }
            else
                MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// 开闸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_OpenDoor_In_Click(object sender, EventArgs e)
        {
            try
            {
                if (ForceNum_In != -1)
                {
                    bool deviceInfo = DeviceInfoList[ForceNum_In].BaseDevice.TriggerSignal();
                    if (deviceInfo) TimingMessageBox.Show("开闸成功！", "温馨提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("错误操作，未选中设备！", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }


        /// <summary>
        /// comboBox_IP_In发生改变时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void comboBox_IP_In_SelectedIndexChanged(object sender, EventArgs e)
        {
            ForceIP_In = comboBox_IP_In.SelectedItem.ToString();
            comboBox_IP_In.SelectedIndex = 0;
            if (ForceIP_In == DeviceInfoList[0].IPAddr)
                ForceNum_In = 0;
            else
                ForceNum_In = -1;
        }
        #endregion

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            //sendData(plateNo.Insert(1,"-"));
            sendData("苏-A6RE01");

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            GolCom._weightMater1.SendCode(Conversion.ResetPlank("00"));
            GolCom._weightMater2.SendCode(Conversion.ResetPlank("00"));
            GolCom._weightMater1.SendCode(Conversion.ConfigPlank("01"));
            GolCom._weightMater2.SendCode(Conversion.ConfigPlank("02"));
            //Conversion.ResetPlank("00");
        }


    }
}
