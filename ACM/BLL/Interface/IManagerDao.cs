using System;
using System.Collections.Generic;
using System.Linq;
using ACM.Entity;
namespace ACM.BLL.Interface
{
    interface IManagerDao
    {
        bool insert_Info(ManagerVO manager);   //增加信息
        bool delete_Info(ManagerVO manager);   //删除信息
        bool update_Info(ManagerVO manager);   //修改信息
        IList<ManagerVO> select_Info();         //查看信息
        ManagerVO selectOne_Info(ManagerVO manager);//查询一条信息
        IList<ManagerVO> selectNoOne_Info(ManagerVO manager);
        IList<ManagerVO> selectName_Info(string name);//根据姓名查询
    }
}
