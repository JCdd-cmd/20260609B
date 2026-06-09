using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum MediumType
    {
        CarNum = 1,  //车号识别
        IC = 2,  //IC
        IDCard = 3, //身份证
        IC_CarNum = 4,  // IC或车号识别
        IDCard_CarNum = 5,  //身份证或车号识别
        IDCard_IC = 6,  //身份证或IC
        ICCarNum = 7,  // IC和车号识别
        IDCardCarNum = 8,  //身份证和车号识别
        IDCard_IC_CarNum = 9 //身份证或IC或车号识别
    }
}