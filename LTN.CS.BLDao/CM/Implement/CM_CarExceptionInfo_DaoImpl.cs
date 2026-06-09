using LTN.CS.BLDao.CM.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.CM.Implement
{
	public class CM_CarExceptionInfo_DaoImpl : BaseDaoImp, ICM_CarExceptionInfo_Dao, IBaseDao
	{
		public override string DataMaperNameSpace => "CM_CarExceptionInfo";
	}
}
