using Common.Logging;
using LTN.CS.Base.Helper;
using LTN.CS.Core.Aspects;
using LTN.CS.Core.Common;
using Spring.Aop;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.AdviceLog  
*   模块名称: LogBeforeAdvice 
*   作用： 方法执行前日志
*   作者：016523-kolio
*	创建时间：2018/6/9 8:31:06
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.AdviceLog
{
    public class LogBeforeAdvice : IMethodBeforeAdvice
    {
        /// <summary>
        /// 日志对象
        /// </summary>
        private readonly ILog log = LogManager.GetLogger(typeof(LogAfterAdvice));
        /// <summary>
        /// 日志写入服务
        /// </summary>
        public ILogWriteService LogWriteService { get; set; }

        public void Before(MethodInfo method, object[] args, object target)
        {
            string ExceptionMsg = string.Empty;
            Hashtable hashtable = new Hashtable();
            LogPointAttribute classAttribute = null;
            try
            {
                object att = Attribute.GetCustomAttribute(method, typeof(LogPointAttribute));
                classAttribute = att == null ? new LogPointAttribute() { UseLog = false } : (LogPointAttribute)att;
                if (classAttribute != null && classAttribute.UseLog && (classAttribute.Position == LogPosition.BeforeProceed))
                {
                    string TargetName = target.GetType().FullName;
                    string MethodName = method.Name;
                    string Arguments = string.Empty;
                    string Result = string.Empty;
                    hashtable["TargetName"] = TargetName;
                    hashtable["MethodName"] = MethodName;
                    hashtable["Arguments"] = Arguments;
                    hashtable["Result"] = Result;
                    hashtable["ExceptionMsg"] = ExceptionMsg;
                    hashtable["IntId"] = 0;
                    hashtable["UserId"] = MySessionHelper.LogUserId;
                    hashtable["UserName"] = MySessionHelper.LogUserName;
                    hashtable["UserNickName"] = MySessionHelper.LogUserNickName;
                    hashtable["ComputerIP"] = MySessionHelper.IP;
                    if (args != null)
                    {
                        Arguments = MyJsonHelper.SerializeObject(args);
                        hashtable["Arguments"] = Arguments;
                    }
                    LogWriteService.Affairs_Insert_New(hashtable);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
        }
    }
}
