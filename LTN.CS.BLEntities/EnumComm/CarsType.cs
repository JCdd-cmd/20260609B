using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum CarsType
    {
        Empty = -1,//请选择
        Van = 0,  //货车
        Car = 1,  //客车
        Engineeringvehicles = 2,  // 工程车辆
        Farmvehicles = 3,  //农用车辆
        Othercar = 4,  //其他
        DangerCar = 5, //危化品车
        FireEngine = 6 //消防车

    }
}
