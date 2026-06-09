using System;
using System.Collections.Generic;
using System.Linq;
using ACM.Entity;
namespace ACM.BLL.Interface
{
    public interface ICarCardDao
    {
        bool insert_Info(CarCardVO carcard);   //增加信息
        bool delete_Info(CarCardVO carcard);   //删除信息
        bool update_Info(CarCardVO carcard);   //修改信息
        CarCardVO selectCardNO_Info(string cardNo);
        CarCardVO selectPlateNO_Info(string carPlateNO);
        IList<CarCardVO> select_Info();         //查看信息
        IList<CarCardVO> select_ShowInfo();
        IList<CarCardVO> selectCardNO_Info(CarCardVO carcard);//根据卡号查询
        IList<CarCardVO> selectJobNO_Info(CarCardVO carcard);//根据工号查询
        IList<CarCardVO> selectDepartment_Info(string Department);//根据部门查询
        IList<CarCardVO> selectName_Info(string Name); //根据姓名查询
        IList<CarCardVO> selectUpdate_Info();//查询需要更新的数据
        IList<CarCardVO> selectNewRecord_Info();//查询新发的卡记录数据

        IList<CarCardVO> selectLostCard_Info();//查询挂失的卡记录数据
        IList<CarCardVO> selectCancelCard_Info();//查询注销的卡记录数据
        IList<CarCardVO> selectAbnormalCard_Info();//查询状态异常的卡记录数据

    }
}