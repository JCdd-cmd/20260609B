using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ACM.BLL.Interface;
using ACM.Entity;
using System.Configuration;
using System.Data.SqlClient;
using ACM.DAL;
using ACM.Tool;
using System.Data;

namespace ACM.BLL.Implement
{

    public class MJ_CardNewDaoImpl : IMJ_CardNew
    {
        /// 拼接字符串
        /// </summary>
        public static string connectionString = ConfigurationSettings.AppSettings["connectionstring"];
        public static string connectionString_NewRecord = ConfigurationSettings.AppSettings["connectionString_NewRecord"];
       
        public IList<MJ_CardNew> selectALL_Info()
        {
            IList<MJ_CardNew> list = new List<MJ_CardNew>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 500  * from MJ_CardNew order by ID desc",connectionString, null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            MJ_CardNew cv = new MJ_CardNew();


                            cv.ID = Convert.ToInt32(row["ID"]);
                            if (row["CardNO"] != null)
                            {
                                cv.CardNO = Convert.ToString(row["CardNO"]);
                            }
                            cv.CardNO = row["CardNO"] == DBNull.Value ? "" : Convert.ToString(row["CardNO"]);
                            cv.IDNO = row["IDNO"] == DBNull.Value ? "" : Convert.ToString(row["IDNO"]);
                            cv.IdentityNO = row["IdentityNO"] == DBNull.Value ? "" : Convert.ToString(row["IdentityNO"]);
                            cv.CarNO1 = row["CarNO1"] == DBNull.Value ? "" : Convert.ToString(row["CarNO1"]);
                            cv.CarNO2 = row["CarNO2"] == DBNull.Value ? "" : Convert.ToString(row["CarNO2"]);
                            cv.CarNO3 = row["CarNO3"] == DBNull.Value ? "" : Convert.ToString(row["CarNO3"]);
                            cv.CardTypeID = row["CardTypeID"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeID"]);
                            cv.CardTypeName = row["CardTypeName"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeName"]);
                            cv.EndDate = row["EndDate"] == DBNull.Value ? "" : Convert.ToString(row["EndDate"]);
                            cv.count1 = row["count1"] == DBNull.Value ? 0 : Convert.ToInt32(row["count1"]);
                            cv.count2 = row["count2"] == DBNull.Value ? 0 : Convert.ToInt32(row["count2"]);
                            cv.CardFlag1 = row["CardFlag1"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag1"]);
                            cv.CardFlag2 = row["CardFlag2"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag2"]);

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

        public IList<MJ_CardNew> selectNO_Info()
        {
            IList<MJ_CardNew> list = new List<MJ_CardNew>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 200 * from MJ_CardNew where  CardFlag1=0 or CardFlag2=0  order by count1,count2 desc", connectionString,null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            MJ_CardNew cv = new MJ_CardNew();
                            

                                cv.ID = Convert.ToInt32(row["ID"]);
                                if(row["CardNO"]!=null)
                                {
                                     cv.CardNO = Convert.ToString(row["CardNO"]);
                                }
                                cv.CardNO=row["CardNO"]== DBNull.Value ?"":Convert.ToString(row["CardNO"]);
                                cv.IDNO =row["IDNO"]== DBNull.Value ?"": Convert.ToString(row["IDNO"]);
                                cv.IdentityNO = row["IdentityNO"]== DBNull.Value ?"":Convert.ToString(row["IdentityNO"]);
                                cv.CarNO1 = row["CarNO1"]== DBNull.Value ?"":Convert.ToString(row["CarNO1"]);
                                cv.CarNO2 = row["CarNO2"]== DBNull.Value ?"":Convert.ToString(row["CarNO2"]);
                                cv.CarNO3 =row["CarNO3"]== DBNull.Value ?"": Convert.ToString(row["CarNO3"]);
                                cv.CardTypeID =row["CardTypeID"]== DBNull.Value ?"": Convert.ToString(row["CardTypeID"]);
                                cv.CardTypeName = row["CardTypeName"]== DBNull.Value ?"":Convert.ToString(row["CardTypeName"]);
                                cv.EndDate = row["EndDate"]== DBNull.Value ?"":Convert.ToString(row["EndDate"]);
                                cv.count1 = row["count1"]== DBNull.Value ?0:Convert.ToInt32(row["count1"]);
                                cv.count2 =row["count2"]== DBNull.Value ?0: Convert.ToInt32(row["count2"]);
                                cv.CardFlag1 =row["CardFlag1"]== DBNull.Value ?0: Convert.ToInt32(row["CardFlag1"]);
                                cv.CardFlag2 = row["CardFlag2"]== DBNull.Value ?0:Convert.ToInt32(row["CardFlag2"]);
                            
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

        public IList<MJ_CardNew> selectCar_Info(string name)
        {
            throw new NotImplementedException();
        }


        public bool updatecount1_Info(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  count1=count1+1  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("count1",carcard.count1) 
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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

        public bool updateflag1_Info(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  CardFlag1=@CardFlag1  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("CardFlag1",carcard.CardFlag1) 
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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

        public bool updatecount2_Info(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  count2=count2+1  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("count2",carcard.count2) 
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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
        public bool updatecount2all_Info(string id)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  count2=count2+1  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",id),
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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
        public static bool updatebalancetime(DateTime dt)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  Temp set  Balancetime=@Balancetime";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("Balancetime",dt),
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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
        public bool updateflag2_Info(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  CardFlag2=@CardFlag2  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("CardFlag2",carcard.CardFlag2) 
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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


        public IList<MJ_CardNew> selectNO1_Info()
        {
            IList<MJ_CardNew> list = new List<MJ_CardNew>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select  * from MJ_CardNew where  CardFlag1=0  order by count1 desc",connectionString, null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            MJ_CardNew cv = new MJ_CardNew();


                            cv.ID = Convert.ToInt32(row["ID"]);
                            if (row["CardNO"] != null)
                            {
                                cv.CardNO = Convert.ToString(row["CardNO"]);
                            }
                            cv.CardNO = row["CardNO"] == DBNull.Value ? "" : Convert.ToString(row["CardNO"]);
                            cv.IDNO = row["IDNO"] == DBNull.Value ? "" : Convert.ToString(row["IDNO"]);
                            cv.IdentityNO = row["IdentityNO"] == DBNull.Value ? "" : Convert.ToString(row["IdentityNO"]);
                            cv.CarNO1 = row["CarNO1"] == DBNull.Value ? "" : Convert.ToString(row["CarNO1"]);
                            cv.CarNO2 = row["CarNO2"] == DBNull.Value ? "" : Convert.ToString(row["CarNO2"]);
                            cv.CarNO3 = row["CarNO3"] == DBNull.Value ? "" : Convert.ToString(row["CarNO3"]);
                            cv.CardTypeID = row["CardTypeID"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeID"]);
                            cv.CardTypeName = row["CardTypeName"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeName"]);
                            cv.EndDate = row["EndDate"] == DBNull.Value ? "" : Convert.ToString(row["EndDate"]);
                            cv.count1 = row["count1"] == DBNull.Value ? 0 : Convert.ToInt32(row["count1"]);
                            cv.count2 = row["count2"] == DBNull.Value ? 0 : Convert.ToInt32(row["count2"]);
                            cv.CardFlag1 = row["CardFlag1"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag1"]);
                            cv.CardFlag2 = row["CardFlag2"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag2"]);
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

        public IList<MJ_CardNew> selectNO2_Info()
        {
            IList<MJ_CardNew> list = new List<MJ_CardNew>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 1 * from MJ_CardNew where  CardFlag2=0   order by count2 desc",connectionString, null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            MJ_CardNew cv = new MJ_CardNew();


                            cv.ID = Convert.ToInt32(row["ID"]);
                            if (row["CardNO"] != null)
                            {
                                cv.CardNO = Convert.ToString(row["CardNO"]);
                            }
                            cv.CardNO = row["CardNO"] == DBNull.Value ? "" : Convert.ToString(row["CardNO"]);
                            cv.IDNO = row["IDNO"] == DBNull.Value ? "" : Convert.ToString(row["IDNO"]);
                            cv.IdentityNO = row["IdentityNO"] == DBNull.Value ? "" : Convert.ToString(row["IdentityNO"]);
                            cv.CarNO1 = row["CarNO1"] == DBNull.Value ? "" : Convert.ToString(row["CarNO1"]);
                            cv.CarNO2 = row["CarNO2"] == DBNull.Value ? "" : Convert.ToString(row["CarNO2"]);
                            cv.CarNO3 = row["CarNO3"] == DBNull.Value ? "" : Convert.ToString(row["CarNO3"]);
                            cv.CardTypeID = row["CardTypeID"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeID"]);
                            cv.CardTypeName = row["CardTypeName"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeName"]);
                            cv.EndDate = row["EndDate"] == DBNull.Value ? "" : Convert.ToString(row["EndDate"]);
                            cv.count1 = row["count1"] == DBNull.Value ? 0 : Convert.ToInt32(row["count1"]);
                            cv.count2 = row["count2"] == DBNull.Value ? 0 : Convert.ToInt32(row["count2"]);
                            cv.CardFlag1 = row["CardFlag1"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag1"]);
                            cv.CardFlag2 = row["CardFlag2"] == DBNull.Value ? 0 : Convert.ToInt32(row["CardFlag2"]);
                            list.Add(cv);
                            //修改flag=1
                           // updateFlag2(cv.ID);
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


        //public static bool updateFlag2(int dt)
        //{
        //    bool flag = false;
        //    SqlConnection conn = null;
        //    SqlTransaction st = null;
        //    try
        //    {
        //        conn = SQLHelperNEW.GetConn(connectionString);
        //        st = conn.BeginTransaction();
        //        const string sql = "update  MJ_CardNew set  CardFlag2=1 where ID=@id";
        //        SqlParameter[] parameter = new SqlParameter[]
        //        {
        //           new SqlParameter("id",dt),
        //        };
        //        flag = SQLHelper.updateData(conn, st, sql, parameter);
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


        //public bool updateflag1bytime()
        //{
        //    bool flag = false;
        //    SqlConnection conn = null;
        //    SqlTransaction st = null;
        //    try
        //    {
        //        conn = SQLHelperNEW.GetConn(connectionString);
        //        st = conn.BeginTransaction();
           
        //        using (DataTable dt = SQLHelper.selectData("SELECT  A.ID,B.[NO],A.IDNO,B.IdentityNO,c.CarNO, c.CardTypeID,c.CardTypeName,CONVERT(varchar(100), c.EndDate, 112)+'0000' timw ,c.CardBalanceDate from [172.18.200.73].[jsoctnet420].MC.CardInfo A,[172.18.200.73].[jsoctnet420].HR.Person B,[172.18.200.73].[jsoctnet420].tc.CardInfo C  WHERE A.PersonID=B.ID AND a.ID=c.IssueID and SUBSTRING(c.MacNO  ,34 ,2) = '11'  and c.CardBalanceDate>(select top 1 balancetime from temp  order by c.CardBalanceDate desc)", null))
        //        {
        //            if (dt != null)
        //            {
        //                for (int i = 0; i < dt.Rows.Count; i++)
        //                {
        //                    DataRow row = dt.Rows[i];
        //                    MJ_CardNew cv = new MJ_CardNew();
        //                    cv.ID = Convert.ToInt32(row["ID"]);
        //                    cv.CardNO = row["NO"] == DBNull.Value ? "" : Convert.ToString(row["NO"]);
        //                    cv.IDNO = row["IDNO"] == DBNull.Value ? "" : Convert.ToString(row["IDNO"]);
        //                    cv.IdentityNO = row["IdentityNO"] == DBNull.Value ? "" : Convert.ToString(row["IdentityNO"]);
        //                    cv.CarNO1 = row["CarNO"] == DBNull.Value ? "" : Convert.ToString(row["CarNO"]);
        //                    cv.CardTypeID = row["CardTypeID"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeID"]);
        //                    cv.CardTypeName = row["CardTypeName"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeName"]);
        //                    if (cv.CardTypeID == "1")
        //                        cv.EndDate = "202812310000";
        //                    else
        //                        cv.EndDate = row["timw"] == DBNull.Value ? "" : Convert.ToString(row["timw"]);
                          
        //                    string sql = String.Format("SELECT * FROM [NG_NEW].[dbo].[MJ_CardNew] where ID={0}",  cv.ID);
        //                    DataTable cc = SQLHelper.selectData(sql);
                            
        //                    if(cc!=null)
        //                    {
        //                        updateMJ_CardNew(cv);
        //                    }
        //                    else
        //                    {
        //                        insert_Info(cv);
        //                    }

                            
        //                }
        //            }
        //        }
        //        using (DataTable dt = SQLHelper.selectData("SELECT top 1 CardBalanceDate FROM [172.18.200.73].[jsoctnet420].[TC].[CardInfo] order by  CardBalanceDate desc", null))
        //        {
        //            if (dt != null)
        //            {
        //                for (int i = 0; i < dt.Rows.Count; i++)
        //                {
        //                    DataRow row = dt.Rows[i];
        //                    updatebalancetime(Convert.ToDateTime(row["CardBalanceDate"]));
        //                }

        //            }

        //        }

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


        public bool updateFlag2(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  CardFlag2=1  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID)
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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

        public bool updateflag1bytime()
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;

            SqlConnection conn2 = null;
            SqlTransaction st2 = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                conn2 = SQLHelperNEW.GetConn(connectionString_NewRecord);
                st = conn.BeginTransaction();
                st2 = conn2.BeginTransaction();
                string tempTime="";
                //从本地查询temp时间
                using (DataTable dt = SQLHelper.selectData("select top 1 Balancetime from temp", connectionString,null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            tempTime = row["Balancetime"].ToString();
                        }
                    }
                }
                //73  cast('2012-11-11 00:00:00' as datetime)
                string s73 = string.Format(@"SELECT  A.ID,B.[NO],A.IDNO,B.IdentityNO,c.CarNO, c.CardTypeID,c.CardTypeName,CONVERT(varchar(100), c.EndDate, 112)+'0000' timw ,c.CardBalanceDate from MC.CardInfo A,HR.Person B,tc.CardInfo C  WHERE A.PersonID=B.ID AND a.ID=c.IssueID and SUBSTRING(c.MacNO  ,34 ,2) = '11'  and c.CardBalanceDate>'{0}'", tempTime);
                using (DataTable dt = SQLHelper.selectData(s73, connectionString_NewRecord, null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            MJ_CardNew cv = new MJ_CardNew();
                            cv.ID = Convert.ToInt32(row["ID"]);
                            cv.CardNO = row["NO"] == DBNull.Value ? "" : Convert.ToString(row["NO"]);
                            cv.IDNO = row["IDNO"] == DBNull.Value ? "" : Convert.ToString(row["IDNO"]);
                            cv.IdentityNO = row["IdentityNO"] == DBNull.Value ? "" : Convert.ToString(row["IdentityNO"]);
                            cv.CarNO1 = row["CarNO"] == DBNull.Value ? "" : Convert.ToString(row["CarNO"]);
                            cv.CardTypeID = row["CardTypeID"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeID"]);
                            cv.CardTypeName = row["CardTypeName"] == DBNull.Value ? "" : Convert.ToString(row["CardTypeName"]);
                            if (cv.CardTypeID == "1")
                                cv.EndDate = "202812310000";
                            else
                                cv.EndDate = row["timw"] == DBNull.Value ? "" : Convert.ToString(row["timw"]);

                            string sql = String.Format("SELECT * FROM [MJ_CardNew] where ID={0}", cv.ID);
                            DataTable cc = SQLHelper.selectData(sql,connectionString);

                            if (cc != null  && cc.Rows.Count>0)
                            {
                                updateMJ_CardNew(cv);
                            }
                            else
                            {
                                insert_Info(cv);
                            }


                        }
                    }
                }

                using (DataTable dt = SQLHelper.selectData("SELECT top 1 CardBalanceDate FROM [TC].[CardInfo] order by  CardBalanceDate desc", connectionString_NewRecord,null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            updatebalancetime(Convert.ToDateTime(row["CardBalanceDate"]));
                        }

                    }

                }

                st.Commit();
                st2.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag = false;
                }
                if (st2 != null)
                {
                    st2.Rollback();
                    flag = false;
                }
                Log.WriteLogTxt(ex, "");//记录异常
            }
            finally
            {
                SQLHelperNEW.CloseConn(conn);
                SQLHelperNEW.CloseConn(conn2);
            }
            return flag;
        }


        public bool updateMJ_CardNew(MJ_CardNew carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  CardNO=@CardNO,IDNO=@IDNO,IdentityNO=@IdentityNO,CarNO1=@CarNO1,CardTypeID=@CardTypeID,CardTypeName=@CardTypeName,EndDate=@EndDate,count1=0,count2=0,CardFlag1=0,CardFlag2=0  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("CardNO",carcard.CardNO) ,
                   new SqlParameter("IDNO",carcard.IDNO),
                   new SqlParameter("IdentityNO",carcard.IdentityNO) ,
                   new SqlParameter("CarNO1",carcard.CarNO1),
                   new SqlParameter("CardTypeID",carcard.CardTypeID) ,
                   new SqlParameter("CardTypeName",carcard.CardTypeName),
                   new SqlParameter("EndDate",carcard.EndDate), 
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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

        public bool insert_Info(MJ_CardNew carcard)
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
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("CardNO",carcard.CardNO) ,
                   new SqlParameter("IDNO",carcard.IDNO),
                   new SqlParameter("IdentityNO",carcard.IdentityNO) ,
                   new SqlParameter("CarNO1",carcard.CarNO1),
                   new SqlParameter("CardTypeID",carcard.CardTypeID) ,
                   new SqlParameter("CardTypeName",carcard.CardTypeName),
                   new SqlParameter("EndDate",carcard.EndDate), 
                   new SqlParameter("count1",carcard.count1),
                   new SqlParameter("count2",carcard.count2),
                   new SqlParameter("CardFlag1",carcard.CardFlag1),
                   new SqlParameter("CardFlag2",carcard.CardFlag2)
                };
                flag = SQLHelper.insertData(conn, st, @"insert into MJ_CardNew ([ID]
      ,[CardNO]
      ,[IDNO]
      ,[IdentityNO]
      ,[CarNO1]
      ,[CardTypeID]
      ,[CardTypeName]
      ,[EndDate]
      ,[count1]
      ,[count2]
      ,[CardFlag1]
      ,[CardFlag2]) values (@ID,@CardNO,@IDNO,@IdentityNO,@CarNO1,@CardTypeID,@CardTypeName,@EndDate,@count1,@count2,@CardFlag1,@CardFlag2)", parameter);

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



        public bool insert_SwipCard(SwipCard carcard)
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
                   new SqlParameter("I_BanId",carcard.BanId),
                   new SqlParameter("I_KeyId",carcard.KeyId) ,
                   new SqlParameter("I_LimitId",carcard.LimitId),
                   new SqlParameter("C_GoCity",carcard.GoCity),
                   new SqlParameter("D_SwipTime",carcard.swipTime)
                };
                flag = SQLHelper.insertData(conn, st, @"insert into MJ_SwipCard ([I_BanId]
      ,[I_KeyId]
      ,[I_LimitId]
      ,[C_GoCity],[D_SwipTime]) values (@I_BanId,@I_KeyId,@I_LimitId,@C_GoCity,@D_SwipTime)", parameter);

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


        public  bool updateFlagWei0()
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelperNEW.GetConn(connectionString);
                st = conn.BeginTransaction();
                const string sql = "update  MJ_CardNew set  CardFlag2=0";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   
                };
                flag = SQLHelper.updateData(conn, st, sql, parameter);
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
    }
}
