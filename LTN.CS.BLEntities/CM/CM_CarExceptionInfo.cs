using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.CM
{
	public class CM_CarExceptionInfo : BaseEntity
	{
		public int IntId { get; set; }

		public string CarNo { get; set; }

		public string Channel { get; set; }

		public string Reason { get; set; }

		public DateTime CreateDate { get; set; }
	}

}
