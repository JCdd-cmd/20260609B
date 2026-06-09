using MyBatis.DataMapper.TypeHandlers;
using System;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Common  
*   模块名称: OuiNonBoolTypeHandlerCallback 
*   作用：     &lt; result property="BannerOption" type="bool" dbType="bit" column="B_DataFlag" /&gt;
*   作者：016523-kolio
*	创建时间：2018/5/8 16:43:41
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Common
{
    public class OuiNonBoolTypeHandlerCallback : ITypeHandlerCallback
    {
        #region 接口实现-ITypeHandlerCallback

        public object NullValue
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// 获取结果集数据
        /// </summary>
        /// <param name="getter"></param>
        /// <returns></returns>
        public object GetResult(IResultGetter getter)
        {
            object rs = null;
            string s = getter.Value == null|| getter.Value == DBNull.Value ? string.Empty : Convert.ToString(getter.Value);
            switch (s)
            {
                case "1":
                    rs = true;
                    break;
                case "0":
                    rs = false;
                    break;
                default:
                    rs = null;
                    break;
            }
            return rs;
        }

        public void SetParameter(IParameterSetter setter, object parameter)
        {
            bool? b = parameter == null ? null : (bool?)Convert.ToBoolean(parameter);
            if (b == null)
            {
                setter.Value = DBNull.Value;
            }
            else if (b.Value)
            {
                setter.Value = 1;
            }
            else if (!b.Value)
            {
                setter.Value = 0;
            }
        }

        /// <summary>
        /// 数据库值转换为对象值   Bit->Bool
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public object ValueOf(string s)
        {
            object rs = null;
            s = s ?? string.Empty;
            switch (s)
            {
                case "1":
                    rs = true;
                    break;
                case "0":
                    rs = false;
                    break;
                default:
                    rs = null;
                    break;
            }
            return rs;
        }
        #endregion
    }
}
