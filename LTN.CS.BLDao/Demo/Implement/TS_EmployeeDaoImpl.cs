using LTN.CS.BLDao.Demo.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.Demo;
using System.Collections;
using System.Data;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLDao.Demo.Implement  
*   模块名称: TS_EmployeeDaoImpl 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/11 10:04:14
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLDao.Demo.Implement
{
    public class TS_EmployeeDaoImpl : BaseDaoImp, ITS_EmployeeDao
    {
        public override string DataMaperNameSpace
        {
            get
            {
                return "TS_Employee";
            }
        }

        /// <summary>
        /// 进阶查询
        /// </summary>
        /// <param name="dic"></param>
        /// <returns></returns>
        public IList<TS_Employee> Execute_QueryByDic(Hashtable dic)
        {
            IList<TS_Employee> list = Basedao.dataMapper.QueryForList<TS_Employee>("TS_Employee.QueryForListByDic", dic);
            return list;
        }

        /// <summary>
        /// 查询对象-根据工号
        /// </summary>
        /// <param name="empNo"></param>
        /// <returns></returns>
        public TS_Employee Execute_QueryByNo(string empNo)
        {
            TS_Employee entity = Basedao.dataMapper.QueryForObject<TS_Employee>("TS_Employee.QueryForListByNo", empNo);
            return entity;
        }

        /// <summary>
        /// 查询存储过程
        /// </summary>
        /// <param name="empNo"></param>
        /// <returns></returns>
        //public IList<Hashtable> Affairs_QueryByHashTableForDataTable(Hashtable  hashtable)
        //{
        //    IList<Hashtable> entity = Basedao.dataMapper.QueryForList<Hashtable>("TS_Employee.ps_QueryFlowData", hashtable);
        //    return entity;
        //}

        /// <summary>
        /// 查询存储过程
        /// </summary>
        /// <param name="empNo"></param>
        /// <returns></returns>
        //public DataTable Affairs_QueryByHashTableForDataTable(Hashtable hashtable)
        //{
        //    DataTable entity = Basedao.dataMapper.QueryForDataTable("TS_Employee.ps_QueryFlowDataForDataTable", hashtable);
        //    return entity;
        //}
    }
}
