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
  public  class DC_BusinessImpl:BaseBusiness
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
                    string result1 = new Regex(pattern1).Match(strData).Value;
                    int ruledetailId  = Convert.ToInt32( new Regex(pattern2).Match(strData).Value);
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                    //更新数据库中的下发状态
                    if (uc_Comm_Contracts.Contracts_UpdateAuthorizationIdentityForWCF(ruledetailId, true))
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
            bool flag = false;
            ISerialPort serialport;
            DC_Data dcdata = new DC_Data();
            if (type.GetType() == typeof(DC_Data))
            {
                dcdata = (DC_Data)type;
                serialport = getSerialPort(dcdata.ControllerId);
                //修改DC:[MK(主键)][DK(明细主键)][S(权限状态 Y  N )][C(权限主档ID)][I(身份证号)]]
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getDCData(dcdata.MkId, dcdata.DkId, dcdata.AuthormationStatus, dcdata.AuthormationMainId, dcdata.IndentifyCard)))
                    {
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
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }
    }
}
