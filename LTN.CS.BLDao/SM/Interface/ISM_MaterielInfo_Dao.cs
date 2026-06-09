using LTN.CS.BLEntities.SM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.SM.Interface
{
	public interface ISM_MaterielInfo_Dao : IBaseDao
	{	
		SM_MaterielInfo Execute_QueryObjectByMaterialName(string materielName);
	}
}
