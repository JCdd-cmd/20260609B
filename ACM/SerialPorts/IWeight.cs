using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace ACM.SerialPorts
{
    public interface IWeight
    {
        /// <summary>
        /// 连接（初始化串口）
        /// </summary>
        /// <param name="comno">串口号</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="stopBits">停止位</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="parity">校验码</param>
        /// <returns>是否成功</returns>
        bool Init(string comno, int baudRate, StopBits stopBits, int dataBits, Parity parity, Encoding encoding);
        /// <summary>
        /// 处理数据
        /// </summary>
        void dealdata();
        /// <summary>
        /// 发送数据
        /// </summary>
        void SendCode(string data);
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data"></param>
        void SendbtyeCode(string data);
        /// <summary>
        /// 关闭串口
        /// </summary>
        void stop();



    }
}
