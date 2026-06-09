using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Data;
using ACM.DAL;
using ACM.Entity;
using ACM.BLL.Interface;
using ACM.Tool;
namespace ACM.BLL.Implement
{
    public class CarCardDaolmpl:ICarCardDao
    {
        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        public bool insert_Info(CarCardVO carcard) 
        {
            SqlConnection conn = null;
            SqlTransaction st = null;
            bool flag=false;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("NO",carcard.NO),
                   new SqlParameter("CardNO",carcard.CardNO),
                   new SqlParameter("CarPlateNO",carcard.CarPlateNO),
                   new SqlParameter("CarOwnerName",carcard.CarOwnerName),
                   new SqlParameter("JobNO",carcard.JobNO),
                   new SqlParameter("Department",carcard.Department),
                   new SqlParameter("StartTime",carcard.StartTime),
                   new SqlParameter("EndTime",carcard.EndTime),
                   new SqlParameter("IssuingCardFlag",carcard.IssuingCardFlag),
                   new SqlParameter("CardLostFlag",carcard.CardLostFlag),
                   new SqlParameter("CancelFlag",carcard.CancelFlag),
                   new SqlParameter("State",carcard.State),
                   new SqlParameter("Note",carcard.Note)
                };
                flag = SQLHelper.insertData(conn, st, @"insert into MJ_CardInfo ([NO]
      ,[CardNO]
      ,[CarPlateNO]
      ,[CarOwnerName]
      ,[JobNO]
      ,[Department]
      ,[StartTime]
      ,[EndTime]
      ,[IssuingCardFlag]
      ,[CardLostFlag]
      ,[CancelFlag]
      ,[State]
      ,[Note]) values (@NO,@CardNO,@CarPlateNO,@CarOwnerName,@JobNO,@Department,@StartTime,@EndTime,@IssuingCardFlag,@CardLostFlag,@CancelFlag,@State,@Note)", parameter);
               
                st.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag=false;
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
        public bool delete_Info(CarCardVO carcard) 
        {
            bool flag = false;
            SqlConnection conn=null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                SqlParameter[] parameter = new SqlParameter[] 
                {
                    new SqlParameter("ID",carcard.ID)
                };
                flag = SQLHelper.deleteData(conn, st, "delete  from MJ_CardInfo where ID=@ID", parameter);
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
        /// 修改
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        public bool update_Info(CarCardVO carcard)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                const string sql = "update MJ_CardInfo set NO=@NO,CardNO=@CardNO,CarPlateNO=@CarPlateNO,CarOwnerName=@CarOwnerName,JobNO=@JobNO,Department=@Department,StartTime=@StartTime,EndTime=@EndTime,IssuingCardFlag=@IssuingCardFlag,CardLostFlag=@CardLostFlag,CancelFlag=@CancelFlag,State=@State,Note=@Note  where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",carcard.ID),
                   new SqlParameter("NO",carcard.NO),
                   new SqlParameter("CardNO",carcard.CardNO),
                   new SqlParameter("CarPlateNO",carcard.CarPlateNO),
                   new SqlParameter("CarOwnerName",carcard.CarOwnerName),
                   new SqlParameter("JobNO",carcard.JobNO),
                   new SqlParameter("Department",carcard.Department),
                   new SqlParameter("StartTime",carcard.StartTime),
                   new SqlParameter("EndTime",carcard.EndTime),
                   new SqlParameter("IssuingCardFlag",carcard.IssuingCardFlag),
                   new SqlParameter("CardLostFlag",carcard.CardLostFlag),
                   new SqlParameter("CancelFlag",carcard.CancelFlag),
                   new SqlParameter("State",carcard.State),
                   new SqlParameter("Note",carcard.Note) 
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


        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> select_Info()
        {
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 200  * from MJ_CardInfo order by ID desc", null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            CarCardVO cv = new CarCardVO()
                            {
                                ID = Convert.ToInt32(row["ID"]),
                                NO = Convert.ToString(row["NO"]),
                                CardNO = Convert.ToString(row["CardNO"]),
                                CarPlateNO = Convert.ToString(row["CarPlateNO"]),
                                CarOwnerName = Convert.ToString(row["CarOwnerName"]),
                                JobNO = Convert.ToString(row["JobNO"]),
                                Department = Convert.ToString(row["Department"]),
                                StartTime = Convert.ToDateTime(row["StartTime"]),
                                EndTime = Convert.ToDateTime(row["EndTime"]),
                                IssuingCardFlag = Convert.ToString(row["IssuingCardFlag"]),
                                CardLostFlag = Convert.ToString(row["CardLostFlag"]),
                                CancelFlag = Convert.ToString(row["CancelFlag"]),
                                State = Convert.ToString(row["State"]),
                                Note = Convert.ToString(row["Note"])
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
        /// 查询
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> select_ShowInfo()
        {
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select top 100 * from MJ_CardInfo order by ID desc", null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            CarCardVO cv = new CarCardVO()
                            {
                                ID = Convert.ToInt32(row["ID"]),
                                NO = Convert.ToString(row["NO"]),
                                CardNO = Convert.ToString(row["CardNO"]),
                                CarPlateNO = Convert.ToString(row["CarPlateNO"]),
                                CarOwnerName = Convert.ToString(row["CarOwnerName"]),
                                JobNO = Convert.ToString(row["JobNO"]),
                                Department = Convert.ToString(row["Department"]),
                                StartTime = Convert.ToDateTime(row["StartTime"]),
                                EndTime = Convert.ToDateTime(row["EndTime"]),
                                IssuingCardFlag = Convert.ToString(row["IssuingCardFlag"]),
                                CardLostFlag = Convert.ToString(row["CardLostFlag"]),
                                CancelFlag = Convert.ToString(row["CancelFlag"]),
                                State = Convert.ToString(row["State"]),
                                Note = Convert.ToString(row["Note"])
                            };
                            list.Add(cv);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }

            return list;
        }

        /// <summary>
        /// 根据卡号查询
        /// </summary>
        /// <returns></returns>
        public  IList<CarCardVO> selectCardNO_Info(CarCardVO carcard)
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("CardNO",carcard.CardNO)    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where CardNO=@CardNO order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// 根据卡号查询
        /// </summary>
        /// <returns></returns>
        public CarCardVO selectCardNO_Info(string CardNo)
        {
            SqlConnection conn = null;
            CarCardVO cv = null;
            try
            {
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("CardNO",CardNo)    
                };
                SqlDataReader reader = SQLHelper.selectOneData("select top 1 * from MJ_CardInfo where CardNO = @CardNO order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return cv;
        }


        /// <summary>
        /// 根据车牌号查询
        /// </summary>
        /// <returns></returns>
        public CarCardVO selectPlateNO_Info(string carPlateNO)
        {
            SqlConnection conn = null;
            CarCardVO cv = null;
            try
            {
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
                {
                    new SqlParameter("carPlateNO",carPlateNO)    
                };
                SqlDataReader reader = SQLHelper.selectOneData("select top 1 * from MJ_CardInfo where CarPlateNO = @carPlateNO order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");//记录异常
            }
            return cv;
        }


        /// <summary>
        /// 根据工号查询
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectJobNO_Info(CarCardVO carcard)
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("JobNO",String.Format("%{0}%", carcard.JobNO))    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where JobNO like @JobNO order by ID desc", out conn, parameter);
                if(reader!=null)
                {
                    while (reader.Read())
                    {
                        cv = new CarCardVO();
                        cv.ID = reader.GetInt32(0);
                        cv.NO = reader.GetString(1);
                        cv.CardNO = reader.GetString(2);
                        cv.CarPlateNO = reader.GetString(3);
                        cv.CarOwnerName = reader.GetString(4);
                        cv.JobNO = reader.GetString(5);
                        cv.Department = reader.GetString(6);
                        cv.StartTime = reader.GetDateTime(7);
                        cv.EndTime = reader.GetDateTime(8);
                        cv.IssuingCardFlag = reader.GetString(9);
                        cv.CardLostFlag = reader.GetString(10);
                        cv.CancelFlag = reader.GetString(11);
                        cv.State = reader.GetString(12);
                        cv.Note = reader.GetString(13);
                        list.Add(cv);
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
        /// 根据部门查询
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectDepartment_Info(string Department)
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("Department",String.Format("%{0}%", Department))    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select top 200 * from MJ_CardInfo where Department like @Department order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// 根据姓名查询
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectName_Info(string Name)
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("CarOwnerName",String.Format("%{0}%", Name))    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where CarOwnerName like @CarOwnerName order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// 查询需要更新的数据
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectUpdate_Info()
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlDataReader reader = SQLHelper.selectOneData("select top 20 * from MJ_CardInfo where ((IssuingCardFlag like  '______[0][1]') or (IssuingCardFlag like  '______[1][0]')or (IssuingCardFlag like  '______[0][0]')) order by ID desc ", out conn);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// //查询新发的卡记录数据
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectNewRecord_Info()
        {
            IList<CarCardVO> list = new List<CarCardVO>();
            const string strSql = @"SELECT MCC.IDNO AS CardNO,HRC.No AS CarPlateNO,HRP.Name AS CarOwnerName,HRP.NO AS JobNO,HRD.Name AS Department,MCC.IssueDate AS StartTime FROM MC.CardInfo AS MCC
                                    INNER JOIN HR.Car AS HRC ON HRC.PersonID = MCC.PersonID
                                    INNER JOIN HR.Person AS HRP ON HRP.ID=MCC.PersonID
                                    INNER JOIN HR.Dept AS HRD ON HRD.ID=HRP.DeptID
                                    INNER JOIN TC.CardInfo AS TCC ON TCC.ID=MCC.ID
                                    WHERE MCC.IssueDate > CONVERT(varchar(100), DATEADD(DAY, -1, GETDATE()), 23)  
                                    AND TCC.MacNOEx in('11010011011100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000'
				                                     , '11010011011100000011100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000'
				                                     , '11010011011100000000011110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000'
				                                     , '11010011011100000011111110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000')
                                    ORDER BY MCC.IssueDate DESC";
            try
            {
                using (DataTable dt = SQLHelper.selectData_NewRecord(strSql,null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            CarCardVO cv = new CarCardVO()
                            {
                                NO = "999999",
                                CardNO = Convert.ToString(row["CardNO"]).Trim(),
                                CarPlateNO = Convert.ToString(row["CarPlateNO"]).Trim().Replace("-",""),
                                CarOwnerName = Convert.ToString(row["CarOwnerName"]).Trim(),
                                JobNO = Convert.ToString(row["JobNO"]).Trim(),
                                Department = Convert.ToString(row["Department"]).Trim(),
                                StartTime = Convert.ToDateTime(row["StartTime"]),
                                EndTime = Convert.ToDateTime(row["StartTime"]).AddYears(2),
                                State = "00000011",
                                IssuingCardFlag = "00000000",
                                CardLostFlag = "00000000",
                                CancelFlag = "00000000",
                                Note = ""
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
        /// //查询挂失的卡记录数据
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectLostCard_Info()
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where ((CardLostFlag like  '______[0][1]') or (CardLostFlag like  '______[1][0]')or (CardLostFlag like  '______[1][1]')) order by ID desc ", out conn);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// //查询注销的卡记录数据
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectCancelCard_Info()
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where ((CancelFlag like  '______[0][1]') or (CancelFlag like  '______[1][0]')or (CancelFlag like  '______[1][1]')) order by ID desc ", out conn);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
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
        /// 查询状态异常的卡记录数据
        /// </summary>
        /// <returns></returns>
        public IList<CarCardVO> selectAbnormalCard_Info()
        {
            SqlConnection conn = null;
            IList<CarCardVO> list = new List<CarCardVO>();
            try
            {
                CarCardVO cv = null;
                conn = SQLHelper.GetConn();
                SqlDataReader reader = SQLHelper.selectOneData("select * from MJ_CardInfo where ((State like  '______[0][1]') or (State like  '______[1][0]')or (State like  '______[0][0]')) order by ID desc ", out conn);
                while (reader.Read())
                {
                    cv = new CarCardVO();
                    cv.ID = reader.GetInt32(0);
                    cv.NO = reader.GetString(1);
                    cv.CardNO = reader.GetString(2);
                    cv.CarPlateNO = reader.GetString(3);
                    cv.CarOwnerName = reader.GetString(4);
                    cv.JobNO = reader.GetString(5);
                    cv.Department = reader.GetString(6);
                    cv.StartTime = reader.GetDateTime(7);
                    cv.EndTime = reader.GetDateTime(8);
                    cv.IssuingCardFlag = reader.GetString(9);
                    cv.CardLostFlag = reader.GetString(10);
                    cv.CancelFlag = reader.GetString(11);
                    cv.State = reader.GetString(12);
                    cv.Note = reader.GetString(13);
                    list.Add(cv);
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
