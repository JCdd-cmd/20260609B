using DevExpress.Utils;
using DevExpress.Utils.Design;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Design;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Helper  
*   模块名称: GToolStrip
*   作用：扩展ToolStrip，支援Images
*   作者：016523-kolio
*	创建时间：2018/2/23 15:16:08
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    #region GToolStrip
    [ToolboxBitmap(typeof(ToolStrip))]
    public class GToolStrip : ToolStrip
    {
        #region 构造函数
        public GToolStrip()
        {
            InitializeComponent();
            this.Renderer = new GToolStripRender();
            this.GripStyle = ToolStripGripStyle.Hidden;
            images = imageList;
        }
        #endregion

        #region 实例变量
        private ImageCollection imageList;
        object images;
        [Browsable(true)]
        [DefaultValue(null)]
        [TypeConverter(typeof(ImageCollectionImagesConverter))]
        public object Images
        {
            get
            {
                return images;
            }
            set
            {
                images = value;
            }
        }

        private IContainer components;
        #endregion

        #region 初始化控件 

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GToolStrip));
            this.imageList = new DevExpress.Utils.ImageCollection();
            ((System.ComponentModel.ISupportInitialize)(this.imageList)).BeginInit();
            this.SuspendLayout();
            // 
            // imageList
            // 
            this.imageList.ImageStream = ((DevExpress.Utils.ImageCollectionStreamer)(resources.GetObject("imageList.ImageStream")));
            this.imageList.Images.SetKeyName(0, "查询.png");
            this.imageList.Images.SetKeyName(1, "新增.png");
            this.imageList.Images.SetKeyName(2, "修改.png");
            this.imageList.Images.SetKeyName(3, "删除.png");
            this.imageList.Images.SetKeyName(4, "确定.png");
            this.imageList.Images.SetKeyName(5, "取消.png");
            this.imageList.Images.SetKeyName(6, "禁用.png");
            this.imageList.Images.SetKeyName(7, "启用.png");
            this.imageList.Images.SetKeyName(8, "选中.png");
            this.imageList.Images.SetKeyName(9, "去除.png");
            this.imageList.Images.SetKeyName(10, "重置密码.png");
            this.imageList.Images.SetKeyName(11, "限制.png");
            ((System.ComponentModel.ISupportInitialize)(this.imageList)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
    }

    #endregion

    #region GToolStripButton

    /// <summary>
    /// 扩展ToolStripButton，支援ImageIndex
    /// </summary>
    [ToolboxBitmap(typeof(ToolStripButton))]
    public class GToolStripButton : ToolStripButton
    {
        int imageidex = -1;

        [Browsable(false)]
        public object Images
        {
            get
            {
                if (this.Owner != null)
                {
                    return (this.Owner as GToolStrip).Images;
                }
                return null;
            }
        }

        [Browsable(true)]
        [DefaultValue(-1)]
        [ImageList("Images")]
        [Editor(typeof(ImageIndexesEditor), typeof(UITypeEditor))]
        public new int ImageIndex
        {
            get { return imageidex; }
            set
            {
                imageidex = value;

                if (Images is ImageCollection)
                {
                    var img = Images as ImageCollection;
                    base.Image = value < 0 ? null : img.Images[value];
                }
                else if (Images is ImageList)
                {
                    var img = Images as ImageList;
                    base.Image = value < 0 ? null : img.Images[value];
                }
            }
        }

        [DefaultValue("")]
        [AssociationType(typeof(EnumButtonText))]
        [Editor(typeof(EnumStringEditor), typeof(UITypeEditor))]
        public new string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                if (!Text.ToLower().Contains("toolstrip"))
                    DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (this.Text.ToLower().StartsWith("gtoolstripbutton"))
            {
                this.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            }
        }

    }

    #endregion

    #region 扩展ToolStrip控件（ToolStripControlHost）

    [ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip)]
    public abstract class GToolStripBaseEdit<E> : ToolStripControlHost where E : System.Windows.Forms.Control
    {
        public GToolStripBaseEdit()
            : base(Activator.CreateInstance<E>())
        {
        }

        public E InnerEditor
        {
            get { return base.Control as E; }
        }
    }

    [ToolboxBitmap(typeof(TextEdit))]
    public class GToolStripTextEdit : GToolStripBaseEdit<TextEdit>
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (this.Text.ToLower().StartsWith("gtoolstriptextedit"))
            {
                this.InnerEditor.Text = string.Empty;
            }
        }
    }

    [ToolboxBitmap(typeof(DateEdit))]
    public class GToolStripDateTime : GToolStripBaseEdit<DateEdit>
    {
    }

    [ToolboxBitmap(typeof(CheckEdit))]
    public class GToolStripCheckEdit : GToolStripBaseEdit<CheckEdit>
    {
    }

    [ToolboxBitmap(typeof(ImageComboBoxEdit))]
    public class GToolStripImageComboBoxEdit : GToolStripBaseEdit<ImageComboBoxEdit>
    {
    }

    #endregion

    #region GButtonType

    /// <summary>
    /// 按钮文本集合
    /// </summary>
    public enum EnumButtonText
    {
        查询, 新增, 修改, 删除, 确认, 取消, 禁用, 启用, 选中, 去除, 全选, 取消全选
    }

    #endregion

}
