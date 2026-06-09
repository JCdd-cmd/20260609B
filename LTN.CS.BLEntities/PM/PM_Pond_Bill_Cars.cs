using LTN.CS.Base.BaseComm;
using LTN.CS.BLEntities.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.PM
{
    public class PM_Pond_Bill_Cars: BaseEntity
    {
        public int IntId { get; set; }
        public int BillId { get; set; }
        public DateTime? TareDateTime { get; set; }
        public decimal? TareWeight { get; set; }
        public DateTime? GrossDateTime { get; set; }
        public decimal? GrossWeight { get; set; }
        public DateTime? NetDateTime { get; set; }
        public decimal? NetWeight { get; set; }
        public string MaterielName { get; set; }
        public int I_BBusinessId { get; set; }
        public DateTime? D_BillCreateTime { get; set; }
    }
}
