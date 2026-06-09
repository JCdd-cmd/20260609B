using LTN.CS.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: LogPointAttribute 
*   作用： 是否记录日志特性
*   作者：016523-kolio
*	创建时间：2018/6/8 9:13:52
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.AdviceLog
{
    /// <summary>
    /// 是否记录日志特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class LogPointAttribute : Attribute
    {
        /// <summary>
        /// 开启日志
        /// </summary>
        public bool UseLog { get; set; }

        /// <summary>
        /// 日志位置
        /// </summary>
        public LogPosition Position { get; set; }

    }
}
