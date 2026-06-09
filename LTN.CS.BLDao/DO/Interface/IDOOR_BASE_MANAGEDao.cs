using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using System.Collections;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_BASE_MANAGEDao : IBaseDao
	{
		DOOR_BASE_MANAGE Execute_QueryByByPcIp(string PcIP);

		string Execute_ProcFortest(Hashtable param);
	}
}
