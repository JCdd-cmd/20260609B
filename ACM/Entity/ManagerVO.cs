using System;
using System.Collections.Generic;
using System.Linq;
namespace ACM.Entity
{
    public class ManagerVO  //用户实体
    {
        public int ID{set;get;}             //主键ID,自增列
        public string Name{set;get;}        //管理员姓名
        public string NO{set;get;}          //管理员工号
        public string PWD { set; get; }     //登陆密码
        public string Limit{set;get;}       //管理员权限
        public DateTime StartTime{ set; get; } //开始时间
        public DateTime EndTime{set;get;}   //有限期
        public String StateFlag{set;get;}   //管理员状态
    }
}
