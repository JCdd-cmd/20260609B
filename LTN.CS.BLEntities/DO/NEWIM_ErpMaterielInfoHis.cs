using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
    //二级物料类
    public class NEWIM_ErpMaterielInfoHis : BaseEntity
    {
        public int I_AutoId { get; set; }
        public string I_ErpId { get; set; }
        //物料代码
        public string C_MaterielCode { get; set; }
        //物料名称
        public string C_MaterielName { get; set; }

        public string C_UpMaterielCode { get; set; }

        public string C_UpMaterielName { get; set; }



    }
}