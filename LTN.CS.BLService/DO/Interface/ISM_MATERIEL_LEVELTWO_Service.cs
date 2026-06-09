using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLService.DO.Interface
{
	public interface ISM_MATERIEL_LEVELTWO_Service : IBaseService
	{
        SM_MATERIEL_LEVELTWO Affairs_QueryForObjectByMaterielName(string materielName);


    }
}