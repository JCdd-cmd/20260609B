using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ACM.Entity
{
    public class SwipCard
    {
        public int IntId { get; set; }
        public int BanId { get; set; }
        public int KeyId { get; set; }
        public int LimitId { get; set; }
        public string GoCity { get; set; }
        public DateTime swipTime { get; set; }
    }
}
