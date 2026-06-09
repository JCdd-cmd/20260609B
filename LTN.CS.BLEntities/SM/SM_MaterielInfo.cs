using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.SM
{
	public class SM_MaterielInfo : BaseEntity
	{
		public int IntId { get; set; }

		public string MaterielName { get; set; }

		public string Remark { get; set; }

		public string MaterielCode { get; set; }

		public int MainId { get; set; }
	}
}
