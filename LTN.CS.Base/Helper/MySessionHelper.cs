using LTN.CS.Base.BaseComm;
using LTN.CS.Core.Common;
using System;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.Helper
*   模块名称: MySessionHelper 
*   作用：登陆信息缓存
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    public static class MySessionHelper
    {
        /// <summary>
        /// 静态构造函数初始化静态变量
        /// </summary>
        static MySessionHelper()
        {
            RefMenuTimed = DateTime.MinValue;
            MacAddress = ComputerInfo.GetFirstMac();
            IP = ComputerInfo.GetFirstIP();
            IsLogIn = false;
        }

        /// <summary>
        /// 登录的用户
        /// </summary>
        public static BaseUserEntity LogUser { get; set; }

        /// <summary>
        /// 登录后的用户ID
        /// </summary>
        public static int LogUserId { get; set; }

        /// <summary>
        /// 登录后的用户名
        /// </summary>
        public static string LogUserName { get; set; }

        /// <summary>
        /// 登录后的用户别名
        /// </summary>
        public static string LogUserNickName { get; set; }

        /// <summary>
        /// 选中的分组页名
        /// </summary>
        public static string SelectPageName { get; set; }

        /// <summary>
        /// 刷新菜单历史事件
        /// </summary>
        public static DateTime RefMenuTimed { get; set; }

        /// <summary>
        /// 登录机器Mac地址
        /// </summary>
        public static string MacAddress { get; private set; }

        /// <summary>
        /// 登录机器的IP
        /// </summary>
        public static string IP { get; private set; }

        /// <summary>
        /// 当前商家ID
        /// </summary>
        public static int BusinessId { get; set; }

        /// <summary>
        /// 当前商家名称
        /// </summary>
        public static string BusinessName { get; set; }

        /// <summary>
        /// 是否登陆
        /// </summary>
        public static bool IsLogIn { get; set; }

        /// <summary>
        /// 自定义皮肤
        /// </summary>
        public static string CustomSkin { get; set; }

        /// <summary>
        /// 重置登陆信息
        /// </summary>
        /// <param name="logUserId">用户ID</param>
        /// <param name="logUserName">用户名称</param>
        /// <param name="logUserNickName">用户昵称</param>
        /// <param name="logUser">登陆用户对象</param>
        public static void ResetLoger(int logUserId, string logUserName, string logUserNickName,string customSkin, BaseUserEntity logUser)
        {
            LogUserId = logUserId;
            LogUserName = logUserName;
            LogUserNickName = logUserNickName;
            CustomSkin = customSkin;
            LogUser = logUser;
        }
    }
}
