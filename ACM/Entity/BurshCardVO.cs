using System;
using System.Collections.Generic;
using System.Linq;
namespace ACM.Entity
{
    public class BurshCardVO  //刷卡记录实体
    {
        public int ID { get; set; }
        public string CardNO { get; set; }
        public string CarPlateNO { get; set; }
        public string CarOwnerName { get; set; }
        public string JobNO { get; set; }
        public string Attribute { get; set; }
        public string CreditCardTime { get; set; }
    }
}
