using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class CAR_AUTHORIZATION_DETAIL_ServiceImpl : BaseServiceImpl<ICAR_AUTHORIZATION_DETAILDao>, ICAR_AUTHORIZATION_DETAIL_Service
    {
        [ServicesTransaction(UseTransaction = false)]
        public IList<CAR_AUTHORIZATION_DETAIL> Affairs_QueryForObjectByContiton(AuthContition authContition)
        {
            IList<CAR_AUTHORIZATION_DETAIL> rs = null;
            try
            {
                rs = MainDao.Execute_QueryForObjectByCarNo(authContition);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());
            }
            return rs;
        }
    }
}