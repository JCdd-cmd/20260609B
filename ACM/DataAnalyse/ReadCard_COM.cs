using System;
using System.Collections.Generic;
using System.Linq;
using ACM.Tool;
using System.IO.Ports;
using ACM.SerialPorts;
using System.Windows.Forms;
namespace ACM.DataAnalyse
{
    class ReadCard_COM
    {
        /// <summary>
        /// 得到卡号
        /// </summary>
        /// <returns></returns>
        public static string getCardNO()
        {
            SerialPort readSerialPort = GlobalVariate.ReadCard_SerialPort;
            string ReadCardNO = null;    //读到的卡号
            try
            {
                if (readSerialPort != null)
                {
                    byte[] read = null;
                    if (readSerialPort.IsOpen)
                    {
                        DateTime beforDT = DateTime.Now;
                        do
                        {
                            read = SerialPort_Operation.ReadData(readSerialPort.PortName);
                            if (read != null)
                            {
                                if (read.Length == 4)
                                    break;
                            }
                            DateTime afterDT = DateTime.Now;
                            int time = afterDT.Subtract(beforDT).Seconds;
                            if (time > 2)
                                break; //当没有刷卡时程序循环2s好跳出循环，防止死循环
                        }
                        while (true);
                        if (read != null)
                        {
                            for (int i = read.Length - 1; i >= 0; i--)
                            {
                                ReadCardNO += read[i].ToString("X");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("请设置串口信息", "温馨提示",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                TimingMessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return ReadCardNO;
        }
    }
}
