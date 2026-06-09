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
    public enum ICState
    {
        Empty = -1,      //请选择
        NullObject = 0,  //空
        NormalUse = 1,   //正常使用
        ReportLoss = 2   // 挂失
    }
}
