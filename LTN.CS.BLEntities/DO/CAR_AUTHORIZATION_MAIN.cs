using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class CAR_AUTHORIZATION_MAIN : BaseEntity
	{
		public int ID { get; set; }

		public string METERIALNAME { get; set; }

		public int ISWASHCAR { get; set; }

		public DateTime WASHTIME { get; set; }

		public string WASHADDRESS { get; set; }

		public DateTime AUTHORIZATIONSTARTTIME { get; set; }

		public DateTime AUTHORIZATIONENDTIME { get; set; }

		public string AUTHORIZATIONCARNO { get; set; }

		public string AUTHORIZATIONCARID { get; set; }

		public int AUTHORIZATIONSTATUS { get; set; }

		public string CONTRACTNO { get; set; }

		public string CONTRACTID { get; set; }

		public int BUSSINESSTYPE { get; set; }

		public string PASTAUTHORIZATION { get; set; }

		public int INTISACTIVE { get; set; }

		public int INTISDELETE { get; set; }

		public string CREATEUSERID { get; set; }

		public DateTime CREATETIME { get; set; }

		public string UPDATEUSERID { get; set; }

		public DateTime UPDATETIME { get; set; }

		public int AUTHORIZAITONTYPE { get; set; }

		public string CARTYPE { get; set; }

		public int INOUTSTATUS { get; set; }

		public int ISFINISHEDWASH { get; set; }

		public string AUTHORIZATIONNO { get; set; }

		public string REASONS { get; set; }

		public string DISPATCH_REL { get; set; }
	}
}