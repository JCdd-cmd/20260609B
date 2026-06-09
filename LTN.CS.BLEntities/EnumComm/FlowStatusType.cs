using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: EducationType 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/10 21:27:07
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum FlowStatusType
    {
        Empty = -1,//请选择
        AuditCompletion = 0,// 审核完成-未下发
        Processed = 1,  //已授权
        Invalid = 2,  //作废
        DealedFailure = 3,  //处理失败
    }
}
