using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_CARS_RECORD_FINISHED_Service : IBaseService
	{
		int Excute_ProcForFhishedTableRecord(Hashtable param);

		DOOR_CARS_RECORD_FINISHED Affairs_QueryBYCondition(CarQueryCondition carQueryCondition);

		IList<DOOR_CARS_RECORD_FINISHED> Affairs_QueryForObjectByLEVELONE(string CARSNO);

    }
}