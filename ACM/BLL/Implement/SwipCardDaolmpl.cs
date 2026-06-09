using System;
using System.Collections.Generic;
using System.Linq;
using ACM.DAL;
using ACM.Entity;
using ACM.BLL.Interface;
using ACM.Tool;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
namespace ACM.BLL.Implement
{
    class SwipCardDaolmpl : ISwipCardDao
    {
        public static string connectionString = ConfigurationSettings.AppSettings["connectionstring"];
        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
//        public bool insert_Info(BurshCardVO creditCard)
//        {
//            SqlConnection conn = null;
//            SqlTransaction st = null;
//            bool flag = false;
//            try
//            {
//                conn = SQLHelper.GetConn();
//                st = conn.BeginTransaction();
//                SqlParameter[] parameter = new SqlParameter[]
//                {
//                   new SqlParameter("CardNO",creditCard.CardNO),
//                   new SqlParameter("Attribute",creditCard.Attribute),
//                   new SqlParameter("CreditCardTime",creditCard.CreditCardTime),
//                };
//                flag = SQLHelper.insertData(conn, st, @"insert into MJ_BrushCardRecord ([CardNO]
//                ,[Attribute]
//                ,[CreditCardTime]) values (@CardNO,@Attribute,@CreditCardTime)", parameter);

//                st.Commit();
//            }
//            catch (Exception ex)
//            {
//                if (st != null)
//                {
//                    st.Rollback();
//                    flag = false;
//                }
//                Log.WriteLogTxt(ex, "");
//            }
//            finally
//            {
//                SQLHelper.CloseConn(conn);
//            }
//            return flag;
//        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        //public bool delete_Info(string CardNO)
        //{
        //    bool flag = false;
        //    SqlConnection conn = null;
        //    SqlTransaction st = null;
        //    try
        //    {
        //        conn = SQLHelper.GetConn();
        //        st = conn.BeginTransaction();
        //        SqlParameter[] parameter = new SqlParameter[] 
        //        {
        //            new SqlParameter("CardNO",CardNO)
        //        };
        //        flag = SQLHelper.deleteData(conn, st, "delete  from MJ_BrushCardRecord where CardNO=@CardNO", parameter);
        //        st.Commit();
        //    }
        //    catch (Exception ex)
        //    {
        //        if (st != null)
        //        {
        //            st.Rollback();
        //            flag = false;
        //        }
        //        Log.WriteLogTxt(ex, "");//记录异常
        //    }
        //    finally
        //    {
        //        SQLHelper.CloseConn(conn);
        //    }
        //    return flag;
        //}

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        //public bool delete_Info(SwipCard recordVO)
        //{
        //    bool flag = false;
        //    SqlConnection conn = null;
        //    SqlTransaction st = null;
        //    try
        //    {
        //        conn = SQLHelper.GetConn();
        //        st = conn.BeginTransaction();
        //        SqlParameter[] parameter = new SqlParameter[] 
        //        {
        //            new SqlParameter("ID",recordVO.IntId)
        //        };
        //        flag = SQLHelper.deleteData(conn, st, "delete  from MJ_SwipCard where ID=@ID", parameter);
        //        st.Commit();
        //    }
        //    catch (Exception ex)
        //    {
        //        if (st != null)
        //        {
        //            st.Rollback();
        //            flag = false;
        //        }
        //        Log.WriteLogTxt(ex, "");//记录异常
        //    }
        //    finally
        //    {
        //        SQLHelper.CloseConn(conn);
        //    }
        //    return flag;
        //}


        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public IList<BurshCardVO> select_Info()
        {
            IList<BurshCardVO> list = new List<BurshCardVO>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 200 C.CardNO,C.CarNO1,R.D_SwipTime from MJ_SwipCard as R inner join MJ_CardNew as C on R.I_LimitId=C.ID order by R.D_SwipTime desc",connectionString, null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            BurshCardVO cv = new BurshCardVO()
                            {
                               // ID = Convert.ToInt32(row["ID"]),
                                CardNO = Convert.ToString(row["CardNO"]),
                                CarPlateNO = Convert.ToString(row["CarNO1"]),
                               // CarOwnerName = Convert.ToString(row["CarOwnerName"]),
                                //JobNO = Convert.ToString(row["JobNO"]),
                                //Attribute = Convert.ToString(row["Attribute"]),
                                CreditCardTime = Convert.ToString(Convert.ToDateTime(row["D_SwipTime"]))
                            };
                            list.Add(cv);
                        }
                    }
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
        public IList<BurshCardVO> selectTime_Info(DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<BurshCardVO> list = new List<BurshCardVO>();
            try
            {
                BurshCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("startTime",startTime),
                    new SqlParameter("endTime",endTime)
                };
                SqlDataReader reader = SQLHelper.selectOneData("select  C.CardNO,C.CarNO1,R.D_SwipTime from MJ_SwipCard as R inner join MJ_CardNew as C on R.I_LimitId=C.ID where R.D_SwipTime > @startTime AND R.D_SwipTime < @endTime order by D_SwipTime desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new BurshCardVO();
                    //cv.ID = reader.GetInt32(0);
                    cv.CardNO = reader.GetString(0);
                    cv.CarPlateNO = reader.GetString(1);
                    //cv.CarOwnerName = reader.GetString(3);
                    //cv.JobNO = reader.GetString(4);
                   //cv.Attribute = reader.GetString(5);
                    cv.CreditCardTime = Convert.ToString(reader.GetDateTime(2));
                    list.Add(cv);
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
        /// <param name="CardNO"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IList<BurshCardVO> selectCardNoAndTime_Info(string JobNO, DateTime startTime, DateTime endTime)
        {
            SqlConnection conn = null;
            IList<BurshCardVO> list = new List<BurshCardVO>();
            try
            {
                BurshCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("CardNO",String.Format("%{0}%", JobNO)),
                new SqlParameter("startTime",startTime),
                new SqlParameter("endTime",endTime)
            };
                SqlDataReader reader = SQLHelper.selectOneData("select  C.CardNO,C.CarNO1,R.D_SwipTime from MJ_SwipCard as R inner join MJ_CardNew as C on R.I_LimitId=C.ID where C.CardNO like @CardNO AND R.D_SwipTime > @startTime AND R.D_SwipTime < @endTime order by R.D_SwipTime desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new BurshCardVO();
                    //cv.ID = reader.GetInt32(0);
                    cv.CardNO = reader.GetString(0);
                    cv.CarPlateNO = reader.GetString(1);
                    //cv.CarOwnerName = reader.GetString(3);
                   // cv.JobNO = reader.GetString(4);
                    //cv.Attribute = reader.GetString(5);
                    cv.CreditCardTime = Convert.ToString(reader.GetDateTime(2));
                    list.Add(cv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return list;
        }



        /// <summary>
        /// 根据姓名和时间查询
        /// </summary>
        /// <param name="CardNO"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        //public IList<BurshCardVO> selectNameAndTime_Info(string name, DateTime startTime, DateTime endTime)
        //{
        //    SqlConnection conn = null;
        //    IList<BurshCardVO> list = new List<BurshCardVO>();
        //    try
        //    {
        //        BurshCardVO cv = null;
        //        conn = SQLHelper.GetConn();
        //        SqlParameter[] parameter = new SqlParameter[]
        //    {
        //        new SqlParameter("name",String.Format("%{0}%", name)),
        //        new SqlParameter("startTime",startTime),
        //        new SqlParameter("endTime",endTime)
        //    };
        //        SqlDataReader reader = SQLHelper.selectOneData("select R.ID,C.CardNO,C.CarPlateNO,C.CarOwnerName,C.JobNO,R.Attribute,R.CreditCardTime from MJ_BrushCardRecord as R inner join MJ_CardInfo as C on R.CardNO=C.CardNO where CarOwnerName like @name AND R.CreditCardTime > @startTime AND R.CreditCardTime < @endTime order by CreditCardTime desc", out conn, parameter);
        //        while (reader.Read())
        //        {
        //            cv = new BurshCardVO();
        //            cv.ID = reader.GetInt32(0);
        //            cv.CardNO = reader.GetString(1);
        //            cv.CarPlateNO = reader.GetString(2);
        //            cv.CarOwnerName = reader.GetString(3);
        //            cv.JobNO = reader.GetString(4);
        //            cv.Attribute = reader.GetString(5);
        //            cv.CreditCardTime = Convert.ToString(reader.GetDateTime(6));
        //            list.Add(cv);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.WriteLogTxt(ex, "");//记录异常
        //    }
        //    return list;
        //}
    }
}
