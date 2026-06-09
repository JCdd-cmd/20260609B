using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: ViolateResultType 
*   作用：处理结果枚举类
*   作者：022274-pig
*	创建时间：2018/6/10 21:27:07
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum ViolateResultType
    {
        Empty = -1,//请选择
        Record = 0,//记录黑名单
        Education=1,  //教育
        Punish=2 //经济处罚
    }
}
