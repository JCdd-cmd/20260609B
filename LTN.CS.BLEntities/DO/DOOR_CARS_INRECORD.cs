using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_CARS_INRECORD : BaseEntity
	{
		public int ID { get; set; }

		public string AREA_ID { get; set; }

		public string AUTHORIZATION_ID { get; set; }

		public string CARS_NO { get; set; }

		public string IN_CARS_DETAILTYPE { get; set; }

		public int IN_RECORD_STATUS { get; set; }

		public int IN_CONTROLLER_ID { get; set; }

		public string IN_CHANNEL_NO { get; set; }

		public string IN_CHANNEL_NAME { get; set; }

		public DateTime IN_TIME { get; set; }

		public int IN_MEDIUM { get; set; }

		public string IN_CARS_NO { get; set; }

		public string IN_CARS_PLATECOLOR { get; set; }

		public string IN_CARS_PICPATH { get; set; }

		public int INTISACTIVE { get; set; }

		public int INTISDELETE { get; set; }

		public string CREATEUSERID { get; set; }

		public DateTime CREATEDATETIME { get; set; }

		public string UPDATEUSERID { get; set; }

		public DateTime UPDATEDATETIME { get; set; }

		public string COMPANYID { get; set; }

		public string IN_CARS_PICPATHNEW { get; set; }
		public string MATERIAL { get; set; }
		/// <summary>
		/// 是否已经匹配出厂记录
		/// </summary>
		public int ISMATCH { get; set; }
        public string MG_NO { get; set; }
        public string DZ_NO { get; set; }
    }
}
