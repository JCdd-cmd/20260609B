using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.CM
{
	public class CM_BASIC_BUSINESS : BaseEntity
	{
		public int I_IntId { get; set; }

		public int C_PondSiteType { get; set; }

		public string C_BusinessName { get; set; }
	}
}
