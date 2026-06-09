using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common  
*   模块名称: LogPosition 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/8 9:10:15
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Common
{
    public enum LogPosition
    {
        BeforeProceed = 1,  //执行前
        AfterReturnNoEx = 2, // 执行后不记录异常
        AfterReturnHasEx = 3  //执行后记录异常
    }
}
