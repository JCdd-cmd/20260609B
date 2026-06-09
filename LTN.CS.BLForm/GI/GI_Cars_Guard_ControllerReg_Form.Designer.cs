namespace LTN.CS.BLForm.GI
{
    partial class GI_Cars_Guard_ControllerReg_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GI_Cars_Guard_ControllerReg_Form));
            this.gToolStrip1 = new LTN.CS.Base.Helper.GToolStrip();
            this.gToolStripButton5 = new LTN.CS.Base.Helper.GToolStripButton();
            this.gToolStripButton1 = new LTN.CS.Base.Helper.GToolStripButton();
            this.gToolStripButton2 = new LTN.CS.Base.Helper.GToolStripButton();
            this.gToolStripButton3 = new LTN.CS.Base.Helper.GToolStripButton();
            this.gToolStripButton4 = new LTN.CS.Base.Helper.GToolStripButton();
            this.gcl_main = new DevExpress.XtraGrid.GridControl();
            this.gvw_main = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcl_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvw_main)).BeginInit();
            this.SuspendLayout();
            // 
            // gToolStrip1
            // 
            this.gToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.gToolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.gToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gToolStripButton5,
            this.gToolStripButton1,
            this.gToolStripButton2,
            this.gToolStripButton3,
            this.gToolStripButton4});
            this.gToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.gToolStrip1.Name = "gToolStrip1";
            this.gToolStrip1.Size = new System.Drawing.Size(1199, 27);
            this.gToolStrip1.TabIndex = 4;
            this.gToolStrip1.Text = "gToolStrip1";
            // 
            // gToolStripButton5
            // 
            this.gToolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("gToolStripButton5.Image")));
            this.gToolStripButton5.ImageIndex = 9;
            this.gToolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.gToolStripButton5.Name = "gToolStripButton5";
            this.gToolStripButton5.Size = new System.Drawing.Size(183, 24);
            this.gToolStripButton5.Text = "下发车牌识别是否放行";
            this.gToolStripButton5.Click += new System.EventHandler(this.gToolStripButton5_Click);
            // 
            // gToolStripButton1
            // 
            this.gToolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("gToolStripButton1.Image")));
            this.gToolStripButton1.ImageIndex = 0;
            this.gToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.gToolStripButton1.Name = "gToolStripButton1";
            this.gToolStripButton1.Size = new System.Drawing.Size(63, 24);
            this.gToolStripButton1.Text = "查询";
            // 
            // gToolStripButton2
            // 
            this.gToolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("gToolStripButton2.Image")));
            this.gToolStripButton2.ImageIndex = 8;
            this.gToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.gToolStripButton2.Name = "gToolStripButton2";
            this.gToolStripButton2.Size = new System.Drawing.Size(123, 24);
            this.gToolStripButton2.Text = "下发控制器ID";
            this.gToolStripButton2.Click += new System.EventHandler(this.gToolStripButton2_Click);
            // 
            // gToolStripButton3
            // 
            this.gToolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("gToolStripButton3.Image")));
            this.gToolStripButton3.ImageIndex = 4;
            this.gToolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.gToolStripButton3.Name = "gToolStripButton3";
            this.gToolStripButton3.Size = new System.Drawing.Size(123, 24);
            this.gToolStripButton3.Text = "重置控制器ID";
            this.gToolStripButton3.Click += new System.EventHandler(this.gToolStripButton3_Click);
            // 
            // gToolStripButton4
            // 
            this.gToolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("gToolStripButton4.Image")));
            this.gToolStripButton4.ImageIndex = 9;
            this.gToolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.gToolStripButton4.Name = "gToolStripButton4";
            this.gToolStripButton4.Size = new System.Drawing.Size(123, 24);
            this.gToolStripButton4.Text = "下发控制逻辑";
            this.gToolStripButton4.Click += new System.EventHandler(this.gToolStripButton4_Click);
            // 
            // gcl_main
            // 
            this.gcl_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcl_main.Location = new System.Drawing.Point(0, 27);
            this.gcl_main.MainView = this.gvw_main;
            this.gcl_main.Name = "gcl_main";
            this.gcl_main.Size = new System.Drawing.Size(1199, 612);
            this.gcl_main.TabIndex = 7;
            this.gcl_main.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvw_main});
            // 
            // gvw_main
            // 
            this.gvw_main.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn6,
            this.gridColumn8,
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn7,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12});
            this.gvw_main.GridControl = this.gcl_main;
            this.gvw_main.Name = "gvw_main";
            this.gvw_main.OptionsView.ShowGroupPanel = false;
            this.gvw_main.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvw_main_FocusedRowChanged);
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "主键";
            this.gridColumn6.FieldName = "IntId";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.OptionsColumn.AllowEdit = false;
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 0;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "控制器ID";
            this.gridColumn8.FieldName = "ControllerId";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.OptionsColumn.AllowEdit = false;
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 1;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "控制器编号";
            this.gridColumn1.FieldName = "ControllerNo";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.AllowEdit = false;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "控制器名称";
            this.gridColumn2.FieldName = "ControllerName";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsColumn.AllowEdit = false;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 3;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "控制器描述";
            this.gridColumn3.FieldName = "ControllerDesc";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsColumn.AllowEdit = false;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 4;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "控制器下发状态";
            this.gridColumn4.FieldName = "NeedDown";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsColumn.AllowEdit = false;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 5;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "是否开启禁行时段";
            this.gridColumn5.FieldName = "UsedRestrictions";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.OptionsColumn.AllowEdit = false;
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 6;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "是否开启一进一出";
            this.gridColumn7.FieldName = "IsOneInOneOut";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.OptionsColumn.AllowEdit = false;
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 7;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "是否检查停留超时";
            this.gridColumn9.FieldName = "IsCheckStayTime";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.OptionsColumn.AllowEdit = false;
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 8;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "是否检查校验次数";
            this.gridColumn10.FieldName = "NeedCheckCount";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.OptionsColumn.AllowEdit = false;
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 9;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "控制器逻辑下发状态";
            this.gridColumn11.FieldName = "LogControllNeedDown";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.OptionsColumn.AllowEdit = false;
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 11;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "是否车牌识别放行";
            this.gridColumn12.FieldName = "IsCanAutoGo";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.OptionsColumn.AllowEdit = false;
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 10;
            // 
            // GI_Cars_Guard_ControllerReg_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 639);
            this.Controls.Add(this.gcl_main);
            this.Controls.Add(this.gToolStrip1);
            this.Name = "GI_Cars_Guard_ControllerReg_Form";
            this.Text = "上位机控制器管理";
            this.Load += new System.EventHandler(this.GI_Cars_Guard_ControllerReg_Form_Load);
            this.gToolStrip1.ResumeLayout(false);
            this.gToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcl_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvw_main)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Base.Helper.GToolStrip gToolStrip1;
        private Base.Helper.GToolStripButton gToolStripButton1;
        private Base.Helper.GToolStripButton gToolStripButton2;
        private Base.Helper.GToolStripButton gToolStripButton3;
        private Base.Helper.GToolStripButton gToolStripButton4;
        private Base.Helper.GToolStripButton gToolStripButton5;
        private DevExpress.XtraGrid.GridControl gcl_main;
        private DevExpress.XtraGrid.Views.Grid.GridView gvw_main;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
    }
}