using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Windows.Forms;
namespace ACM.Tool
{
    class NetWork_Connection
    {
        public static bool GetNetConn()
        {
            bool flag = false;
            try
            {
                Ping p = new Ping();//创建Ping对象p
                PingReply pr = p.Send("172.18.200.72");//向指定IP或者主机名的计算机发送ICMP协议的ping数据包
                if (pr.Status == IPStatus.Success)//如果ping成功
                {
                    flag = true;
                }
                else
                {
                    MessageBox.Show("网络连接错误，请检查网络连接是否正常","错误提示",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return flag;
        }
    }
}
