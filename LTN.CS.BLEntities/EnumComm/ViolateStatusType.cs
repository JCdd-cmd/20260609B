using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: ViolateStatusType 
*   作用：记录状态枚举类
*   作者：022274-pig
*	创建时间：2018/6/10 21:28:22
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum ViolateStatusType
    {
        Empty = -1,  //请选择
        Undisposed = 0,    //未处理
        Disposed = 1,       //已处理
    }
}
