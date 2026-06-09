using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.Common
{
   public class LoginInfoForCapture
    {
        public int mUserId { get; set; }
        public string loginIp { get; set; }
        /// <summary>
        /// 0  入口   1  出口 
        /// </summary>
        public string channelType { get; set; }
        /// <summary>
        /// 车头，车厢
        /// </summary>
        public string controllerName { get; set; }

    }
}
