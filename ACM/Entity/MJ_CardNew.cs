using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ACM.Entity
{
    public class MJ_CardNew
    {
        public int ID { set; get; } //主键ID,自增列
        public string CardNO { set; get; } //卡号
        public string IDNO { set; get; }        //物理卡号
        public string IdentityNO { set; get; }          //身份证号
        public string CarNO1 { set; get; }     //车牌
        public string CarNO2 { set; get; }     //车牌
        public string CarNO3 { set; get; }     //车牌
        public string CardTypeID { set; get; }       //卡类型
        public string CardTypeName { set; get; }        //卡类型
        public string EndDate { set; get; }          //权限时间
        public int count1 { set; get; }     //下发次数1
        public int count2 { set; get; }       //下发次数2
        public int CardFlag1 { set; get; } //板子1权限是否下发
        public int CardFlag2 { set; get; }   //板子2权限是否下发
    }
}
