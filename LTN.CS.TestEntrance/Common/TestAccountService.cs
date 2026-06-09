using LTN.CS.Base.BaseComm;
using LTN.CS.BaseDao.BM.Interface;
using LTN.CS.BaseEntities.BM;
using LTN.CS.BaseEntities.Domain;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.Common  
*   模块名称: TestAccountService 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/6 10:45:10
*   修改历史：
*****************************************************************/
namespace LTN.CS.TestEntrance.Common
{
    [Services]
    public class TestAccountService : BaseServiceImpl<ITestAccountDao>, ITestAccountService
    {
        /// <summary>
        /// 用户Dao
        /// </summary>
        public IBM_UserDao UserDao { get; set; }

        [ServicesTransaction(UseTransaction = true)]
        public override object Affairs_Insert<E>(E parameterObject)
        {
            object rs = null;
            BM_User user = GetUser();
            rs = UserDao.Execute_Insert(user);
            rs = MainDao.Execute_Insert(parameterObject);

            return rs;
        }

        [ServicesTransaction(UseTransaction = false)]
        public Account Affairs_QueryById(int id)
        {
            Account rs = null;
            rs = MainDao.Execute_QueryById(id);
            //throw new Exception("Test");
            return rs;
        }

        private BM_User GetUser()
        {
            BM_User user = new BM_User();
            user.UserName = "Test01";
            user.CreateUser = new BaseUserEntity() { IntId = 1 };
            return user;
        }
    }
}
