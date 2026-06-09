using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class PM_Bill_Cars : BaseEntity
	{
		public int IntId { get; set; }

		public string CarsNo { get; set; }

		public int BillStatus { get; set; }

		public int BasicType { get; set; }

		public string FromDeptName { get; set; }
		public string MaterielNo { get; set; }
		public string MaterielName { get; set; }
		public DateTime BillCreateTime { get; set; }
	}
}
