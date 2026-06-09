using Common.Logging;
using Common.Logging.Configuration;
using Common.Logging.Log4Net;
using LTN.CS.BaseEntities.Domain;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.Common;
using LTN.CS.TestEntrance.Common;
using MyBatis.DataMapper.Session;
using MyBatis.DataMapper.Session.Transaction;
using NUnit.Framework;
using Spring.Aop.Framework.AutoProxy;
using Spring.Context;
using Spring.Testing.NUnit;
using System;
using System.Collections.Generic;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.BaseTest  
*   模块名称: TestAbstractDependencyInjectionSpringContextTests 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/2 21:13:59
*   修改历史：
*****************************************************************/
namespace LTN.CS.TestEntrance.BaseTest
{
    [TestFixture]
    public class BaseSpringTest : AbstractDependencyInjectionSpringContextTests
    {
        public static readonly string[] CONFIGLOCATIONS = new string[]
        {
               "assembly://LTN.CS.Resource/LTN.CS.Resource.SpringConfig.Test/Test.xml",
                "assembly://LTN.CS.Resource/LTN.CS.Resource.SpringConfig/Main.xml",
                "assembly://LTN.CS.Resource/LTN.CS.Resource.SpringConfig/Module_Base.xml",
                "assembly://LTN.CS.Resource/LTN.CS.Resource.SpringConfig/Module_BL.xml"

        };

        [SetUp]
        public override void SetUp()
        {
            NameValueCollection properties = new NameValueCollection();
            properties.Add("configType", "FILE");
            properties.Add("configFile", "~/Log4netConfig/Log4Net.xml");
            Log4NetLoggerFactoryAdapter adapter = new Log4NetLoggerFactoryAdapter(properties);
            LogManager.Adapter = adapter;
            ILog log = LogManager.GetLogger(typeof(BaseSpringTest));
            base.SetUp();
        }

        public BaseSpringTest()
        {
        }

        public BaseSpringTest(bool registerWithContextRegistry)
        {
            base.RegisterContextWithContextRegistry = registerWithContextRegistry;
        }

        public IConfigurableApplicationContext ApplicationContext
        {
            get { return base.applicationContext; }
        }

        protected override string[] ConfigLocations
        {
            get { return CONFIGLOCATIONS; }
        }

        public new bool HasCachedContext(object key)
        {
            return base.HasCachedContext(key);
        }

        [Test]
        public void Test_S1()
        {
            //Form1 mainform = ApplicationContext.GetObject("Form1") as Form1;
            //Image image = ApplicationContext.GetResourceObject("bubblechamber") as Image;
            //string right = ProjectConfiguration.CopyRight;
            //string dataSource = MySpringHelper.GetSpringResource("sqlMapMain_FilePath");
            BaseDataMapDaoFactory daoFactory = ApplicationContext.GetObject("BaseDataMapDaoFactoryForDBMain") as BaseDataMapDaoFactory;
            BaseDataMapDao mapDao = daoFactory.GetBaseDataMapDaoImpl();
            using (ISession session = mapDao.sessionFactory.OpenSession())
            {
                using (ITransaction transaction = session.BeginTransaction())
                {
                    mapDao.dataMapper.Insert("Account.InsertAccountViaParameterMap", NewAccount6());
                    transaction.Commit();
                }
            }
        }

        [Test]
        public void BaseTest()
        {
            TestForm service = ApplicationContext.GetObject("TestForm") as TestForm;
            Assert.IsNotNull(service);
        }


        [Test]
        public void Test_AOP()
        {
            TestForm service = ApplicationContext.GetObject("TestForm") as TestForm;
            AttributeAutoProxyCreator creator = ApplicationContext.GetObject("DataMapDaoProxyFactoryObject") as AttributeAutoProxyCreator;
            TestAccountDao dao = ApplicationContext.GetObject("TestAccountDao") as TestAccountDao;
            Type type = creator.AttributeTypes[0];
            //TestAccountService service = ApplicationContext.GetObject("TestAccountService") as TestAccountService;
            Account account = NewAccount6();
            //account.Id++;
            object rs = service.Insert(account);
            account = service.QueryById(6);
            account = service.QueryById(7);
            //Account  ac = service.
            //account.Id++;
            //rs = service.Insert(account);
        }

        /// <summary>
        /// Create a new account with id = 6
        /// </summary>
        /// <returns>An account</returns>
        protected Account NewAccount6()
        {
            Account account = new Account();
            account.CartOption = new EnumEntity<PersonType?>(100);
            account.CartOption = new EnumEntity<PersonType?>(100);
            string str = account.CartOption.StrValue;
            account.Id = 7;
            account.FirstName = "Calamity";
            account.LastName = "Jane";
            account.EmailAddress = "no_email@provided.com";
            account.BannerOption = false;

            IList<EnumberEntity> rs = account.CartOption.EnumToList();
            return account;
        }
    }
}
