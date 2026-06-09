using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using System.Collections;

namespace LTN.CS.BLDao.DO.Implement
{
    public class DOOR_BASE_MANAGEDaoImpl : BaseDaoImp, IDOOR_BASE_MANAGEDao
    {
		public string Execute_ProcFortest(Hashtable param)
		{
			return base.Basedao.dataMapper.QueryForObject<string>("DOOR_BASE_MANAGE.PRC_AutoCreateTest", param);
		}

		public DOOR_BASE_MANAGE Execute_QueryByByPcIp(string PcIP)
		{
			return base.Basedao.dataMapper.QueryForObject<DOOR_BASE_MANAGE>("DOOR_BASE_MANAGE.QueryByPcIp", PcIP);
		}
	}
}
