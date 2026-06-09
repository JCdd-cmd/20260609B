using DevExpress.XtraEditors;
using LTN.CS.Base;
using LTN.CS.Base.Helper;
using LTN.CS.BLEntities.CR;
using LTN.CS.BLService.CR.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLForm.CR
{
    public partial class CR_Cars_Result_Form : CoreForm
    {
        #region 实例变量
        private CR_Cars_Result SelectMainEntity { get; set; }
        /// <summary>
        /// 当前执行事件
        /// </summary>
        private EventHandler EventMainNow;

        /// <summary>
        /// 当前选中实体ID
        /// </summary>
        private int SelectMainId { get; set; }
        /// <summary>
        /// 当前选中行号
        /// </summary>
        private int SelectMainRowNum { get; set; }
        /// <summary>
        /// 是否需要切换当前选中数据
        /// </summary>
        private bool QueryMain { get; set; }

        public Hashtable hashtable { get; set; }

        /// <summary>
        /// 进阶查询画面ID
        /// </summary>
        public override string ReQueryUIID
        {
            get
            {
                return "CR_Cars_Result_Form_ReUI";
            }
        }
        #endregion

        #region 注入变量
        /// <summary>
        /// 主业务服务
        /// </summary>
        private ICR_Cars_ResultService MainService { get; set; }
        #endregion

        #region 构造函数
        public CR_Cars_Result_Form()
        {
            InitializeComponent();
        }
        #endregion

        #region 自定义方法
        /// <summary>
        /// 设定Grid数据
        /// </summary>
        private void SetMainGridData(bool isFirst)
        {
            WaitCallback wc = (o) =>
            {
                Action ac = () =>
                {
                    int selectMainIdOld = SelectMainId;
                    QueryMain = false;
                    setHashtable();
                    if (hashtable != null && hashtable.Count > 0 )
                    {
                        gcl_center.DataSource = MainService.Affair_QueryByForList(hashtable);
                    }
                    else
                    {
                        var rs = MainService.Affairs_QueryForList<CR_Cars_Result>(null);
                        gcl_center.DataSource = rs;
                    }
                    //gvw_main.BestFitColumns(); //注释影响效率卡顿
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
                    CR_Cars_Result user = gvw_main.GetRow(i) as CR_Cars_Result;
                    if (user.IntId == SelectMainId)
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
                btn_refresh.Enabled = true;
            }
            else
            {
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
            SelectMainEntity = (bindingSource == null ? null : bindingSource.Current) as CR_Cars_Result;
            return rs;
        }

        /// <summary>
        /// 更新画面值
        /// </summary>
        private void SetMainEditer(CR_Cars_Result selectMainEntity)
        {
            if (selectMainEntity != null)
            {
                cRCarsResultBindingSource.DataSource = selectMainEntity;
                dlc_main.ValidateChildren();  //数据验证

                IList<CR_Cars_Result> lists = MainService.Affairs_Querypicture(selectMainEntity.IntId);
                CR_Cars_Result carSmallImg = lists[0];
                byte[] bytePic = carSmallImg.CarSmallImg;
                if (bytePic != null)
                {
                    MemoryStream stm = new MemoryStream(bytePic);
                    p_picBox.Image = Image.FromStream(stm);

                    p_picBox.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                else
                {
                    p_picBox.Image = null;
                    p_picBox.Refresh();
                }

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
            //dlc_main.CausesValidation = true;
            //dlc_main.AutoValidate = AutoValidate.EnableAllowFocusChange;
            CR_Cars_Result selectMainEntityTemp = new CR_Cars_Result();
            selectMainEntityTemp = new CR_Cars_Result()
            {
                CreateUser = MySessionHelper.LogUser,
                UpdateUser = MySessionHelper.LogUser,
                DataFlag = true,
            };
            cRCarsResultBindingSource.DataSource = selectMainEntityTemp;
            p_picBox.Image = null;
            p_picBox.Refresh();
        }

        public void setHashtable()
        {
            hashtable = new Hashtable();
            if (!string.IsNullOrEmpty(txt_ChannelName.Text))
            {
                hashtable["ChannelName"] = txt_ChannelName.Text.Trim();
            }
            if (!string.IsNullOrEmpty(txt_CarNo.Text))
            {
                hashtable["CarPlateNo"] = txt_CarNo.Text.Trim();
            }
            if (!string.IsNullOrEmpty(txt_RecogniseIP.Text))
            {
                hashtable["RecogniseIP"] = txt_RecogniseIP.Text.Trim();
            }
            if (!string.IsNullOrEmpty(date_StartTime.Text))
            {
                hashtable["ApplayDate"] = date_StartTime.Text.Trim();
            }
            if (!string.IsNullOrEmpty(date_EndTime.Text))
            {
                hashtable["ApplayDate2"] = date_EndTime.Text.Trim();
            }
        }

        #endregion

        #region 控件事件
        /// <summary>
        /// 焦点行切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (QueryMain && EventMainNow == null)
            {
                var entity = gvw_main.GetFocusedRow() as CR_Cars_Result;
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
                SetMainButtonEnabled(true);
            }
        }

        /// <summary>
        /// 刷新按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_refresh_Click(object sender, EventArgs e)
        {
            SetMainGridData(false);
        }

        /// <summary>
        /// 画面加载完成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CR_Cars_Result_Form_Shown(object sender, EventArgs e)
        {
            InitView(gvw_main);
            SetVHEnable(EventMainNow != null);
            SetMainGridData(true); //查询Grid控件的数据
            SetMainButtonEnabled(true);  //按钮区初始化
        }

        /// <summary>
        /// 画面停用事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CR_Cars_Result_Form_Deactivate(object sender, EventArgs e)
        {
            SetVHEnable(false);
        }

        private void CR_Cars_Result_Form_Load(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
