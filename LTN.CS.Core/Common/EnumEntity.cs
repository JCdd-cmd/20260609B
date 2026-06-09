using LTN.CS.Core.Helper;
using MyBatis.DataMapper.Model.Cache.Implementation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    [Serializable]
    public class EnumEntity<T>
    {
        #region 字段
        /// <summary>
        /// 高可用缓存池
        /// </summary>
        private static LruCache cache = new LruCache() { Size = 100 };

        /// <summary>
        /// 枚举数据字典容器
        /// </summary>
        private Dictionary<int, EnumberEntity> dictionary = new Dictionary<int, EnumberEntity>();

        /// <summary>
        ///  枚举类型值
        /// </summary>
        private T enumValue;

        /// <summary>
        ///  int类型值
        /// </summary>
        private int? intValue;

        /// <summary>
        ///  string类型值
        /// </summary>
        private string strValue;
        #endregion

        #region 构造函数
        /// <summary>
        /// 空构造函数
        /// </summary>
        public EnumEntity()
        {
            EnumToDic();
        }

        /// <summary>
        /// 构造函数-int
        /// </summary>
        /// <param name="args"></param>
        public EnumEntity(int args)
        {
            EnumToDic();
            IntValue = args;
        }

        /// <summary>
        /// 构造函数-枚举
        /// </summary>
        /// <param name="args"></param>
        public EnumEntity(T args)
        {
            EnumToDic();
            EnumValue = args;
        }
        #endregion

        #region 属性
        /// <summary>
        /// 枚举类型值
        /// </summary>
        public T EnumValue
        {
            get
            {
                return enumValue;
            }
            set
            {
                this.enumValue = value;
                if (value == null)
                {
                    intValue = null;
                }
                else
                {
                    Type t = value.GetType();
                    if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        t = Nullable.GetUnderlyingType(t);
                    }
                    if (t.IsEnum)        //判断类型是否枚举
                    {
                        intValue = Convert.ToInt32(value);
                    }
                    else
                    {
                        intValue = null;
                    }
                }
            }
        }

        /// <summary>
        /// int类型值
        /// </summary>
        public int? IntValue
        {
            get
            {
                return intValue;
            }
            set
            {
                this.intValue = value;
                if (value == null)
                {
                    enumValue = default(T);
                }
                else
                {
                    try
                    {
                        Type t = typeof(T);
                        if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            t = Nullable.GetUnderlyingType(t);
                        }
                        if (t.IsEnum)        //判断类型是否枚举
                        {
                            enumValue = (T)Enum.ToObject(t, value.Value);   //类型转换
                        }
                        else
                        {
                            enumValue = default(T);
                        }
                    }
                    catch (Exception)
                    {
                        enumValue = default(T);
                    }
                }
            }
        }

        /// <summary>
        /// 字符串值
        /// </summary>
        public string StrValue
        {
            get
            {
                if (enumValue == null && IntValue != null)
                {
                    strValue = string.Empty;
                }
                else if (IntValue == null)
                {
                    strValue = string.Empty;
                }
                else
                {
                    try
                    {
                        string enumStrTemp = Convert.ToString(enumValue);    //第一种写法
                        //enumStrTemp = Enum.GetName(typeof(T), enumValue);  //第二种写法
                        //strValue = MySpringHelper.GetSpringResource(enumStrTemp);
                        if (IntValue.Value != -1)
                        {
                            if (dictionary != null && dictionary.ContainsKey(IntValue.Value))
                            {
                                strValue = dictionary[IntValue.Value].Desction;
                            }
                            else
                            {
                                //string enumStrTemp = Convert.ToString(enumValue);    //第一种写法
                                //enumStrTemp = Enum.GetName(typeof(T), enumValue);  //第二种写法
                                strValue = MySpringHelper.GetSpringResource(enumStrTemp);
                            }
                        }
                        else
                        {
                            strValue = "";
                        }
                    }
                    catch (Exception)
                    {
                        strValue = string.Empty;
                    }
                }
                return strValue;
            }
            private set { }
        }

        /// <summary>
        /// 枚举转列表
        /// </summary>
        /// <returns></returns>
        public IList<EnumberEntity> EnumToList()
        {

            IList<EnumberEntity> list = null;
            try
            {
                list = dictionary.Values.ToList();
                list = list.OrderBy(mbox => mbox.EnumValue).ToList();
            }
            catch (Exception)
            {

            }
            return list;
        }

        /// <summary>
        /// 初始化枚举类
        /// </summary>
        private void EnumToDic()
        {
            try
            {
                Type t = typeof(T);
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    t = Nullable.GetUnderlyingType(t);
                }
                string className = t.FullName;
                if (!cache.ContainsKey(className))
                {
                    foreach (var e in Enum.GetValues(t))
                    {
                        EnumberEntity dic = new EnumberEntity();
                        object[] objArr = e.GetType().GetField(e.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true);
                        string keyStr = Convert.ToString(e);
                        dic.EnumValue = Convert.ToInt32(e);
                        dic.EnumName = keyStr;
                        if (objArr != null && objArr.Length == 1)
                        {
                            DescriptionAttribute attribute = objArr[0] as DescriptionAttribute;
                            dic.Desction = attribute.Description;
                        }
                        else
                        {
                            dic.Desction = MySpringHelper.GetSpringResource(keyStr);
                        }
                        dictionary[Convert.ToInt32(e)] = dic;
                    }
                    cache[className] = dictionary;
                }
                else
                {
                    dictionary = cache[className] as Dictionary<int, EnumberEntity>;
                }
            }
            catch (Exception)
            {

            }
        }

        #endregion
    }
}
