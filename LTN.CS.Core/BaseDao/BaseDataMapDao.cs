using MyBatis.DataMapper;
using MyBatis.DataMapper.Configuration;
using MyBatis.DataMapper.Configuration.Interpreters.Config.Xml;
using MyBatis.DataMapper.Configuration.Module;
using MyBatis.DataMapper.Session;
using MyBatis.DataMapper.Session.Stores;
using System;
using System.Collections.Generic;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: BaseDataMapDao 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/3 14:07:44
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    public class BaseDataMapDao
    {
        /// <summary>
        /// 数据操作实例
        /// </summary>
        public IDataMapper dataMapper = null;
        /// <summary>
        /// 关键字转换委托
        /// </summary>
        private KeyConvert ConvertKey = null;
        /// <summary>
        /// 会话工厂
        /// </summary>
        public ISessionFactory sessionFactory = null;
        /// <summary>
        /// 会话容器
        /// </summary>
        public ISessionStore sessionStore = null;
        /// <summary>
        /// 配置设置
        /// </summary>
        private ConfigurationSetting configurationSetting;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="resourceUri"></param>
        public BaseDataMapDao(string resourceUri, IList<Module> modules)
        {
            configurationSetting = new ConfigurationSetting();
            try
            {
                IConfigurationEngine engine = new DefaultConfigurationEngine(configurationSetting);
                if (modules != null && modules.Count > 0)
                {
                    foreach (Module module in modules)
                    {
                        engine.RegisterModule(module);
                    }
                }
                configurationSetting.SessionStore = new HybridWebThreadSessionStore(Guid.NewGuid().ToString());
                engine.RegisterInterpreter(new XmlConfigurationInterpreter(resourceUri));
                IMapperFactory mapperFactory = engine.BuildMapperFactory();
                sessionFactory = engine.ModelStore.SessionFactory;
                dataMapper = ((IDataMapperAccessor)mapperFactory).DataMapper;
                sessionStore = ((IModelStoreAccessor)dataMapper).ModelStore.SessionStore;
            }
            catch (Exception ex)
            {
                Exception e = ex;
                while (e != null)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine(e.StackTrace);
                    e = e.InnerException;
                }
                throw;
            }
            if (sessionFactory.DataSource.DbProvider.Id.IndexOf("PostgreSql") >= 0)
            {
                ConvertKey = new KeyConvert(Lower);
            }
            else if (sessionFactory.DataSource.DbProvider.Id.IndexOf("oracle") >= 0)
            {
                ConvertKey = new KeyConvert(Upper);
            }
            else
            {
                ConvertKey = new KeyConvert(Normal);
            }

        }

        /// <summary>
        /// 正常
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected static string Normal(string key)
        {
            return key;
        }
        /// <summary>
        /// 大写
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected static string Upper(string key)
        {
            return key.ToUpper();
        }
        /// <summary>
        /// 小写
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected static string Lower(string key)
        {
            return key.ToLower();
        }

    }
}
