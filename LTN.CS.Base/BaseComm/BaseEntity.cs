using LTN.CS.Base.Helper;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core
*   模块名称: BaseEntity 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.BaseComm
{
    [DataContract]
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public class BaseEntity
    {
        /// <summary>
        /// 数据标记（停启用）
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? DataFlag { get; set; }

        /// <summary>
        /// 新增时间
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 用户信息-新增
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BaseUserEntity CreateUser { get; set; }

        /// <summary>
        /// 用户信息-修改
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BaseUserEntity UpdateUser { get; set; }

        /// <summary>
        /// 传入的字符型整数数字转换为数字整数
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static int ConvertToInt32(object input)
        {
            int rtn;
            bool flag = int.TryParse(Convert.ToString(input), out rtn);

            if (!flag)
                rtn = 0;

            return rtn;

        }

        /// <summary>
        /// 传入的字符型整数数字转换为数字整数
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool ConvertToBool(object input)
        {
            bool rtn;
            bool flag = bool.TryParse(Convert.ToString(input), out rtn);

            if (!flag)
                rtn = false;

            return rtn;

        }

        /// <summary>
        /// 获取实体主键
        /// </summary>
        /// <returns></returns>
        public virtual bool? GetDataFlag()
        {
            bool? rs = false;
            try
            {
                if (this == null)
                {
                    rs = false;
                }
                else
                {
                    PropertyInfo[] fields = GetType().GetProperties();
                    foreach (PropertyInfo fi in fields)
                    {
                        if (fi.Name == "DataFlag")
                        {
                            var obj = fi.GetValue(this, null);
                            if (obj != null)
                            {
                                rs = BaseEntity.ConvertToBool(obj);
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 获取实体主键
        /// </summary>
        /// <returns></returns>
        public virtual int? GetIntId()
        {
            int? rs = null;
            try
            {
                if (this == null)
                {
                    rs = null;
                }
                else
                {
                    PropertyInfo[] fields = GetType().GetProperties();
                    foreach (PropertyInfo fi in fields)
                    {
                        if (fi.Name == "IntId")
                        {
                            var obj = fi.GetValue(this, null);
                            if (obj != null)
                            {
                                rs = BaseEntity.ConvertToInt32(obj);
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 复制实体
        /// </summary>
        /// <returns>Reference to the new cloned 
        /// object.</returns>
        public virtual object Clone()
        {
            object newObject = Activator.CreateInstance(GetType());
            try
            {
                if (this == null)
                {
                    return null;
                }
                //First we create an instance of this specific type.


                //We get the array of fields for the new type instance.
                PropertyInfo[] fields = newObject.GetType().GetProperties();
                int i = 0;

                foreach (PropertyInfo fi in GetType().GetProperties())
                {
                    Type thistype = fi.GetType();
                    Object field = thistype.GetConstructor(new Type[0]) == null ? new object() : Activator.CreateInstance(fi.GetType());
                    //We query if the fiels support the ICloneable interface.
                    //Type ICloneType = .
                    //            GetInterface("ICloneable", true);
                    MethodInfo cloneMethod = field.GetType().GetMethod("Clone");
                    if (cloneMethod != null)
                    {

                        //We use the clone method to set the new value to the field.
                        if (fields[i].CanWrite)
                        {
                            fields[i].SetValue(newObject, fi.GetValue(this, null), null);
                        }

                    }
                    else
                    {
                        // If the field doesn't support the ICloneable 
                        // interface then just set it.
                        if (fi.Name != "CLASS_VERSION" && fi.Name != "IsUnique")
                        {
                            if (fields[i].CanWrite)
                            {
                                fields[i].SetValue(newObject, fi.GetValue(this, null), null);
                            }
                        }

                    }

                    //Now we check if the object support the 
                    //IEnumerable interface, so if it does
                    //we need to enumerate all its items and check if 
                    //they support the ICloneable interface.
                    Type IEnumerableType = fi.GetType().GetInterface
                                    ("IEnumerable", true);
                    if (IEnumerableType != null)
                    {
                        //Get the IEnumerable interface from the field.
                        IEnumerable IEnum = (IEnumerable)fi.GetValue(this, null);

                        //This version support the IList and the 
                        //IDictionary interfaces to iterate on collections.
                        Type IListType = fields[i].PropertyType.GetInterface
                                            ("IList", true);
                        Type IDicType = fields[i].PropertyType.GetInterface
                                            ("IDictionary", true);

                        int j = 0;
                        if (IListType != null)
                        {
                            //Getting the IList interface.
                            IList list = (IList)fields[i].GetValue(newObject, null);

                            foreach (object obj in IEnum)
                            {
                                //Checking to see if the current item 
                                //support the ICloneable interface.


                                MethodInfo cloneMethodIEnum = obj.GetType().GetMethod("Clone");
                                if (cloneMethodIEnum != null)
                                {
                                    //If it does support the ICloneable interface, 
                                    //we use it to set the clone of
                                    //the object in the list.
                                    BaseEntity clone = (BaseEntity)obj;

                                    list[j] = clone.Clone();
                                }

                                //NOTE: If the item in the list is not 
                                //support the ICloneable interface then in the 
                                //cloned list this item will be the same 
                                //item as in the original list
                                //(as long as this type is a reference type).

                                j++;
                            }
                        }
                        else if (IDicType != null)
                        {
                            //Getting the dictionary interface.
                            IDictionary dic = (IDictionary)fields[i].
                                                GetValue(newObject, null);
                            j = 0;

                            foreach (DictionaryEntry de in IEnum)
                            {
                                MethodInfo cloneMethodDictionaryEntry = de.GetType().GetMethod("Clone");
                                if (cloneMethodDictionaryEntry != null)
                                {
                                    BaseEntity clone = (BaseEntity)de.Value;
                                    dic[de.Key] = clone.Clone();
                                }
                                j++;
                            }
                        }
                    }
                    i++;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return newObject;
        }

        /// <summary>
        /// 重载ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return MyJsonHelper.SerializeObject(this);
        }
    }
}
