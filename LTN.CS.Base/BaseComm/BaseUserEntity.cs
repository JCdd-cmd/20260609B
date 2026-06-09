using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.BaseComm  
*   模块名称: BaseUserEntity 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/5 11:53:13
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.BaseComm
{
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public class BaseUserEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? IntId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserName { get; set; }

        /// <summary>
        /// 用户别名
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserNickName { get; set; }
    }
}
