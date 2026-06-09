using LTN.CS.BLDao.Demo.Interface;
using LTN.CS.BLEntities.Demo;
using LTN.CS.BLService.Demo.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLService.Demo.Implement  
*   模块名称: TS_EmployeeServiceImpl 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/11 10:01:13
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLService.Demo.Implement
{
    [Services]
    public class TS_EmployeeServiceImpl : BaseServiceImpl<ITS_EmployeeDao>, ITS_EmployeeService
    {
        /// <summary>
        ///  查询列表-进阶查询
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public IList<TS_Employee> Affairs_QueryByDic(Hashtable dic)
        {
            IList<TS_Employee> rs = null;
            try
            {
                rs = MainDao.Execute_QueryByDic(dic);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                throw ex;
            }
            return rs;
        }

        /// <summary>
        ///  查询对象-根据人员工号
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public TS_Employee Affairs_QueryByNo(string empNo)
        {
            TS_Employee rs = null;
            try
            {
                rs = MainDao.Execute_QueryByNo(empNo);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                throw ex;
            }
            return rs;
        }
    }
}
