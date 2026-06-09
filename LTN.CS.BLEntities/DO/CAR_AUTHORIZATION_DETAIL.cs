using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class CAR_AUTHORIZATION_DETAIL : BaseEntity
	{
		public int ID { get; set; }

		public int AUTHORIZATIONID { get; set; }

		public string CARNO { get; set; }

		public int PASTID { get; set; }

		public string PASTNO { get; set; }

		public int AUTHORIZATIONSTATUS { get; set; }
	}
}
