using LTN.CS.BLEntities.Demo;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLDao.Demo.Interface  
*   模块名称: ITS_EmployeeDao 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/11 10:04:00
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLDao.Demo.Interface
{
    public interface ITS_EmployeeDao : IBaseDao
    {
        //DataTablAffairs_QueryByHashTableForDataTablele(Hashtable hashtable);

        /// <summary>
        /// 查询存储过程
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        //IList<HashtableAffairs_QueryByHashTableForDataTablele(Hashtable hashtable);

        /// <summary>
        ///  查询对象-根据人员工号
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        TS_Employee Execute_QueryByNo(string empNo);

        /// <summary>
        ///  查询列表-进阶查询
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IList<TS_Employee> Execute_QueryByDic(Hashtable dic);
    }
}
