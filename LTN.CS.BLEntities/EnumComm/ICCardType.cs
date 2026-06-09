using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: GuardNodeType 
*   作用：
*   作者：012089-day
*	创建时间：2018/9/10 10:25:07
*   修改历史：
*****************************************************************/

namespace LTN.CS.BLEntities.EnumComm
{
    public enum ICCardType
    {
        Empty = -1,//请选择
        StaffCard = 0,  //员工卡
        VehicleCard = 1,  //车辆门禁卡
        MeasureCard = 2, //计量卡
    }
}
