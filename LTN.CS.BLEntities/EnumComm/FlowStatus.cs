using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
  public  enum FlowStatus
    {
        IsCheck = 0,//审核完成
        processed = 1,//已处理
        cancle = 2,//作废
        processedFail = 3 //处理失败
    }
}
