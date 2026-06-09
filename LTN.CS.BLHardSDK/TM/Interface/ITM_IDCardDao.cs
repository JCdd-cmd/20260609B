using LTN.CS.BLEntities.TM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.TM.Interface
{
    public interface ITM_IDCardDao
    {
        int getConn(int m_iPort);//连接读卡器
        TM_IDCard getInfoWithFingerprint(int m_iPort);//获取身份信息包含指纹
        TM_IDCard getInfoWithOutFingerprint(int m_iPort);//获取身份信息不包含指纹
    }
}
