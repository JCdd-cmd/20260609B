using Common.Logging;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseService  
*   模块名称: BaseServiceImpl 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/9 11:22:19
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseService
{
    [Services()]
    public abstract class BaseServiceImpl<T> : IBaseService
        where T : IBaseDao
    {
        #region 字段
        /// <summary>
        /// 日志对象
        /// </summary>
        protected ILog logObj;
        #endregion

        #region 属性
        /// <summary>
        /// MainDao对象
        /// </summary>
        public T MainDao { get; set; }

        #endregion

        #region 构造函数
        /// <summary>
        /// 构造函数-空
        /// </summary>
        public BaseServiceImpl()
        {
            logObj = LogManager.GetLogger(this.GetType());
        }
        #endregion

        #region 接口实现-IBaseService

        /// <summary>
        /// 执行通用查询存储过程
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public IList<Hashtable> Affairs_ps_QueryData(Hashtable hashtable)
        {
            IList<Hashtable> rs = null;
            try
            {
                rs = MainDao.Execute_ps_QueryData(hashtable);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
             //   throw ex

            }
            return rs;
        }

        /// <summary>
        /// 执行通用查询存储过程
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public DataTable Affairs_ps_QueryDataForDataTable(Hashtable hashtable)
        {
            DataTable rs = null;
            try
            {
                rs = MainDao.Execute_ps_QueryDataForDataTable(hashtable);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
              //  throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 根据自定义SQL查询数量
        /// </summary>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public int Affairs_QueryCountByCustomSQL(Hashtable hashtable)
        {
            int rs = -1;
            try
            {
                rs = MainDao.Execute_QueryCountByCustomSQL(hashtable);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
             //   throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 获取数据库时间
        /// </summary>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public DateTime? Affairs_DBTime()
        {
            DateTime? dateTime = null;
            try
            {
                dateTime = MainDao.Execute_DBTime();
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
               // throw ex;
            }
            return dateTime;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = true)]
        public virtual object Affairs_Delete<E>(E parameterObject)
        {
            object rs = null;
            try
            {
                rs = MainDao.Execute_Delete(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                
            }
            return rs;
        }

        /// <summary>
        /// 禁用
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = true)]
        public virtual object Affairs_Disabled<E>(E parameterObject)
        {
            object rs = null;
            try
            {
                rs = MainDao.Execute_Disabled(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                //throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = true)]
        public virtual object Affairs_Insert<E>(E parameterObject)
        {
            object rs = null;
            try
            {
                rs = MainDao.Execute_Insert(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
               // throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = true)]
        public virtual object Affairs_Update<E>(E parameterObject)
        {
            object rs = null;
            try
            {
                rs = MainDao.Execute_Update(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
               // throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 查询实体-根据Id
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public virtual E Affairs_QueryObjectById<E>(object parameterObject)
        {
            E rs = default(E);
            try
            {
                rs = MainDao.Execute_QueryObjectById<E>(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                //throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        [ServicesTransaction(UseTransaction = false)]
        public IList<E> Affairs_QueryForList<E>(object parameterObject)
        {
            IList<E> rs = default(IList<E>);
            try
            {
                rs = MainDao.Execute_QueryForList<E>(parameterObject);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                //throw ex;
            }
            return rs;
        }
        #endregion
    }
}
