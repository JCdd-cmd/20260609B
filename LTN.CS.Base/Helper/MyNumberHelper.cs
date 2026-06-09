using System;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.Helper
*   模块名称: MyNumberHelper 
*   作用：数值类型工具类
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    public class MyNumberHelper
    {
        /// <summary>
        /// int32-->byte[]
        /// </summary>
        /// <param name="i">int32类型的数据</param>
        /// <returns></returns>
        public static byte[] intToByte(int i)
        {
            byte[] abyte0 = new byte[4];
            abyte0[0] = (byte)(0xff & i);
            abyte0[1] = (byte)((0xff00 & i) >> 8);
            abyte0[2] = (byte)((0xff0000 & i) >> 16);
            abyte0[3] = (byte)((0xff000000 & i) >> 24);
            return abyte0;
        }

        /// <summary>
        /// byte[]-->int32
        /// </summary>
        /// <param name="args">输入byte[]</param>
        /// <returns></returns>
        public static int byteToInt(byte[] args)
        {
            return BitConverter.ToInt32(args, 0); ;
        }

        /// <summary>
        /// object-->int 如果出错则返回0
        /// </summary>
        /// <param name="input">输入参数</param>
        /// <returns></returns>
        public static int ConvertToInt32(object input)
        {
            int rtn;
            bool flag = int.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(int);
            return rtn;
        }

        /// <summary>
        /// object-->uint 如果出错则返回0
        /// </summary>
        /// <param name="input">输入参数</param>
        /// <returns></returns>
        public static uint ConvertToUInt32(object input)
        {
            uint rtn;
            bool flag = uint.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(uint);
            return rtn;
        }

        /// <summary>
        /// 获取异常类型名字
        /// </summary>
        /// <param name="ex">输入异常</param>
        /// <returns></returns>
        public static string GetExceptionType(Exception ex)
        {
            string exceptionType = ex.GetType().ToString();
            return exceptionType.Substring(
                exceptionType.LastIndexOf('.') + 1);
        }


        /// <summary>
        ///  Decimal-->Int32 如果出错则返回0
        /// </summary>
        /// <param name="argument"></param>
        /// <returns></returns>
        public static int DecimalTo_Int32(decimal argument, out string errMsg)
        {
            object Int32Value = default(decimal);
            errMsg = string.Empty;
            // Convert the argument to an int value.
            try
            {
                Int32Value = (int)argument;
            }
            catch (Exception ex)
            {
                errMsg = GetExceptionType(ex);
            }
            return MyNumberHelper.ConvertToInt32(Int32Value);
        }

        /// <summary>
        ///  Decimal-->uint 如果出错则返回0
        /// </summary>
        /// <param name="argument"></param>
        /// <returns></returns>
        public static uint DecimalToU_Int32(decimal argument, out string errMsg)
        {
            object UInt32Value = default(decimal);
            errMsg = string.Empty;
            // Convert the argument to a uint value.
            try
            {
                UInt32Value = (uint)argument;
            }
            catch (Exception ex)
            {
                errMsg = GetExceptionType(ex);
            }
            return MyNumberHelper.ConvertToUInt32(UInt32Value);
        }

        /// <summary>
        /// object-->decimal  如果出错则返回0
        /// </summary>
        /// <param name="input">decimal</param>
        /// <returns></returns>
        public static decimal ConvertToDecimal(object input)
        {
            decimal rtn;
            bool flag = decimal.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(decimal);
            return rtn;

        }

        /// <summary>
        /// object-->long  如果出错则返回0
        /// </summary>
        /// <param name="input">long</param>
        /// <returns></returns>
        public static long ConvertToLong(object input)
        {
            long rtn;
            bool flag = long.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(long);
            return rtn;

        }

        /// <summary>
        /// object-->double  如果出错则返回0
        /// </summary>
        /// <param name="input">double</param>
        /// <returns></returns>
        public static double ConvertToDouble(object input)
        {
            double rtn;
            bool flag = double.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(double);
            return rtn;
        }

        /// <summary>
        /// object-->ushort  如果出错则返回0
        /// </summary>
        /// <param name="input">double</param>
        /// <returns></returns>
        public static ushort ConvertToUnShort(object input)
        {
            ushort rtn;
            bool flag = ushort.TryParse(Convert.ToString(input), out rtn);
            if (!flag)
                rtn = default(ushort);
            return rtn;
        }
    }
}
