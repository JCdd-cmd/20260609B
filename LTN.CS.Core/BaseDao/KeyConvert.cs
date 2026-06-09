using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: BaseDataMapDao 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/3 14:07:44
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    /// <summary>
    /// 关键字转换委托
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public delegate string KeyConvert(string key);
}
