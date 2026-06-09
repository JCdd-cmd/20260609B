using LTN.CS.Base.BaseComm;
 
using LTN.CS.BLEntities.EnumComm;
using LTN.CS.Core.Common;
using System;
using System.ComponentModel.DataAnnotations;

namespace LTN.CS.BLEntities.TS
{
    public class TS_Model:BaseEntity
    {  
        /// <summary>
        /// 主键
        /// </summary>
        public int IntId { get; set; }
        /// <summary>
        /// 员工工号
        /// </summary>
        [Required(ErrorMessage ="工号是必填的！")]
        public string EmpNo { get; set; }
        [Required(ErrorMessage ="姓名是必填的！")]
        public string EmpName { get; set; }
        public EnumEntity<Gender?> Gender { get; set; }
        public DateTime? Birthday { get; set; }
        public EnumEntity<EducationType?> Education { get; set; }

        [StringLength(18, ErrorMessage = "电话号码长度10-18", MinimumLength = 10)]
        [Required(ErrorMessage ="电话是必填的！")]
        public string PhoneNo { get; set; }
        /// <summary>
        /// 微信
        /// </summary>
        public string WeChart { get; set; }

        /// <summary>
        /// 工作单位ID
        /// </summary>
        public int WorkUnitId { get; set; }
        /// <summary>
        /// 工作单位
        /// </summary>
        public string WorkUnit { get; set; }

        /// <summary>
        /// 家庭地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 工作经验
        /// </summary>
        public string Experience { get; set; }

 
    }
}
