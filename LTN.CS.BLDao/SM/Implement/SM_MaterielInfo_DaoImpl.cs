using LTN.CS.BLDao.SM.Interface;
using LTN.CS.BLEntities.SM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.SM.Implement
{
	public class SM_MaterielInfo_DaoImpl : BaseDaoImp, ISM_MaterielInfo_Dao
	{
		public SM_MaterielInfo Execute_QueryObjectByMaterialName(string materielName)
		{
			return base.Basedao.dataMapper.QueryForObject<SM_MaterielInfo>("SM_MaterielInfo.selectByMaterielName", materielName);
		}
	}
}
