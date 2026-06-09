using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.AdviceLog  
*   模块名称: ILogWriteService 
*   作用： 切面写入日志接口
*   作者：016523-kolio
*	创建时间：2018/6/8 20:20:44
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Aspects
{
    public interface ILogWriteService
    {
        /// <summary>
        /// 日志写入
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Affairs_Insert_New(Hashtable parameterObject,object arguments =null, object result = null);
    }
}
