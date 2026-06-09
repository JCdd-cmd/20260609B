using LTN.CS.BaseEntities.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.Common  
*   模块名称: TestForm 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/6 14:02:52
*   修改历史：
*****************************************************************/
namespace LTN.CS.TestEntrance.Common
{
    public class TestForm
    {
        public ITestAccountService Service { get; set; }

        public object Insert(Account account)
        {
            object rs= Service.Affairs_Insert(account);
            return rs;
        }

        public Account QueryById(int identifiant)
        {
            Account rs = Service.Affairs_QueryById(identifiant);
            return rs;
        }
    }
}
