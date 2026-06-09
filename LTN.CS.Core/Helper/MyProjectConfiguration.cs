using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Resource.AppContext  
*   模块名称: ProjectConfiguration 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/4 8:50:39
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Helper
{
    public static class MyProjectConfiguration
    {
        /// <summary>
        /// 当前应用程序的名称
        /// </summary>
        public static string HomePage { get { return MySpringHelper.GetSpringResource("HomePage"); } }
        /// <summary>
        /// 当前应用程序的名称
        /// </summary>
        public static string ApplicationName { get { return MySpringHelper.GetSpringResource("ApplicationName"); } }

        /// <summary>
        /// 当前应用程序的名称
        /// </summary>
        public static string ShortApplicationName { get { return MySpringHelper.GetSpringResource("ShortApplicationName"); } }

        /// <summary>
        /// 当前制造商版权商的名称
        /// </summary>
        public static string Manufacturer { get { return MySpringHelper.GetSpringResource("Manufacturer"); } }

        /// <summary>
        /// 当前版权所有名称
        /// </summary>
        public static string CopyRight { get { return MySpringHelper.GetSpringResource("CopyRight"); } }

        /// <summary>
        /// 当前初始化密码
        /// </summary>
        public static string DefaultPassword { get { return MySpringHelper.GetSpringResource("DefaultPassword"); } }

        /// <summary>
        /// 当前应用程序是否允许同时打开多个相同的TabPage
        /// </summary>
        public static bool UserERPLogin { get { return Convert.ToBoolean(MySpringHelper.GetSpringResource("UserERPLogin")); } }
        /// <summary>
        /// Token 超时时间
        /// </summary>
        public static double TokenOutTime { get { return Convert.ToDouble(MySpringHelper.GetSpringResource("TokenOutTime")); } }

        /// <summary>
        /// 工程类型：0-管理平台 1 上位机 2 通讯服务
        /// </summary>
        public static int ProjectType { get { return Convert.ToInt32(MySpringHelper.GetSpringResource("ProjectType")); } }
    }
}
