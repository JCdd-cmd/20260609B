using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
    public abstract class  SocketBase
    {
        public abstract bool GetData(Socket socket, string strData, out string msg); //抽象方法必须是公有的 

        public abstract bool SendData(object type,Socket socket);
    }
}
