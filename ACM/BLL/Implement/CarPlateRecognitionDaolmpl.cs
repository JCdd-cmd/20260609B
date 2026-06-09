using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ACM.BLL.Interface;
using ACM.DAL;
using ACM.Entity;
using ACM.Tool;
namespace ACM.BLL.Implement
{
    class CarPlateRecognitionDaolmpl : ICarPlateRecognitionDao
    {
        ICarCardDao cardao = new CarCardDaolmpl();

        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        public bool insert_Info(CarPlateRecognitionVO lpr)
        {
            SqlConnection conn = null;
            SqlTransaction st = null;
            bool flag = false;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("CarPlateNO",lpr.CarPlateNO),
                   new SqlParameter("PlateColor",lpr.PlateColor),
                   new SqlParameter("Attribute",lpr.Attribute),
                   new SqlParameter("Time",Convert.ToDateTime(lpr.Time)),
                };
                flag = SQLHelper.insertData(conn, st, @"insert into MJ_RecognitionRecord ([CarPlateNO]
                                                      ,[PlateColor]
                                                      ,[Attribute]
                                                      ,[Time]) values (@CarPlateNO,@PlateColor,@Attribute,@Time)", parameter);

                st.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag = false;
                }
                Log.WriteLogTxt(ex, "");//记录异常
            }
            finally
            {
                SQLHelper.CloseConn(conn);
            }
            return flag;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        public bool delete_Info(CarPlateRecognitionVO lpr)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                SqlParameter[] parameter = new SqlParameter[] 
                {
                    new SqlParameter("ID",lpr.ID)
                };
                flag = SQLHelper.deleteData(conn, st, "delete  from MJ_RecognitionRecord where ID=@ID", parameter);
                st.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag = false;
                }
                Log.WriteLogTxt(ex, "");//记录异常
            }
            finally
            {
                SQLHelper.CloseConn(conn);
            }
            return flag;
        }

        /// <summary>
        /// 查询全部
        /// </summary>
        /// <returns></returns>
        public IList<CarPlateRecognitionVO> select_Info()
        {
            SqlConnection conn = null;
            IList<CarPlateRecognitionVO> list = new List<CarPlateRecognitionVO>();
            try
            {
                CarPlateRecognitionVO lv = null;
                conn = SQLHelper.GetConn();
                SqlDataReader reader = SQLHelper.selectOneData(@"select top 100 tcl.ID, tcc.CarOwnerName,tcc.JobNO,tcc.Department,tcc.CardNO,tcc.CarPlateNO,tcl.PlateColor,tcl.Attribute,tcl.Time from MJ_RecognitionRecord as tcl
                                                                 inner join MJ_CardInfo as tcc on tcl.CarPlateNO = tcc.CarPlateNO order by ID desc", out conn);
                while (reader.Read())
                {
                    lv = new CarPlateRecognitionVO();
                    lv.ID = reader.GetInt32(0);
                    lv.CarOwnerName = reader.GetString(1);
                    lv.JobNO = reader.GetString(2);
                    lv.Department = reader.GetString(3);
                    lv.CardNO = reader.GetString(4);
                    lv.CarPlateNO = reader.GetString(5);
                    lv.PlateColor = reader.GetString(6);
                    lv.Attribute = reader.GetString(7);
                    lv.Time = reader.GetDateTime(8).ToString();
                    list.Add(lv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            
            return list;
        }


        /// <summary>
        /// 根据时间查询
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IList<CarPlateRecognitionVO> select_Info(DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<CarPlateRecognitionVO> list = new List<CarPlateRecognitionVO>();
            try
            {
                CarPlateRecognitionVO lv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("startTime",startTime),
                    new SqlParameter("endTime",endTime)
                };
                SqlDataReader reader = SQLHelper.selectOneData(@"select top 50 tcl.ID, tcc.CarOwnerName,tcc.JobNO,tcc.Department,tcc.CardNO,tcc.CarPlateNO,tcl.PlateColor,tcl.Attribute,tcl.Time from MJ_RecognitionRecord as tcl
                                                                 inner join MJ_CardInfo as tcc on tcl.CarPlateNO = tcc.CarPlateNO
                                                                 where tcl.Time > @startTime AND tcl.Time < @endTime 
                                                                 order by tcl.ID desc", out conn,parameter);
                while (reader.Read())
                {
                    lv = new CarPlateRecognitionVO();
                    lv.ID = reader.GetInt32(0);
                    lv.CarOwnerName = reader.GetString(1);
                    lv.JobNO = reader.GetString(2);
                    lv.Department = reader.GetString(3);
                    lv.CardNO = reader.GetString(4);
                    lv.CarPlateNO = reader.GetString(5);
                    lv.PlateColor = reader.GetString(6);
                    lv.Attribute = reader.GetString(7);
                    lv.Time = reader.GetDateTime(8).ToString();
                    list.Add(lv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return list;
        }
        /// <summary>
        /// 根据工号和时间查询
        /// </summary>
        /// <param name="JobNO"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IList<CarPlateRecognitionVO> selectJobNOAndTime_Info(string JobNO, DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<CarPlateRecognitionVO> list = new List<CarPlateRecognitionVO>();
            try
            {
                CarPlateRecognitionVO lv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("jobNO",String.Format("%{0}%", JobNO)),
                    new SqlParameter("startTime",startTime),
                    new SqlParameter("endTime",endTime)
                };
                SqlDataReader reader = SQLHelper.selectOneData(@"select top 100 tcl.ID, tcc.CarOwnerName,tcc.JobNO,tcc.Department,tcc.CardNO,tcc.CarPlateNO,tcl.PlateColor,tcl.Attribute,tcl.Time from MJ_RecognitionRecord as tcl
                                                                 inner join MJ_CardInfo as tcc on tcl.CarPlateNO = tcc.CarPlateNO
                                                                 where tcc.JobNO like @jobNO AND tcl.Time > @startTime AND tcl.Time < @endTime 
                                                                 order by tcl.ID desc", out conn, parameter);
                while (reader.Read())
                {
                    lv = new CarPlateRecognitionVO();
                    lv.ID = reader.GetInt32(0);
                    lv.CarOwnerName = reader.GetString(1);
                    lv.JobNO = reader.GetString(2);
                    lv.Department = reader.GetString(3);
                    lv.CardNO = reader.GetString(4);
                    lv.CarPlateNO = reader.GetString(5);
                    lv.PlateColor = reader.GetString(6);
                    lv.Attribute = reader.GetString(7);
                    lv.Time = Convert.ToString(reader.GetDateTime(8));
                    list.Add(lv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return list;
        }
        /// <summary>
        /// 根据姓名时间查询
        /// </summary>
        /// <param name="name"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IList<CarPlateRecognitionVO> selectNameAndTime_Info(string name, DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<CarPlateRecognitionVO> list = new List<CarPlateRecognitionVO>();
            try
            {
                CarPlateRecognitionVO lv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("name",String.Format("%{0}%", name)),
                    new SqlParameter("startTime",startTime),
                    new SqlParameter("endTime",endTime)
                };
                SqlDataReader reader = SQLHelper.selectOneData(@"select top 100 tcl.ID, tcc.CarOwnerName,tcc.JobNO,tcc.Department,tcc.CardNO,tcc.CarPlateNO,tcl.PlateColor,tcl.Attribute,tcl.Time from MJ_RecognitionRecord as tcl
                                                                 inner join MJ_CardInfo as tcc on tcl.CarPlateNO = tcc.CarPlateNO
                                                                 where tcc.CarOwnerName like @name AND tcl.Time > @startTime AND tcl.Time < @endTime 
                                                                 order by tcl.ID desc", out conn, parameter);
                while (reader.Read())
                {
                    lv = new CarPlateRecognitionVO();
                    lv.ID = reader.GetInt32(0);
                    lv.CarOwnerName = reader.GetString(1);
                    lv.JobNO = reader.GetString(2);
                    lv.Department = reader.GetString(3);
                    lv.CardNO = reader.GetString(4);
                    lv.CarPlateNO = reader.GetString(5);
                    lv.PlateColor = reader.GetString(6);
                    lv.Attribute = reader.GetString(7);
                    lv.Time = Convert.ToString(reader.GetDateTime(8));
                    list.Add(lv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return list;
        }
        /// <summary>
        /// 根据车牌号时间查询
        /// </summary>
        /// <param name="PlateNO"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IList<CarPlateRecognitionVO> selectPlateNOAndTime_Info(string PlateNO, DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<CarPlateRecognitionVO> list = new List<CarPlateRecognitionVO>();
            try
            {
                CarPlateRecognitionVO lv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("PlateNO",String.Format("%{0}%", PlateNO)),
                    new SqlParameter("startTime",startTime),
                    new SqlParameter("endTime",endTime)
                };
                SqlDataReader reader = SQLHelper.selectOneData(@"select top 200 tcl.ID, tcc.CarOwnerName,tcc.JobNO,tcc.Department,tcc.CardNO,tcc.CarPlateNO,tcl.PlateColor,tcl.Attribute,tcl.Time from MJ_RecognitionRecord as tcl
                                                                 inner join MJ_CardInfo as tcc on tcl.CarPlateNO = tcc.CarPlateNO
                                                                 where tcc.CarPlateNO like @PlateNO AND tcl.Time > @startTime AND tcl.Time < @endTime 
                                                                 order by tcl.ID desc", out conn, parameter);
                while (reader.Read())
                {
                    lv = new CarPlateRecognitionVO();
                    lv.ID = reader.GetInt32(0);
                    lv.CarOwnerName = reader.GetString(1);
                    lv.JobNO = reader.GetString(2);
                    lv.Department = reader.GetString(3);
                    lv.CardNO = reader.GetString(4);
                    lv.CarPlateNO = reader.GetString(5);
                    lv.PlateColor = reader.GetString(6);
                    lv.Attribute = reader.GetString(7);
                    lv.Time = Convert.ToString(reader.GetDateTime(9));
                    list.Add(lv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return list;
        }
    }
}
