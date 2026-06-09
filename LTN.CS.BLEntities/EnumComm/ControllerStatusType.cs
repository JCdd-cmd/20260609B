using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public  enum ControllerStatusType
    {
        Empty = -1,//请选择
        OnLine = 0,  //在线
        OffLine = 1,  //离线
        Stop = 2,  // 停用
    }
}
