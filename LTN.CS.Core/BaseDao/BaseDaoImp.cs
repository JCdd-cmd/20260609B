using Common.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: BaseDaoImp 
*   作用： Dao基础实现
*   作者：016523-kolio
*	创建时间：2018/5/8 15:52:36
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    public abstract class BaseDaoImp : IBaseDao
    {
        #region 字段
        /// <summary>
        /// 日志对象
        /// </summary>
        protected ILog logObj;

        #endregion

        #region 构造函数
        /// <summary>
        /// 构造函数-空
        /// </summary>
        public BaseDaoImp()
        {
            logObj = LogManager.GetLogger(this.GetType());
        }
        #endregion

        #region 属性
        /// <summary>
        /// DataMap实例
        /// </summary>
        public BaseDataMapDao Basedao { set; get; }

        /// <summary>
        /// 数据库连接生成工厂
        /// </summary>
        public BaseDataMapDaoFactory BasedaoFactory { set; get; }

        /// <summary>
        /// 默认Maps文件的命名空间
        /// </summary>
        public virtual string DataMaperNameSpace
        {
            get
            {
                return string.Empty;
            }

            private set
            {
            }
        }

        #endregion

        #region 接口实现-IBaseDao

        /// <summary>
        /// 根据自定义SQL查询数量
        /// </summary>
        /// <returns></returns>
        public int Execute_QueryCountByCustomSQL(Hashtable  hashtable)
        {
            int rs = -1;
            try
            {
                if (hashtable == null || hashtable.Count == 0)
                {
                    rs = -1;
                }
                else
                {
                    rs = Basedao.dataMapper.QueryForObject<int>("Common.QueryCountByCustomSQL", hashtable);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rs;
        }

        /// <summary>
        /// 查询数据库时间
        /// </summary>
        /// <returns></returns>
        public DateTime Execute_DBTime()
        {
            DateTime rs = Basedao.dataMapper.QueryForObject<DateTime>("Common.DBDate", null);
            return rs;
        }


        /// <summary>
        /// 执行通用存储过程查询
        /// </summary>
        /// <returns></returns>
        public IList<Hashtable> Execute_ps_QueryData(Hashtable hashtable)
        {
            IList<Hashtable> rs = Basedao.dataMapper.QueryForList<Hashtable>("Common.ps_QueryData", hashtable);
            return rs;
        }

        /// <summary>
        /// 执行通用存储过程查询
        /// </summary>
        /// <returns></returns>
        public DataTable Execute_ps_QueryDataForDataTable(Hashtable hashtable)
        {
            DataTable rs = Basedao.dataMapper.QueryForDataTable("Common.ps_QueryDataForDataTable", hashtable);
            return rs;
        }


        /// <summary>
        /// 新增-Dao
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual object Execute_Insert(object parameterObject)
        {
            object rs = Basedao.dataMapper.Insert($"{this.DataMaperNameSpace}.Insert", parameterObject);
            return rs;
        }

        /// <summary>
        /// 修改-Dao
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual object Execute_Update(object parameterObject)
        {
            object rs = Basedao.dataMapper.Update($"{this.DataMaperNameSpace}.Update", parameterObject);
            return rs;
        }

        /// <summary>
        /// 删除-Dao
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual object Execute_Delete(object parameterObject)
        {
            object rs = Basedao.dataMapper.Delete($"{this.DataMaperNameSpace}.Delete", parameterObject);
            return rs;
        }

        /// <summary>
        /// 禁用
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual object Execute_Disabled(object parameterObject)
        {
            object rs = Basedao.dataMapper.Update($"{this.DataMaperNameSpace}.Disabled", parameterObject);
            return rs;
        }

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual object Execute_Exists(object parameterObject)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取最大值
        /// </summary>
        /// <returns></returns>
        public virtual object Execute_GetMaxID()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual IList<E> Execute_QueryForList<E>(object parameterObject)
        {
            IList<E> list = Basedao.dataMapper.QueryForList<E>($"{this.DataMaperNameSpace}.QueryForList", parameterObject);
            return list;
        }

        /// <summary>
        /// 查询所有-间隔
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <param name="skipResults"></param>
        /// <param name="maxResults"></param>
        /// <returns></returns>
        public virtual IList<E> Execute_QueryForList<E>(object parameterObject, int skipResults, int maxResults)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///  查询某个对象
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual E Execute_QueryForObject<E>(object parameterObject)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///  查询某个对象-主键
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        public virtual E Execute_QueryObjectById<E>(object parameterObject)
        {
            E rs = Basedao.dataMapper.QueryForObject<E>($"{this.DataMaperNameSpace}.QueryObjectById", parameterObject);
            return rs;
        }
        #endregion
    }
}
