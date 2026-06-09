using LTN.CS.Base.Helper;
using LTN.CS.BaseEntities.Domain;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.Common  
*   模块名称: TestAccountDao 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/6 10:38:08
*   修改历史：
*****************************************************************/
namespace LTN.CS.TestEntrance.Common
{
    public interface ITestAccountDao : IBaseDao
    {
        Account Execute_QueryById(int id);

        BaseDataMapDao Basedao { get; set; }
        BaseDataMapDaoFactory BasedaoFactory { get; set; }
    }
    public class TestAccountDao : BaseDaoImp,ITestAccountDao
    {
        public override object Execute_Insert(object account)
        {
            object rs = Basedao.dataMapper.Insert("Account.InsertAccountViaParameterMap", account);
            logObj.Error(MyJsonHelper.SerializeObject<Account>(account));
            return rs;
        }

        public Account Execute_QueryById(int id)
        {
            Account account = Basedao.dataMapper.QueryForObject<Account>("Account.JIRA260", id);
            return account;
        }
    }
}
