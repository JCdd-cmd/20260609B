using LTN.CS.BaseEntities.Domain;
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
    public interface ITestAccountService : IBaseService
    {
        Account Affairs_QueryById(int id);
    }
}
