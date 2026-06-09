using Common.Logging;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using LTN.CS.Base.CustomUI;
using System;
using System.Windows.Forms;

namespace LTN.CS.Base
{
    public partial class CoreForm : XtraForm
    {
        #region 实例变量
        /// <summary>
        /// 错误提示管理器
        /// </summary>
        public DXErrorProvider DxErrorProvider { get; set; }
        /// <summary>
        /// 进阶查询ID
        /// </summary>
        public virtual string ReQueryUIID { get { return "BaseUI_ReQuery"; } private set { } }

        /// <summary>
        /// 进阶查询自定义控件
        /// </summary>
        public BaseUI_ReQuery baseUI { get; set; }

        protected ILog logObj;
        #endregion

        #region 构造函数
        public CoreForm()
        {
            InitializeComponent();
            logObj = LogManager.GetLogger(this.GetType());
        }

        #endregion

        #region 自定义方法
        /// <summary>
        /// 初始化控件集合
        /// </summary>
        public virtual void InitControlCollection()
        {
        }



        /// <summary>
        /// 重新加载画面
        /// </summary>
        public void ReLoadForm()
        {
            OnLoad(null);
        }

        /// <summary>
        /// 打印预览
        /// </summary>
        public virtual void PrintTable()
        {
            Control.ControlCollection ccs = this.Controls;
            int n;
            if ((n = ccs.Count) > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Control ctl = ccs[i];
                    if (ctl is GridControl || ctl.GetType().IsSubclassOf(typeof(GridControl)))
                    {
                        GridControl gc = ctl as GridControl;
                        gc.ShowPrintPreview();
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 导出数据
        /// </summary>
        public virtual void ExportTable()
        {

        }


        /// <summary>
        /// 设定操作说明步骤
        /// </summary>
        /// <param name="index"></param>
        public virtual void SetLesson(int index)
        {

        }

        /// <summary>
        /// 结束操作
        /// </summary>
        public virtual void EndTutorial()
        {

        }

        /// <summary>
        /// 设定验证控件可视
        /// </summary>
        public virtual void SetVHEnable(bool enable)
        {

        }

        /// <summary>
        /// 增加行号
        /// </summary>
        /// <param name="view"></param>
        public void InitView(GridView view)
        {
            view.CustomDrawRowIndicator += gvw_main_CustomDrawRowIndicator;
            view.RowCountChanged += gvw_main_RowCountChanged;
        }
        #endregion

        #region 控件事件
        /// <summary>
        /// 画面关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CoreForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        /// <summary>
        /// 画面打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CoreForm_Shown(object sender, EventArgs e)
        {
            InitControlCollection();
        }


        /// <summary>
        /// 重置容器内所有控件数据绑定类型
        /// </summary>
        /// <param name="control"></param>
        protected void ReLoadDataBingsUpdateModeForContainer(Control control)
        {
            foreach (Control cl in control.Controls)
            {
                ReLoadDataBingsUpdateMode(cl);
            }
        }

        /// <summary>
        /// 重新修改自动更新模式
        /// </summary>
        /// <param name="control"></param>
        protected void ReLoadDataBingsUpdateMode(Control control)
        {
            foreach (Binding bd in control.DataBindings)
            {
                bd.DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
            }
        }

        /// <summary>
        /// 增加行号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator && e.RowHandle > -1)
            {

                e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gvw_main_RowCountChanged(object sender, EventArgs e)
        {
            if (sender is GridView)
            {
                GridView GridView = sender as GridView;
                if (GridView.RowCount > -2 && GridView.RowCount < 1000)
                {
                    GridView.IndicatorWidth = 35;
                }
                else if (GridView.RowCount < 10000)
                {
                    GridView.IndicatorWidth = 45;
                }
                else if (GridView.RowCount < 100000)
                {
                    GridView.IndicatorWidth = 50;
                }
                else if (GridView.RowCount < 1000000)
                {
                    GridView.IndicatorWidth = 60;
                }
            }
        }
        #endregion
    }
}