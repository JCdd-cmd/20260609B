using DevExpress.Utils.VisualEffects;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using LTN.CS.Base;
using LTN.CS.Base.Helper;
using LTN.CS.BLEntities.EnumComm;
using LTN.CS.BLEntities.GI;
using LTN.CS.BLService.CR.Interface;
using LTN.CS.BLService.GI.Interface;
using LTN.CS.Core.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLForm.GI
{
    public partial class GI_Cars_Guard_Alarm_Form : CoreForm
    {

        #region 实例变量

        private GI_Cars_Guard_Channel SelectLeftEntity { get; set; }


        private GI_Cars_Guard_Alarm SelectMainEntity { get; set; }
        /// <summary>
        /// 当前执行事件
        /// </summary>
        private EventHandler EventMainNow;

        /// <summary>
        /// 是否需要切换当前选中的数据
        /// </summary>
        private bool QueryLeft { get; set; }

        /// <summary>
        /// 当前选中实体ID
        /// </summary>
        private int SelectLeftId { get; set; }

        private int SelectMainId { get; set; }
        /// <summary>
        /// 当前选中行号
        /// </summary>
        private int SelectMainRowNum { get; set; }

        /// <summary>
        /// 主档当前选中的行号
        /// </summary>
        private int SelectLeftRowNum { get; set; }
        /// <summary>
        /// 是否需要切换当前选中数据
        /// </summary>
        private bool QueryMain { get; set; }

        /// <summary>
        /// 进阶查询画面ID
        /// </summary>
        public override string ReQueryUIID
        {
            get
            {
                return "";
            }
        }
        #endregion

        #region 注入变量
        /// <summary>
        /// 主业务服务
        /// </summary>
        private IGI_Cars_Guard_AlarmService MainService { get; set; }
        public IGI_Cars_Guard_ChannelService ChannelService { get; set; }

        public ICR_Cars_InRecordService inRecordService { get; set; }
        public ICR_Cars_OutRecordService outRecordService { get; set; }
        #endregion

        #region 自定义方法
        /// <summary>
        /// 按钮文本可变处理
        /// </summary>
        private void ChangeBtnText()
        {
            if (SelectMainEntity != null && SelectMainEntity.DataFlag != null)
            {
                btn_isForbid.Text = SelectMainEntity.DataFlag.Value ? "禁用" : "启用";
                btn_isForbid.ImageIndex = SelectMainEntity.DataFlag.Value ? 6 : 7;
            }
        }



        /// <summary>
        /// 焦点行转换
        /// </summary>
        private void SetMainFocusRow()
        {
            int rowcount = gvw_main.RowCount;
            bool isFocused = false;
            if (SelectMainId != 0)
            {
                for (int i = 0; i < rowcount; i++)
                {
                    GI_Cars_Guard_Alarm user = gvw_main.GetRow(i) as GI_Cars_Guard_Alarm;
                    if (user.IntId == SelectLeftId)
                    {
                        gvw_main.FocusedRowHandle = i;
                        SelectMainRowNum = i;
                        isFocused = true;
                        break;
                    }
                }
            }
            if (SelectMainId == 0 || !isFocused)
            {
                if (rowcount - 1 < SelectMainRowNum)
                {
                    gvw_main.FocusedRowHandle = rowcount - 1;
                    SelectMainRowNum = rowcount - 1;
                }
                else
                {
                    gvw_main.FocusedRowHandle = SelectMainRowNum;
                }
            }
        }

        /// <summary>
        /// 停启用验证
        /// </summary>
        /// <param name="enable"></param>
        public override void SetVHEnable(bool enable)
        {
            foreach (AdornerElement ae in adornerUIManager.Elements)
            {
                ae.Visible = enable;
            }
        }

        /// <summary>
        /// 设定编辑区是否可用
        /// </summary>
        /// <param name="flag"></param>
        /// <param name="cc"></param>
        protected virtual void SetMainEditerEnabled(bool flag, Control cc)
        {
            if (flag)
            {
                //控件失去焦点后验证
                dlc_main.CausesValidation = false;
                dlc_main.AutoValidate = AutoValidate.EnableAllowFocusChange;
            }
            else
            {
                //不进行隐式验证
                dlc_main.CausesValidation = false;
                dlc_main.AutoValidate = AutoValidate.Disable;
                SetVHEnable(false);
            }
            Control.ControlCollection ccs = cc.Controls;
            int n;
            if ((n = ccs.Count) > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Control ctl = ccs[i];
                    if (ctl.GetType().IsSubclassOf(typeof(BaseEdit)))
                    {
                        ctl.Enabled = flag;
                        txt_AlarmNo.Enabled = false;
                    }
                }
            }
        }

        /// <summary>
        /// 主档按钮状态
        /// </summary>
        private void SetMainButtonEnabled(bool enabled)
        {
            if (enabled)
            {
                btn_add.Enabled = true;
                btn_update.Enabled = true;
                btn_delete.Enabled = true;
                btn_confirm.Enabled = false;
                btn_cancel.Enabled = false;
                btn_isForbid.Enabled = true;
                btn_refresh.Enabled = true;
            }
            else
            {
                btn_add.Enabled = false;
                btn_update.Enabled = false;
                btn_confirm.Enabled = true;
                btn_cancel.Enabled = true;
                btn_delete.Enabled = false;
                btn_isForbid.Enabled = false;
                btn_refresh.Enabled = false;
            }
        }

        /// <summary>
        /// 更新实体类
        /// </summary>
        /// <param name="isAdd"></param>
        private bool ResetSelectMainEntity()
        {
            bool rs = dlc_main.ValidateChildren(); //数据验证
            BindingSource bindingSource = dlc_main.DataSource as BindingSource;
            SelectMainEntity = (bindingSource == null ? null : bindingSource.Current) as GI_Cars_Guard_Alarm;
            return rs;
        }

        /// <summary>
        /// 更新画面值
        /// </summary>
        private void SetMainEditer(GI_Cars_Guard_Alarm selectMainEntity)
        {
            if (selectMainEntity != null)
            {
                customerBindingSource.DataSource = selectMainEntity;
                dlc_main.ValidateChildren();  //数据验证
            }
            else
            {
                ClearMainEditer();
            }
        }

        /// <summary>
        /// 清空实体
        /// </summary>
        private void ClearMainEditer()
        {
            GI_Cars_Guard_Alarm selectMainEntityTemp = new GI_Cars_Guard_Alarm();
            selectMainEntityTemp = new GI_Cars_Guard_Alarm()
            {
                COMNo = new EnumEntity<COMNo?>(-1),
                COMRate = new EnumEntity<COMRate?>(-1),
                CreateUser = MySessionHelper.LogUser,
                UpdateUser = MySessionHelper.LogUser,
                DataFlag = true,
               Channel = SelectLeftEntity,
            };
            customerBindingSource.DataSource = selectMainEntityTemp;
        }

        /// <summary>
        /// 用户自定义添加
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CustomMainInsert(object sender, EventArgs e)
        {
            try
            {
                if (ResetSelectMainEntity())
                {

                    var rs = MainService.Affairs_Insert(SelectMainEntity);
                    if (rs is CustomDBError)
                    {
                        MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
                    }
                    else
                    {
                        SelectMainId = Convert.ToInt32(rs);
                        btn_confirm.Click -= EventMainNow;
                        EventMainNow = null;
                        SetMainEditerEnabled(false, dlc_main);        //关闭编辑区
                        SetMainButtonEnabled(true);         //初始化按钮
                        SetMainGridData(false);
                        ReLeftFocusRow();
                    }
                }
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// 重置主档焦点行
        /// </summary>
        private void ReLeftFocusRow()
        {
            QueryMain = false;
            SetLeftFocusRow();
            QueryMain = true;
        }

        /// <summary>
        /// 用户自定义修改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CustomMainUpdate(object sender, EventArgs e)
        {
            try
            {
                if (ResetSelectMainEntity())
                {
                    var rs = MainService.Affairs_Update(SelectMainEntity);
                    if (rs is CustomDBError)
                    {
                        MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
                    }
                    else
                    {
                        btn_confirm.Click -= EventMainNow;
                        EventMainNow = null;
                        SetMainEditerEnabled(false, dlc_main);        //关闭编辑区
                        SetMainButtonEnabled(true);         //初始化按钮
                        SetMainGridData(false);
                        ReLeftFocusRow();
                    }
                }
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// 用户自定义删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CustomMainDelete()
        {
            try
            {
                var rs = MainService.Affairs_Delete(SelectMainEntity);
                if (rs is CustomDBError)
                {
                    MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
                }
                else
                {
                    SetMainGridData(false);
                }
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }



        /// <summary>
        /// 用户自定义禁用
        /// </summary>
        private void CustomDisable()
        {
            try
            {
                if (SelectMainEntity != null && SelectMainEntity.DataFlag != null)
                {
                    SelectMainEntity.DataFlag = !SelectMainEntity.DataFlag;
                    SelectMainEntity.UpdateUser = MySessionHelper.LogUser;
                    var rs = MainService.Affairs_Disabled(SelectMainEntity);
                    if (rs is CustomDBError)
                    {
                        MyMessageDxUtil.ShowError(((CustomDBError)rs).ErrorMsg);
                        return;
                    }
                    SetMainGridData(false);
                }
            }
            catch (Exception ep)
            {
                MyMessageDxUtil.ShowError(ep.Message);
            }
        }

        /// <summary>
        /// 设下拉数据
        /// </summary>
        private void Setlup_COMNoData()
        {
            try
            {
                lup_COMNo.Properties.DataSource = new EnumEntity<COMNo>().EnumToList();
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }

        private void Setlup_COMRateData()
        {
            try
            {
                lup_COMRate.Properties.DataSource = new EnumEntity<COMRate>().EnumToList();
            }
            catch (Exception ex)
            {
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }
        #endregion

        #region 控件事件
        /// <summary>
        ///从档焦点行切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (QueryMain && EventMainNow == null)
            {
                var entity = gvw_main.GetFocusedRow() as GI_Cars_Guard_Alarm;
                if (entity != null)
                {
                    SetMainEditer(entity);
                    SelectMainId = entity.IntId;
                    SelectMainRowNum = gvw_main.FocusedRowHandle;
                }
                else
                {
                    SetMainEditer(null);
                    SelectMainId = 0;
                    SelectMainRowNum = 0;
                }
                SelectMainEntity = entity;
                ChangeBtnText();
                SetMainButtonEnabled(true);
            }
        }

        /// <summary>
        /// 新增按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_add_Click(object sender, EventArgs e)
        {
            SetVHEnable(true);
            EventMainNow = CustomMainInsert;  // 绑定当前新增执行事件
            btn_confirm.Click += EventMainNow;  //给确定按钮绑定新增事件
            SetMainEditerEnabled(true, dlc_main);         // 打开编辑区 
            ClearMainEditer();                   //清空界面
            SetMainButtonEnabled(false);        //修改按钮可用性
        }

        /// <summary>
        /// 修改按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_update_Click(object sender, EventArgs e)
        {
            SetVHEnable(true);
            SetMainEditerEnabled(true, dlc_main);
            SetMainButtonEnabled(false);
            EventMainNow = CustomMainUpdate;
            btn_confirm.Click += EventMainNow;
        }

        /// <summary>
        /// 取消按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            btn_confirm.Click -= EventMainNow;  //删除确定按钮绑定事件
            EventMainNow = null;                 //删除当前EventMainNow 关联的委托
            SetVHEnable(false);
            SetMainEditerEnabled(false, dlc_main);        //关闭编辑区
            SetMainButtonEnabled(true);         //初始化按钮
            gvw_main_FocusedRowChanged(null, null); //获取当前焦点行数据
        }

        /// <summary>
        /// 删除按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (SelectMainEntity.DataFlag != null && !SelectMainEntity.DataFlag.Value)
            {
                if (MyMessageDxUtil.ShowYesNoAndTips("删除后无法恢复，是否确认删除？") == System.Windows.Forms.DialogResult.Yes)
                {
                    CustomMainDelete();
                }
            }
            else
            {
                MyMessageDxUtil.ShowError("该报警器为启用状态，无法删除，请先禁用该报警器！");
            }
        }

        /// <summary>
        /// 禁用服务按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_ISFORBID_Click(object sender, EventArgs e)
        {
            CustomDisable();
        }



        /// <summary>
        /// 画面加载完成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GI_Cars_Guard_Alarm_Form_Shown(object sender, EventArgs e)
        {

            SetLeftGridData(true);
            SetVHEnable(EventMainNow != null);
            Setlup_COMNoData();
            Setlup_COMRateData();
            txt_AlarmNo.InvalidValue += OnServiceNoInvalidValue;
            //txt_AlarmNo.Validating += OnServiceNoValidating;
            QueryMain = true;  // 能否查询的判断
            SetMainEditerEnabled(false, dlc_main); //把编辑区禁用
            SetMainGridData(true); //查询Grid控件的数据
            SetMainButtonEnabled(true);  //按钮区初始化
        }

        /// <summary>
        /// 设置主档grid数据
        /// </summary>
        private void SetLeftGridData(bool isFirst)
        {
            WaitCallback wc = (o) =>
            {
                Action ac = () =>
                {
                    int selectMainIdOld = SelectLeftId;
                    QueryLeft = false;
                    Hashtable dictionary = baseUI == null ? null : baseUI.GetQueryCondition();
                    gcl_main1.DataSource = ChannelService.Affairs_QueryForList<GI_Cars_Guard_Channel>(null);
                    gvw_main1.BestFitColumns();
                    if (!isFirst)
                    {
                        SelectLeftId = selectMainIdOld;
                        SetLeftFocusRow();
                    }
                    QueryLeft = true;
                    gvw_main1_FocusedRowChanged(null, null);
                };
                Invoke(ac);
            };
            ThreadPool.QueueUserWorkItem(wc);
        }

        /// <summary>
        /// 主档焦点
        /// </summary>
        private void SetLeftFocusRow()
        {
            int rowcount = gvw_main1.RowCount;
            bool isFocused = false;
            if (SelectLeftId != 0)
            {
                for (int i = 0; i < rowcount; i++)
                {
                    GI_Cars_Guard_Channel user = gvw_main1.GetRow(i) as GI_Cars_Guard_Channel;
                    if (user.IntId == SelectLeftId)
                    {
                        gvw_main1.FocusedRowHandle = i;
                        SelectLeftRowNum = i;
                        isFocused = true;
                        break;
                    }
                }
            }
            if (SelectLeftId == 0 || !isFocused)
            {
                if (rowcount - 1 < SelectLeftRowNum)
                {
                    gvw_main1.FocusedRowHandle = rowcount - 1;
                    SelectLeftRowNum = rowcount - 1;
                }
                else
                {
                    gvw_main1.FocusedRowHandle = SelectLeftRowNum;
                }
            }
        }

        /// <summary>
        /// 主档焦点行转换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (QueryLeft && EventMainNow == null)
            {
                var entity = gvw_main1.GetFocusedRow() as GI_Cars_Guard_Channel;
                if (entity != null)
                {
                    SelectLeftEntity = entity;
                    SelectLeftId = entity.IntId;
                    SelectLeftRowNum = gvw_main1.FocusedRowHandle;
                    SetMainGridData(false);
                }
                else
                {
                    SelectLeftEntity = null;
                    SelectMainId = 0;
                    SelectMainRowNum = 0;
                }
            }
        }

        /// <summary>
        /// 设置从档grid数据
        /// </summary>
        /// <param name="v"></param>
        private void SetMainGridData(bool isFirst)
        {
            WaitCallback wc = (o) =>
            {
                Action ac = () =>
                {
                    int selectMainIdOld = SelectMainId;
                    QueryMain = false;
                    Hashtable dictionary = baseUI == null ? null : baseUI.GetQueryCondition();
                    if (SelectLeftEntity != null)
                    {
                        gcl_center.DataSource = MainService.ExecuteDB_QueryByChannleId(SelectLeftEntity.IntId);
                        gvw_main.BestFitColumns();
                    }
                    else
                    {
                        gcl_center.DataSource = null;
                    }
                    gvw_main.BestFitColumns();
                    QueryMain = true;
                    if (!isFirst)
                    {
                        SelectMainId = selectMainIdOld;
                        SetMainFocusRow();
                    }
                    gvw_main_FocusedRowChanged(null, null);
                };
                Invoke(ac);
            };
            ThreadPool.QueueUserWorkItem(wc);
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            SetLeftGridData(false);
        }


        /// <summary>
        /// 修改验证错误信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void OnServiceNoInvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            if (e.ErrorText == "无效值")
            {
                e.ErrorText = Convert.ToString(vhAlarmNo.Tag);
                e.ErrorText = Convert.ToString(vhChannelNo.Tag);
            }
        }

        /// <summary>
        /// 追加验证事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //void OnServiceNoValidating(object sender, CancelEventArgs e)
        //{
        //    if (!e.Cancel && EventMainNow != null)
        //    {
        //        GI_Cars_Guard_Alarm user = MainService.Affairs_QueryByNo(txt_AlarmNo.Text);
        //        if (user != null && user.IntId > 0)
        //        {
        //            if (EventMainNow == CustomMainInsert)
        //            {
        //                e.Cancel = true;
        //                vhAlarmNo.Tag = "服务编号已存在";
        //            }
        //            if (EventMainNow == CustomMainUpdate)
        //            {
        //                if (user.IntId != SelectMainEntity.IntId)
        //                {
        //                    e.Cancel = true;
        //                    vhAlarmNo.Tag = "服务编号已存在";
        //                }
        //            }
        //        }
        //    }
        //}

        /// <summary>
        /// 画面停用事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GI_Cars_Guard_Alarm_Form_Deactivate(object sender, EventArgs e)
        {
            SetVHEnable(false);
        }

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CM_Cars_Guard_Alarm_Form_Load(object sender, EventArgs e)
        {

        }
        #endregion

        #region 构造方法
        public GI_Cars_Guard_Alarm_Form()
        {
            InitializeComponent();
        }
        #endregion



    }
}

  
        


    


