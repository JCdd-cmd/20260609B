using LTN.CS.Core.Helper;
using MyBatis.DataMapper.Configuration.Module;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Core.BaseDao  
*   模块名称: BaseSqlMapDaoFactory 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/3 20:28:00
*   修改历史：
*****************************************************************/
namespace LTN.CS.Core.BaseDao
{
    public class BaseDataMapDaoFactory
    {
        /// <summary>
        /// 数据库连接字符串配置key
        /// </summary>
        private readonly string Key;
        /// <summary>
        /// 数据库连接队列缓存
        /// </summary>
        private ConcurrentQueue<BaseDataMapDao> SendQueue;
        /// <summary>
        /// 连接总数
        /// </summary>
        private int SumConn;
        /// <summary>
        /// 连接最大数
        /// </summary>
        private readonly int MaxConn;
        /// <summary>
        /// DataMap  Modules
        /// </summary>
        private IList<Module> Modules;

        /// <summary>
        /// 默认事务隔离级别
        /// </summary>
        private IsolationLevel Level;

        /// <summary>
        /// 获取默认事务隔离级别
        /// </summary>
        public IsolationLevel DefuLevel
        {
            private set { }
            get
            {
                return Level;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="keyStr"> 数据库资源主键 </param>
        /// <param name="maxConn"> 最大连接数 </param>
        /// <param name="initConn"> 初始化连接数 </param>
        /// <param name="list"> 别名注册类 </param>
        /// <param name="isolationLevel"> 默认事务隔离级别 </param>
        public BaseDataMapDaoFactory(string keyStr, int maxConn, int initConn, IList<Module> list, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            Key = keyStr;
            MaxConn = maxConn;
            Modules = list;
            Level = isolationLevel;
            Init(initConn);
        }

        /// <summary>
        /// 初始化连接池
        /// </summary>
        /// <param name="initConn"></param>
        private void Init(int initConn)
        {
            if (BaseDaoContainer.data.ContainsKey(Key))
            {
                SendQueue = BaseDaoContainer.data[Key];
            }
            else
            {
                SendQueue = new ConcurrentQueue<BaseDataMapDao>();
                BaseDaoContainer.data[Key] = SendQueue;
            }
            string uri = MySpringHelper.GetSpringResource(Key);
            BaseDataMapDao dao = new BaseDataMapDao(uri, Modules);
            for (int i = 0; i < initConn; i++)
            {
                SendQueue.Enqueue(dao);
                Interlocked.Increment(ref SumConn);
            }
        }

        /// <summary>
        /// 获取数据库连接
        /// </summary>
        /// <returns></returns>
        public BaseDataMapDao GetBaseDataMapDaoImpl()
        {
            BaseDataMapDao rs = null;
            //int Count = 0;
            while (true)
            {
                if (SendQueue.Count > 0)
                {
                    bool ders = SendQueue.TryDequeue(out rs);
                    if (ders)
                    {
                        //Console.WriteLine("DaoCount" + Count);
                        break;
                    }
                    Thread.Sleep(5);
                }
                else
                {
                    if (SumConn >= MaxConn)
                    {
                        bool ders = SendQueue.TryDequeue(out rs);
                        if (ders)
                        {
                            //Console.WriteLine("DaoCount" + Count);
                            break;
                        }
                        Thread.Sleep(5);
                    }
                    else
                    {
                        rs = new BaseDataMapDao(Key, Modules);
                        Interlocked.Increment(ref SumConn);
                        //Console.WriteLine("DaoCount" + Count);
                        break;
                    }
                }
                //Count++;
            }
            return rs;
        }

        /// <summary>
        /// 将数据库连接返还缓存 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dao"></param>
        public void EnqueueDao(BaseDataMapDao dao)
        {
            if (BaseDaoContainer.data.ContainsKey(Key))
            {
                BaseDaoContainer.data[Key].Enqueue(dao);
            }
        }
    }
}
