using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.DO
{
	public class DRIVER_MSG_POOL : BaseEntity
	{
		public int ID { get; set; }

		public string CAR_NO { get; set; }

		public int DATA_TYPE { get; set; }

		public string MSG_BODY { get; set; }

		public int STATUS { get; set; }

		public string CREATEUSERID { get; set; }

		public DateTime? CREATETIME { get; set; }

		public string UPDATEUSERID { get; set; }

		public DateTime? UPDATETIME { get; set; }

		public string COMPANYID { get; set; }
	}
}
