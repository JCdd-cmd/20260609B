using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Implement
{
   public class DOOR_CARS_INRECORDDaoImpl:BaseDaoImp, IDOOR_CARS_INRECORDDao
    {
		public override string DataMaperNameSpace => "DOOR_CARS_INRECORD";

		public DOOR_CARS_INRECORD Execute_QueryTopByCarNo(string aUTHORIZATIONCARNO)
		{
			return Basedao.dataMapper.QueryForObject<DOOR_CARS_INRECORD>("DOOR_CARS_INRECORD.QueryByCarNo", aUTHORIZATIONCARNO);
		}

		public DOOR_CARS_INRECORD Execute_QueryInRecordByCarNo(CarQueryCondition condition)
		{
			return Basedao.dataMapper.QueryForObject<DOOR_CARS_INRECORD>("DOOR_CARS_INRECORD.SelectTopInRecord", condition);
		}

		public DOOR_CARS_INRECORD Execute_QueryTopBycarNo(string carNo)
		{
			return Basedao.dataMapper.QueryForObject<DOOR_CARS_INRECORD>("DOOR_CARS_INRECORD.SelectTopByCarNo", carNo);
		}

        public DOOR_CARS_INRECORD Execute_QueryById(QueryParamsCondition con)
        {
            return Basedao.dataMapper.QueryForObject<DOOR_CARS_INRECORD>("DOOR_CARS_INRECORD.SelectById", con);
        }

        public DOOR_CARS_INRECORD Execute_QueryByIdAndData(QueryParamsCondition con)
        {
            return Basedao.dataMapper.QueryForObject<DOOR_CARS_INRECORD>("DOOR_CARS_INRECORD.SelectByIdAndData", con);
        }
    }
}