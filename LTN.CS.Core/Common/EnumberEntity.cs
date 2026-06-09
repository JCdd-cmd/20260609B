using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common  
*   模块名称: EnumEntity 
*   作用：  枚举类封装
*   作者：016523-kolio
*	创建时间：2018/5/9 8:24:58
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Common
{
    public class EnumberEntity
    {
        /// <summary>  
        /// 枚举的描述  
        /// </summary>  
        public string Desction { set; get; }

        /// <summary>  
        /// 枚举名称  
        /// </summary>  
        public string EnumName { set; get; }

        /// <summary>  
        /// 枚举对象的值  
        /// </summary>  
        public int EnumValue { set; get; }
    }
}
