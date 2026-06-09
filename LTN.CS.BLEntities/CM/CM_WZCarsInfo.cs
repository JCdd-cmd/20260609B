using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.CM
{
	public class CM_WZCarsInfo : BaseEntity
	{
		public int IntId { get; set; }

		public string CarNo { get; set; }

		public int Type { get; set; }
	}
}
