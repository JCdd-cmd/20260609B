using AopAlliance.Intercept;
using Common.Logging;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.Common;
using System;
using System.Collections;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Aspects  
*   模块名称: DataMapDaoAroundAdvice 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/6 10:09:42
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Aspects
{
    public class DataMapDaoAroundAdvice : IMethodInterceptor
    {
        /// <summary>
        /// 日志写入服务
        /// </summary>
        public ILogWriteService LogWriteService { get; set; }
        /// <summary>
        /// 日志对象
        /// </summary>
        private readonly ILog log = LogManager.GetLogger(typeof(DataMapDaoAroundAdvice));
        public object Invoke(IMethodInvocation invocation)
        {
            log.Info("DataMapDaoAroundInvoke" + invocation.Method.Name);
            object result = null;
            string ExceptionMsg = string.Empty;
            Hashtable hashtable = new Hashtable();
            ServicesTransactionAttribute classAttribute = null;
            try
            {
                object att = Attribute.GetCustomAttribute(invocation.Method, typeof(ServicesTransactionAttribute));
                classAttribute = att == null ? new ServicesTransactionAttribute() { UseLog = false } : (ServicesTransactionAttribute)att;
                string TargetName = invocation.TargetType.FullName;
                string MethodName = invocation.Method.Name;
                string Arguments = string.Empty;
                string Result = string.Empty;
                hashtable["TargetName"] = TargetName;
                hashtable["MethodName"] = MethodName;
                hashtable["Arguments"] = Arguments;
                hashtable["Result"] = Result;
                hashtable["ExceptionMsg"] = ExceptionMsg;
                hashtable["IntId"] = 0;
                if (classAttribute != null && classAttribute.UseLog)
                {
                    object[] args = invocation.Arguments;

                    if (classAttribute.Position == LogPosition.BeforeProceed)
                    {
                        //log.Info(MyJsonHelper.SerializeObject(hashtable));
                        LogWriteService.Affairs_Insert_New(hashtable, args);
                    }
                }
                result = invocation.Proceed();
                if (classAttribute != null && (classAttribute.Position == LogPosition.AfterReturnHasEx || classAttribute.Position == LogPosition.AfterReturnNoEx))
                {
                    LogWriteService.Affairs_Insert_New(hashtable, invocation.Arguments, result);
                }
            }
            catch (Exception ex)
            {
                if (classAttribute != null && classAttribute.Position == LogPosition.AfterReturnHasEx)
                {
                    ExceptionMsg = ex.Message;
                    hashtable["ExceptionMsg"] = ExceptionMsg;
                    LogWriteService.Affairs_Insert_New(hashtable, invocation.Arguments);
                }
                log.Error(ex.Message);
                result = new CustomDBError("业务操作执行错误", ex.Message, ex.GetType().Name, invocation.This.GetType().Name);
            }
            return result;
        }
    }
}
