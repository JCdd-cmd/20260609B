using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
using ACM.Tool;
using System.Windows.Forms;
namespace ACM.SerialPorts
{
    public class SerialPort_Operation 
    {
        /// <summary>
        /// 设置串口属性
        /// </summary>
        public static string errMsg = string.Empty;
        const int dataBits = 8;
        const int stopBits = 1;
        const int parity = 0;
        const  bool RtsEnable = false;
        const int minLength = 1;
        const SerialDataReceivedEventHandler handler = null;
        /// <summary>
        /// 获取串口名
        /// </summary>
        /// <returns></returns>
        public static string[] GetPortNames()
        {
            return MySerialPortHelper.ScanPort();
        }
        /// <summary>
        /// 设置串口
        /// </summary>
        /// <param name="comPortName"></param>
        /// <param name="baudRate"></param>
        /// <returns></returns>
        public static SerialPort GetSerialPort(string comPortName, int baudRate)
        {
            SerialPort mySerialPort = null;
            try
            {
                mySerialPort=MySerialPortHelper.SetSerialPortAndOpen(out errMsg, comPortName, baudRate, dataBits, stopBits, parity, RtsEnable, handler);
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return mySerialPort;
        }

        /// <summary>
        /// 打开串口
        /// </summary>
        public static bool OpenSerialPort(string comPortName,int baudRate)
        {
            bool openResult = false;
            try
            {
                openResult = MySerialPortHelper.SetSerialPortAndOpen(out errMsg, comPortName, baudRate, dataBits, stopBits, parity, RtsEnable);
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log.WriteLogTxt(ex, "");
            }
            return openResult;
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        /// <param name="comPortName"></param>
        /// <returns></returns>
        public static bool CloseSerialPort(string comPortName) 
        {
            bool closeResult = false;
            try 
            {
                closeResult=MySerialPortHelper.CloseSerialPortAndRemove(out errMsg, comPortName);
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return closeResult;  
        }
        /// <summary>
        /// 写数据到串口
        /// </summary>
        /// <param name="comPortName"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool WriteData(string comPortName, byte[] byteArray) 
        {
            bool writeResult=false;
            try
            {
                writeResult = MySerialPortHelper.WriteByteData(out errMsg, comPortName, byteArray);
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return writeResult;
        }
        /// <summary>
        /// 读串口数据
        /// </summary>
        /// <param name="comPortName"></param>
        /// <returns></returns>
        public static byte[] ReadData(string comPortName)
        {
            byte[] read = null;
            try
            {
                read=MySerialPortHelper.ReadByteData(out errMsg, comPortName, minLength);
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return read;
        }
    }
}
