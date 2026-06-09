using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
namespace ACM.Entity
{
    class CarPlateRecognitionVO  //车牌识别实体
    {
        public int ID { get; set; }
        public string CarOwnerName { get; set; }
        public string JobNO { get; set; }
        public string Department { get; set; }
        public string CardNO { get; set; }
        public string CarPlateNO { get; set; }
        public string PlateColor { get; set; }
        public string Attribute { get; set; }
        public string Time { get; set; }
    }
}
