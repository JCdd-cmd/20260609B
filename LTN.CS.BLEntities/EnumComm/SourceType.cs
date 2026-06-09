using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum SourceType
    {
        Empty = -1,//请选择
        Entranceguard = 0,  //门禁系统
        Logistics = 2,  //物流车辆
        Temporary= 3, // 临时申请
        Network = 4  // 外网注册
    }
}
