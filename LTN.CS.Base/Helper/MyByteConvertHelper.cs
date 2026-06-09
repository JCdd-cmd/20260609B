using System;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.Helper  
*   模块名称: MyByteConvertHelper 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/9/13 19:29:14
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    public static class MyByteConvertHelper
    {
        /// <summary>
        /// byte[] ->> 16进制字符串
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ByteToHexStr(byte[] input)
        {
            StringBuilder ret = new StringBuilder();
            string hex = string.Empty;
            try
            {
                foreach (byte b in input)
                {
                    //{0:X2} 大写
                    ret.AppendFormat("{0:x2}", b);
                }
                hex = ret.ToString();
            }
            catch (Exception)
            {
                
            }
            return hex.ToUpper();
        }
    }
}
