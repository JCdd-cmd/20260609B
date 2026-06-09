using LTN.CS.BLDao.PM.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.EnumComm;
using LTN.CS.BLEntities.PM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections;
using System.Collections.Generic;

namespace LTN.CS.BLDao.PM.Implement
{
    public class PM_Pond_Bill_Cars_DaoImpl : BaseDaoImp, IPM_Pond_Bill_Cars_Dao
    {
		public PM_Pond_Bill_Cars Execute_QueryObjectByCarNo(string carNo)
		{
			return Basedao.dataMapper.QueryForObject<PM_Pond_Bill_Cars>("selectPM_Pond_Bill_CarsAllByCarNo", carNo);
		}

        public IList<PM_Pond_Bill_Cars> Execute_QueryObjectByCarNoAndDate(string carNo, DateTime startDate)
        {
            // 使用 Hashtable 传递多个参数
            Hashtable parameters = new Hashtable();
            parameters.Add("CarNo", carNo);

            // 明确指定日期范围（推荐）
            parameters.Add("StartDate", startDate);
            //parameters.Add("EndDate", DateTime.Now);  // 可选：显式传递结束时间

            var sql = Basedao.dataMapper.QueryForList<PM_Pond_Bill_Cars>(
                "selectPM_Pond_Bill_CarsByCarNoAndDate",
                parameters);
            return sql;
        }

        public IList<PM_Pond_Bill_Cars> Execute_QueryObjectByNetDateTime(PmPondBillContition condition)
        {
           
            var sql = Basedao.dataMapper.QueryForList<PM_Pond_Bill_Cars>(
                "selectPM_Pond_Bill_CarsByNetDateTime",
                condition);
            return sql;
        }


    }
    }
