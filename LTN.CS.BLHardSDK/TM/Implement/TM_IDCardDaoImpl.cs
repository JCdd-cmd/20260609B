using System;
using System.Text;
using LTN.CS.BLHardSDK.TM.Interface;

namespace LTN.CS.BLHardSDK.TM.Implement
{
    public class TM_IDCardDaoImpl : ITM_IDCardDao
    {
        /// <summary>
        /// 连接读卡器
        /// </summary>
        /// <param name="m_iPort"></param>
        /// <returns></returns>
        public int getConn(int m_iPort)
        {
            int i;
            i = TM_IDCard_DLL.Syn_FindReader();
            m_iPort = i;
            if (i > 0)
            {
                return m_iPort;
            }

            return 0;
        }

        /// <summary>
        /// 获取身份证中的信息，包含指纹
        /// </summary>
        /// <param name="m_iPort"></param>
        public TM_IDCard getInfoWithFingerprint(int m_iPort)
        {
            TM_IDCard CardMsg = new TM_IDCard();

            int nRet, nPort;
            byte[] cPath = new byte[255];
            byte[] pucIIN = new byte[4];
            byte[] pucSN = new byte[8];
            byte[] ucPath = new byte[256];
            nPort = m_iPort;

            TM_IDCard_DLL.Syn_SetPhotoPath(0, ref cPath[0]);	//设置照片路径	iOption 路径选项	0=C:	1=当前路径	2=指定路径
            //cPhotoPath	绝对路径,仅在iOption=2时有效
            TM_IDCard_DLL.Syn_SetPhotoType(1); //0 = bmp ,1 = jpg , 2 = base64 , 3 = WLT ,4 = 不生成
            TM_IDCard_DLL.Syn_SetPhotoName(2); // 生成照片文件名 0=tmp 1=姓名 2=身份证号 3=姓名_身份证号 

            TM_IDCard_DLL.Syn_SetSexType(1);	// 0=卡中存储的数据	1=解释之后的数据,男、女、未知
            TM_IDCard_DLL.Syn_SetNationType(1);// 0=卡中存储的数据	1=解释之后的数据 2=解释之后加"族"
            TM_IDCard_DLL.Syn_SetBornType(1);			// 0=YYYYMMDD,1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD
            TM_IDCard_DLL.Syn_SetUserLifeBType(1);	// 0=YYYYMMDD,1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD
            TM_IDCard_DLL.Syn_SetUserLifeEType(1, 1);	// 0=YYYYMMDD(不转换),1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD,
            // 0=长期 不转换,	1=长期转换为 有效期开始+50年           
            if (TM_IDCard_DLL.Syn_OpenPort(nPort) == 0)
            {
                if (TM_IDCard_DLL.Syn_SetMaxRFByte(nPort, 80, 0) == 0)
                {
                    nRet = TM_IDCard_DLL.Syn_StartFindIDCard(nPort, ref pucIIN[0], 0);
                    nRet = TM_IDCard_DLL.Syn_SelectIDCard(nPort, ref pucSN[0], 0);
                    nRet = TM_IDCard_DLL.Syn_ReadMsg(nPort, 0, ref CardMsg);
                    if (nRet == 0 || nRet == 1)
                    {
                        ASCIIEncoding encoding = new ASCIIEncoding();
                        //CardMsg.ucPath = Convert.ToString(System.DateTime.Now) + "  指纹信息文件名:" + encoding.GetString(ucPath, 0, 256);
                        //CardMsg.Msg = true;
                        return CardMsg;
                    }
                    else
                    {
                       // CardMsg.Msg = false;
                    }
                }
            }
            else
            {
                //CardMsg.Msg = false;
            }

            return CardMsg;
        }

        /// <summary>
        /// 获取身份证中的信息，不包含指纹
        /// </summary>
        /// <param name="m_iPort"></param>
        public TM_IDCard getInfoWithOutFingerprint(int m_iPort)
        {
            TM_IDCard CardMsg = new TM_IDCard();
            int nRet, nPort;
            byte[] cPath = new byte[255];
            byte[] pucIIN = new byte[4];
            byte[] pucSN = new byte[8];
            nPort = m_iPort;
            TM_IDCard_DLL.Syn_SetPhotoPath(0, ref cPath[0]);  //设置照片路径	iOption 路径选项	0=C:	1=当前路径	2=指定路径
                                                          //cPhotoPath	绝对路径,仅在iOption=2时有效
            TM_IDCard_DLL.Syn_SetPhotoType(4); //0 = bmp ,1 = jpg , 2 = base64 , 3 = WLT ,4 = 不生成
            TM_IDCard_DLL.Syn_SetPhotoName(2); // 生成照片文件名 0=tmp 1=姓名 2=身份证号 3=姓名_身份证号 

            TM_IDCard_DLL.Syn_SetSexType(1);  // 0=卡中存储的数据	1=解释之后的数据,男、女、未知
            TM_IDCard_DLL.Syn_SetNationType(1);// 0=卡中存储的数据	1=解释之后的数据 2=解释之后加"族"
            TM_IDCard_DLL.Syn_SetBornType(1);         // 0=YYYYMMDD,1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD
            TM_IDCard_DLL.Syn_SetUserLifeBType(1);    // 0=YYYYMMDD,1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD
            TM_IDCard_DLL.Syn_SetUserLifeEType(1, 1); // 0=YYYYMMDD(不转换),1=YYYY年MM月DD日,2=YYYY.MM.DD,3=YYYY-MM-DD,4=YYYY/MM/DD,
                                                  // 0=长期 不转换,	1=长期转换为 有效期开始+50年           
            if (TM_IDCard_DLL.Syn_OpenPort(nPort) == 0)
            {
                if (TM_IDCard_DLL.Syn_SetMaxRFByte(nPort, 80, 0) == 0)
                {
                    nRet = TM_IDCard_DLL.Syn_StartFindIDCard(nPort, ref pucIIN[0], 0);
                    nRet = TM_IDCard_DLL.Syn_SelectIDCard(nPort, ref pucSN[0], 0);
                    try
                    {
                        nRet = TM_IDCard_DLL.Syn_ReadMsg(nPort, 1, ref CardMsg);
                    }
                    catch (Exception ex)
                    {
                        throw; 
                    }
             
                    if (nRet == 0)
                    {
                        return CardMsg;
                    }
                    else
                    {
                      //  CardMsg.Msg = false;
                    }
                }
            }
            else
            {
               // CardMsg.Msg = false;
            }

            return CardMsg;
        }
    }
}
