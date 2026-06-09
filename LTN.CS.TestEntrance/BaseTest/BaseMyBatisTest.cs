using LTN.CS.BaseEntities.Domain;
using LTN.CS.Core.BaseDao;
using MyBatis.DataMapper.Configuration.Module;
using MyBatis.DataMapper.Session;
using MyBatis.DataMapper.Session.Transaction;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.BaseTest  
*   模块名称: BaseMyBatisTest 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/3 15:13:14
*   修改历史：
*****************************************************************/
namespace LTN.CS.TestEntrance.BaseTest
{
    [TestFixture]
    public class BaseMyBatisTest
    {
        protected BaseDataMapDao mapDao = null;

        #region   测试启动和卸载
        [OneTimeSetUp]
        protected void SetUpFixture()
        {
            IList<Module> list = new List<Module>();
            list.Add(new AliasModule());
            mapDao = new BaseDataMapDao("assembly://LTN.CS.Resource/MyBatisConfig/sqlMapMain.config", list);
        }

        [OneTimeTearDown]
        protected virtual void TearDownFixture()
        {
            mapDao = null;
        }
        #endregion

        [Test]
        public void Command_aftertransaction_should_work()
        {
            Account accountInsert = NewAccount6();
            using (ISession session = mapDao.sessionFactory.OpenSession())
            {
                using (ITransaction transaction = session.BeginTransaction())
                {
                }

                using (ITransaction transaction = session.BeginTransaction())
                {
                    mapDao.dataMapper.Insert("InsertAccountViaParameterMap", accountInsert);
                    transaction.Commit();
                }


                using (ITransaction transaction = session.BeginTransaction())
                {
                    transaction.Rollback();
                }
                Account account = (Account)mapDao.dataMapper.QueryForObject("GetAccountNullableEmail", 6);
                Assert.IsNotNull(account);
            }

        }
        /// <summary>
        /// Create a new account with id = 6
        /// </summary>
        /// <returns>An account</returns>
        protected Account NewAccount6()
        {
            Account account = new Account();
            account.Id = 6;
            account.FirstName = "Calamity";
            account.LastName = "Jane";
            account.EmailAddress = "no_email@provided.com";
            return account;
        }
    }
}
