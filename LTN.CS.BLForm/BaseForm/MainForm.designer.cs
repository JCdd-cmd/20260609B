using DevExpress.XtraTab;

namespace LTN.CS.BLForm.BaseForm
{
    partial class MainForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DevExpress.XtraBars.Ribbon.GalleryItemGroup galleryItemGroup1 = new DevExpress.XtraBars.Ribbon.GalleryItemGroup();
            DevExpress.XtraBars.Ribbon.GalleryItemGroup galleryItemGroup2 = new DevExpress.XtraBars.Ribbon.GalleryItemGroup();
            DevExpress.XtraBars.Ribbon.GalleryItemGroup galleryItemGroup3 = new DevExpress.XtraBars.Ribbon.GalleryItemGroup();
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem2 = new DevExpress.Utils.ToolTipItem();
            this.mainRibbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.applicationMenu1 = new DevExpress.XtraBars.Ribbon.ApplicationMenu(this.components);
            this.barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem3 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem4 = new DevExpress.XtraBars.BarButtonItem();
            this.barAndDockingController = new DevExpress.XtraBars.BarAndDockingController(this.components);
            this.biAbout = new DevExpress.XtraBars.BarButtonItem();
            this.biExit = new DevExpress.XtraBars.BarButtonItem();
            this.skinGalleryBarItem = new DevExpress.XtraBars.RibbonGalleryBarItem();
            this.print = new DevExpress.XtraBars.BarButtonItem();
            this.export = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonGroupLeft = new DevExpress.XtraBars.BarButtonGroup();
            this.barStaticItemleft = new DevExpress.XtraBars.BarStaticItem();
            this.barButtonGroupRight = new DevExpress.XtraBars.BarButtonGroup();
            this.barStaticItemRight = new DevExpress.XtraBars.BarStaticItem();
            this.barStaticItemCenter = new DevExpress.XtraBars.BarStaticItem();
            this.barButtonItem5 = new DevExpress.XtraBars.BarButtonItem();
            this.barHeaderItem1 = new DevExpress.XtraBars.BarHeaderItem();
            this.barHeaderItem2 = new DevExpress.XtraBars.BarHeaderItem();
            this.barStaticItem1 = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.xtraTabbedMdiManager1 = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            this.nbc_Requery = new DevExpress.XtraNavBar.NavBarControl();
            this.nbg__Requery = new DevExpress.XtraNavBar.NavBarGroup();
            this.nbc__Requery = new DevExpress.XtraNavBar.NavBarGroupControlContainer();
            this.pnl__Requery = new System.Windows.Forms.Panel();
            this.AlarmTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.mainRibbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationMenu1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbc_Requery)).BeginInit();
            this.nbc_Requery.SuspendLayout();
            this.nbc__Requery.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainRibbon
            // 
            this.mainRibbon.ApplicationButtonDropDownControl = this.applicationMenu1;
            this.mainRibbon.ApplicationButtonText = null;
            this.mainRibbon.Controller = this.barAndDockingController;
            this.mainRibbon.ExpandCollapseItem.Id = 0;
            this.mainRibbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.mainRibbon.ExpandCollapseItem,
            this.biAbout,
            this.biExit,
            this.skinGalleryBarItem,
            this.print,
            this.export,
            this.barButtonGroupLeft,
            this.barStaticItemleft,
            this.barButtonGroupRight,
            this.barStaticItemRight,
            this.barButtonItem1,
            this.barButtonItem2,
            this.barButtonItem3,
            this.barButtonItem4,
            this.barStaticItemCenter,
            this.barButtonItem5,
            this.barHeaderItem1,
            this.barHeaderItem2,
            this.barStaticItem1});
            this.mainRibbon.Location = new System.Drawing.Point(0, 0);
            this.mainRibbon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.mainRibbon.MaxItemId = 6;
            this.mainRibbon.Name = "mainRibbon";
            this.mainRibbon.PageCategoryAlignment = DevExpress.XtraBars.Ribbon.RibbonPageCategoryAlignment.Right;
            this.mainRibbon.PageHeaderItemLinks.Add(this.biAbout);
            this.mainRibbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.mainRibbon.QuickToolbarItemLinks.Add(this.print, "答应");
            this.mainRibbon.QuickToolbarItemLinks.Add(this.export, "导出");
            this.mainRibbon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2010;
            this.mainRibbon.Size = new System.Drawing.Size(1014, 147);
            this.mainRibbon.StatusBar = this.ribbonStatusBar1;
            this.mainRibbon.TransparentEditors = true;
            // 
            // applicationMenu1
            // 
            this.applicationMenu1.ItemLinks.Add(this.barButtonItem2, true);
            this.applicationMenu1.ItemLinks.Add(this.barButtonItem1);
            this.applicationMenu1.ItemLinks.Add(this.barButtonItem3);
            this.applicationMenu1.ItemLinks.Add(this.barButtonItem4);
            this.applicationMenu1.Name = "applicationMenu1";
            this.applicationMenu1.Ribbon = this.mainRibbon;
            // 
            // barButtonItem2
            // 
            this.barButtonItem2.Caption = "锁定                 Alt+F1";
            this.barButtonItem2.Id = 51;
            this.barButtonItem2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem2.ImageOptions.Image")));
            this.barButtonItem2.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F1));
            this.barButtonItem2.Name = "barButtonItem2";
            this.barButtonItem2.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem2_ItemClick);
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "退出                 Alt+F4            ";
            this.barButtonItem1.Id = 49;
            this.barButtonItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem1.ImageOptions.Image")));
            this.barButtonItem1.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4));
            this.barButtonItem1.Name = "barButtonItem1";
            this.barButtonItem1.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem1_ItemClick);
            // 
            // barButtonItem3
            // 
            this.barButtonItem3.Caption = "刷新                 Alt+F5";
            this.barButtonItem3.Id = 52;
            this.barButtonItem3.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem3.ImageOptions.Image")));
            this.barButtonItem3.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F5));
            this.barButtonItem3.Name = "barButtonItem3";
            this.barButtonItem3.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem3_ItemClick);
            // 
            // barButtonItem4
            // 
            this.barButtonItem4.Caption = "修改密码           Alt+F6";
            this.barButtonItem4.Id = 53;
            this.barButtonItem4.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem4.ImageOptions.Image")));
            this.barButtonItem4.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F6));
            this.barButtonItem4.Name = "barButtonItem4";
            this.barButtonItem4.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem4_ItemClick);
            // 
            // barAndDockingController
            // 
            this.barAndDockingController.PropertiesBar.AllowLinkLighting = false;
            this.barAndDockingController.PropertiesBar.DefaultGlyphSize = new System.Drawing.Size(16, 16);
            this.barAndDockingController.PropertiesBar.DefaultLargeGlyphSize = new System.Drawing.Size(32, 32);
            // 
            // biAbout
            // 
            this.biAbout.Caption = "关于";
            this.biAbout.Id = 6;
            this.biAbout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("biAbout.ImageOptions.Image")));
            this.biAbout.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("biAbout.ImageOptions.LargeImage")));
            this.biAbout.Name = "biAbout";
            this.biAbout.Visibility = DevExpress.XtraBars.BarItemVisibility.OnlyInRuntime;
            this.biAbout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.OnAboutItemClick);
            // 
            // biExit
            // 
            this.biExit.Caption = "&Exit";
            this.biExit.Id = 12;
            this.biExit.Name = "biExit";
            // 
            // skinGalleryBarItem
            // 
            // 
            // 
            // 
            this.skinGalleryBarItem.Gallery.AllowHoverImages = true;
            this.skinGalleryBarItem.Gallery.FixedHoverImageSize = false;
            galleryItemGroup1.Caption = "Standard";
            galleryItemGroup2.Caption = "Bonus";
            galleryItemGroup2.Visible = false;
            galleryItemGroup3.Caption = "Office";
            galleryItemGroup3.Visible = false;
            this.skinGalleryBarItem.Gallery.Groups.AddRange(new DevExpress.XtraBars.Ribbon.GalleryItemGroup[] {
            galleryItemGroup1,
            galleryItemGroup2,
            galleryItemGroup3});
            this.skinGalleryBarItem.Gallery.ImageSize = new System.Drawing.Size(58, 43);
            this.skinGalleryBarItem.Gallery.ItemCheckMode = DevExpress.XtraBars.Ribbon.Gallery.ItemCheckMode.SingleRadio;
            this.skinGalleryBarItem.Id = 1;
            this.skinGalleryBarItem.Name = "skinGalleryBarItem";
            // 
            // print
            // 
            this.print.Id = 43;
            this.print.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("print.ImageOptions.Image")));
            this.print.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("print.ImageOptions.LargeImage")));
            this.print.Name = "print";
            toolTipItem1.Text = "打印";
            superToolTip1.Items.Add(toolTipItem1);
            this.print.SuperTip = superToolTip1;
            this.print.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.print_ItemClick);
            // 
            // export
            // 
            this.export.Id = 44;
            this.export.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("export.ImageOptions.Image")));
            this.export.Name = "export";
            toolTipItem2.Text = "导出";
            superToolTip2.Items.Add(toolTipItem2);
            this.export.SuperTip = superToolTip2;
            this.export.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.export_ItemClick);
            // 
            // barButtonGroupLeft
            // 
            this.barButtonGroupLeft.Caption = "barButtonGroupLeft";
            this.barButtonGroupLeft.Id = 45;
            this.barButtonGroupLeft.ItemLinks.Add(this.barStaticItemleft);
            this.barButtonGroupLeft.Name = "barButtonGroupLeft";
            // 
            // barStaticItemleft
            // 
            this.barStaticItemleft.Caption = "东方特钢门禁控制终端";
            this.barStaticItemleft.Id = 46;
            this.barStaticItemleft.Name = "barStaticItemleft";
            this.barStaticItemleft.TextAlignment = System.Drawing.StringAlignment.Near;
            // 
            // barButtonGroupRight
            // 
            this.barButtonGroupRight.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonGroupRight.Caption = "barButtonGroupRight";
            this.barButtonGroupRight.Id = 47;
            this.barButtonGroupRight.ItemLinks.Add(this.barStaticItemRight);
            this.barButtonGroupRight.Name = "barButtonGroupRight";
            // 
            // barStaticItemRight
            // 
            this.barStaticItemRight.Caption = "当前系统版本号:";
            this.barStaticItemRight.Id = 48;
            this.barStaticItemRight.Name = "barStaticItemRight";
            this.barStaticItemRight.TextAlignment = System.Drawing.StringAlignment.Near;
            // 
            // barStaticItemCenter
            // 
            this.barStaticItemCenter.Caption = "当前商户:";
            this.barStaticItemCenter.Id = 60;
            this.barStaticItemCenter.Name = "barStaticItemCenter";
            this.barStaticItemCenter.TextAlignment = System.Drawing.StringAlignment.Near;
            // 
            // barButtonItem5
            // 
            this.barButtonItem5.Caption = "车牌识别监控";
            this.barButtonItem5.Id = 1;
            this.barButtonItem5.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem5.ImageOptions.Image")));
            this.barButtonItem5.Name = "barButtonItem5";
            this.barButtonItem5.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.barButtonItem5.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem5_ItemClick);
            // 
            // barHeaderItem1
            // 
            this.barHeaderItem1.Caption = "barHeaderItem1";
            this.barHeaderItem1.Id = 3;
            this.barHeaderItem1.Name = "barHeaderItem1";
            // 
            // barHeaderItem2
            // 
            this.barHeaderItem2.Caption = "barHeaderItem2";
            this.barHeaderItem2.Id = 4;
            this.barHeaderItem2.Name = "barHeaderItem2";
            // 
            // barStaticItem1
            // 
            this.barStaticItem1.Caption = "barStaticItem1";
            this.barStaticItem1.Id = 5;
            this.barStaticItem1.Name = "barStaticItem1";
            this.barStaticItem1.TextAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "管理";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.barButtonItem5);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "视频监控";
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.ItemLinks.Add(this.barButtonGroupLeft);
            this.ribbonStatusBar1.ItemLinks.Add(this.barButtonGroupRight);
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 599);
            this.ribbonStatusBar1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.mainRibbon;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1014, 31);
            // 
            // xtraTabbedMdiManager1
            // 
            this.xtraTabbedMdiManager1.AllowDragDrop = DevExpress.Utils.DefaultBoolean.True;
            this.xtraTabbedMdiManager1.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPagesAndTabControlHeader;
            this.xtraTabbedMdiManager1.CloseTabOnMiddleClick = DevExpress.XtraTabbedMdi.CloseTabOnMiddleClick.OnMouseDown;
            this.xtraTabbedMdiManager1.Controller = this.barAndDockingController;
            this.xtraTabbedMdiManager1.FloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
            this.xtraTabbedMdiManager1.FloatOnDrag = DevExpress.Utils.DefaultBoolean.True;
            this.xtraTabbedMdiManager1.FloatPageDragMode = DevExpress.XtraTabbedMdi.FloatPageDragMode.Preview;
            this.xtraTabbedMdiManager1.HeaderButtonsShowMode = DevExpress.XtraTab.TabButtonShowMode.WhenNeeded;
            this.xtraTabbedMdiManager1.MdiParent = this;
            this.xtraTabbedMdiManager1.SelectedPageChanged += new System.EventHandler(this.xtraTabbedMdiManager1_SelectedPageChanged);
            // 
            // nbc_Requery
            // 
            this.nbc_Requery.ActiveGroup = this.nbg__Requery;
            this.nbc_Requery.Appearance.GroupHeader.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.nbc_Requery.Appearance.GroupHeader.Options.UseFont = true;
            this.nbc_Requery.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.nbc_Requery.Controls.Add(this.nbc__Requery);
            this.nbc_Requery.Dock = System.Windows.Forms.DockStyle.Right;
            this.nbc_Requery.Groups.AddRange(new DevExpress.XtraNavBar.NavBarGroup[] {
            this.nbg__Requery});
            this.nbc_Requery.Location = new System.Drawing.Point(774, 147);
            this.nbc_Requery.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nbc_Requery.Name = "nbc_Requery";
            this.nbc_Requery.OptionsNavPane.ExpandedWidth = 240;
            this.nbc_Requery.OptionsNavPane.ShowGroupImageInHeader = true;
            this.nbc_Requery.OptionsNavPane.ShowOverflowPanel = false;
            this.nbc_Requery.PaintStyleKind = DevExpress.XtraNavBar.NavBarViewKind.NavigationPane;
            this.nbc_Requery.Size = new System.Drawing.Size(240, 452);
            this.nbc_Requery.StoreDefaultPaintStyleName = true;
            this.nbc_Requery.TabIndex = 3;
            this.nbc_Requery.Text = "navBarControl1";
            // 
            // nbg__Requery
            // 
            this.nbg__Requery.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.nbg__Requery.Caption = "进阶查询";
            this.nbg__Requery.ControlContainer = this.nbc__Requery;
            this.nbg__Requery.Expanded = true;
            this.nbg__Requery.GroupClientHeight = 414;
            this.nbg__Requery.GroupStyle = DevExpress.XtraNavBar.NavBarGroupStyle.ControlContainer;
            this.nbg__Requery.Name = "nbg__Requery";
            // 
            // nbc__Requery
            // 
            this.nbc__Requery.Controls.Add(this.pnl__Requery);
            this.nbc__Requery.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nbc__Requery.Name = "nbc__Requery";
            this.nbc__Requery.Size = new System.Drawing.Size(240, 412);
            this.nbc__Requery.TabIndex = 0;
            // 
            // pnl__Requery
            // 
            this.pnl__Requery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl__Requery.Location = new System.Drawing.Point(0, 0);
            this.pnl__Requery.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl__Requery.Name = "pnl__Requery";
            this.pnl__Requery.Size = new System.Drawing.Size(240, 412);
            this.pnl__Requery.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AccessibleName = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1014, 630);
            this.Controls.Add(this.nbc_Requery);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Controls.Add(this.mainRibbon);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(800, 400);
            this.Name = "MainForm";
            this.Ribbon = this.mainRibbon;
            this.StatusBar = this.ribbonStatusBar1;
            this.Text = "江苏金恒JH4N平台";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mainRibbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationMenu1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbc_Requery)).EndInit();
            this.nbc_Requery.ResumeLayout(false);
            this.nbc__Requery.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.BarButtonItem biAbout;
        private DevExpress.XtraBars.BarButtonItem biExit;
        private DevExpress.XtraBars.Ribbon.RibbonControl mainRibbon;
        private DevExpress.XtraBars.Ribbon.ApplicationMenu applicationMenu1;
        private DevExpress.XtraBars.RibbonGalleryBarItem skinGalleryBarItem;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraBars.BarAndDockingController barAndDockingController;
        private DevExpress.XtraBars.BarButtonItem print;
        private DevExpress.XtraBars.BarButtonItem export;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager1;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroupLeft;
        private DevExpress.XtraBars.BarStaticItem barStaticItemleft;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroupRight;
        private DevExpress.XtraBars.BarStaticItem barStaticItemRight;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.BarButtonItem barButtonItem3;
        private DevExpress.XtraBars.BarButtonItem barButtonItem4;
        private DevExpress.XtraBars.BarStaticItem barStaticItemCenter;
        private DevExpress.XtraNavBar.NavBarControl nbc_Requery;
        private DevExpress.XtraNavBar.NavBarGroup nbg__Requery;
        private DevExpress.XtraNavBar.NavBarGroupControlContainer nbc__Requery;
        private System.Windows.Forms.Panel pnl__Requery;
        private System.Windows.Forms.Timer AlarmTimer;
        private DevExpress.XtraBars.BarButtonItem barButtonItem5;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItem1;
        private DevExpress.XtraBars.BarHeaderItem barHeaderItem2;
        private DevExpress.XtraBars.BarStaticItem barStaticItem1;
    }
}
