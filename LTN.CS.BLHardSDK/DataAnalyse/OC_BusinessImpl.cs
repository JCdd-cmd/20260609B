using LTN.CS.BLContracts.UC;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
    public class OC_BusinessImpl : BaseBusiness
    {
        public override bool sendagain
        {
            get
            {
                return true;
            }
        }

        public override int sendagainnum
        {
            get
            {
                return 3;
            }
        }

        public override int sendagaintime
        {
            get
            {
                return 3;
            }
        }

        public override string ThroughCom
        {
            get
            {
                return "COM1";
            }
        }

        public override int timenum
        {
            get
            {
                return 20;
            }
        }

        public override bool getdata(string strData, out string msg)
        {
            bool flag = false;
            string xiaoxi = "数据正常";
            try
            {
                string acS = strData.Substring(strData.Length - 1, 1);
                if (acS == "S")
                {
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})"; //控制器ID
                    string pattern2 = @"(?is)(?<=\()(.*)(?=\))";   //EK主键
                    string controllerId = new Regex(pattern1).Match(strData).Value.Substring(0,3);
                    string Ekid = new Regex(pattern2).Match(strData).Value;
                    //将下发逻辑状态改位以下发
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                   bool rs= uc_Comm_Contracts.Contracts_UpdateLogicStatusForWCF(controllerId, true);
                    if (rs)
                    {
                        flag = true;
                    }
                }
                msg = xiaoxi;
                return flag;
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return flag;
            }
        }

        public override bool senddata(object type)
        {
            bool flag = false;
            ISerialPort serialport;
            OC_Data ocdata = new OC_Data();
            if (type.GetType() == typeof(OC_Data))
            {
                ocdata = (OC_Data)type;
                serialport = getSerialPort(ocdata.ControllerId);
                if (serialport != null)
                {
                    if (serialport.SendCode(Conversion.getOCData(ocdata.EkId, ocdata.isOneInOut, ocdata.isStartForbiddenTime,ocdata.isCheckStayTimeOut,ocdata.isCheckCarInCount)))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }


        public ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId + ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }
    }
}
