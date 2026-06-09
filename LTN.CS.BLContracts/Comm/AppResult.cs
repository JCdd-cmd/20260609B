using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLContracts.Comm  
*   模块名称: AppResult 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/12/11 14:30:02
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLContracts.Comm
{
    public class AppResult
    {
        /// <summary>
        /// 操作结果 200 - 成功  404 -内部错误
        /// </summary>
        public int StatueCode { get; set; }

        /// <summary>
        /// 提示信息
        /// </summary>
        public string MsgStr { get; set; }

        /// <summary>
        /// 结果数据
        /// </summary>
        public string result { get; set; }
    }
}
