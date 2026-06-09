using Common.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.Helper  
*   模块名称: MyAssemblyHelper 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/8/23 20:30:35
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    public static class  MyAssemblyHelper
    {
        /// <summary>
        /// 日志
        /// </summary>
        private static readonly ILog log = LogManager.GetLogger("MyAssemblyHelper");
        private readonly static CultureInfo resourceCulture = CultureInfo.CreateSpecificCulture("en-US");
        public static object GetResoures(string assemblyName, string baseName, string resourceName)
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                object obj = MyResourceManagerPool.getManager(assemblyName, baseName).GetObject(resourceName, resourceCulture);
                return obj;
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return null;
            }

        }
        public static T GetResoures<T>(string assemblyName, string baseName, string resourceName)
        {
            try
            {
                object obj = MyAssemblyHelper.GetResoures(assemblyName, baseName, resourceName);
                return (T)obj;
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return default(T);
            }
        }

        /// <summary>
        /// 获取动态库中嵌入的资源
        /// </summary>
        /// <returns></returns>
        public static Stream GetAssemblyResoures(this Assembly assembly,string name)
        {
            Stream stream = null;
            try
            {
                stream = assembly.GetManifestResourceStream(name);
            }
            catch (Exception)
            {
                
            }
            return stream;
        }
    }
}
