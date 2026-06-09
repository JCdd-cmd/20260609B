using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: EducationType 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/6/10 21:27:07
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum TransactStatusType
    {
        Empty = -1,//请选择
        NoSend = 0,//未发卡
        Sended = 1,  //已发卡
        Fetched = 2,  //已收卡
        Polish = 3,  //作废
    }
}
