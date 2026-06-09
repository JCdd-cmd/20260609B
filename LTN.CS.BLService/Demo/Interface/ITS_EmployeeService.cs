using LTN.CS.BLEntities.Demo;
using LTN.CS.Core.BaseService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLService.Demo  
*   模块名称: ITS_EmployeeService 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/11 9:59:24
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLService.Demo.Interface
{
    public interface ITS_EmployeeService  : IBaseService
    {
        /// <summary>
        ///  查询对象-根据人员工号
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        TS_Employee Affairs_QueryByNo(string empNo);

        /// <summary>
        ///  查询列表-进阶查询
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IList<TS_Employee> Affairs_QueryByDic(Hashtable dic);
    }
}
