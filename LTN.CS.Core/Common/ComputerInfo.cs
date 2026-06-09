using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common
*   模块名称: ComputerInfo 
*   作用：获取电脑信息
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Common
{
    public static class ComputerInfo
    {
        /// <summary>
        /// 静态构造函数
        /// </summary>
        static ComputerInfo()
        {
            GetUpNetworkInterface();
        }
        /// <summary>
        /// 当前在用网卡配置信息
        /// </summary>
        //private static NetworkInterface adapterUp;

        /// <summary>
        /// 未知字符串
        /// </summary>
        private static readonly string unKnowStr = "unknow";

        /// <summary>
        /// IP地址列表
        /// </summary>
        private static IList<string> Net_IPs = new List<string>();

        /// <summary>
        /// MAC地址列表
        /// </summary>
        private static IList<string> Net_MacNos = new List<string>();

        /// <summary>
        /// 返回IP列表
        /// </summary>
        /// <returns></returns>
        public static IList<string> GetIPList()
        {
            return Net_IPs;
        }

        /// <summary>
        /// 返回MAC列表
        /// </summary>
        /// <returns></returns>
        public static IList<string> GetMACList()
        {
            return Net_MacNos;
        }

        /// <summary>
        /// 获取第一个IP
        /// </summary>
        /// <returns></returns>
        public static string GetFirstIP()
        {
            return Net_IPs.FirstOrDefault();
        }

        /// <summary>
        /// 获取第一个MacNo
        /// </summary>
        /// <returns></returns>
        public static string GetFirstMac()
        {
            return Net_MacNos.FirstOrDefault();
        }

        /// <summary>
        /// 是否包含IP
        /// </summary>
        /// <param name="IPStr"></param>
        /// <returns></returns>
        public static bool HasIPStr(string IPStr)
        {
            return Net_IPs.Contains(IPStr);
        }

        /// <summary>
        /// 是否包含Mac地址
        /// </summary>
        /// <param name="MacStr"></param>
        /// <returns></returns>
        public static bool HasMacStr(string MacStr)
        {
            return Net_MacNos.Contains(MacStr);
        }

        /// <summary>
        /// 获取当前在用网卡配置信息
        /// </summary>
        private static void GetUpNetworkInterface()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface adapter in nics)
            {
                if (adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    if (adapter.OperationalStatus == OperationalStatus.Up)
                    {
                        Net_IPs.Add(GetIPAddress(adapter));
                        Net_MacNos.Add(GetNetCardMacAddress(adapter));
                    }
                }
                if (adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                {
                    if (adapter.OperationalStatus == OperationalStatus.Up)
                    {
                        Net_IPs.Add(GetIPAddress(adapter));
                        Net_MacNos.Add(GetNetCardMacAddress(adapter));
                    }
                }
            }
        }

        /// <summary>
        /// 获取网卡MAC地址
        /// </summary>
        /// <returns></returns>
        public static string GetNetCardMacAddress(NetworkInterface adapterUp)
        {
            //获取网卡硬件地址 
            string mac = unKnowStr;
            try
            {
                if (adapterUp != null)
                {
                    PhysicalAddress pa = adapterUp.GetPhysicalAddress();
                    mac = GetMacNoFromAddress(pa);
                }
            }
            catch
            {
            }
            return mac;
        }

        /// <summary>
        /// 根据物理地址配置获取物理地址 例 E8-9E-B4-12-C4-7E
        /// </summary>
        /// <param name="pa"></param>
        /// <returns></returns>
        private static string GetMacNoFromAddress(PhysicalAddress pa)
        {
            string rs = unKnowStr;
            if (pa != null)
            {
                byte[] bytes = pa.GetAddressBytes();//返回当前实例的地址
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("X2"));//以十六进制格式化
                    if (i != bytes.Length - 1)
                    {
                        sb.Append("-");
                    }
                }
                rs = sb.ToString();
            }
            return rs;
        }


        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIPAddress(NetworkInterface adapterUpTemp)
        {
            //获取网卡硬件地址 
            string IPStr = unKnowStr;
            try
            {
                if (adapterUpTemp != null)
                {
                    IPInterfaceProperties ip = adapterUpTemp.GetIPProperties();
                    UnicastIPAddressInformationCollection ipCollection = ip.UnicastAddresses;
                    foreach (UnicastIPAddressInformation ipadd in ipCollection)
                    {
                        //判断是否为ipv4
                        if (ipadd.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            IPStr = ipadd.Address.ToString();
                        }
                    }
                }
            }
            catch
            {
            }
            return IPStr;
        }

        /// <summary>
        /// 获取计算机名
        /// </summary>
        /// <returns></returns>
        public static string GetComputerName()
        {
            try
            {
                return Dns.GetHostName();
            }
            catch
            {
                return unKnowStr;
            }
        }

        /// <summary>
        /// CPU序列号代码
        /// </summary>
        /// <returns></returns>
        public static string GetCpuID()
        {
            //获取CPU序列号代码 
            string cpuInfo = unKnowStr;//cpu序列号 
            try
            {
                ManagementClass mc = new ManagementClass("Win32_Processor");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
                    break;
                }
                moc = null;
                mc = null;
            }
            catch
            {
            }
            return cpuInfo;
        }

        /// <summary>
        /// 获取硬盘ID
        /// </summary>
        /// <returns></returns>
        public static string GetDiskID()
        {
            //获取硬盘ID 
            String HDid = unKnowStr;
            try
            {
                ManagementClass mc = new ManagementClass("Win32_DiskDrive");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    HDid = (string)mo.Properties["SerialNumber"].Value;
                }
                moc = null;
                mc = null;
            }
            catch
            {
            }
            return HDid;
        }

        /// <summary> 
        /// 操作系统的登录用户名 
        /// </summary> 
        /// <returns></returns> 
        public static string GetUserName()
        {
            string st = unKnowStr;
            try
            {
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    st = mo["UserName"].ToString();
                }
                moc = null;
                mc = null;
            }
            catch
            {
            }
            return st;
        }

        /// <summary> 
        /// PC类型 
        /// </summary> 
        /// <returns></returns> 
        public static string GetSystemType()
        {
            string st = unKnowStr;
            try
            {
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    st = mo["SystemType"].ToString();
                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
            }
            return st;
        }

        /// <summary> 
        ///  物理内存
        /// </summary> 
        /// <returns></returns> 
        public static string GetTotalPhysicalMemory()
        {
            string st = unKnowStr;
            try
            {
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    st = mo["TotalPhysicalMemory"].ToString();
                }
                moc = null;
                mc = null;
            }
            catch
            {
            }
            return st;
        }
    }
}
