using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using LTN.CS.Base;
using LTN.CS.Base.Helper;
using LTN.CS.BLEntities.GI;
using LTN.CS.BLHardSDK.DataAnalyse;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.BLService.CA.Interface;
using LTN.CS.BLService.GI.Interface;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLForm.GI
*   模块名称: GI_Cars_Guard_ControllerReg_Form 
*   作用：控制器注册
*   作者：001289
*	创建时间：2018/9/12 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLForm.GI
{
    public partial class GI_Cars_Guard_ControllerReg_Form : CoreForm
    {
        public GI_Cars_Guard_ControllerReg_Form()
        {
            InitializeComponent();
        }

        string ip = MySessionHelper.IP;
        //string ip = "172.18.155.120";
        #region 注入变量

        /// <summary>
        /// 主业务服务
        /// </summary>
        private IGI_Cars_Guard_ControllerService MainService { get; set; }

        /// <summary>
        /// 通道
        /// </summary>
        private IGI_Cars_Guard_ChannelService GI_Cars_Guard_ChannelService { get; set; }

        /// <summary>
        /// 上位机服务
        /// </summary>
        private IGI_Cars_Guard_UpperPCService UpperPCService { get; set; }

        /// <summary>
        /// 控制器查询
        /// </summary>
        public IList<GI_Cars_Guard_Controller> Cars_Guard_Controllerlist { get; set; }

        public GI_Cars_Guard_Controller selectMainEntity { get; set; }

        public ICA_Cars_Authorization_MainService authorizationbusiness { get; set; }

        private EventHandler EventMainNow;


        #endregion

        #region 本机信息

        /// <summary>
        /// 获取网卡Mac
        /// </summary>
        /// <returns></returns>
        public static string GetNetCardMacAddress()
        {
            try
            {
                string mac = string.Empty;
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc;
                moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        mac = mo["MacAddress"].ToString();
                        break;
                    }
                }
                moc.Dispose();
                mc.Dispose();

                return mac;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }

        #endregion

        IList<GI_Cars_Guard_Controller> channelList;

        /// <summary>
        /// 窗口加载事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GI_Cars_Guard_ControllerReg_Form_Load(object sender, EventArgs e)
        {              
              gcl_main.DataSource = UpperPCService.Affairs_QueryForListByIP(ip);        
            string mac = GetNetCardMacAddress();
            channelList= UpperPCService.Affairs_QueryForListByIP(ip);
        }

        /// <summary>
        /// 下发板子ID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gToolStripButton2_Click(object sender, EventArgs e)
        {
            SI_Data sidata = new SI_Data();
            sidata.EkId = EKCounter.counter;
            if (selectMainEntity.Channel.ChannelType.IntValue==0)
            {
                sidata.ControllerId = selectMainEntity.ControllerId + "1";
            }
            else
            {
                sidata.ControllerId = selectMainEntity.ControllerId + "2";
            }           
            BaseBusiness sibusiness = MySpringHelper.ApplicationContext.GetObject("SI_BusinessImpl") as BaseBusiness;
            sibusiness.senddata(sidata);
        }

        /// <summary>
        /// 表格焦点行切换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (EventMainNow == null)
            {
                var entity = gvw_main.GetFocusedRow() as GI_Cars_Guard_Controller;
                selectMainEntity = entity;
            }
        }

        /// <summary>
        /// 重置板子ID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gToolStripButton3_Click(object sender, EventArgs e)
        {
            RI_Data ridata = new RI_Data();
            ridata.EkId = EKCounter.counter;
            if (selectMainEntity.Channel.ChannelType.IntValue == 0)
            {
                ridata.ControllerId = selectMainEntity.ControllerId + "1";
            }
            else
            {
                ridata.ControllerId = selectMainEntity.ControllerId + "2";
            }
            BaseBusiness ribusiness = MySpringHelper.ApplicationContext.GetObject("RI_BusinessImpl") as BaseBusiness;
            ribusiness.senddata(ridata);
        }

        /// <summary>
        /// 下发控制器逻辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gToolStripButton4_Click(object sender, EventArgs e)
        {
            OC_Data ocdata = new OC_Data();
            ocdata.ControllerId = selectMainEntity.ControllerId;
            ocdata.isCheckCarInCount = (selectMainEntity.NeedCheckCount ? 1 : 0).ToString();
            ocdata.isOneInOut = (selectMainEntity.IsOneInOneOut ? 1 : 0).ToString();
            ocdata.isCheckStayTimeOut = (selectMainEntity.IsCheckStayTime ? 1 : 0).ToString();
            ocdata.isStartForbiddenTime = (selectMainEntity.UsedRestrictions ? 1 : 0).ToString();
            ocdata.EkId= EKCounter.counter.ToString();
            BaseBusiness ocbusiness = MySpringHelper.ApplicationContext.GetObject("OC_BusinessImpl") as BaseBusiness;
            ocbusiness.senddata(ocdata);
        }

        /// <summary>
        /// 下发车牌识别是否放行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gToolStripButton5_Click(object sender, EventArgs e)
        {
            OG_Data ogdata = new OG_Data();
            ogdata.ControllerId = selectMainEntity.ControllerId;
            ogdata.isCarAutoGo = (selectMainEntity.IsCanAutoGo ? 1 : 0).ToString();
            ogdata.EkId = EKCounter.counter.ToString();
            BaseBusiness ogbusiness = MySpringHelper.ApplicationContext.GetObject("OG_BusinessImpl") as BaseBusiness;
            ogbusiness.senddata(ogdata);
        }
    }
}