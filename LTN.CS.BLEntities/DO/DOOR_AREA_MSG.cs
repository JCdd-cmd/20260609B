using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_AREA_MSG : BaseEntity
	{
		public int Id { get; set; }

		public string AREA_NO { get; set; }

		public string AREA_NAME { get; set; }

		public string AREA_DESC { get; set; }

		public int INTISACTIVE { get; set; }

		public int INTISDELETE { get; set; }

		public string CREATEUSERID { get; set; }

		public string UPDATEUSERID { get; set; }

		public string COMPANYID { get; set; }
	}
}
