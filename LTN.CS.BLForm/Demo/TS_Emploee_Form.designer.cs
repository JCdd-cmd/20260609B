using LTN.CS.Base.Helper;

namespace LTN.CS.BLForm.Demo
{
    partial class TS_Employee_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TS_Employee_Form));
            this.dlc_main = new DevExpress.XtraDataLayout.DataLayoutControl();
            this.gButtonEdit1 = new LTN.CS.BaseCustomUI.Comm.GButtonEdit();
            this.customerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txt_ISFORBID = new DevExpress.XtraEditors.CheckEdit();
            this.mme_Exprience = new DevExpress.XtraEditors.MemoEdit();
            this.txt_Address = new DevExpress.XtraEditors.TextEdit();
            this.txt_Wechart = new DevExpress.XtraEditors.TextEdit();
            this.txt_Phone = new DevExpress.XtraEditors.TextEdit();
            this.lue_Enducation = new DevExpress.XtraEditors.LookUpEdit();
            this.enumberEntityBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.det_Birth = new DevExpress.XtraEditors.DateEdit();
            this.rgp_Gender = new DevExpress.XtraEditors.RadioGroup();
            this.txt_Name = new DevExpress.XtraEditors.TextEdit();
            this.txt_EmpNO = new DevExpress.XtraEditors.TextEdit();
            this.txt_Work = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.Dic_IntId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Dic_DicDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.工号 = new DevExpress.XtraLayout.LayoutControlItem();
            this.姓名 = new DevExpress.XtraLayout.LayoutControlItem();
            this.工作学习经历 = new DevExpress.XtraLayout.LayoutControlItem();
            this.出生年月 = new DevExpress.XtraLayout.LayoutControlItem();
            this.移动电话 = new DevExpress.XtraLayout.LayoutControlItem();
            this.微信号 = new DevExpress.XtraLayout.LayoutControlItem();
            this.工作单位 = new DevExpress.XtraLayout.LayoutControlItem();
            this.家庭住址 = new DevExpress.XtraLayout.LayoutControlItem();
            this.教育程度 = new DevExpress.XtraLayout.LayoutControlItem();
            this.性别 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.字典测试 = new DevExpress.XtraLayout.LayoutControlItem();
            this.gcl_center = new DevExpress.XtraGrid.GridControl();
            this.gvw_main = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.adornerUIManager = new DevExpress.Utils.VisualEffects.AdornerUIManager(this.components);
            this.gud_Main = new DevExpress.Utils.VisualEffects.Guide();
            this.bdg_Main = new DevExpress.Utils.VisualEffects.Badge();
            this.vhEmpNO = new DevExpress.Utils.VisualEffects.ValidationHint();
            this.vhPhoneNo = new DevExpress.Utils.VisualEffects.ValidationHint();
            this.vhEmpName = new DevExpress.Utils.VisualEffects.ValidationHint();
            this.pcl_Main = new DevExpress.XtraEditors.PanelControl();
            this.gToolStrip1 = new LTN.CS.Base.Helper.GToolStrip();
            this.btn_add = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_update = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_confirm = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_cancel = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_delete = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_isForbid = new LTN.CS.Base.Helper.GToolStripButton();
            this.btn_refresh = new LTN.CS.Base.Helper.GToolStripButton();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            ((System.ComponentModel.ISupportInitialize)(this.dlc_main)).BeginInit();
            this.dlc_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gButtonEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ISFORBID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mme_Exprience.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Address.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Wechart.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Phone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lue_Enducation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enumberEntityBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.det_Birth.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.det_Birth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgp_Gender.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Name.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpNO.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Work.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.工号)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.姓名)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.工作学习经历)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.出生年月)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.移动电话)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.微信号)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.工作单位)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.家庭住址)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.教育程度)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.性别)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.字典测试)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcl_center)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvw_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.adornerUIManager)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcl_Main)).BeginInit();
            this.pcl_Main.SuspendLayout();
            this.gToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dlc_main
            // 
            this.dlc_main.Controls.Add(this.gButtonEdit1);
            this.dlc_main.Controls.Add(this.txt_ISFORBID);
            this.dlc_main.Controls.Add(this.mme_Exprience);
            this.dlc_main.Controls.Add(this.txt_Address);
            this.dlc_main.Controls.Add(this.txt_Wechart);
            this.dlc_main.Controls.Add(this.txt_Phone);
            this.dlc_main.Controls.Add(this.lue_Enducation);
            this.dlc_main.Controls.Add(this.det_Birth);
            this.dlc_main.Controls.Add(this.rgp_Gender);
            this.dlc_main.Controls.Add(this.txt_Name);
            this.dlc_main.Controls.Add(this.txt_EmpNO);
            this.dlc_main.Controls.Add(this.txt_Work);
            this.dlc_main.DataSource = this.customerBindingSource;
            this.dlc_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dlc_main.Location = new System.Drawing.Point(2, 2);
            this.dlc_main.Name = "dlc_main";
            this.dlc_main.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(509, 309, 283, 400);
            this.dlc_main.Root = this.layoutControlGroup1;
            this.dlc_main.Size = new System.Drawing.Size(857, 213);
            this.dlc_main.TabIndex = 0;
            this.dlc_main.Text = "dataLayoutControl1";
            // 
            // gButtonEdit1
            // 
            this.gButtonEdit1.DataBindings.Add(new System.Windows.Forms.Binding("Dictionary_Detail", this.customerBindingSource, "DictionaryTest", true));
            this.gButtonEdit1.DicKey = "WorkDept";
            this.gButtonEdit1.Location = new System.Drawing.Point(711, 65);
            this.gButtonEdit1.MainService = null;
            this.gButtonEdit1.Name = "gButtonEdit1";
            this.gButtonEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search)});
            this.gButtonEdit1.Size = new System.Drawing.Size(124, 20);
            this.gButtonEdit1.StyleController = this.dlc_main;
            this.gButtonEdit1.TabIndex = 24;
            // 
            // customerBindingSource
            // 
            this.customerBindingSource.DataSource = typeof(LTN.CS.BLEntities.Demo.TS_Employee);
            // 
            // txt_ISFORBID
            // 
            this.txt_ISFORBID.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "DataFlag", true));
            this.txt_ISFORBID.Location = new System.Drawing.Point(636, 41);
            this.txt_ISFORBID.Name = "txt_ISFORBID";
            this.txt_ISFORBID.Properties.Caption = "是否启用";
            this.txt_ISFORBID.Size = new System.Drawing.Size(199, 19);
            this.txt_ISFORBID.StyleController = this.dlc_main;
            this.txt_ISFORBID.TabIndex = 23;
            // 
            // mme_Exprience
            // 
            this.mme_Exprience.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "Experience", true));
            this.mme_Exprience.Location = new System.Drawing.Point(87, 89);
            this.mme_Exprience.Name = "mme_Exprience";
            this.mme_Exprience.Size = new System.Drawing.Size(758, 112);
            this.mme_Exprience.StyleController = this.dlc_main;
            this.mme_Exprience.TabIndex = 22;
            // 
            // txt_Address
            // 
            this.txt_Address.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "Address", true));
            this.txt_Address.Location = new System.Drawing.Point(454, 65);
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new System.Drawing.Size(178, 20);
            this.txt_Address.StyleController = this.dlc_main;
            this.txt_Address.TabIndex = 21;
            // 
            // txt_Wechart
            // 
            this.txt_Wechart.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "WeChart", true));
            this.txt_Wechart.Location = new System.Drawing.Point(454, 41);
            this.txt_Wechart.Name = "txt_Wechart";
            this.txt_Wechart.Size = new System.Drawing.Size(178, 20);
            this.txt_Wechart.StyleController = this.dlc_main;
            this.txt_Wechart.TabIndex = 19;
            // 
            // txt_Phone
            // 
            this.txt_Phone.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "PhoneNo", true));
            this.txt_Phone.Location = new System.Drawing.Point(252, 41);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.Size = new System.Drawing.Size(123, 20);
            this.txt_Phone.StyleController = this.dlc_main;
            this.txt_Phone.TabIndex = 18;
            // 
            // lue_Enducation
            // 
            this.lue_Enducation.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "Education.IntValue", true));
            this.lue_Enducation.Location = new System.Drawing.Point(454, 12);
            this.lue_Enducation.Name = "lue_Enducation";
            this.lue_Enducation.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lue_Enducation.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Desction", 25, "学历")});
            this.lue_Enducation.Properties.DataSource = this.enumberEntityBindingSource;
            this.lue_Enducation.Properties.DisplayMember = "Desction";
            this.lue_Enducation.Properties.NullText = "";
            this.lue_Enducation.Properties.ValueMember = "EnumValue";
            this.lue_Enducation.Size = new System.Drawing.Size(178, 20);
            this.lue_Enducation.StyleController = this.dlc_main;
            this.lue_Enducation.TabIndex = 20;
            // 
            // enumberEntityBindingSource
            // 
            this.enumberEntityBindingSource.DataSource = typeof(LTN.CS.Core.Common.EnumberEntity);
            // 
            // det_Birth
            // 
            this.det_Birth.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "Birthday", true));
            this.det_Birth.EditValue = null;
            this.det_Birth.Location = new System.Drawing.Point(87, 41);
            this.det_Birth.Name = "det_Birth";
            this.det_Birth.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.det_Birth.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.det_Birth.Properties.Mask.EditMask = "";
            this.det_Birth.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.det_Birth.Size = new System.Drawing.Size(86, 20);
            this.det_Birth.StyleController = this.dlc_main;
            this.det_Birth.TabIndex = 16;
            // 
            // rgp_Gender
            // 
            this.rgp_Gender.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "Gender.IntValue", true));
            this.rgp_Gender.Location = new System.Drawing.Point(711, 12);
            this.rgp_Gender.Name = "rgp_Gender";
            this.rgp_Gender.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "男"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "女")});
            this.rgp_Gender.Size = new System.Drawing.Size(124, 25);
            this.rgp_Gender.StyleController = this.dlc_main;
            this.rgp_Gender.TabIndex = 13;
            // 
            // txt_Name
            // 
            this.txt_Name.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "EmpName", true));
            this.txt_Name.Location = new System.Drawing.Point(252, 12);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(123, 20);
            this.txt_Name.StyleController = this.dlc_main;
            this.txt_Name.TabIndex = 15;
            // 
            // txt_EmpNO
            // 
            this.txt_EmpNO.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "EmpNo", true));
            this.txt_EmpNO.Location = new System.Drawing.Point(87, 12);
            this.txt_EmpNO.Name = "txt_EmpNO";
            this.txt_EmpNO.Size = new System.Drawing.Size(86, 20);
            this.txt_EmpNO.StyleController = this.dlc_main;
            this.txt_EmpNO.TabIndex = 14;
            // 
            // txt_Work
            // 
            this.txt_Work.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", this.customerBindingSource, "WorkUnitId", true));
            this.txt_Work.Location = new System.Drawing.Point(87, 65);
            this.txt_Work.Name = "txt_Work";
            this.txt_Work.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txt_Work.Properties.DisplayMember = "DicDesc";
            this.txt_Work.Properties.NullText = "";
            this.txt_Work.Properties.ValueMember = "IntId";
            this.txt_Work.Properties.View = this.searchLookUpEdit1View;
            this.txt_Work.Size = new System.Drawing.Size(288, 20);
            this.txt_Work.StyleController = this.dlc_main;
            this.txt_Work.TabIndex = 17;
            this.txt_Work.ToolTip = "请选择";
            // 
            // searchLookUpEdit1View
            // 
            this.searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Dic_IntId,
            this.Dic_DicDesc});
            this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
            this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // Dic_IntId
            // 
            this.Dic_IntId.Caption = "ID";
            this.Dic_IntId.FieldName = "IntId";
            this.Dic_IntId.Name = "Dic_IntId";
            this.Dic_IntId.Visible = true;
            this.Dic_IntId.VisibleIndex = 0;
            this.Dic_IntId.Width = 132;
            // 
            // Dic_DicDesc
            // 
            this.Dic_DicDesc.Caption = "工作地点";
            this.Dic_DicDesc.FieldName = "DicDesc";
            this.Dic_DicDesc.Name = "Dic_DicDesc";
            this.Dic_DicDesc.Visible = true;
            this.Dic_DicDesc.VisibleIndex = 1;
            this.Dic_DicDesc.Width = 564;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem1,
            this.工号,
            this.姓名,
            this.工作学习经历,
            this.出生年月,
            this.移动电话,
            this.微信号,
            this.工作单位,
            this.家庭住址,
            this.教育程度,
            this.性别,
            this.layoutControlItem1,
            this.字典测试});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(857, 213);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(827, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(10, 77);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // 工号
            // 
            this.工号.Control = this.txt_EmpNO;
            this.工号.Location = new System.Drawing.Point(0, 0);
            this.工号.Name = "工号";
            this.工号.Size = new System.Drawing.Size(165, 29);
            this.工号.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 姓名
            // 
            this.姓名.Control = this.txt_Name;
            this.姓名.Location = new System.Drawing.Point(165, 0);
            this.姓名.Name = "姓名";
            this.姓名.Size = new System.Drawing.Size(202, 29);
            this.姓名.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 工作学习经历
            // 
            this.工作学习经历.Control = this.mme_Exprience;
            this.工作学习经历.Location = new System.Drawing.Point(0, 77);
            this.工作学习经历.Name = "工作学习经历";
            this.工作学习经历.Size = new System.Drawing.Size(837, 116);
            this.工作学习经历.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 出生年月
            // 
            this.出生年月.Control = this.det_Birth;
            this.出生年月.Location = new System.Drawing.Point(0, 29);
            this.出生年月.Name = "出生年月";
            this.出生年月.Size = new System.Drawing.Size(165, 24);
            this.出生年月.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 移动电话
            // 
            this.移动电话.Control = this.txt_Phone;
            this.移动电话.Location = new System.Drawing.Point(165, 29);
            this.移动电话.Name = "移动电话";
            this.移动电话.Size = new System.Drawing.Size(202, 24);
            this.移动电话.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 微信号
            // 
            this.微信号.Control = this.txt_Wechart;
            this.微信号.Location = new System.Drawing.Point(367, 29);
            this.微信号.Name = "微信号";
            this.微信号.Size = new System.Drawing.Size(257, 24);
            this.微信号.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 工作单位
            // 
            this.工作单位.Control = this.txt_Work;
            this.工作单位.Location = new System.Drawing.Point(0, 53);
            this.工作单位.Name = "工作单位";
            this.工作单位.Size = new System.Drawing.Size(367, 24);
            this.工作单位.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 家庭住址
            // 
            this.家庭住址.Control = this.txt_Address;
            this.家庭住址.Location = new System.Drawing.Point(367, 53);
            this.家庭住址.Name = "家庭住址";
            this.家庭住址.Size = new System.Drawing.Size(257, 24);
            this.家庭住址.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 教育程度
            // 
            this.教育程度.Control = this.lue_Enducation;
            this.教育程度.Location = new System.Drawing.Point(367, 0);
            this.教育程度.Name = "教育程度";
            this.教育程度.Size = new System.Drawing.Size(257, 29);
            this.教育程度.TextSize = new System.Drawing.Size(72, 14);
            // 
            // 性别
            // 
            this.性别.Control = this.rgp_Gender;
            this.性别.Location = new System.Drawing.Point(624, 0);
            this.性别.Name = "性别";
            this.性别.Size = new System.Drawing.Size(203, 29);
            this.性别.TextSize = new System.Drawing.Size(72, 14);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txt_ISFORBID;
            this.layoutControlItem1.Location = new System.Drawing.Point(624, 29);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(203, 24);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // 字典测试
            // 
            this.字典测试.Control = this.gButtonEdit1;
            this.字典测试.Location = new System.Drawing.Point(624, 53);
            this.字典测试.Name = "字典测试";
            this.字典测试.Size = new System.Drawing.Size(203, 24);
            this.字典测试.TextSize = new System.Drawing.Size(72, 14);
            // 
            // gcl_center
            // 
            this.gcl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcl_center.Location = new System.Drawing.Point(0, 242);
            this.gcl_center.MainView = this.gvw_main;
            this.gcl_center.Name = "gcl_center";
            this.gcl_center.Size = new System.Drawing.Size(861, 202);
            this.gcl_center.TabIndex = 14;
            this.gcl_center.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvw_main});
            // 
            // gvw_main
            // 
            this.gvw_main.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn17,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12,
            this.gridColumn14,
            this.gridColumn13,
            this.gridColumn15,
            this.gridColumn16});
            this.gvw_main.GridControl = this.gcl_center;
            this.gvw_main.Name = "gvw_main";
            this.gvw_main.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.gvw_main.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.gvw_main.OptionsBehavior.Editable = false;
            this.gvw_main.OptionsView.ColumnAutoWidth = false;
            this.gvw_main.OptionsView.ShowGroupPanel = false;
            this.gvw_main.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvw_main_FocusedRowChanged);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "主键";
            this.gridColumn1.FieldName = "IntId";
            this.gridColumn1.Name = "gridColumn1";
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "工号";
            this.gridColumn2.FieldName = "EmpNo";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "姓名";
            this.gridColumn3.FieldName = "EmpName";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "性别";
            this.gridColumn4.FieldName = "Gender.StrValue";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 2;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "生日";
            this.gridColumn5.DisplayFormat.FormatString = "D";
            this.gridColumn5.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn5.FieldName = "Birthday";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 4;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "学历";
            this.gridColumn6.FieldName = "Education.StrValue";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 5;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "联系电话";
            this.gridColumn7.FieldName = "PhoneNo";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 6;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "微信号";
            this.gridColumn8.FieldName = "WeChart";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 7;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "工作单位";
            this.gridColumn9.FieldName = "WorkUnit";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 8;
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "字典测试";
            this.gridColumn17.FieldName = "DictionaryTest.StrDicFieldA";
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.Visible = true;
            this.gridColumn17.VisibleIndex = 9;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "家庭住址";
            this.gridColumn10.FieldName = "Address";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 10;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "工作学习经历";
            this.gridColumn11.FieldName = "Experience";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 11;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "新增人员";
            this.gridColumn12.FieldName = "CreateUser.UserNickName";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 12;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "新增时间";
            this.gridColumn14.DisplayFormat.FormatString = "G";
            this.gridColumn14.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn14.FieldName = "CreateTime";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 13;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "修改人员";
            this.gridColumn13.FieldName = "UpdateUser.UserNickName";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 14;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "修改时间";
            this.gridColumn15.DisplayFormat.FormatString = "G";
            this.gridColumn15.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn15.FieldName = "UpdateTime";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 15;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "是否启用";
            this.gridColumn16.FieldName = "DataFlag";
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 3;
            // 
            // adornerUIManager
            // 
            this.adornerUIManager.Elements.Add(this.gud_Main);
            this.adornerUIManager.Elements.Add(this.bdg_Main);
            this.adornerUIManager.Elements.Add(this.vhEmpNO);
            this.adornerUIManager.Elements.Add(this.vhPhoneNo);
            this.adornerUIManager.Elements.Add(this.vhEmpName);
            this.adornerUIManager.Owner = this.dlc_main;
            this.adornerUIManager.ValidationHintAppearances.IndeterminateState.Font = new System.Drawing.Font("Tahoma", 10F);
            this.adornerUIManager.ValidationHintAppearances.IndeterminateState.Options.UseFont = true;
            this.adornerUIManager.ValidationHintAppearances.InvalidState.Font = new System.Drawing.Font("Tahoma", 10F);
            this.adornerUIManager.ValidationHintAppearances.InvalidState.Options.UseFont = true;
            this.adornerUIManager.ValidationHintAppearances.ValidState.Font = new System.Drawing.Font("Tahoma", 10F);
            this.adornerUIManager.ValidationHintAppearances.ValidState.Options.UseFont = true;
            // 
            // bdg_Main
            // 
            this.bdg_Main.Properties.Location = System.Drawing.ContentAlignment.TopRight;
            this.bdg_Main.Properties.Offset = new System.Drawing.Point(-60, 14);
            this.bdg_Main.Properties.Text = "操作说明";
            this.bdg_Main.Properties.TextMargin = new System.Windows.Forms.Padding(5);
            // 
            // vhEmpNO
            // 
            this.vhEmpNO.TargetElement = this.txt_EmpNO;
            // 
            // vhPhoneNo
            // 
            this.vhPhoneNo.TargetElement = this.txt_Phone;
            // 
            // vhEmpName
            // 
            this.vhEmpName.TargetElement = this.txt_Name;
            // 
            // pcl_Main
            // 
            this.pcl_Main.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pcl_Main.Appearance.Options.UseBackColor = true;
            this.pcl_Main.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.pcl_Main.Controls.Add(this.dlc_main);
            this.pcl_Main.Dock = System.Windows.Forms.DockStyle.Top;
            this.pcl_Main.Location = new System.Drawing.Point(0, 0);
            this.pcl_Main.Margin = new System.Windows.Forms.Padding(0);
            this.pcl_Main.Name = "pcl_Main";
            this.pcl_Main.Size = new System.Drawing.Size(861, 217);
            this.pcl_Main.TabIndex = 15;
            // 
            // gToolStrip1
            // 
            this.gToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.gToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btn_add,
            this.btn_update,
            this.btn_confirm,
            this.btn_cancel,
            this.btn_delete,
            this.btn_isForbid,
            this.btn_refresh});
            this.gToolStrip1.Location = new System.Drawing.Point(0, 217);
            this.gToolStrip1.Name = "gToolStrip1";
            this.gToolStrip1.Size = new System.Drawing.Size(861, 25);
            this.gToolStrip1.TabIndex = 16;
            this.gToolStrip1.Text = "gToolStrip1";
            // 
            // btn_add
            // 
            this.btn_add.Image = ((System.Drawing.Image)(resources.GetObject("btn_add.Image")));
            this.btn_add.ImageIndex = 1;
            this.btn_add.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(52, 22);
            this.btn_add.Text = "新增";
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_update
            // 
            this.btn_update.Image = ((System.Drawing.Image)(resources.GetObject("btn_update.Image")));
            this.btn_update.ImageIndex = 2;
            this.btn_update.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(52, 22);
            this.btn_update.Text = "修改";
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_confirm
            // 
            this.btn_confirm.Image = ((System.Drawing.Image)(resources.GetObject("btn_confirm.Image")));
            this.btn_confirm.ImageIndex = 4;
            this.btn_confirm.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_confirm.Name = "btn_confirm";
            this.btn_confirm.Size = new System.Drawing.Size(52, 22);
            this.btn_confirm.Text = "确认";
            // 
            // btn_cancel
            // 
            this.btn_cancel.Image = ((System.Drawing.Image)(resources.GetObject("btn_cancel.Image")));
            this.btn_cancel.ImageIndex = 5;
            this.btn_cancel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(52, 22);
            this.btn_cancel.Text = "取消";
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete.Image")));
            this.btn_delete.ImageIndex = 3;
            this.btn_delete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(52, 22);
            this.btn_delete.Text = "删除";
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_isForbid
            // 
            this.btn_isForbid.Image = ((System.Drawing.Image)(resources.GetObject("btn_isForbid.Image")));
            this.btn_isForbid.ImageIndex = 6;
            this.btn_isForbid.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_isForbid.Name = "btn_isForbid";
            this.btn_isForbid.Size = new System.Drawing.Size(52, 22);
            this.btn_isForbid.Text = "禁用";
            this.btn_isForbid.Click += new System.EventHandler(this.btn_ISFORBID_Click);
            // 
            // btn_refresh
            // 
            this.btn_refresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_refresh.Image")));
            this.btn_refresh.ImageIndex = 0;
            this.btn_refresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_refresh.Name = "btn_refresh";
            this.btn_refresh.Size = new System.Drawing.Size(52, 22);
            this.btn_refresh.Text = "查询";
            this.btn_refresh.Click += new System.EventHandler(this.btn_refresh_Click);
            // 
            // directorySearcher1
            // 
            this.directorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01");
            // 
            // TS_Employee_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 444);
            this.Controls.Add(this.gcl_center);
            this.Controls.Add(this.gToolStrip1);
            this.Controls.Add(this.pcl_Main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TS_Employee_Form";
            this.Text = "员工信息";
            this.Deactivate += new System.EventHandler(this.TS_Employee_Form_Deactivate);
            this.Shown += new System.EventHandler(this.TS_Employee_Form_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dlc_main)).EndInit();
            this.dlc_main.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gButtonEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ISFORBID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mme_Exprience.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Address.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Wechart.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Phone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lue_Enducation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enumberEntityBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.det_Birth.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.det_Birth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgp_Gender.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Name.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpNO.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_Work.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.工号)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.姓名)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.工作学习经历)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.出生年月)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.移动电话)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.微信号)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.工作单位)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.家庭住址)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.教育程度)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.性别)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.字典测试)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcl_center)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvw_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.adornerUIManager)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcl_Main)).EndInit();
            this.pcl_Main.ResumeLayout(false);
            this.gToolStrip1.ResumeLayout(false);
            this.gToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.PanelControl pcl_Main;
        private DevExpress.XtraDataLayout.DataLayoutControl dlc_main;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraEditors.TextEdit txt_EmpNO;
        private DevExpress.XtraLayout.LayoutControlItem 工号;
        private DevExpress.XtraEditors.TextEdit txt_Name;
        private DevExpress.XtraLayout.LayoutControlItem 姓名;
        private DevExpress.XtraEditors.RadioGroup rgp_Gender;
        private DevExpress.XtraLayout.LayoutControlItem 性别;
        private DevExpress.XtraEditors.DateEdit det_Birth;
        private DevExpress.XtraLayout.LayoutControlItem 出生年月;
        private DevExpress.XtraEditors.LookUpEdit lue_Enducation;
        private DevExpress.XtraLayout.LayoutControlItem 教育程度;
        private DevExpress.XtraEditors.TextEdit txt_Phone;
        private DevExpress.XtraLayout.LayoutControlItem 移动电话;
        private DevExpress.XtraEditors.TextEdit txt_Wechart;
        private DevExpress.XtraLayout.LayoutControlItem 微信号;
        private DevExpress.XtraLayout.LayoutControlItem 工作单位;
        private DevExpress.XtraEditors.TextEdit txt_Address;
        private DevExpress.XtraLayout.LayoutControlItem 家庭住址;
        private DevExpress.XtraEditors.MemoEdit mme_Exprience;
        private DevExpress.XtraLayout.LayoutControlItem 工作学习经历;
        private DevExpress.XtraGrid.GridControl gcl_center;
        private DevExpress.XtraGrid.Views.Grid.GridView gvw_main;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private System.Windows.Forms.BindingSource customerBindingSource;
        private DevExpress.Utils.VisualEffects.AdornerUIManager adornerUIManager;
        private DevExpress.Utils.VisualEffects.ValidationHint vhEmpNO;
        private DevExpress.Utils.VisualEffects.ValidationHint vhPhoneNo;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraEditors.SearchLookUpEdit txt_Work;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn Dic_IntId;
        private DevExpress.XtraGrid.Columns.GridColumn Dic_DicDesc;
        private DevExpress.Utils.VisualEffects.Badge bdg_Main;
        private DevExpress.Utils.VisualEffects.Guide gud_Main;
        private DevExpress.Utils.VisualEffects.ValidationHint vhEmpName;
        private GToolStrip gToolStrip1;
        private GToolStripButton btn_add;
        private GToolStripButton btn_update;
        private GToolStripButton btn_confirm;
        private GToolStripButton btn_cancel;
        private GToolStripButton btn_delete;
        private GToolStripButton btn_isForbid;
        private GToolStripButton btn_refresh;
        private DevExpress.XtraEditors.CheckEdit txt_ISFORBID;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private System.Windows.Forms.BindingSource enumberEntityBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private BaseCustomUI.Comm.GButtonEdit gButtonEdit1;
        private DevExpress.XtraLayout.LayoutControlItem 字典测试;
        private System.DirectoryServices.DirectorySearcher directorySearcher1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
    }
}