using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Implement
{
    public class DOOR_AREA_MSGDaoImpl : BaseDaoImp, IDOOR_AREA_MSGDao
    {
		public DOOR_AREA_MSG Execute_QueryByAreaId(string areaId)
		{
			return base.Basedao.dataMapper.QueryForObject<DOOR_AREA_MSG>("DOOR_AREA_MSG.QueryByAreaId", areaId);
		}

		public IList<DOOR_AREA_MSG> Execute_QueryByForList()
		{
			return base.Basedao.dataMapper.QueryForList<DOOR_AREA_MSG>("DOOR_AREA_MSG.QueryForList", null);
		}
	}
}
