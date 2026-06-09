using DevExpress.XtraEditors;
using System;
using System.Collections;
using System.Linq;
using System.Windows.Forms;

namespace LTN.CS.Base.CustomUI
{
    public partial class BaseUI_ReQuery : XtraUserControl
    {
        public BaseUI_ReQuery()
        {
            InitializeComponent();
        }

        public virtual Hashtable GetQueryCondition()
        {
            return null;
        }
        /// <summary>
        /// F5清空
        /// </summary>
        public virtual void Clear_ReUI()
        {

        }

        /// <summary>
        /// F5清空
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected override bool ProcessDialogKey(Keys keyData)
        {
            #region PageDown
            if (keyData == Keys.F5)
            {
                Clear_ReUI();
            }
            return base.ProcessDialogKey(keyData);
            #endregion
        }
    }
}
