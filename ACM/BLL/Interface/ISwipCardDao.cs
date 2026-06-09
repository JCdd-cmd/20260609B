using System;
using System.Collections.Generic;
using System.Linq;
using ACM.Entity;
namespace ACM.BLL.Interface
{
    interface ISwipCardDao
    {
       // bool insert_Info(SwipCard swipingcard);           //增加信息
        //bool delete_Info(string CardNO);                            //删除信息
       // bool delete_Info(SwipCard recordVO);
        IList<BurshCardVO> select_Info();                    //查询全部信息
        IList<BurshCardVO> selectTime_Info(DateTime startTime, DateTime endTime);
        IList<BurshCardVO> selectCardNoAndTime_Info(string JobNO, DateTime startTime, DateTime endTime);//根据卡号和时间查询
        //IList<SwipCard> selectNameAndTime_Info(string name, DateTime startTime, DateTime endTime);//根据姓名时间查询
    }
}
