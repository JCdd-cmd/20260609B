using LTN.CS.BLContracts.UC;
using LTN.CS.BLEntities.CA.WCF;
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
  public  class HR_BusinessImpl:BaseBusiness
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
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                    string result1 = new Regex(pattern1).Match(strData).Value;
                    result1 = result1.Substring(0, 3);
                    //板子ID，控制器ID
                    int id1 = strData.IndexOf("(");
                    int id2 = strData.IndexOf(")");
                    int id3 = strData.LastIndexOf("(");
                    int id4 = strData.LastIndexOf(")");
                    string result2 = strData.Substring(id1 + 1, id2 - id1 - 1);   //车牌号
                    string result3 = strData.Substring(id3 + 1, id4 - id3 - 1);   //授权ID
                    string ControlledId =result1;
                    int AuthorizationId = Convert.ToInt32(result3);
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                     IList<CA_Cars_CanInCount_WCF> list;
                    list = uc_Comm_Contracts.Contracts_QueryUnfinishedRecordDetail(ControlledId, AuthorizationId);
                   HR_Data hrdata = new HR_Data();
                if (list.Count != 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].RecordStatus != 3)
                        {
                            hrdata.isExistUnfishedRecord = "0";  //待修改
                            hrdata.AuthormationId = list[i].AuthorizationId.ToString();
                            hrdata.ControllerId = ControlledId;
                            hrdata.CarNo = list[i].CarsNo;
                            senddata(hrdata);
                        }
                        else
                        {
                            hrdata.isExistUnfishedRecord = "1";
                            hrdata.AuthormationId = list[i].AuthorizationId.ToString();
                            hrdata.ControllerId = list[i].ControllerId;
                            hrdata.CarNo = list[i].CarsNo;
                            senddata(hrdata);
                        }
                    }
                }
                else
                {
                    hrdata.AuthormationId = AuthorizationId.ToString();
                    hrdata.ControllerId = ControlledId;
                    hrdata.CarNo = result2;
                    hrdata.isExistUnfishedRecord = "0";
                    senddata(hrdata);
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
            HR_Data hrdata = new HR_Data();
            if (type.GetType() == typeof(HR_Data))
            {
                hrdata = (HR_Data)type;
                serialport = getSerialPort(hrdata.ControllerId);
                //修改  CN:[EK(主键)][C(车牌号)]
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getHRData(hrdata.CarNo, hrdata.AuthormationId, hrdata.isExistUnfishedRecord)))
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
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }




    }
}
