using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using ACM.DAL;
using System.Data;
using ACM.BLL.Interface;
using ACM.Entity;
using ACM.Tool;
namespace ACM.BLL.Implement
{
    class ManagerDaolmpl : IManagerDao
    {
        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        public bool insert_Info(ManagerVO manager) 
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
                   new SqlParameter("Name",manager.Name),
                   new SqlParameter("NO",manager.NO),
                   new SqlParameter("PWD",manager.PWD),
                   new SqlParameter("Limit",manager.Limit),
                   new SqlParameter("StartTime",manager.StartTime),
                   new SqlParameter("EndTime",manager.EndTime),
                   new SqlParameter("StateFlag",manager.StateFlag)
                };
                flag = SQLHelper.insertData(conn, st, @"insert into HR_Person ([Name]
      ,[NO]
      ,[PWD]
      ,[Limit]
      ,[StartTime]
      ,[EndTime]
      ,[StateFlag]) values (@Name,@NO,@PWD,@Limit,@StartTime,@EndTime,@StateFlag)", parameter);
                st.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag=false;
                }
                Log.WriteLogTxt(ex, "");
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
        public bool delete_Info(ManagerVO manager) 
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
                    new SqlParameter("NO",manager.NO)
                };
                flag = SQLHelper.deleteData(conn, st, "delete  from HR_Person where NO=@NO", parameter);
                st.Commit();
            }
            catch (Exception ex)
            {
                if (st != null)
                {
                    st.Rollback();
                    flag = false;
                }
                Log.WriteLogTxt(ex, "");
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
        public bool update_Info(ManagerVO manager)
        {
            bool flag = false;
            SqlConnection conn = null;
            SqlTransaction st = null;
            try
            {
                conn = SQLHelper.GetConn();
                st = conn.BeginTransaction();
                const string sql = "update HR_Person set Name=@Name,NO=@NO,PWD=@PWD,Limit=@Limit,StartTime=@StartTime,EndTime=@EndTime,StateFlag=@StateFlag where ID=@ID ";
                SqlParameter[] parameter = new SqlParameter[]
                {
                   new SqlParameter("ID",manager.ID),
                   new SqlParameter("Name",manager.Name),
                   new SqlParameter("NO",manager.NO),
                   new SqlParameter("PWD",manager.PWD),
                   new SqlParameter("Limit",manager.Limit),
                   new SqlParameter("StartTime",manager.StartTime),
                   new SqlParameter("EndTime",manager.EndTime),
                   new SqlParameter("StateFlag",manager.StateFlag)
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
                Log.WriteLogTxt(ex, "");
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
        public IList<ManagerVO> select_Info()
        {
            IList<ManagerVO> list = new List<ManagerVO>();
            try
            {
                using (DataTable dt = SQLHelper.selectData("select * from HR_Person order by ID desc", null))
                {
                    if (dt != null)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            ManagerVO manager = new ManagerVO()
                            {
                                ID = Convert.ToInt32(row["ID"]),
                                Name = Convert.ToString(row["Name"]),
                                NO = Convert.ToString(row["NO"]),
                                PWD = Convert.ToString(row["PWD"]),
                                Limit=Convert.ToString(row["Limit"]),
                                StartTime = Convert.ToDateTime(row["StartTime"]),
                                EndTime = Convert.ToDateTime(row["EndTime"]),
                                StateFlag = Convert.ToString(row["StateFlag"])
                            };
                            list.Add(manager);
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
        /// 查询一条对象
        /// </summary>
        /// <returns></returns>
        public ManagerVO selectOne_Info(ManagerVO manager)
        {
            SqlConnection conn=null;
            ManagerVO mv = null; 
            try
            {
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("NO",manager.NO)    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from HR_Person where NO=@NO order by ID desc", out conn, parameter);
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        mv = new ManagerVO();
                        mv.ID = reader.GetInt32(0);
                        mv.Name = reader.GetString(1);
                        mv.NO = reader.GetString(2);
                        mv.PWD = reader.GetString(3);
                        mv.Limit = reader.GetString(4);
                        mv.StartTime = reader.GetDateTime(5);
                        mv.EndTime = reader.GetDateTime(6);
                        mv.StateFlag = reader.GetString(7);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return mv;
        }




        /// <summary>
        /// 根据编号查询
        /// </summary>
        /// <returns></returns>
        public IList<ManagerVO> selectNoOne_Info(ManagerVO manager)
        {
            SqlConnection conn = null;
            IList<ManagerVO> list = new List<ManagerVO>();
            try
            {
                ManagerVO mv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("NO",String.Format("%{0}%", manager.NO))    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from HR_Person where NO like @NO order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    mv = new ManagerVO();
                    mv.ID = reader.GetInt32(0);
                    mv.Name = reader.GetString(1);
                    mv.NO = reader.GetString(2);
                    mv.PWD = reader.GetString(3);
                    mv.Limit = reader.GetString(4);
                    mv.StartTime = reader.GetDateTime(5);
                    mv.EndTime = reader.GetDateTime(6);
                    mv.StateFlag = reader.GetString(7);
                    list.Add(mv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return list;
        }


        /// <summary>
        /// 根据姓名查询
        /// </summary>
        /// <returns></returns>
        public IList<ManagerVO> selectName_Info(string name)
        {
            SqlConnection conn = null;
            IList<ManagerVO> list = new List<ManagerVO>();
            try
            {
                ManagerVO mv = null;
                conn = SQLHelper.GetConn();
                SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("name",String.Format("%{0}%", name))    
            };
                SqlDataReader reader = SQLHelper.selectOneData("select * from HR_Person where Name like @name order by ID desc", out conn, parameter);
                while (reader.Read())
                {
                    mv = new ManagerVO();
                    mv.ID = reader.GetInt32(0);
                    mv.Name = reader.GetString(1);
                    mv.NO = reader.GetString(2);
                    mv.PWD = reader.GetString(3);
                    mv.Limit = reader.GetString(4);
                    mv.StartTime = reader.GetDateTime(5);
                    mv.EndTime = reader.GetDateTime(6);
                    mv.StateFlag = reader.GetString(7);
                    list.Add(mv);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return list;
        }
    }
}
