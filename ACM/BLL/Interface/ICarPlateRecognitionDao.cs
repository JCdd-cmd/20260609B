using System;
using System.Collections.Generic;
using System.Linq;
using ACM.Entity;
namespace ACM.BLL.Interface
{
    interface ICarPlateRecognitionDao
    {
        bool insert_Info(CarPlateRecognitionVO lpr);           //增加信息
        bool delete_Info(CarPlateRecognitionVO lpr);                            //删除信息
        IList<CarPlateRecognitionVO> select_Info();                    //查询全部信息
        IList<CarPlateRecognitionVO> select_Info(DateTime startTime, DateTime endTime);
        IList<CarPlateRecognitionVO> selectJobNOAndTime_Info(string JobNO, DateTime startTime, DateTime endTime);//根据卡号和时间查询
        IList<CarPlateRecognitionVO> selectNameAndTime_Info(string name, DateTime startTime, DateTime endTime);//根据姓名时间查询
        IList<CarPlateRecognitionVO> selectPlateNOAndTime_Info(string PlateNO, DateTime startTime, DateTime endTime); //根据车牌号时间查询
    }
}
