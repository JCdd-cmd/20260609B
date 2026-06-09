using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum PSourceType
    {
        Empty = -1,//请选择
        Formal = 0,  // 正式工
        Informal = 1, //外协人员
        Informality = 2, //外来人员
        Community = 3,//社区人员
        Temporary = 4,//临时申请
        Labour = 5,//劳务
        Subsidiary = 6, //关联公司
        Logisticsdriver = 7,//物流司机
        //Entranceguard = 1,  //门禁系统
        //Logistics = 2,  //物流车辆
        //Temporary= 3, // 临时申请
        //Network = 3  // 外网注册
    }
}
