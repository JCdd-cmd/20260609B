using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: Gender 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/10 21:28:22
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum Gender
    {
        Empty = -1,  //请选择
        Female = 0,    //男
        Male = 1,       //女
        Unknown = 2     //未知
    }
}
