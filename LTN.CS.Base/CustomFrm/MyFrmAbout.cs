using DevExpress.Utils.Win;
using DevExpress.XtraEditors;
using LTN.CS.Core.Helper;
using System;
using System.Drawing;
using System.Windows.Forms;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.CustomFrm
*   模块名称: MyFrmAbout 
*   作用：关于画面逻辑
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.CustomFrm
{
    public class MyFrmAbout : XtraForm
    {
        #region 实例变量
        private Bitmap backgroundBitmap; //背景图片
        private bool blnMoving = false;  //画面移动状态
        private double dOpacity;
        private Font font1, font2;
        private LinkLabel llbDevExpress;  //URL地址
        private int MouseDownX, MouseDownY;
        private Rectangle moveFormRectangle = new Rectangle(120, 45, 35, 35); //画面圆角
        private string text;
        private string copyright1;
        private string copyright2 = "ALL RIGHTS RESERVED";
        private Timer timer1;
        /// <summary>
        /// 检查操作系统是否支持
        /// </summary>
        private bool IsRegionSupported
        {
            get
            {
                return (System.Environment.OSVersion.Version.Major > 5 || (System.Environment.OSVersion.Version.Major == 5 && System.Environment.OSVersion.Version.Minor > 0));
            }
        }

        /// <summary>
        /// 初始化构造属性
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (IsRegionSupported)
                    cp.ClassStyle |= 0x20000;
                return cp;
            }
        }
        #endregion

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="s"></param>
        public MyFrmAbout(string s)
        {
            InitializeComponent();
            text = s;
            this.dOpacity = 0.15;
            int year = DateTime.Now.Year;
            if (year < 2007) year = 2007;
            copyright1 = String.Format("Copyright  2005-{0} {1}", year, MyProjectConfiguration.CopyRight);
            backgroundBitmap = MySpringHelper.GetImageResource("about") as Bitmap;
            backgroundBitmap.MakeTransparent();
            ClientSize = backgroundBitmap.Size;
            llbDevExpress.Text = "http://www.jhict.cn/";
            llbDevExpress.Width = Width;
            llbDevExpress.Location = new Point(0, 154);
            try
            {
                llbDevExpress.Font = new Font("黑体", 9);
                font1 = new Font("黑体", 9);
                font2 = new Font("黑体", 7);
            }
            catch
            {
            }
            if (IsRegionSupported)
                Region = BitmapToRegion.Convert(backgroundBitmap, Color.Empty);
        }

        /// <summary>
        /// 初始化画面
        /// </summary>
        private void InitializeComponent()
        {
            this.llbDevExpress = new LinkLabel();
            this.timer1 = new Timer();
            this.SuspendLayout();
            // 
            // llbDevExpress
            // 
            this.llbDevExpress.BackColor = Color.Transparent;
            this.llbDevExpress.LinkColor = Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(222)))), ((int)(((byte)(255)))));
            this.llbDevExpress.Location = new Point(0, 0);
            this.llbDevExpress.Name = "llbDevExpress";
            this.llbDevExpress.Size = new Size(342, 18);
            this.llbDevExpress.TabIndex = 1;
            this.llbDevExpress.TextAlign = ContentAlignment.TopCenter;
            this.llbDevExpress.LinkClicked += new LinkLabelLinkClickedEventHandler(this.llbDevExpress_LinkClicked);
            this.llbDevExpress.MouseEnter += new EventHandler(this.llbDevExpress_MouseEnter);
            this.llbDevExpress.MouseLeave += new EventHandler(this.llbDevExpress_MouseLeave);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // MyFrmAbout
            // 
            this.AutoScaleDimensions = new SizeF(6F, 12F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Magenta;
            this.ClientSize = new Size(344, 160);
            this.ControlBox = false;
            this.Controls.Add(this.llbDevExpress);
            this.FormBorderStyle = FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MyFrmAbout";
            this.Opacity = 0D;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.TransparencyKey = Color.Magenta;
            this.Paint += new PaintEventHandler(this.frmAbout_Paint);
            this.KeyDown += new KeyEventHandler(this.frmAbout_KeyDown);
            this.MouseDown += new MouseEventHandler(this.frmAbout_MouseDown);
            this.MouseMove += new MouseEventHandler(this.frmAbout_MouseMove);
            this.MouseUp += new MouseEventHandler(this.frmAbout_MouseUp);
            this.ResumeLayout(false);

        }
        #endregion

        #region 自定义方法
        /// <summary>
        /// 析构函数
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// 显示画面
        /// </summary>
        /// <param name="title"></param>
        public static void Show(string title)
        {
            MyFrmAbout box = new MyFrmAbout(title);
            box.ShowDialog();
        }
        #endregion

        #region 控件事件
        /// <summary>
        /// 键盘事件-点击其他地方关闭当前画面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAbout_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape) Close();
        }

        /// <summary>
        /// 鼠标拖拽画面-鼠标按下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAbout_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (!moveFormRectangle.Contains(e.X, e.Y)) Close();
            blnMoving = true;
            MouseDownX = e.X;
            MouseDownY = e.Y;
        }

        /// <summary>
        /// 鼠标拖拽画面-鼠标移动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAbout_MouseMove(object sender, MouseEventArgs e)
        {
            if (blnMoving)
                this.Location = new Point(
                    this.Location.X + (e.X - MouseDownX),
                    this.Location.Y + (e.Y - MouseDownY));
        }

        /// <summary>
        /// 鼠标拖拽画面-鼠标抬起
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAbout_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                blnMoving = false;
        }

        /// <summary>
        /// 绘制画面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAbout_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.DrawImage(backgroundBitmap, 0, 0);
            if (font1 == null) return;
            using (StringFormat stf = new StringFormat())
            {
                stf.Alignment = StringAlignment.Center;
                stf.Trimming = StringTrimming.EllipsisCharacter;
                SolidBrush brush1 = new SolidBrush(Color.FromArgb(190, 190, 190));
                SolidBrush brush2 = new SolidBrush(Color.FromArgb(255, 255, 255));
                e.Graphics.DrawString(copyright1, font2, brush1, new Rectangle(0, 175, Width, 15), stf);
                e.Graphics.DrawString(copyright2, font2, brush1, new Rectangle(0, 185, Width, 15), stf);
                e.Graphics.DrawString(text, font1, brush2, new Rectangle(10, 115, Width - 20, 30), stf);
            }
        }
        /// <summary>
        /// 定时关闭逻辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, System.EventArgs e)
        {
            if (Opacity < 1)
                Opacity += dOpacity;
            else
                timer1.Enabled = false;
        }

        /// <summary>
        /// 链接点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void llbDevExpress_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            llbDevExpress.LinkVisited = true;
            System.Diagnostics.Process process = new System.Diagnostics.Process();
            process.StartInfo.FileName = "http://www.jhict.cn/";
            process.StartInfo.Verb = "Open";
            process.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;
            process.Start();
        }

        /// <summary>
        /// 鼠标经过事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void llbDevExpress_MouseEnter(object sender, System.EventArgs e)
        {
            llbDevExpress.LinkColor = Color.FromArgb(49, 118, 214);
        }

        /// <summary>
        /// 鼠标厉害事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void llbDevExpress_MouseLeave(object sender, System.EventArgs e)
        {
            llbDevExpress.LinkColor = Color.FromArgb(171, 222, 255);
        }

        #endregion
    }
}
