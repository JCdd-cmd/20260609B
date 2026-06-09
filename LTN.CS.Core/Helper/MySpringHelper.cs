using Spring.Aop.Framework;
using Spring.Aop.Framework.DynamicProxy;
using Spring.Context;
using Spring.Context.Support;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Helper  
*   模块名称: MySpringHelper 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/3 22:29:11
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Helper
{
    public static class MySpringHelper
    {
        static IApplicationContext ResourceApplicationContext
        {
            get { return new XmlApplicationContext("assembly://LTN.CS.Resource/LTN.CS.Resource.SpringConfig/AppContext.xml"); }
        }

        /// <summary>
        /// 获取Spring中配置的静态资源 - 文本
        /// </summary>
        /// <param name="keyStr"></param>
        /// <returns></returns>
        public static string GetSpringResource(string keyStr)
        {
            string rsStr = string.Empty;
            try
            {

                //IDictionary<string, object> directory = (MySpringHelper.ResourceApplicationContext.GetObjectsOfType(typeof(System.Resources.ResourceManager)));
                //ResourceManager manager =  (ResourceManager)directory.Values.ToList()[0];
                rsStr = MySpringHelper.ResourceApplicationContext.GetMessage(keyStr, CultureInfo.CurrentCulture);
            }
            catch (Exception)
            {

            }
            return rsStr;
        }

        /// <summary>
        ///  获取Spring中配置的静态资源 - 图片
        /// </summary>
        /// <param name="keyStr"></param>
        /// <returns></returns>
        public static Image GetImageResource(string keyStr)
        {
            Image image = null;
            try
            {
                image = ResourceApplicationContext.GetResourceObject(keyStr) as Image;
            }
            catch (Exception)
            {

            }
            return image;
        }

        /// <summary>
        ///  获取Spring中配置的静态资源 - 文件
        /// </summary>
        /// <param name="keyStr"></param>
        /// <returns></returns>
        public static Object GetFileResource(string keyStr)
        {
            Object image = null;
            try
            {
                image = ResourceApplicationContext.GetResourceObject(keyStr);
            }
            catch (Exception)
            {

            }
            return image;
        }

        /// <summary>
        ///  获取Spring中配置的静态资源 - 图标
        /// </summary>
        /// <param name="keyStr"></param>
        /// <returns></returns>
        public static Icon GetIconResource(string keyStr)
        {
            Icon image = null;
            try
            {
                image = ResourceApplicationContext.GetResourceObject(keyStr) as Icon;
            }
            catch (Exception)
            {

            }
            return image;
        }

        /// <summary>
        /// 返回当前Spring的上下文
        /// </summary>
        public static IApplicationContext ApplicationContext
        {
            get { return ContextRegistry.GetContext(); }
        }

        /// <summary>
        /// 获取容器对象-如果是代理获取源对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public static T GetObject<T>(string name)
        {
            T t = default(T);
            try
            {
                var t_v = MySpringHelper.ApplicationContext.GetObject(name);
                //获取主界面
                if (AopUtils.IsCompositionAopProxy(t_v))
                {
                    t = (T)((t_v as BaseCompositionAopProxy).m_targetSource.GetTarget());
                }
                else
                {
                    t = (T)t_v;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return t;
        }

        /// <summary>
        /// 获取容器对象-如果是代理获取源对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public static T GetObjectSelf<T>(string name)
        {
            T t = default(T);
            try
            {
                t = (T)MySpringHelper.ApplicationContext.GetObject(name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return t;
        }
    }
}
