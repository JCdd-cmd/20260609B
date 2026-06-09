using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_CARS_RECORD_FINISHEDDao : IBaseDao
	{
		int Execute_ProcForFishedRecord(Hashtable param);

		DOOR_CARS_RECORD_FINISHED Execute_QueryForObjectBycondition(CarQueryCondition carQueryCondition);

		IList<DOOR_CARS_RECORD_FINISHED> Execute_QueryForLEVELONE(string CARSNO);

    }
}