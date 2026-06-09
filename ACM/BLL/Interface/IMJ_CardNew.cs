using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ACM.Entity;

namespace ACM.BLL.Interface
{
    public interface IMJ_CardNew
    {
        IList<MJ_CardNew> selectALL_Info();         //查看所有信息
        IList<MJ_CardNew> selectNO_Info();         //查看未发送信息
        IList<MJ_CardNew> selectNO1_Info();         //查看未发送信息
        IList<MJ_CardNew> selectNO2_Info();         //查看未发送信息
        IList<MJ_CardNew> selectCar_Info(string carno);//根据卡号查询

        bool updateflag1bytime();   //根据时间修改状态
        bool updateMJ_CardNew(MJ_CardNew carcard);   //更改数据
        bool insert_Info(MJ_CardNew carcard);   //增加信息

        bool updatecount1_Info(MJ_CardNew carcard);   //修改信息
        bool updateflag1_Info(MJ_CardNew carcard);   //修改信息
        bool updatecount2_Info(MJ_CardNew carcard);   //修改信息
        bool updatecount2all_Info(string id);   //修改信息
        bool updateflag2_Info(MJ_CardNew carcard);   //修改信息


        bool insert_SwipCard(SwipCard carcard);

        bool updateFlag2(MJ_CardNew carcard);

        bool updateFlagWei0(); 

    }
}
