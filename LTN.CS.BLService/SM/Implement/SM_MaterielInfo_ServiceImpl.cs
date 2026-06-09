using LTN.CS.BLDao.SM.Interface;
using LTN.CS.BLEntities.SM;
using LTN.CS.BLService.SM.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.SM.Implement
{
	[Services]
	public class SM_MaterielInfo_ServiceImpl : BaseServiceImpl<ISM_MaterielInfo_Dao>, ISM_MaterielInfo_Service
	{
		[ServicesTransaction(UseTransaction = false)]
		public SM_MaterielInfo Affairs_QueryByMaterielName(string materielName)
		{
			SM_MaterielInfo rs = null;
			try
			{
				return base.MainDao.Execute_QueryObjectByMaterialName(materielName);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return null;
			}
		}
	}

}
