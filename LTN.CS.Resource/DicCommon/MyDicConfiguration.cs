using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Resource.DicCommon  
*   模块名称: MyDicConfiguration 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/11 14:45:23
*   修改历史：
*****************************************************************/
namespace LTN.CS.Resource.DicCommon
{
    public static class MyDicConfiguration
    {
        /// <summary>
        /// 工作单位
        /// </summary>
        public static string WorkDept { get { return MySpringHelper.GetSpringResource("WorkDept"); } }
    }
}
