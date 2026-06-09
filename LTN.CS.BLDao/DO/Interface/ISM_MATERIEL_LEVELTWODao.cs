using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface ISM_MATERIEL_LEVELTWODao : IBaseDao
	{
        SM_MATERIEL_LEVELTWO Execute_QueryForObjectByMaterielName(string materielName);
        //CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByCarNo(string carNo);
    }
}