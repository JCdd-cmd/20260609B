
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    public interface IHvDevice
    {
        /// <summary>
        /// Á¬½Ó
        /// </summary>
        /// <returns></returns>
        bool conncet(string ip, int channletype,string CaptureType);
        /// <summary>
        /// ¹Ø±Õ
        /// </summary>
        /// <returns></returns>
        bool stop();
    }
}