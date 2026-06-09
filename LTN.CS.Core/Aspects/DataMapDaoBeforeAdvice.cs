using Common.Logging;
using LTN.CS.Core.BaseDao;
using MyBatis.DataMapper.Session;
using MyBatis.DataMapper.Session.Transaction;
using Spring.Aop;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Aspects
*   模块名称: SqlMapDaoBeforeAdvice
*   作用：平台事务切面--开启事务 
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.Aspects
{
    public class DataMapDaoBeforeAdvice : IMethodBeforeAdvice
    {
        /// <summary>
        /// 日志对象
        /// </summary>
        private readonly ILog log = LogManager.GetLogger(typeof(DataMapDaoBeforeAdvice));

        /// <summary>
        /// services切面方法：
        /// 1.注入BaseDAO
        /// 2.开启事务
        /// </summary>
        /// <param name="method">方法对象</param>
        /// <param name="args">入参</param>
        /// <param name="target">执行对象</param>
        public void Before(MethodInfo method, object[] args, object target)
        {
            log.Info("Before" + method.Name);
            PropertyInfo[] fields = target.GetType().GetProperties();
            Dictionary<BaseDataMapDaoFactory, BaseDataMapDao> factoryTemp = new Dictionary<BaseDataMapDaoFactory, BaseDataMapDao>();
            foreach (PropertyInfo fi in fields)
            {
                object rs = fi.GetValue(target, null);
                try
                {
                    if (rs == null)
                    {
                        continue;
                    }
                    Type rsType = rs.GetType();
                    PropertyInfo basedaorsInfo = rsType.GetProperty("Basedao", typeof(BaseDataMapDao));
                    PropertyInfo basedaoFactoryrsInfo = rsType.GetProperty("BasedaoFactory", typeof(BaseDataMapDaoFactory));
                    object att = Attribute.GetCustomAttribute(method, typeof(ServicesTransactionAttribute));
                    ServicesTransactionAttribute classAttribute = att == null ? new ServicesTransactionAttribute() {  UseTransaction = true } : (ServicesTransactionAttribute)att;
                    if (basedaoFactoryrsInfo != null)
                    {
                        BaseDataMapDaoFactory basedaoFactory = basedaoFactoryrsInfo.GetValue(rs, null) as BaseDataMapDaoFactory;
                        if (basedaoFactory != null)
                        {
                            BaseDataMapDao dao = null;
                            if (factoryTemp.ContainsKey(basedaoFactory))
                            {
                                dao = factoryTemp[basedaoFactory];
                                basedaorsInfo.SetValue(rs, dao, null);
                            }
                            else
                            {
                                dao = basedaoFactory.GetBaseDataMapDaoImpl();
                                factoryTemp[basedaoFactory] = dao;
                                basedaorsInfo.SetValue(rs, dao, null);
                                if (classAttribute.UseTransaction)
                                {
                                    if (dao.sessionStore.CurrentSession == null)
                                    {
                                        ISession session = dao.sessionFactory.OpenSession();
                                        ITransaction transaction = session.BeginTransaction(classAttribute.IsoLevel == null ? basedaoFactory.DefuLevel : classAttribute.IsoLevel.Value);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error($"{target.GetType().Name} {method.Name} 开启事务失败");
                    log.Error(ex.Message);
                    continue;
                }
            }
        }
    }
}
