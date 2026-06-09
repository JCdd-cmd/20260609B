using Common.Logging;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.Common;
using Spring.Aop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Aspects
*   模块名称: SqlMapDaoAfterAdvice
*   作用：平台事务切面--提交事务
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Aspects
{
    public class DataMapDaoAfterAdvice : IAfterReturningAdvice
    {
        /// <summary>
        /// 日志对象
        /// </summary>
        private readonly ILog log = LogManager.GetLogger(typeof(DataMapDaoAfterAdvice));

        /// <summary>
        /// Service逻辑结束后提交事务
        /// </summary>
        /// <param name="returnValue">返回值</param>
        /// <param name="method">方法对象</param>
        /// <param name="args">入参</param>
        /// <param name="target">执行对象</param>
        public void AfterReturning(object returnValue, MethodInfo method, object[] args, object target)
        {
            log.Info("AfterReturning"+ method.Name);
            //判断是否需要提交事务
            bool isSuccess;
            if (returnValue != null && (returnValue.GetType().Equals(typeof(CustomDBError)) || returnValue.GetType().IsSubclassOf(typeof(CustomDBError))))
                isSuccess = false;
            else
                isSuccess = true;
            PropertyInfo[] fields = target.GetType().GetProperties();
            //多个Dao 连接的缓存
            Dictionary<BaseDataMapDao, BaseDataMapDaoFactory> factoryTemp = new Dictionary<BaseDataMapDao, BaseDataMapDaoFactory>();
            //循环Dao处理
            foreach (PropertyInfo fi in fields)
            {
                object rs = fi.GetValue(target, null);
                if (rs == null)
                {
                    continue;
                }
                Type rsType = rs.GetType();
                //检查是否存在连接和连接工厂
                PropertyInfo rsInfo = rsType.GetProperty("Basedao", typeof(BaseDataMapDao));
                PropertyInfo basedaoFactoryrsInfo = rsType.GetProperty("BasedaoFactory", typeof(BaseDataMapDaoFactory));
                if (basedaoFactoryrsInfo != null)
                {
                    object obj = rsInfo.GetValue(rs, null);
                    BaseDataMapDao basedao = obj == null ? null : obj as BaseDataMapDao;
                    if (basedao != null)
                    {
                        obj = basedaoFactoryrsInfo.GetValue(rs, null);
                        BaseDataMapDaoFactory basedaoFactory = obj == null ? null : obj as BaseDataMapDaoFactory;
                        try
                        {
                            //获取事务配置属性
                            object att = Attribute.GetCustomAttribute(method, typeof(ServicesTransactionAttribute));
                            ServicesTransactionAttribute classAttribute = att == null ? new ServicesTransactionAttribute() { UseTransaction = true } : (ServicesTransactionAttribute)att;
                            if (factoryTemp.ContainsKey(basedao))
                            {
                                continue;
                            }
                            else
                            {
                                factoryTemp[basedao] = basedaoFactory;
                                //如果开启事务
                                if (classAttribute.UseTransaction)
                                {
                                    if (basedao.sessionStore != null && basedao.sessionStore.CurrentSession != null && basedao.sessionStore.CurrentSession.Transaction != null)
                                    {
                                        if (isSuccess)
                                        {
                                            basedao.sessionStore.CurrentSession.Transaction.Commit();
                                        } //成功后提交
                                        else
                                        {
                                            basedao.sessionStore.CurrentSession.Transaction.Rollback();
                                        } //不成功回滚
                                    }
                                    // 关闭会话
                                    if (basedao.sessionStore != null && basedao.sessionStore.CurrentSession != null)
                                    {
                                        basedao.sessionStore.CurrentSession.Close();
                                    }
                                }
                                basedaoFactory.EnqueueDao(basedao);
                            }
                        }
                        catch (Exception ex)
                        {
                            if (basedao.sessionStore != null && basedao.sessionStore.CurrentSession != null)
                            {
                                basedao.sessionStore.CurrentSession.Close();
                            }
                            if (basedaoFactory != null)
                            {
                                basedaoFactory.EnqueueDao(basedao);
                            }
                            log.Error(ex.Message);
                            continue;
                        }
                    }
                }
            }
        }
    }
}
