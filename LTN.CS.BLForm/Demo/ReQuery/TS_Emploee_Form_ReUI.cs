using LTN.CS.Base.CustomUI;
using System;
using System.Collections;
using System.Linq;

namespace LTN.CS.BLForm.Demo.ReQuery
{
    public partial class TS_Emploee_Form_ReUI : BaseUI_ReQuery
    {
        public TS_Emploee_Form_ReUI()
        {
            InitializeComponent();
        }
        public override Hashtable GetQueryCondition()
        {
            Hashtable condition = new Hashtable();
            if (!string.IsNullOrEmpty(txt_EmpName.Text))
            {
                condition.Add("EmpName", txt_EmpName.Text);
            }
            if (!string.IsNullOrEmpty(txt_EmpNo.Text))
            {
                condition.Add("EmpNo", txt_EmpNo.Text);
            }
            return condition;
        }

        public override void Clear_ReUI()
        {
            base.Clear_ReUI();
            txt_EmpName.Text = string.Empty;
            txt_EmpNo.Text = string.Empty;
        }
    }
}
