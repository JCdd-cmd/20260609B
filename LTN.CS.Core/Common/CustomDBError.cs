using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common  
*   模块名称: CustomDBError 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/5 12:05:01
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Common
{
    public class CustomDBError
    {
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 错误详细信息
        /// </summary>
        public string ErrorDetailMsg { get; set; }

        /// <summary>
        /// 错误类别
        /// </summary>
        public string ErrorType { get; set; }

        /// <summary>
        /// 错误发生对象
        /// </summary>
        public string TagerName { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="msg"></param>
        public CustomDBError(string msg)
        {
            ErrorMsg = msg;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="errorDetailMsg"></param>
        public CustomDBError(string errorMsg, string errorDetailMsg)
        {
            ErrorMsg = errorMsg;
            ErrorDetailMsg = errorDetailMsg;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="errorMsg"></param>
        /// <param name="errorDetailMsg"></param>
        /// <param name="errorType"></param>
        public CustomDBError(string errorMsg, string errorDetailMsg, string errorType)
        {
            ErrorMsg = errorMsg;
            ErrorDetailMsg = errorDetailMsg;
            ErrorType = errorType;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="errorMsg"></param>
        /// <param name="errorDetailMsg"></param>
        /// <param name="errorType"></param>
        /// <param name="tagerName"></param>
        public CustomDBError(string errorMsg, string errorDetailMsg, string errorType, string tagerName)
        {
            ErrorMsg = errorMsg;
            ErrorDetailMsg = errorDetailMsg;
            ErrorType = errorType;
            TagerName = tagerName;
        }
    }
}
