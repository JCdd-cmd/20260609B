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
   public class DOOR_CARS_OUTRECORDDaoImpl:BaseDaoImp, IDOOR_CARS_OUTRECORDDao
    {
		public override string DataMaperNameSpace => "DOOR_CARS_OUTRECORD";

		public DOOR_CARS_OUTRECORD Execute_QueryOutRecordByCarNo(CarQueryCondition condition)
		{
			return base.Basedao.dataMapper.QueryForObject<DOOR_CARS_OUTRECORD>("DOOR_CARS_OUTRECORD.SelectOutRecordTopByCondition", condition);
		}
	}
}
