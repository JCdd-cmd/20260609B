using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum CarsPermissionsRules
    {
        Empty = -1,//请选择
        RU014 = 0,//保产卡
        RU015 = 1,//长期卡
        RU016 = 2,//短期卡（检修）
        RU017 = 3,//临时卡（自临卡）
        RU018 = 4,//临时卡（自货卡）
        RU019 = 5,//临时卡（应急卡）
        RU020 = 6,//工作卡
        RU021 = 7,//过境卡（社区）
        RU022 = 8,//临时卡（手工制卡）
        RU023 = 9,//短期卡（协货）
        RU024 = 10,//过境卡（相关方）
        RU028 = 11,//长期卡（厂牌）
        RU029 = 12,//短期卡（厂牌）
        RU030 = 13,//短期卡（协客）

    }
}
