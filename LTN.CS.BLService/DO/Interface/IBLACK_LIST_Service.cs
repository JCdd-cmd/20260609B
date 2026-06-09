using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IBLACK_LIST_Service : IBaseService
	{
		BLACK_LIST Affairs_QueryByCarNO(string Carno);
	}
}
