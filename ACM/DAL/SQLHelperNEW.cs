using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using ACM.Tool;

namespace ACM.DAL
{
    public class SQLHelperNEW
    {
        /// 拼接字符串
        /// </summary>
        public static string connectionString = ConfigurationSettings.AppSettings["connectionstring"];
        public static string connectionString_NewRecord = ConfigurationSettings.AppSettings["connectionString_NewRecord"];
        /// <summary>
        /// 连接数据库
        /// </summary>
        public static SqlConnection GetConn(string connectstr)
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(connectstr);
                conn.Open();
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return conn;
        }

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        /// <param name="conn"></param>
        public static void CloseConn(SqlConnection conn)
        {
            try
            {
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }

        /// <summary>
        /// 增加数据
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="transaction"></param>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static bool insertData(SqlConnection conn, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            bool flag = false;
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = sql;
                    
                    if (parameters != null)
                    {
                        foreach (SqlParameter parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    if (cmd.ExecuteNonQuery() > 0)
                        flag = true;
                    else
                        flag = false;
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return flag;
        }


        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="transaction"></param>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static bool deleteData(SqlConnection conn, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            bool flag = false;
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = sql;
                   
                    if (parameters != null)
                    {
                        foreach (SqlParameter parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                    }
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return flag;
        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="transaction"></param>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static bool updateData(SqlConnection conn, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            bool flag = false;
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = sql;
                   
                    if (parameters != null)
                    {
                        foreach (SqlParameter parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    if (cmd.ExecuteNonQuery() > 0)
                        flag = true;
                    else
                        flag = false;
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return flag;
        }


        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static DataTable selectData(string sql, params SqlParameter[] parameters)
        {
            DataSet dataset = new DataSet();
            SqlConnection conn = null;
            try
            {
                using (conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.Clear();
                        if (parameters != null)
                        {
                            foreach (SqlParameter parameter in parameters)
                            {
                                cmd.Parameters.Add(parameter);
                            }
                        }
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dataset);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return dataset.Tables[0];
        }

        /// <summary>
        /// 查询新增加的记录
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static DataTable selectData_NewRecord(string sql, params SqlParameter[] parameters)
        {
            DataSet dataset = new DataSet();
            SqlConnection conn = null;
            try
            {
                using (conn = new SqlConnection(connectionString_NewRecord))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.Clear();
                        if (parameters != null)
                        {
                            foreach (SqlParameter parameter in parameters)
                            {
                                cmd.Parameters.Add(parameter);
                            }
                        }
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dataset);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            finally
            {
                CloseConn(conn); //关闭数据库连接
            }
            return dataset.Tables[0];
        }

        /// <summary>
        /// 查询一条数据
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// 
        public static SqlDataReader selectOneData(string sql, out SqlConnection conn, params SqlParameter[] parameters)
        {
            conn = null;
            SqlDataReader rd = null;
            try
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Clear();
                    if (parameters != null)
                    {
                        foreach (SqlParameter parameter in parameters)
                        {
                            cmd.Parameters.Add(parameter);
                        }
                    }
                    rd = cmd.ExecuteReader();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }

            return rd;
        }
    }
}
