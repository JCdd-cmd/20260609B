using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using System.Collections;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IBLACK_LISTDao : IBaseDao
	{
		BLACK_LIST Execute_QueryByByCarNO(string CarNO);
	}

}
