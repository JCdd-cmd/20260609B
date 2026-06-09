using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum NoFlowType
    {
        scrapSteel = 1, //废钢业务
        command = 2, //指挥中心业务
        isNoflowTiHuo = 3,  //流程未申请凭提货单办理
        isNoflowGongHuo = 4, //流程未申请凭送货单办理
        driverGate = 5,//驾驶员跑错门岗
        trafficJam = 6, //交通拥挤紧急放行
        isNoflowWeiXin = 7, //此系统查不到流程微信或老程序能查
        changQiKa = 8  //长期卡
    }
}
