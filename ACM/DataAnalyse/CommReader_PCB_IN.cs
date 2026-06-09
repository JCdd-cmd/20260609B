using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
using System.Threading;
using ACM.Tool;
namespace ACM.DataAnalyse
{
    public class CommReader_PCB_IN
    {
        //单个缓冲区最大长度
        public const int MAX = 50000;
        //数据计数器
        public static int count = 0;
        //数字缓冲区
        public static Byte[] buffer = new Byte[MAX];

        /// 
        /// 串口控件
        /// 
        public static SerialPort _Comm;
        /// 
        /// 扫描的时间间隔 单位毫秒
        /// 
        public static Int32 _interval;

        public static string flagIn = "In";

        //数据处理函数
        public delegate void HandleCommData(Byte[] data, string OutOrIn);
        //事件侦听
        public static event HandleCommData Handlers;

        //负责读写Comm的线程
        public static Thread _workerThread;

        internal CommReader_PCB_IN(SerialPort comm, Int32 interval)
        {
            _Comm = comm;
            //创建读取线程
            _workerThread = new Thread(ReadComm);
            //确保扫描时间间隔不要太小，造成线程长期占用cpu
            if (interval < 10)
                _interval = 10;
            else
                _interval = interval;
        }

        //读取串口数据，为线程执行函数
        public static void ReadComm()
        {
            try
            {
                while (true)
                {
                    Object obj = null;
                    try
                    {
                        //每隔一定时间，从串口读入一字节
                        //如未读到，obj为null
                        obj = _Comm.ReadByte();
                    }
                    catch (Exception)
                    {
                        continue;
                    }

                    if (obj == null)
                    { //未读到数据，线程休眠
                        Thread.Sleep(_interval);
                        continue;
                    }
                    //将读到的一字节数据存入缓存，这里需要做一转换
                    if (count < MAX)
                    {
                        buffer[count++] = Convert.ToByte(obj);
                    }
                    string flag = Convert.ToString(obj);
                    //当达到指定长度时，这里的判断条件可以根据要求变为：
                    // 判断当前读到的字节是否为结束位，等等
                    if (flag == "33")
                    {
                        //复制数据，并清空缓存，计数器也置零
                        Byte[] data = new Byte[MAX];
                        Array.Copy(buffer, data, MAX);
                        count = 0;
                        Array.Clear(buffer, 0, MAX);
                        //通知处理器处理数据
                        if (Handlers != null)
                            Handlers(data, flagIn);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
                //System.Windows.Forms.MessageBox.Show("Test");
            }
        }

        //启动读入器
        public static void Start()
        {
            //启动读取线程
            if (_workerThread.IsAlive)
                return;
            //_Comm.Open();
            _workerThread.Start();
            while (!_workerThread.IsAlive) ;
        }
        //停止读入
        public static void Stop()
        {
            //停止读取线程
            if (_workerThread.IsAlive)
            {
                _workerThread.Abort();
                _workerThread.Join();
            }
            _Comm.Close();
        }



        /// <summary>
        /// 读取下位机数据
        /// </summary>
        public static void InPCB_Read()
        {
            SerialPort PCB_InSerialPort = GlobalVariate.PCB_InSerialPort;
            if (PCB_InSerialPort!=null)
            {
                if (!PCB_InSerialPort.IsOpen)
                {
                    PCB_InSerialPort.Open();
                    GlobalVariate.PCB_InSerialPort = PCB_InSerialPort;
                }
            }
            
            CommReader_PCB_IN reader = new CommReader_PCB_IN(PCB_InSerialPort, 100);
            CommReader_PCB_IN.Handlers += COM_DataHandle.Receive_Data_PCB;  //绑定事件 
            CommReader_PCB_IN.Start();
        }
    }
}
