using LTN.CS.Core.Common;
using System;
using System.Data;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Attributes
*   模块名称: ServicesTransactionAttribute
*   作用：是否开启事务的应用特征
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    /// <summary>
    /// 事务属性特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ServicesTransactionAttribute : Attribute
    {
        /// <summary>
        /// 是否启用事务
        /// </summary>
        public bool UseTransaction { get; set; }

        /// <summary>
        /// 事务执行级别
        /// </summary>
        public IsolationLevel? IsoLevel { get; set; }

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
