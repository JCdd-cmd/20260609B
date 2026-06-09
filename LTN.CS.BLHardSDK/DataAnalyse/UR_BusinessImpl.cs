using LTN.CS.BLContracts.UC;
using LTN.CS.BLEntities.CA;
using LTN.CS.BLEntities.CA.WCF;
using LTN.CS.BLEntities.CR;
using LTN.CS.BLEntities.GI;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.BLService.CA.Interface;
using LTN.CS.BLService.CR.Interface;
using LTN.CS.BLService.GI.Implement;
using LTN.CS.BLService.GI.Interface;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
   public class UR_BusinessImpl:BaseBusiness
    {

        public ICA_Authorization_Identity_MainService authorizationIdMainbusiness { get; set; }
        public ICA_Authorization_ICCard_MainService iccardMainbusiness { get; set; }
        public ICA_ICCard_InfoService iccardInfobusiness { get; set; }
        public ICA_Identity_InfoService identityInfobusiness { get; set; }
        public IGI_Cars_Guard_ControllerService controllerbusiness { get; set; }
        public ICA_Cars_Authorization_MainService authorizationbusiness { get; set; }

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
                    //   string pattern2 = @"(?is)(?<=\[)(.*)(?=\])";
                    string result1 = new Regex(pattern1).Match(strData).Value;                 
                    string controllerId = result1.Substring(0, 3);
                   List<int> list = new List<int>();
                    for (int i = 0; i < strData.Length; i++)
                    {

                        if (strData[i] == '(')
                        {
                            list.Add(i);
                        }
                        if (strData[i] == ')')
                        {
                            list.Add(i);
                        }
                    }
                    string Ekey = strData.Substring(list[0] + 1, list[1] - list[0] - 1);  //E(主键)
                    string authorizationId = strData.Substring(list[2] + 1, list[3] - list[2] - 1); // 权限主档ID
                    string result4 = strData.Substring(list[4] + 1, list[5] - list[4] - 1); 
                    string result5 = strData.Substring(list[6] + 1, list[7] - list[6] - 1);  //系统当前时间
                    string carNo = strData.Substring(list[8] + 1, list[9] - list[8] - 1); //车牌号
                  //根据ID改变数据库中数据权限是否下发，成功为true
                  saveUnfishedRecord(result1, Ekey, authorizationId, carNo);
                  UR_Data urdata = new UR_Data();
                  urdata.ControllerId = controllerId;
                  urdata.EkId = Ekey;
                  urdata.AuthrimationId = authorizationId;
                  urdata.InType =result4;
                  urdata.SendType = "S";
                if (senddata(urdata))
                {
                    flag = true;
                }              
                //根据板子ID
                //if (GolCom.dictionarySerialPort != null)
                //{
                //    GolCom._SerialPort1.SendCode(Conversion.getURData("123", "UF", "234", "S"));
                //}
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
            UR_Data urdata = new UR_Data();
            if (type.GetType() == typeof(UR_Data))
            {
                urdata = (UR_Data)type;
                serialport = getSerialPort(urdata.ControllerId);
                //UR:[K(主键)][Q(权限ID)][T(入厂方式)]:S
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getURData(urdata.EkId, urdata.AuthrimationId, urdata.InType, urdata.SendType)))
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

        public void saveUnfishedRecord(string result,string ekyId,string authorizationid,string carNo)
        {
            CR_Cars_Record_Unfinished controllerEntity = new CR_Cars_Record_Unfinished();
            CR_Cars_Record_Unfinished authorizationEntity = new CR_Cars_Record_Unfinished();
            CR_Cars_Record_Unfinished carRecordUnfished = new CR_Cars_Record_Unfinished();
            CA_Cars_Authorization_Main AuthorizationId = new CA_Cars_Authorization_Main();
            CA_Authorization_Identity_Main IdentityEntity = new CA_Authorization_Identity_Main();
            CA_Authorization_ICCard_Main IccardEntity = new CA_Authorization_ICCard_Main();
            CA_ICCard_Info cardInfoEntity = new CA_ICCard_Info();
            CA_Identity_Info identityInfoEntity = new CA_Identity_Info();
            //ICA_Authorization_Identity_MainService authorizationIdMainbusiness = MySpringHelper.ApplicationContext.GetObject("CA_Authorization_Identity_MainService") as ICA_Authorization_Identity_MainService;
            //ICA_Authorization_ICCard_MainService iccardMainbusiness = MySpringHelper.ApplicationContext.GetObject("CA_Authorization_ICCard_MainService") as ICA_Authorization_ICCard_MainService;
            //ICA_ICCard_InfoService iccardInfobusiness = MySpringHelper.ApplicationContext.GetObject("CA_ICCard_InfoService") as ICA_ICCard_InfoService;
            //ICA_Identity_InfoService identityInfobusiness = MySpringHelper.ApplicationContext.GetObject("CA_Identity_InfoService") as ICA_Identity_InfoService;           
            IdentityEntity = authorizationIdMainbusiness.Affairs_QueryForObectByMainId(Convert.ToInt32(authorizationid));   //身份证授权
            int identityId = Convert.ToInt32(IdentityEntity.IdentityId);
<<<<<<< .mine
            identityInfoEntity = identityInfobusiness.Affairs_QueryByIdentityId(identityId);  //身份证信息          
=======
        //    identityInfoEntity = identityInfobusiness.Affairs_QueryByIdentityId(identityId);  //身份证信息
           
>>>>>>> .r26397
            IccardEntity = iccardMainbusiness.Affairs_QueryForObectByMainId(Convert.ToInt32(authorizationid));   //IC卡授权实体类
            int iccardId =Convert.ToInt32( IccardEntity.ICCardId);          
           // cardInfoEntity = iccardInfobusiness.Affairs_QueryObjectByIntId(iccardId);   //IC卡信息实体类
            carRecordUnfished.InICNo = cardInfoEntity.ICNO;
            carRecordUnfished.IdentityNo = identityInfoEntity.IdentityNo;
            CA_Authorization_IsNeedCheckCount_WCF entity = new CA_Authorization_IsNeedCheckCount_WCF();
            ICR_Cars_Record_UnfinishedService carRecordUnfishedbusiness = MySpringHelper.ApplicationContext.GetObject("CR_Cars_Record_UnfinishedService") as ICR_Cars_Record_UnfinishedService;
            carRecordUnfished.AuthorizationId = new CA_Cars_Authorization_Main() { IntId=Convert.ToInt32(authorizationid) } ;
            //入厂
            if (result.Substring(3)=="1")
            {
                string controllerId = result.Substring(0, 3);
              //  IGI_Cars_Guard_ControllerService controllerbusiness = MySpringHelper.ApplicationContext.GetObject("GI_Cars_Guard_ControllerService") as IGI_Cars_Guard_ControllerService;          
          //      controllerEntity = controllerbusiness.Affaris_QueryByControllerId(controllerId);
                ICA_Cars_Authorization_MainService authorizationbusiness = MySpringHelper.ApplicationContext.GetObject("CA_Cars_Authorization_MainService") as ICA_Cars_Authorization_MainService;
<<<<<<< .mine
             //   authorizationEntity = authorizationbusiness.Contracts_QueryReocrdByAuthorizationId(authorizationid);
=======
           //     authorizationEntity = authorizationbusiness.Contracts_QueryReocrdByAuthorizationId(authorizationid);
>>>>>>> .r26397
                if (controllerEntity!=null)
                {
                    carRecordUnfished.InChannelId =new GI_Cars_Guard_Channel() {IntId = controllerEntity.InChannelId.IntId } ;
                    carRecordUnfished.InPastId =new GI_Cars_Guard_Past() { IntId= controllerEntity.InPastId.IntId };
                    carRecordUnfished.InControllerId =new GI_Cars_Guard_Controller {IntId= controllerEntity.IntId };
                    carRecordUnfished.InChannelNo = controllerEntity.InChannelNo;
                    carRecordUnfished.InChannelName = controllerEntity.InChannelName;
                    carRecordUnfished.RecordStatus = new Core.Common.EnumEntity<BLEntities.EnumComm.RecordStatusType?> { IntValue=1};
                    carRecordUnfished.InDataDownId = Convert.ToInt32(ekyId);
                    carRecordUnfished.InTime = System.DateTime.Now;
                    carRecordUnfished.InDataUpTime = System.DateTime.Now;
                }
                if (authorizationEntity!=null)
                {
                    carRecordUnfished.AuthorizationId =new CA_Cars_Authorization_Main { IntId= authorizationEntity.IntId } ;
                    carRecordUnfished.AreaId = new GI_Cars_Guard_Area { IntId= authorizationEntity.AreaId.IntId } ;
                    carRecordUnfished.IsJobCard = authorizationEntity.IsJobCard;
                    carRecordUnfished.CarsId =new BLEntities.CI.CI_Cars_Info { IntId= authorizationEntity.CarsId.IntId } ;
                    carRecordUnfished.InCarsNo = authorizationEntity.CarsNo;
                    carRecordUnfished.CarsNo = carNo;
                    carRecordUnfished.InMedium =new Core.Common.EnumEntity<BLEntities.EnumComm.OutMediumType?> { IntValue= authorizationEntity.InMedium.IntValue };
                }
                if (carRecordUnfishedbusiness.Affairs_Insert(carRecordUnfished) != null)
                {
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                     entity= uc_Comm_Contracts.Contracts_QueryNeedCheckCount(authorizationid);
                    if (entity.isNeedCheckCount)
                    {
                        //更新入厂次数限制，需要校验入厂次数
                    //    if (authorizationbusiness.UpdateCanInOutByAuthorizationId(authorizationid))
                        {
                              
                        } 
                    }
                }
            }
            //出厂
            {
                string controllerId = result.Substring(0, 3);          
              //  IGI_Cars_Guard_ControllerService controllerbusiness = MySpringHelper.ApplicationContext.GetObject("GI_Cars_Guard_ControllerService") as IGI_Cars_Guard_ControllerService;
        //        controllerEntity = controllerbusiness.Affaris_QueryByControllerId(controllerId);
              //  ICA_Cars_Authorization_MainService authorizationbusiness = MySpringHelper.ApplicationContext.GetObject("CA_Cars_Authorization_MainService") as ICA_Cars_Authorization_MainService;
              //  authorizationEntity = authorizationbusiness.Contracts_QueryReocrdByAuthorizationId(authorizationid);
                if (controllerEntity != null)
                {
                    carRecordUnfished.OutChannelId = new GI_Cars_Guard_Channel() { IntId = controllerEntity.InChannelId.IntId };
                    carRecordUnfished.OutPastId = new GI_Cars_Guard_Past() { IntId = controllerEntity.InPastId.IntId };
                    carRecordUnfished.OutControllerId = new GI_Cars_Guard_Controller { IntId = controllerEntity.IntId };
                    carRecordUnfished.OutChannelNo = controllerEntity.InChannelNo;
                    carRecordUnfished.OutChannelName = controllerEntity.InChannelName;
                    carRecordUnfished.RecordStatus = new Core.Common.EnumEntity<BLEntities.EnumComm.RecordStatusType?> { IntValue = 2 }; ;
                }
                if (authorizationEntity != null)
                {
                    carRecordUnfished.AuthorizationId = new CA_Cars_Authorization_Main { IntId = authorizationEntity.IntId };
                    carRecordUnfished.AreaId = new GI_Cars_Guard_Area { IntId = authorizationEntity.AreaId.IntId };
                    carRecordUnfished.IsJobCard = authorizationEntity.IsJobCard;
                    carRecordUnfished.CarsId = new BLEntities.CI.CI_Cars_Info { IntId = authorizationEntity.CarsId.IntId };
                    carRecordUnfished.OutCarsNo = carNo;
                    carRecordUnfished.CarsNo = authorizationEntity.CarsNo;
                    carRecordUnfished.OutMedium = new Core.Common.EnumEntity<BLEntities.EnumComm.OutMediumType?> { IntValue = authorizationEntity.InMedium.IntValue };
                }
                if (carRecordUnfishedbusiness.Affairs_Insert(carRecordUnfished)!=null)
                {

                }
            }         
        }
    }
}
