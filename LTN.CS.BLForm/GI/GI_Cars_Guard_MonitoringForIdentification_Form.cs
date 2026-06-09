using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using LTN.CS.BLService.GI.Interface;
using System.Management;
using LTN.CS.BLEntities.GI;
using LTN.CS.Base;
using LTN.CS.BLEntities.EnumComm;
using LTN.CS.Core.Common;
using LTN.CS.Base.Helper;

namespace LTN.CS.BLForm.GI
{
    public partial class GI_Cars_Guard_MonitoringForIdentification_Form : CoreForm
    {
        public GI_Cars_Guard_MonitoringForIdentification_Form()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 用于选择的通道
        /// </summary>
        IList<GI_Cars_Guard_Channel> channeList;

        #region 注入变量

        /// <summary>
        /// 主业务服务
        /// </summary>
        private IGI_Cars_Guard_MonitoringService MainService { get; set; }

        private IGI_Cars_Guard_ChannelService ChannelService { get; set; }

        #endregion

        #region 内部函数：本机信息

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

        #region 内部函数，刷新数据源、设置控件值及状态等

        /// <summary>
        /// 刷新数据源
        /// </summary>
        private void RefreshDataSource()
        {
           // channeList = ChannelService.Execute_QueryForListByUpperPCMac(GetNetCardMacAddress());
            lue_Channel.Properties.DataSource = channeList;

            gcl_center.DataSource = MainService.Execute_QueryType1ForListByUpperPCMac(GetNetCardMacAddress());
            gvw_main.BestFitColumns();
        }

        /// <summary>
        /// 设置表单编辑控件值
        /// </summary>
        private void SetEditValue()
        {
            if (gvw_main.GetFocusedRow() == null) return;

            GI_Cars_Guard_Monitoring monitoring = (GI_Cars_Guard_Monitoring)gvw_main.GetFocusedRow();
            lue_Channel.EditValue = monitoring.Channel.IntId;
            txt_MonitoringNo.EditValue = monitoring.MonitoringNo;
            txt_MonitoringName.EditValue = monitoring.MonitoringName;
            txt_MonitoringModel.EditValue = monitoring.MonitoringModel;
            txt_MonitoringDrive.EditValue = monitoring.MonitoringDrive;
            txt_MonitoringVendor.EditValue = monitoring.MonitoringVendor;
            txt_IP.EditValue = monitoring.MonitoringPCIP;
            txt_MonitoringUserName.EditValue = monitoring.MonitoringUserName;
            txt_MonitoringPassword.EditValue = monitoring.MonitoringPassword;
            chk_DataFlag.EditValue = monitoring.DataFlag;
        }

        /// <summary>
        /// 设置按钮为默认状态
        /// </summary>
        private void SetButtonEnableDefault()
        {
            btn_Refresh.Enabled = true;
            btn_add.Enabled = true;
            btn_confirm.Enabled = false;
            btn_cancel.Enabled = false;
            if (gvw_main.RowCount == 0)
            {
                btn_update.Enabled = false;
                btn_delete.Enabled = false;
            }
            else
            {
                btn_update.Enabled = true;
                btn_delete.Enabled = true;
            }
        }

        /// <summary>
        /// 清空表单编辑控件值
        /// </summary>
        private void ClearEditValue()
        {
            lue_Channel.EditValue = null;
            txt_MonitoringNo.EditValue = null;
            txt_MonitoringName.EditValue = null;
            txt_MonitoringModel.EditValue = null;
            txt_MonitoringDrive.EditValue = null;
            txt_MonitoringVendor.EditValue = null;
            txt_IP.EditValue = null;
            txt_MonitoringUserName.EditValue = null;
            txt_MonitoringPassword.EditValue = null;
            chk_DataFlag.EditValue = null;
        }

        #endregion

        #region 控件事件
        private void GI_Cars_Guard_MonitoringForIdentification_Form_Load(object sender, EventArgs e)
        {
            RefreshDataSource();

            layoutControl1.Enabled = false;
            simpleLabelItem1.Text = "上位机车牌识别设备管理";
            SetEditValue();

            SetButtonEnableDefault();
        }
        
        private void gvw_main_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            layoutControl1.Enabled = false;
            simpleLabelItem1.Text = "上位机车牌识别设备管理";
            ClearEditValue();
            SetEditValue();

            SetButtonEnableDefault();
        }
        
        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            ClearEditValue();

            #region 这里记录当前行

            int oldID = 0;
            int oldRow = 0;
            if (gvw_main.RowCount > 0)
            {
                oldID = (gvw_main.GetFocusedRow() as GI_Cars_Guard_Monitoring).IntId;
                oldRow = gvw_main.FocusedRowHandle;
            }
            #endregion

            gcl_center.DataSource = null;
            lue_Channel.Properties.DataSource = null;

            RefreshDataSource();

            layoutControl1.Enabled = false;
            simpleLabelItem1.Text = "上位机车牌识别设备管理";
            SetEditValue();

            SetButtonEnableDefault();

            #region 这里指向原来那行或新的那行

            if (gvw_main.RowCount == 0) return;

            Boolean isfind = false;
            for (int i = 0; i < gvw_main.RowCount; i++)
            {
                if ((gvw_main.GetRow(i) as GI_Cars_Guard_Monitoring).IntId== oldID)
                {
                    gvw_main.FocusedRowHandle = i;
                    isfind = true;
                    break;
                }
            }

            if (isfind != true) //指向原oldrow行
            {
                if (oldRow > gvw_main.RowCount - 1) { oldRow = gvw_main.RowCount - 1; }

                gvw_main.FocusedRowHandle = oldRow;
            }
            #endregion
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            btn_Refresh.Enabled = false;
            btn_add.Enabled = false;
            btn_update.Enabled = false;
            btn_confirm.Enabled = true;
            btn_cancel.Enabled = true;
            btn_delete.Enabled = false;

            simpleLabelItem1.Text = "上位机车牌识别设备管理(新增)";
            layoutControl1.Enabled = true;
            txt_MonitoringNo.EditValue = null;
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            btn_Refresh.Enabled = false;
            btn_add.Enabled = false;
            btn_update.Enabled = false;
            btn_confirm.Enabled = true;
            btn_cancel.Enabled = true;
            btn_delete.Enabled = false;

            simpleLabelItem1.Text = "上位机车牌识别设备管理(修改)";
            layoutControl1.Enabled = true;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            layoutControl1.Enabled = false;
            simpleLabelItem1.Text = "上位机车牌识别设备管理";
            SetEditValue();

            SetButtonEnableDefault();
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (simpleLabelItem1.Text == "上位机车牌识别设备管理(新增)")
            {
                Execute_Insert();
            }else if(simpleLabelItem1.Text == "上位机车牌识别设备管理(修改)")
            {
                Execute_Update();
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (gvw_main.GetFocusedRow() == null) return;

            if (XtraMessageBox.Show("是否删除？", "删除后将不可恢复", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
            {
                return;
            }

            GI_Cars_Guard_Monitoring monitoring = (GI_Cars_Guard_Monitoring)gvw_main.GetFocusedRow();

            var rs = MainService.Affairs_Delete(monitoring);
            if (rs is CustomDBError)
            {
                MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
            }
            else
            {
                XtraMessageBox.Show("删除成功！");

                ClearEditValue();
                layoutControl1.Enabled = false;
                simpleLabelItem1.Text = "上位机车牌识别设备管理";
                SetButtonEnableDefault();

                #region 刷新表格,指向下一行

                int oldRow = gvw_main.FocusedRowHandle;

                gcl_center.DataSource = null;
                lue_Channel.Properties.DataSource = null;
                RefreshDataSource();

                if (oldRow > gvw_main.RowCount - 1) { oldRow = gvw_main.RowCount - 1; }
                gvw_main.FocusedRowHandle = oldRow;

                #endregion

                SetEditValue();
            }
        }

        #endregion

        #region 内部函数，用于提交数据

        /// <summary>
        /// 数据检查不通过
        /// </summary>
        /// <returns></returns>
        private bool notPassDataCheck()
        {
            if (channeList.Count == 0)
            {
                XtraMessageBox.Show("当前设备下没有通道，请先维护通道信息！");
                lue_Channel.Focus();
                return true;
            }

            try
            {
                channeList.First(o => o.IntId == (int)lue_Channel.EditValue);
            }
            catch
            {
                XtraMessageBox.Show("请选择通道！");
                lue_Channel.Focus();
                return true;
            }

            if (txt_MonitoringName.Text.Trim() == "")
            {
                XtraMessageBox.Show("请输入设备名称！");
                txt_MonitoringName.Focus();
                return true;
            }

            if (txt_IP.Text.Trim() == "")
            {
                XtraMessageBox.Show("请输入IP地址！");
                txt_IP.Focus();
                return true;
            }

            return false;
        }

        /// <summary>
        /// 执行新增
        /// </summary>
        private void Execute_Insert()
        {
            if (notPassDataCheck()) return;

            GI_Cars_Guard_Monitoring newMon = new GI_Cars_Guard_Monitoring();
            newMon.CreateUser = MySessionHelper.LogUser;

            SetEntityProperty(newMon);

            var rs = MainService.Affairs_Insert(newMon);
            if (rs is CustomDBError)
            {
                MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
            }
            else
            {
                XtraMessageBox.Show("新增成功！");

                layoutControl1.Enabled = false;
                simpleLabelItem1.Text = "上位机车牌识别设备管理";
                SetButtonEnableDefault();

                #region 刷新表格,指向新的 newMon.IntId

                gcl_center.DataSource = null;
                lue_Channel.Properties.DataSource = null;

                RefreshDataSource();

                for (int i = 0; i < gvw_main.RowCount; i++)
                {
                    if ((gvw_main.GetRow(i) as GI_Cars_Guard_Monitoring).IntId == newMon.IntId)
                    {
                        gvw_main.FocusedRowHandle = i;
                        break;
                    }
                }

                #endregion

                SetEditValue();
            }
        }

        /// <summary>
        /// 执行更新
        /// </summary>
        private void Execute_Update()
        {
            if (notPassDataCheck()) return;

            GI_Cars_Guard_Monitoring monitoring = (GI_Cars_Guard_Monitoring)gvw_main.GetFocusedRow();
            SetEntityProperty(monitoring);

            var rs = MainService.Affairs_Update(monitoring);
            if (rs is CustomDBError)
            {
                MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
            }
            else
            {
                XtraMessageBox.Show("修改成功！");

                layoutControl1.Enabled = false;
                simpleLabelItem1.Text = "上位机车牌识别设备管理";
                SetButtonEnableDefault();

                #region 刷新表格,指向更新的行

                int oldID = monitoring.IntId;

                gcl_center.DataSource = null;
                lue_Channel.Properties.DataSource = null;
                RefreshDataSource();

                for (int i = 0; i < gvw_main.RowCount; i++)
                {
                    if ((gvw_main.GetRow(i) as GI_Cars_Guard_Monitoring).IntId == oldID)
                    {
                        gvw_main.FocusedRowHandle = i;
                        break;
                    }
                }
                #endregion

                SetEditValue();
            }
        }

        /// <summary>
        /// 设置实体属性
        /// </summary>
        /// <param name="monitoring"></param>
        private void SetEntityProperty(GI_Cars_Guard_Monitoring monitoring)
        {
            monitoring.Channel = channeList.First(o => o.IntId == (int)lue_Channel.EditValue);
            //monitoring.MonitoringNo = txt_MonitoringNo.Text;
            monitoring.MonitoringName = txt_MonitoringName.Text.Trim();
            monitoring.MonitoringModel = txt_MonitoringModel.Text.Trim();
            monitoring.MonitoringDrive = txt_MonitoringDrive.Text.Trim();
            monitoring.MonitoringVendor = txt_MonitoringVendor.Text.Trim();
            monitoring.MonitoringPCIP = txt_IP.Text.Trim();
            //monitoring.MonitoringType = MonitoringType.CarCard;
            monitoring.MonitoringType = new EnumEntity<MonitoringType?>(MonitoringType.CarCard);
            monitoring.MonitoringUserName = txt_MonitoringUserName.Text.Trim();
            monitoring.MonitoringPassword = txt_MonitoringPassword.Text.Trim();
            monitoring.DataFlag = chk_DataFlag.Checked;
            monitoring.UpdateUser = MySessionHelper.LogUser;
        }

        #endregion
    }
}