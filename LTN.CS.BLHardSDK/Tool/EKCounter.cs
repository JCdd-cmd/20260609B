using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace LTN.CS.BLHardSDK.Tool
{
    public  class EKCounter
    {
        public static int counter = 1;

        public int addEkCounter()
        {
           int Ekcounter= Interlocked.Increment(ref counter);
            return Ekcounter; 
        }
      

    }
}
