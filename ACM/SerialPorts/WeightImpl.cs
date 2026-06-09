using System;
using System.IO.Ports;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
using System.Threading;
using ACM.Tool;
using ACM.Entity;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ACM.BLL.Interface;
using ACM.BLL.Implement;
using ACM.DataAnalyse;


namespace ACM.SerialPorts
{
    public class WeightImpl : IWeight
    {
        public WeightImpl() { }
        private readonly static IWeight Api = new WeightImpl();
        public static IWeight CreateInstance() { return Api; }


        public static IMJ_CardNew mjcardnew = new MJ_CardNewDaoImpl();
        /// <summary>
        /// 准备关闭串口=true
        /// </summary>
        private bool m_IsTryToClosePort = false;
        private SerialPort _comm1 = new SerialPort();
        //单个缓冲区最大长度
        public const int MAX = 50000;
        private bool m_IsReceiving = false;//是否在接收数据
        public static object locker = new object();//添加一个对象作为锁
        //负责处理byte的线程
        public static Thread _parsingThread;

        static List<byte> byteList = new List<byte>();  

        public bool Init(string comno, int baudRate, StopBits stopBits, int dataBits, Parity parity, Encoding encoding)
        {
            if (_comm1.IsOpen)
            {
                _comm1.Close();
            }
            //关闭时点击，则设置好端口，波特率后打开
            _comm1.PortName = comno;
            _comm1.BaudRate = baudRate;
            _comm1.StopBits = stopBits;
            _comm1.DataBits = dataBits;
            //_comm1.ReadBufferSize = 4096;
            _comm1.Parity = parity;
            _comm1.DataReceived += CommDataReceived;
            _comm1.NewLine = "\r\n";
            _comm1.RtsEnable = true;
            _parsingThread = new Thread(ParsingComm);
            _parsingThread.Start();
            try
            {
                m_IsTryToClosePort = false;
                _comm1.Open();
                return true;
            }
            catch (Exception)
            {
                _comm1 = new SerialPort();
                return false;
            } 
        }
        static string totlstr = "";
        public void CommDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (m_IsTryToClosePort)
            {
                return;
            }
            m_IsReceiving = true;
            //Object obj = null;
            //obj = _comm1.ReadByte();
            //if (obj == null)
            //{ //未读到数据，线程休眠
            //    Thread.Sleep(10);
            //}
            try
            {
                lock (locker)//锁
                {
                    Thread.Sleep(100);
                    //byteList.Add(Convert.ToByte(obj));
                    //string flag = Convert.ToString(obj);
                    //totlstr = totlstr + flag;
                    //int bLength = _comm1.BytesToRead;
                    byte[] rs = new byte[128];
                    _comm1.Read(rs, 0,128);
                    //_comm1.DiscardInBuffer();
                    foreach (var cc in rs)
                    {
                        if (cc!=0)
                        byteList.Add(cc);
                    }
                    _comm1.DiscardInBuffer();
                    
                    ////将读到的一字节数据存入list，这里需要做一转换，只负责存储
                    //byteList.AddRange(rs);
                }
            }
            catch (Exception)
            {
                m_IsReceiving = false;
            }

            m_IsReceiving = false;



        }

        //读取串口数据，为线程执行函数
        public static void ParsingComm()
        {

            try
            {
                while (true)
                {
                    var cc = "";

                    lock (locker)//锁
                    {
                        List<List<byte>> listGroup = new List<List<byte>>();
                        int sindex = 0;
                        int eindex = 0;
                        // List<byte> bytes = new List<byte>();
                        for (int i = 0; i < byteList.Count; i++)
                        {

                            string flagS = Convert.ToString(byteList[i]);

                            string flagE = Convert.ToString(byteList[i]);
                            if (flagE == "3")
                            {
                                eindex = i;
                                List<byte> cList = new List<byte>();
                                cList = byteList.Take(eindex + 1).ToList();
                                Byte[] data = new Byte[MAX];
                                listGroup.Add(cList);
                                data = cList.ToArray();
                                //处理数据
                                COM_DataHandle.getType(data);
                                break;
                            }
                        }
                        if (byteList.Count >= eindex + 1 && eindex>=1)
                        {
                            byteList.RemoveRange(0, eindex + 1);
                        }
                    }

                    //当达到指定长度时，这里的判断条件可以根据要求变为：
                    // 判断当前读到的字节是否为结束位，等等

                    Thread.Sleep(100);
                }

            }
            catch (Exception ex)
            {
             
            }

        }
        /// <summary>
        /// 控制板数据处理
        /// </summary>
        /// <param name="data"></param>
        /// 
        public static void getType(Byte[] dateByte)
        {
            try
            {
                if (dateByte != null)
                {
                    string strData = System.Text.ASCIIEncoding.ASCII.GetString(dateByte).Replace("\0", "").Trim();
                    strData = strData.Substring(1, strData.Length - 1);
                    switch (strData.Substring(0, 2))
                    {
                        case "SI":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                                //p.Status = strData.Substring(7, 1);
                                string flag = strData.Substring(7, 1);
                                if (flag == "S")
                                {
                                    //插入数据库ID 门岗编码  串口 板子ID
                                    MessageBox.Show("配置板子成功！");
                                }
                                else
                                {
                                    //再发
                                }

                            }
                            break;
                        case "RI":
                            {
                                string status = strData.Substring(7, 1);
                                if (status == "S")
                                {
                                    //插入数据库ID 门岗编码  串口 板子ID
                                    MessageBox.Show("重置板子成功！");
                                }
                                else
                                {
                                    //再发
                                }
                            }
                            break;
                        case "AC":
                            {
                                SendCard s = new SendCard();
                                s.BanId = Convert.ToInt32(strData.Substring(4, 2));
                                int g1 = strData.IndexOf('(');
                                int g2 = strData.IndexOf(')');
                                s.IntId = Convert.ToInt32(strData.Substring(g1 + 1, (g2 - g1 - 1)));
                                s.Status = strData.Substring(strData.Length - 2, 1);
                                MJ_CardNew cc = new MJ_CardNew();
                                if (s.Status=="S")
                                {
                           
                                    cc.ID = s.IntId;
                                    cc.CardFlag2 = 1;
                                   
                                    mjcardnew.updateflag2_Info(cc);
                                }
                                mjcardnew.updatecount2_Info(cc);
                                //并修改权限
                            }
                            break;
                        case "UR":
                            {
                                SwipCard sc = new SwipCard();
                                //sc.BanId = Convert.ToInt32(strData.Substring(4, 2));
                                //int intId;
                                //int LimitId;
                                //string GoCity;
                                //int num = 0;
                                //Regex reg = new Regex(@"\(([^)]*)\)");
                                //foreach (Match m in reg.Matches(strData))
                                //{
                                //    string ss = m.Value;
                                //    int g1 = ss.IndexOf('(');
                                //    int g2 = ss.IndexOf(')');
                                //    string regw = ss.Substring(g1 + 1, g2 - g1 - 1);
                                //    if (num == 0)
                                //    {
                                //        sc.IntId = Convert.ToInt32(regw);
                                //        num = num + 1;
                                //    }
                                //    else if (num == 1)
                                //    {
                                //        sc.LimitId = Convert.ToInt32(regw);
                                //        num = num + 1;
                                //    }
                                //    else if (num == 2)
                                //    {
                                //        sc.GoCity = regw;
                                //    }

                                //}
                                //存储刷卡记录，成功返回S，失败返回F
                            }
                            break;
                        case "TR":
                            {
                                //存储刷卡记录成功返回S，失败返回F
                            }
                            break;
                        case "CD":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                                //p.Status = strData.Substring(strData.Length - 1, 1);
                                //成功返回S，失败返回F
                            }
                            break;
                        case "SV":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                                //p.Status = strData.Substring(strData.Length - 1, 1);

                            }
                            break;
                        case "HB":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                                //int g1 = strData.IndexOf('(');
                                //int g2 = strData.IndexOf(')');

                                //p.heartTime = Convert.ToDateTime(strData.Substring(g1 + 1, g2 - g1 - 1));
                            }
                            break;
                        case "FSDB":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(5, 2));
                                //p.Status = strData.Substring(strData.Length - 1, 1);
                            }
                            break;
                        case "FSDE":
                            {
                                PlankId p = new PlankId();
                                //p.BanId = Convert.ToInt32(strData.Substring(5, 2));
                                //strData.Substring(strData.Length - 1, 1);
                            }
                            break;
                    }


                }

            }
            catch (Exception)
            {
                
                
            }
           
        }


        public void SendCode(string data)
        {
            try
            {
                _comm1.Write(data);
            }
            catch (Exception e)
            {
            }
            
        }


        public void SendbtyeCode(string data)
        {

            byte[] bytSend = Encoding.Unicode.GetBytes("苏");

            _comm1.Write(bytSend, 0, bytSend.Length);
        }

        public void stop()
        {
            m_IsTryToClosePort = true;
            while (m_IsReceiving)
            {
                System.Windows.Forms.Application.DoEvents();
            }
            if (_parsingThread.IsAlive)
            {
                _parsingThread.Abort();
                _parsingThread.Join();
            }
            _comm1.Close();
            _comm1.Dispose();
        }

        public void dealdata()
        {

        }
    }
}
