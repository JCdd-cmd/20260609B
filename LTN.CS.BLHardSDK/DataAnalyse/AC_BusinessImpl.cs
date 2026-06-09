using LTN.CS.BLContracts.UC;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.Core.Helper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
   public class AC_BusinessImpl : BaseBusiness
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

            IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
            bool flag = false;
            string xiaoxi = "数据正常";
            try
            {
                string acS = strData.Substring(strData.Length - 1, 1);
                if (acS == "S")
                {
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                    string pattern2 = @"(?is)(?<=\()(.*)(?=\))";
                    string result1 = new Regex(pattern1).Match(strData).Value;
                    int reuldetailId =Convert.ToInt32(  new Regex(pattern2).Match(strData).Value);
                    if (uc_Comm_Contracts.Contracts_UpdateAuthorizationForWCF(reuldetailId, true))
                    {
                        flag = true;
                    }
                    //CA.Cars_Permissions_Rules_Detail 数据状态改成已下发
                    //根据ID改变数据库中数据权限是否下发，成功为true
                    flag = true;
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
            IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
            bool flag = false;
            ISerialPort serialport;
            AC_Data acdate = new AC_Data();
            if (type.GetType() == typeof(AC_Data))
            {
                acdate = (AC_Data)type;
                serialport = getSerialPort(acdate.ControllerId);
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getACData(acdate.MkId, acdate.EkId, acdate.AuthormationStatus, acdate.AuthormationRuleId, acdate.StartTime, acdate.EndTime, acdate.CarNo)))
                    {
                        if (uc_Comm_Contracts.Contracts_UpdateAuthorizationForWCF(Convert.ToInt32(acdate.EkId), false)) 
                        {
                            flag = true;
                        }
                        flag = true;               
                    }
                    Thread.Sleep(timenum);
                }
            }
            return flag;
        }

        /// <summary>
        /// 获取串口信息
        /// </summary>
        /// <param name="ControlledId"></param>
        /// <returns></returns>
        public static ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ "COM1", out _SerialPort1);
            return _SerialPort1;
        }
    }
}
