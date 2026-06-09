using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Design;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.Helper  
*   模块名称: EnumStringEditor
*   作用：自定义控件属性编辑器
*   作者：016523-kolio
*	创建时间：2018/2/23 15:16:08
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.Helper
{
    public class EnumStringEditor : UITypeEditor
    {
        private IList _dataList;
        private readonly ListBox _listBox;

        private Boolean _escKeyPressed;
        private IWindowsFormsEditorService _editorService;

        /// <summary>
        /// 构造函数
        /// </summary>
        public EnumStringEditor()
        {
            _listBox = new ListBox();
            _listBox.BorderStyle = BorderStyle.None;

            // Events
            _listBox.Click += new EventHandler((o, e) =>
            {
                if (_editorService != null) _editorService.CloseDropDown();
            });

            _listBox.PreviewKeyDown += new PreviewKeyDownEventHandler((o, e) =>
            {
                if (e.KeyCode == Keys.Escape) _escKeyPressed = true;
            });
        }

        /// <summary>
        /// 数据列表
        /// </summary>
        protected IList DataList
        {
            get { return (_dataList); }
            set { _dataList = value; }
        }

        /// <summary>
        /// 弹出框
        /// </summary>
        /// <param name="context"></param>
        /// <param name="currentValue"></param>
        private void PopulateListBox(ITypeDescriptorContext context, Object currentValue)
        {
            _listBox.Items.Clear();
            if (_dataList == null) RetrieveDataList(context);

            if (_dataList != null)
            {
                foreach (object obj in _dataList)
                {
                    _listBox.Items.Add(obj.ToString());
                }
                if (currentValue != null)
                    _listBox.SelectedItem = currentValue;
            }

            _listBox.Height = _listBox.PreferredHeight;
        }

        /// <summary>
        ///  重新获取数据
        /// </summary>
        /// <param name="context"></param>
        protected virtual void RetrieveDataList(ITypeDescriptorContext context)
        {
            AssociationTypeAttribute _listAttribute = null;
            // Find the Attribute that has the path to the Enumerations list
            foreach (Attribute attribute in context.PropertyDescriptor.Attributes)
            {
                if (attribute is AssociationTypeAttribute)
                {
                    _listAttribute = attribute as AssociationTypeAttribute;
                    break;
                }
            }

            // If we found the Attribute, find the Data List
            if (_listAttribute != null && _listAttribute.AssociationType.IsEnum)
            {
                _dataList = Enum.GetValues(_listAttribute.AssociationType);
            }
        }

        /// <summary>
        /// 编辑控件值
        /// </summary>
        /// <param name="context"></param>
        /// <param name="provider"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            if ((context != null) && (provider != null))
            {
                _editorService = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;

                if (_editorService != null)
                {
                    _escKeyPressed = false;
                    PopulateListBox(context, value);
                    _editorService.DropDownControl(_listBox);

                    if (!_escKeyPressed)
                    {
                        object obj = this._listBox.SelectedItem;
                        if (obj != null) return obj;
                    }
                }
            }

            return (value);
        }

        /// <summary>
        /// 控件样式
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return (UITypeEditorEditStyle.DropDown);
        }

    }

    /// <summary>
    /// 关联类型属性标签
    /// </summary>
    public class AssociationTypeAttribute : Attribute
    {
        private readonly Type m_Type;
        public AssociationTypeAttribute(Type p_type)
        {
            m_Type = p_type;
        }

        public Type AssociationType
        {
            get { return m_Type; }
        }
    }
}