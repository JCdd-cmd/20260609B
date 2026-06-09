using LTN.CS.BLEntities.SM;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.SM.Interface
{
	public interface ISM_MaterielInfo_Service : IBaseService
	{
		SM_MaterielInfo Affairs_QueryByMaterielName(string materielName);
	}
}
