using System;
using System.Collections.Generic;
using System.Linq;
namespace ACM.Entity
{
    public class CarCardVO //车卡信息实体
    {
        public int ID{get;set;}                //主键，自增列
        public String NO { get; set; }         //操作员工号
        public String CardNO { get; set; }     //卡号
        public String CarPlateNO{get;set;}     //车牌号
        public String CarOwnerName{get;set;}   //车主姓名
        public String JobNO{get;set;}          //工号
        public String Department{get;set;}     //部门
        public DateTime StartTime{get;set;}    //发卡时间
        public DateTime EndTime{get;set;}      //有效期
        public String IssuingCardFlag { get; set; }      //发卡成功标志位
        public String CardLostFlag { get; set; }   //是否挂失
        public String CancelFlag { get; set; }        //注销标志位
        public String State { get; set; }          //状态
        public String Note { get; set; }  //备注信息
    }
}
