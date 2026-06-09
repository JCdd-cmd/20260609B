using LTN.CS.Base.BaseComm;
 
using LTN.CS.BLEntities.EnumComm;
using LTN.CS.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.Demo  
*   模块名称: TS_Employee 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/10 21:35:13
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.Demo
{
    [Serializable]
    public class TS_Employee : BaseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        public int IntId { get; set; }

        /// <summary>
        /// 职工编号
        /// </summary>
        [Required(ErrorMessage = "工号是必填的")]
        public string EmpNo { get; set; }

        /// <summary>
        /// 职工名称
        /// </summary>
        [Required(ErrorMessage = "姓名是必填的")]
        public string EmpName { get; set; }

        /// <summary>
        /// 职工性别
        /// </summary>
        public EnumEntity<Gender?> Gender { get; set; }

        /// <summary>
        /// 职工生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 教育程度
        /// </summary>
        public EnumEntity<EducationType?> Education { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(18, ErrorMessage = "电话号码长度10-18", MinimumLength = 10)]
        [Required(ErrorMessage = "电话号码是必填的")]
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

        /// <summary>
        /// 字典测试字段
        /// </summary>
        //public BM_Dictionary_Detail DictionaryTest { get; set; }
    }
}
