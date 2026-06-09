using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
    public interface IBaseBusiness
    {

        /// <summary>
        /// 操作传进来的btye数组，并返回成功与否和错误信息
        /// </summary>
        /// <param name="dateByte"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        bool OprateBytesData(Byte[] dateByte, out string msg);

    }
}
