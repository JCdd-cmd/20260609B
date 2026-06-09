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
    public class SI_BusinessImpl : BaseBusiness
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
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                    string pattern2 = @"(?is)(?<=\()(.*)(?=\))";
                    string ruledetail = new Regex(pattern1).Match(strData).Value.Substring(0,3);                                       
                    string result2 = new Regex(pattern2).Match(strData).Value;
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                    if (uc_Comm_Contracts.Contracts_UpdateControllerForWCF(ruledetail, true))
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
            SI_Data sidata = new SI_Data();
            if (type.GetType() == typeof(SI_Data))
            {
                sidata = (SI_Data)type;
                serialport = getSerialPort(sidata.ControllerId);
                //SI:{板子Id}[EK(主键)]
                if (serialport!=null) 
                {
                    if (serialport.SendCode(Conversion.getSIData(sidata.ControllerId, sidata.EkId.ToString())))
                    {
                        IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                        if (uc_Comm_Contracts.Contracts_UpdateControllerForWCF(sidata.EkId.ToString(), false))
                        {
                            flag = true;
                        }
                        flag = true;
                    }
                }

            }
            return flag;
        }

        /// <summary>
        /// 获取串口信息
        /// </summary>
        /// <param name="ControlledId"></param>
        /// <returns></returns>
        public ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId.Substring(0,3)+ ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }

    }
}
