using Common.Logging;
 
using LTN.CS.BLHardSDK.DataAnalyse;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.SerialPorts
{
   public class SerialPortImpl : ISerialPort
    {
        private ILog log = (ILog)null;
        private bool m_IsTryToClosePort = false;
        private SerialPort _comm = new SerialPort();
        public const int MAX = 50000;
        private bool m_IsReceiving = false;
        public object locker = new object();
        public object sendlocker = new object();
        public Thread _parsingThread;
        private List<byte> byteList = new List<byte>();
        private static string totlstr = string.Empty;
        public static IDictionary<string, string> dictionary;
        protected ILog logObject;
        private int count = 0;
       // public static IBM_Business_LogicService LogicService { get; set; }

        public SerialPortImpl()
        {
            this.logObject = LogManager.GetLogger(this.GetType());
        }

        public bool Init(string comno, int baudRate, StopBits stopBits, int dataBits, Parity parity, Encoding encoding)
        {
            if (this._comm.IsOpen)
                this._comm.Close();
            this._comm.PortName = comno;
            this._comm.BaudRate = baudRate;
            this._comm.StopBits = stopBits;
            this._comm.DataBits = dataBits;
            this._comm.ReadBufferSize = 8192;
            this._comm.Parity = parity;
            this._comm.DataReceived += new SerialDataReceivedEventHandler(CommDataReceived);
            this._parsingThread = new Thread(new ThreadStart(ParsingComm));
            this._parsingThread.Start();
            try
            {
                dictionary = (IDictionary<string, string>)new Dictionary<string, string>();
                //dictionary = LogicService.ExecuteQueryDictionary();
                this.m_IsTryToClosePort = false;
                this._comm.Open();
                return true;
            }
            catch (Exception ex)
            {
                this._comm = new SerialPort();
                return false;
            }
        }

        public void CommDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (this.m_IsTryToClosePort)
                return;
            this.m_IsReceiving = true;
            try
            {
                Thread.Sleep(5);
                lock (this.locker)
                {
                    if (this._comm != null && this._comm.IsOpen)
                    {
                        int bytesToRead = this._comm.BytesToRead;
                        if (bytesToRead > 0)
                        {
                            if (bytesToRead > 1000)
                                this.logObject.Error((object)("计数：" + (object)bytesToRead));
                            byte[] buffer = new byte[bytesToRead];
                            this._comm.Read(buffer, 0, bytesToRead);
                            this.byteList.AddRange((IEnumerable<byte>)buffer);
                             ++this.count;
                            if (this.count > 100)
                                this.count = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.logObject.Error((object)("CommDataReceived:" + ex.Message));
                this.m_IsReceiving = false;
            }
            this.m_IsReceiving = false;
        }
        public void ParsingComm()
        {
            try
            {
                while (!this.m_IsTryToClosePort && !this.m_IsTryToClosePort)
                {
                    Thread.Sleep(5);
                    if (!this.m_IsReceiving)
                    {
                        lock (this.locker)
                        {
                            try
                            {
                                if (this.byteList.Count > 500 && this.byteList.IndexOf((byte)3) > 500)
                                {
                                    this.byteList.RemoveRange(0, 500);
                                    this.logObject.Error((object)("接收数据不包含3大于500字节数" + this.byteList.Count.ToString()));
                                }
                                int num = 0;
                                while (this.byteList.Count > 15 && this.byteList.Contains((byte)3) && !this.m_IsTryToClosePort)
                                {
                                    if (this.byteList.Count > 1000)
                                        this.logObject.Error((object)("当前需要处理的数据量" + this.byteList.Count.ToString()));
                                    if (this.byteList != null && this.byteList.Count > 15)
                                    {
                                        try
                                        {
                                            for (int index = 0; index < this.byteList.Count; ++index)
                                            {
                                                if (this.byteList[index] == (byte)3)
                                                {
                                                    num = index;
                                                    try
                                                    {
                                                        List<byte> byteList = new List<byte>();
                                                        byte[] array = this.byteList.Take<byte>(num + 1).ToList<byte>().ToArray();
                                                        if (array != null && ((IEnumerable<byte>)array).Contains<byte>((byte)2) && ((IEnumerable<byte>)array).Contains<byte>((byte)58))
                                                        {
                                                            string str = Encoding.ASCII.GetString(array).Replace("\0", string.Empty).Trim();
                                                            string strData = str.Substring(1, str.Length - 2);
                                                            int length = strData.IndexOf(':');
                                                            string businessname = string.Empty;
                                                            string msg = "";
                                                            SerialPortImpl.dictionary.TryGetValue(strData.Substring(0, length), out businessname);
                                                            if (businessname != string.Empty && businessname != null)
                                                            {
                                                                Thread.Sleep(4);
                                                                ThreadPool.QueueUserWorkItem((WaitCallback)(o => (MySpringHelper.ApplicationContext.GetObject(businessname) as BaseBusiness).getdata(strData, out  msg)));
                                                            }
                                                            break;
                                                        }
                                                        break;
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        this.logObject.Error((object)("接收数据异常：" + ex.ToString()));
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                        }
                                        if (this.byteList.Count >= num + 1)
                                            this.byteList.RemoveRange(0, num + 1);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public void dealdata()
        {
            throw new NotImplementedException();
        }

        public bool SendCode(string data, int waitTime = 0)
        {
            try
            {
                lock (this.sendlocker)
                {
                    if (!this._comm.IsOpen)
                        return false;
                    try
                    {
                        this._comm.Write(data);
                        Thread.Sleep(waitTime);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SendbtyeCode(string data)
        {
            if (this._comm.IsOpen)
            {
                try
                {
                    this._comm.Write(data);
                    return true;
                }
                catch (Exception ex)
                {
                   MessageBox.Show(ex.Message, "发送失败", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            else
            {
                MessageBox.Show("串口未开启", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            return false;
        }

        public void stop()
        {
            try
            {
                this.m_IsTryToClosePort = true;
                this._comm.Close();
                this._comm.Dispose();
                this.m_IsReceiving = false;
                if (!this._parsingThread.IsAlive)
                    return;
                this._parsingThread.Abort();
                this._parsingThread.Join();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
