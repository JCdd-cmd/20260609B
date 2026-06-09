using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Implement
{
  public  class DOOR_CARRESULTDaoImpl : BaseDaoImp, IDOOR_CARRESULTDao
    {
		public override string DataMaperNameSpace => "DOOR_CARRESULT";

		public IList<DOOR_CARRESULT> Execute_QueryByCarNo(string carNo)
		{
			return base.Basedao.dataMapper.QueryForList<DOOR_CARRESULT>("Select_QueryByCarNo", carNo);
		}
	}
}
