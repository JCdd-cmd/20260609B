using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseService  
*   模块名称: IBaseService 
*   作用： 服务层接口
*   作者：016523-kolio
*	创建时间：2018/5/9 11:17:14
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseService
{
    public interface IBaseService
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Affairs_Insert<E>(E parameterObject);

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Affairs_Update<E>(E parameterObject);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Affairs_Delete<E>(E parameterObject);

        /// <summary>
        /// 作废
        /// </summary>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        object Affairs_Disabled<E>(E parameterObject);


        /// <summary>
        /// 根据主键查询实体
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        E Affairs_QueryObjectById<E>(object parameterObject);

        /// <summary>
        /// 获取数据库时间
        /// </summary>
        /// <returns></returns>
        DateTime? Affairs_DBTime();

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <typeparam name="E"></typeparam>
        /// <param name="parameterObject"></param>
        /// <returns></returns>
        IList<E> Affairs_QueryForList<E>(object parameterObject);

        /// <summary>
        /// 根据自定义SQL查询数量
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        int Affairs_QueryCountByCustomSQL(Hashtable hashtable);

        /// <summary>
        /// 执行通用存储过程
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        IList<Hashtable> Affairs_ps_QueryData(Hashtable hashtable);

        /// <summary>
        ///  执行通用存储过程
        /// </summary>
        /// <param name="hashtable"></param>
        /// <returns></returns>
        DataTable Affairs_ps_QueryDataForDataTable(Hashtable hashtable);
    }
}
