using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Implement
{
   public class DOOR_CARS_RECORD_UNFINISHEDDaoImpl : BaseDaoImp, IDOOR_CARS_RECORD_UNFINISHEDDao
    {
		public override string DataMaperNameSpace => "DOOR_CARS_RECORD_UNFINISHED";

		public int Execute_DeleteByAuthorizationId(string authorizationId)
		{
			return base.Basedao.dataMapper.Delete("DeleteUnfishedRecordByAuthorizationID", authorizationId);
		}
	}
}
