using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common
*   模块名称: BaseDaoContainer
*   作用：数据库连接缓存
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    public class BaseDaoContainer
    {
        /// <summary>
        /// 数据库连接缓存
        /// </summary>
        public static Dictionary<string, ConcurrentQueue<BaseDataMapDao>> data = new Dictionary<string, ConcurrentQueue<BaseDataMapDao>>();
    }
}
