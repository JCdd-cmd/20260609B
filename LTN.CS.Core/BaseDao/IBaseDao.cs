using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.TestEntrance.Common  
*   模块名称: IBaseDao 
*   作用：Dao的基础接口
*   作者：016523-kolio
*	创建时间：2018/5/6 10:38:08
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    public interface IBaseDao
    {
        /// <summary>
        /// 执行通用存储过程查询
        /// </summary>
        /// <returns></returns>
        IList<Hashtable> Execute_ps_QueryData(Hashtable hashtable);

        /// <summary>
        /// 执行通用存储过程查询
        /// </summary>
        /// <returns></returns>
        DataTable Execute_ps_QueryDataForDataTable(Hashtable hashtable);

        /// <summary>
        /// 获取最大ID
        /// </summary>
        /// <returns></returns>
        object Execute_GetMaxID();

        /// <summary>
        /// 检查是否存在
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Execute_Exists(object parameterObject);

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Execute_Insert(object parameterObject);

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Execute_Update(object parameterObject);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Execute_Delete(object parameterObject);

        /// <summary>
        /// 作废
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Execute_Disabled(object parameterObject);


        /// <summary>
        /// 根据主键查询实体
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        E Execute_QueryObjectById<E>(object parameterObject);

        /// <summary>
        /// 查询集合
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        IList<E> Execute_QueryForList<E>(object parameterObject);

        /// <summary>
        /// 间隔查询集合
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <param name="skipResults"></param>
        /// <param name="maxResults"></param>
        /// <returns></returns>
        IList<E> Execute_QueryForList<E>(object parameterObject, int skipResults, int maxResults);

        /// <summary>
        /// 查询实体
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        E Execute_QueryForObject<E>(object parameterObject);

        /// <summary>
        /// 查询数据库时间
        /// </summary>
        /// <returns></returns>
        DateTime Execute_DBTime();

        /// <summary>
        /// 根据自定义SQL查询数量
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        int Execute_QueryCountByCustomSQL(Hashtable hashtable);
    }
}
