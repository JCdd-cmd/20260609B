using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class BLACK_LIST_ServiceImpl : BaseServiceImpl<IBLACK_LISTDao>, IBLACK_LIST_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public BLACK_LIST Affairs_QueryByCarNO(string Carno)
		{
			BLACK_LIST rs = null;
			try
			{
				 rs=  MainDao.Execute_QueryByByCarNO(Carno);
            }
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
			 
			}
			return rs;
		}
	}
}
