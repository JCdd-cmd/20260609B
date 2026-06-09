namespace LTN.CS.BLForm.Demo.ReQuery
{
    partial class TS_Emploee_Form_ReUI
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.txt_EmpName = new DevExpress.XtraEditors.TextEdit();
            this.txt_EmpNo = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.工号 = new DevExpress.XtraLayout.LayoutControlItem();
            this.姓名 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.工号)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.姓名)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.txt_EmpName);
            this.layoutControl1.Controls.Add(this.txt_EmpNo);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(509, 221, 450, 400);
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(283, 495);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // txt_EmpName
            // 
            this.txt_EmpName.Location = new System.Drawing.Point(39, 36);
            this.txt_EmpName.Name = "txt_EmpName";
            this.txt_EmpName.Size = new System.Drawing.Size(232, 20);
            this.txt_EmpName.StyleController = this.layoutControl1;
            this.txt_EmpName.TabIndex = 5;
            // 
            // txt_EmpNo
            // 
            this.txt_EmpNo.Location = new System.Drawing.Point(39, 12);
            this.txt_EmpNo.Name = "txt_EmpNo";
            this.txt_EmpNo.Size = new System.Drawing.Size(232, 20);
            this.txt_EmpNo.StyleController = this.layoutControl1;
            this.txt_EmpNo.TabIndex = 4;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem1,
            this.工号,
            this.姓名});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(283, 495);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 48);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(263, 427);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // 工号
            // 
            this.工号.Control = this.txt_EmpNo;
            this.工号.Location = new System.Drawing.Point(0, 0);
            this.工号.Name = "工号";
            this.工号.Size = new System.Drawing.Size(263, 24);
            this.工号.TextSize = new System.Drawing.Size(24, 14);
            // 
            // 姓名
            // 
            this.姓名.Control = this.txt_EmpName;
            this.姓名.Location = new System.Drawing.Point(0, 24);
            this.姓名.Name = "姓名";
            this.姓名.Size = new System.Drawing.Size(263, 24);
            this.姓名.TextSize = new System.Drawing.Size(24, 14);
            // 
            // TS_Emploee_New_ReUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl1);
            this.Name = "TS_Emploee_New_ReUI";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_EmpNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.工号)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.姓名)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraEditors.TextEdit txt_EmpName;
        private DevExpress.XtraEditors.TextEdit txt_EmpNo;
        private DevExpress.XtraLayout.LayoutControlItem 工号;
        private DevExpress.XtraLayout.LayoutControlItem 姓名;
    }
}
