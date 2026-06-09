using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: ServicesAttribute 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/6 13:16:19
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ServicesAttribute : Attribute
    {
        /// <summary>
        /// 服务实体默认事务执行级别
        /// </summary>
        public IsolationLevel? IsoLevel { get; set; }
    }
}
