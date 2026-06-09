using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.DO
{
	public class CAR_DISPATCH_ORIGINAL : BaseEntity
	{
		public int ID { get; set; }

		public string CAR_NO { get; set; }

		public string DJ_ID { get; set; }

		public string ERP_ID { get; set; }

		public string DJ_NO { get; set; }

		public string KB_NO { get; set; }

		public string MATERIAL_NAME { get; set; }

		public string MATERIAL_CODE { get; set; }

		public string SPRC { get; set; }

		public string WEIGHT { get; set; }

		public string MEMO { get; set; }

		public string STORE_NAME { get; set; }

		public string STORE_ID { get; set; }

		public string LOAD_NAMES { get; set; }

		public string LOAD_IDS { get; set; }

		public string DOOR_NAMES { get; set; }

		public string DOOR_IDS { get; set; }

		public string SIGN_TIME { get; set; }

		public string SIGN_DOOR { get; set; }

		public int STATUS { get; set; }

		public string CREATEUSERID { get; set; }

		public DateTime? CREATETIME { get; set; }

		public string UPDATEUSERID { get; set; }

		public DateTime? UPDATETIME { get; set; }

		public string COMPANYID { get; set; }

		public string SIGN_REMARK { get; set; }

		public string DISPATCH_MAN { get; set; }

		public string DISPATCH_DATE { get; set; }

		public string DISPATCH_NO { get; set; }
	}
}
