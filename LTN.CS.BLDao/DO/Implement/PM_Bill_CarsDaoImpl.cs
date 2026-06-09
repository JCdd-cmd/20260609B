using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Implement
{
  public  class PM_Bill_CarsDaoImpl : BaseDaoImp, IPM_Bill_CarsDao
    {
		public override string DataMaperNameSpace => "PM_Bill_Cars";

		public PM_Bill_Cars Execute_QueryObjectByCarNo(string recCarNo)
		{
			return Basedao.dataMapper.QueryForObject<PM_Bill_Cars>("PM_Bill_Cars.selectPM_Bill_CarsAllList", recCarNo);
		}

		public PM_Bill_Cars Execute_QueryObjectByCarNoForBusinessType(string carNo)
		{
			return Basedao.dataMapper.QueryForObject<PM_Bill_Cars>("PM_Bill_Cars.selectPM_Bill_CarsAllListForType", carNo);
		}

        public PM_Bill_Cars Execute_QueryObjectByCarById(string billId)
        {
            return Basedao.dataMapper.QueryForObject<PM_Bill_Cars>("PM_Bill_Cars.selectPM_Bill_CarsById", billId);
        }
    }
}
