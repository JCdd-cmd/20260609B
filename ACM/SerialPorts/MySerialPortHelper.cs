using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
using ACM.Tool;
using System.Runtime.InteropServices;
namespace ACM.SerialPorts
{
    public class MySerialPortHelper
    {
        public static Dictionary<string, SerialPort> ports = new Dictionary<string, SerialPort>();
        //扫描电脑端口
        public static string[] ScanPort()
        {
            return SerialPort.GetPortNames();
        }
            /// <summary>
        /// 设置串口参数
        /// </summary>
        /// <param name="comPortName">需要操作的COM口名称</param>
        /// <param name="baudRate">COM的速度</param>
        /// <param name="dataBits">数据长度</param>
        /// <param name="stopBits">停止位</param>
        public static SerialPort SetSerialPortAndOpen(out string errMsg, string comPortName, int baudRate, int dataBits = 8, int stopBits = 1, int parity = 0, bool RtsEnable = false, SerialDataReceivedEventHandler handler = null)
        {
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            try
            {

                if (ports.ContainsKey(comPortName))
                {
                    _serialPort = ports[comPortName];
                    if (_serialPort != null && _serialPort.IsOpen)
                    {
                        _serialPort.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex,"");
            }
            try
            {
                _serialPort = new SerialPort();
                _serialPort.PortName = comPortName;
                _serialPort.BaudRate = baudRate;
                _serialPort.Parity = (Parity)parity;
                _serialPort.DataBits = dataBits;
                _serialPort.StopBits = (StopBits)stopBits;
                _serialPort.Handshake = Handshake.None;
                _serialPort.RtsEnable = RtsEnable;
                _serialPort.ReadTimeout = 3000;
                if (handler != null)
                {
                    _serialPort.DataReceived += handler;
                }
                ports[comPortName] = _serialPort;
                _serialPort.Open();
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return _serialPort;
        }
        /// <summary>
        /// 设置串口参数
        /// </summary>
        /// <param name="comPortName">需要操作的COM口名称</param>
        /// <param name="baudRate">COM的速度</param>
        /// <param name="dataBits">数据长度</param>
        /// <param name="stopBits">停止位</param>
        public static bool SetSerialPortAndOpen(out string errMsg,string comPortName, int baudRate, int dataBits = 8, int stopBits = 1, int parity = 0, bool RtsEnable = false)
        {
            bool rs = false;
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            try
            {

                if (ports.ContainsKey(comPortName))
                {
                    _serialPort = ports[comPortName];
                    if (_serialPort != null)
                    {
                        if (_serialPort.IsOpen)
                        {
                            _serialPort.Close();
                        }
                        _serialPort.Dispose();
                        _serialPort = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            try
            {
                if (comPortName != null && comPortName != string.Empty)
                {
                    _serialPort = new SerialPort();
                    _serialPort.PortName = comPortName;
                    _serialPort.BaudRate = baudRate;
                    _serialPort.Parity = (Parity)parity;
                    _serialPort.DataBits = dataBits;
                    _serialPort.StopBits = (StopBits)stopBits;
                    _serialPort.Handshake = Handshake.None;
                    _serialPort.RtsEnable = RtsEnable;
                    _serialPort.ReadTimeout = 3000;
                    _serialPort.Open();
                    ports[comPortName] = _serialPort;
                    rs = true;
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return rs;
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        /// <param name="errMsg"></param>
        /// <param name="comPortName"></param>
        /// <returns></returns>
        public static bool CloseSerialPortAndRemove(out string errMsg, string comPortName)
        {
            bool rs = false;
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            try
            {

                if (ports.ContainsKey(comPortName))
                {
                    _serialPort = ports[comPortName];
                    if (_serialPort != null)
                    {
                        if (_serialPort.IsOpen)
                        {
                            _serialPort.Close();
                        }
                        _serialPort.Dispose();
                        _serialPort = null;
                    }
                }
                rs = true;
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return rs;
        }

        /// <summary>
        /// 关闭所有串口
        /// </summary>
        /// <param name="errMsg"></param>
        public static bool CloseAllSerialPort(out string errMsg)
        {
            bool rs = false;
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            List<string> keys = ports.Keys.ToList();
            foreach (string keyStr in keys)
            {
                try
                {
                    _serialPort = ports[keyStr];
                    if (_serialPort != null)
                    {
                        if (_serialPort.IsOpen)
                        {
                            _serialPort.Close();
                        }
                        _serialPort.Dispose();
                        _serialPort = null;
                        rs = true;
                    }
                }
                catch (Exception ex)
                {
                    Log.WriteLogTxt(ex, "");
                }
            }
            return rs;
        }

        /// <summary>
        /// 写串口数据
        /// </summary>
        /// <param name="errMsg"></param>
        /// <param name="comPortName"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool WriteByteData(out string errMsg, string comPortName, byte[] data)
        {
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            bool rs = false;
            try
            {
                if (ports.ContainsKey(comPortName))
                {
                    _serialPort = ports[comPortName];
                    if (_serialPort != null && _serialPort.IsOpen)
                    {
                        _serialPort.Write(data,0,data.Count());
                        rs = true;
                    }
                    else
                    {
                        errMsg = "串口关闭";
                    }
                }
                else
                {
                    rs = false;
                }
            }
            catch (Exception ex)
            {
                rs = false;
                Log.WriteLogTxt(ex, "");
            }
            return rs;
        }
        /// <summary>
        /// 读取串口数据
        /// </summary>
        /// <param name="errMsg"></param>
        /// <param name="comPortName"></param>
        /// <param name="minLength"></param>
        /// <returns></returns>
        public static byte[] ReadByteData(out string errMsg, string comPortName, int minLength)
        {
            SerialPort _serialPort = null;
            errMsg = string.Empty;
            byte[] _data = null;
            try
            {
                if (ports.ContainsKey(comPortName))
                {
                    _serialPort = ports[comPortName];
                    if (_serialPort != null && _serialPort.IsOpen)
                    {
                        System.Threading.Thread.Sleep(100);
                        if (_serialPort.BytesToRead >= minLength)
                        {
                            _data = new byte[_serialPort.BytesToRead];
                            _serialPort.Read(_data, 0, _data.Length);
                        }
                        if (DateTime.Now.ToString("mmss").Substring(1, 3) == "000")
                        {
                            FlushMemory();
                        }
                    }
                    else
                    {
                        errMsg = "串口关闭";
                    }
                }
            }
            catch (Exception ex)
            {
                _data = null;
                Log.WriteLogTxt(ex, "");
            }
            return _data;
        }

        //刷新内存
        /// <summary>
        /// 清除缓存
        /// </summary>
        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr proc, int min, int max);
        public static void FlushMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
            }
        }
    }
}
