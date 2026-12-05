using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopController : Controller
    {
        [HttpPost("[action]/{db}")]
        public IActionResult getCounterBalance(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                string RegKey = data.GetProperty("RegKey").GetString();
                using SqlConnection con = new SqlConnection(conStr);        

                string n_ = "SELECT CtrName,CtrAmt,AID FROM dbo.GetCounterAmt('" + RegKey + "')";//Having က refund လုပ်ပြီးသားမပါ
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoShopLogin(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
              using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();

                string n_ = "Select Top(1)  ISNULL(StoreStd,0) As StoreStd,StoreDate,ISNULL(StartVrNo,'') As StartVrNo,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" + RegKey + 
          "' and Store = N'" + Store + "'";

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoShopLoginNotOpening(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                //       string n_ = "Select Top(1)  StoreDate,ISNULL(StartVrNo,0) As StartVrNo,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" + RegKey +
                //"' and Store = N'" + Store + "' and StoreDate =  '" + Today.Date + "'";
                string n_ = "SELECT TOP (1)    StoreDate,ISNULL(StartVrNo, 0) AS StartVrNo,CONVERT(varchar(10), GETDATE(), 23) AS FormattedDateTime," +
    "ISNULL(AdjDay, 0) AS AdjDay FROM dbo.TblStore WHERE rKey = '" + RegKey +"'   AND Store = '" + Store +"'" +
 " AND StoreDate >= CONVERT(date, GETDATE())   AND StoreDate < DATEADD(day, 1, CONVERT(date, GETDATE()));";
                //("Select Top(1) FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" &
                //                     RegKey & "' and Store = N'" & cboStore.Text & "'"
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoShopLoginNotOpening_2(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                //       string n_ = "Select Top(1)  StoreDate,ISNULL(StartVrNo,0) As StartVrNo,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" + RegKey +
                //"' and Store = N'" + Store + "' and StoreDate =  '" + Today.Date + "'";
                string n_ = "Select Top(1) FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" +
                                     RegKey + "' and Store = N'" + Store + "'";           
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoExecuteLogin(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string SrvDate = data.GetProperty("SrvDate").GetString();
                string Store = data.GetProperty("Store").GetString();
                string n_ = "Update TblStore Set StoreDate = '" + SrvDate + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + Store + "';";
                                DataTable dt = new DataTable();
                //int S_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblStock Where Barcode = N'" + Barcode +
                //          "' and Store = N'" + Store + "' and rKey = '" + rkey + "'", con);
                bool CompleteStd = true;
                if (n_ != "")
                {
                    CompleteStd = (GlobalClass.ExecuteNonQuery(n_, con));
                }
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Save Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Fails, (Barcode, အမည်ကို ပြန်စစ်ပါ)",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        //[HttpPost("[action]/{db}")]
        //public IActionResult DoExecuteQuery(string db, [FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        string conStr = GlobalClass.GetSqlConnectionString(db);
        //        using SqlConnection con = new SqlConnection(conStr);
        //        string SqlQuy = data.GetProperty("SqlQuy").GetString();             
        //        DataTable dt = new DataTable();
        //        bool CompleteStd = true;
        //        if (SqlQuy != "")
        //        {
        //            CompleteStd = (GlobalClass.ExecuteNonQuery(SqlQuy, con));
        //        }
        //        if (CompleteStd)
        //        {
        //            return Ok(new
        //            {
        //                message = "Save Complete",
        //                std = 0,
        //            });
        //        }
        //        else
        //        {
        //            return Ok(new
        //            {
        //                message = "Fails, (Barcode, အမည်ကို ပြန်စစ်ပါ)",
        //                std = 1,
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            message = ex.Message,
        //            std = -1,
        //        });
        //    }
        //}

        [HttpPost("[action]/{db}")]
        public IActionResult DoChangeAccPwd(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtOldPwd = data.GetProperty("txtOldPwd").GetString();
                string txtNewPwd = data.GetProperty("txtNewPwd").GetString();
                string txtAcName = data.GetProperty("txtAcName").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                int ChkOld = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblAccount Where UserName = N'" + txtAcName + "' and Pwd = N'" +
                                           txtOldPwd + "' and rKey = '" + RegKey + "'", con);
                if (ChkOld > 0) {
                    string M_  = "Update TblAccount Set Pwd = N'" + txtNewPwd + "' Where AID = '" + ChkOld + "' and rKey = '" + RegKey + "';";
            string log_  = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Change Account Pwd','" + LoginDate +
                        "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'UserName: " + txtAcName + "');";
                    bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_ + log_, con));
                    if(CompleteStd)
                    {
                        return Ok(new
                        {
                            std = 0,
                            message = "Update Complete!"
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            std = 1,
                            message = "Update fail!"
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Wrong old password!"
                    });
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoChangeChrPwd(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtOldPwd = data.GetProperty("txtOldPwd").GetString();
                string UsrName = data.GetProperty("UsrName").GetString();
                string txtNewPwd = data.GetProperty("txtNewPwd").GetString();    
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                int ChkOld = GlobalClass.ExecuteQueryReturnInt("Select AID  from TblLogin Where UserName = N'" + UsrName + "'  and PWD = N'" + txtOldPwd + "' and rKey = '" + RegKey + "'", con);
                if (ChkOld > 0)
                {
                    string M_ = "Update TblLogin Set PWD = N'" + txtNewPwd + "' Where AID = '" + ChkOld + "' and rKey = '" + RegKey + "';";
                    string log_ = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Change Cashier Pwd','" + LoginDate +
                                "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'UserName: " + UsrName + "');";
                    bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_ + log_, con));
                    if (CompleteStd)
                    {
                        return Ok(new
                        {
                            std = 0,
                            message = "Update Complete!"
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            std = 1,
                            message = "Update fail!"
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Wrong old password!"
                    });
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }


        /*            Dim GuidString As String = GetLocalMachineId()
  Dim sq As String = "Select Top(1) AID,Counter,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" & ctrName & "' and rKey = '" & RegKey & "'"
  Dim ds As New DataSet
  Dim da As SqlDataAdapter
  da = New SqlDataAdapter(sq, conn)
  da.Fill(ds, "E")
  If ds.Tables("E").Rows.Count > 0 Then
      Dim upd As String = "Update TblCounter Set LogInStd ='1',Mac = N'" & GuidString & "' Where AID = '" & ds.Tables("E").Rows(0).Item("AID") & "' and rKey = '" & RegKey & "';"
      If ds.Tables("E").Rows(0).Item("LogInStd") = 1 Then
          If ds.Tables("E").Rows(0).Item("Mac") <> GuidString Then
              'MsgBox(ctrName & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ ဝင်မရပါ။ ကောင်တာအသစ် သွင်းမည် (Yes)!")
              Return ""
          Else
              Return upd
          End If
      Else
          Return upd
      End If
  Else
      MsgBox("ကောင်တာအမည်မှားနေသည် Login ပြန်ဝင်ပါ။")
      Return ""
  End If*/
        [HttpPost("[action]/{db}")]
        public IActionResult DoLoginUserStd(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string UsrName = data.GetProperty("UsrName").GetString();
                string Pwd = data.GetProperty("Pwd").GetString();
                string GuidString = data.GetProperty("GuidString").GetString();
                string CounterName = data.GetProperty("CounterName").GetString();

                string CtrStd = "";
                string msg = "";

                int ChkOld = GlobalClass.ExecuteQueryReturnInt("Select AID  from TblLogin Where UserName = N'" + UsrName + "'  and PWD = N'" + Pwd + "' and rKey = '" + RegKey + "'", con);
                if (ChkOld > 0)
                {
                    string M_ = "Select Top(1) AID,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" + CounterName + "' and rKey = '" + RegKey + "'";
                    var result = GlobalClass.GetStringTo3Val(M_, con);
                    string AID = result[0];
                    string Mac = result[1];
                    string LogInStd = result[2];
                    if (AID != "0")
                    {
                        string upd = "Update TblCounter Set LogInStd ='1',Mac = N'" + GuidString + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
                        if (LogInStd == "1")
                        {
                            if (Mac != GuidString)
                            {
                                CtrStd = "";                                
                                msg = "ok!";
                            }
                            else
                            {
                                CtrStd = upd;
                            }
                        }
                        else
                        {
                            CtrStd = upd;
                        }
                    }
                    else
                    {
                        msg = "ကောင်တာအမည်မှားနေသည် Login ပြန်ဝင်ပါ။";
                        CtrStd = "";
                    }
                    //============
                    return Ok(new
                    {
                        std = 0,
                        message = msg,
                        qry = CtrStd
                    });
                    //============
                }

                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Wrong password!",
                        qry = ""
                    });
                }
                }

              catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoLoginUserStdV2(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string UsrName = data.GetProperty("UsrName").GetString();
                string Pwd = data.GetProperty("Pwd").GetString();
                string GuidString = data.GetProperty("GuidString").GetString();
                string CounterName = data.GetProperty("CounterName").GetString();

                string CtrStd = "";
                string msg = "";
                int ChkOld = GlobalClass.ExecuteQueryReturnInt("Select AID  from TblLogin Where UserName = N'" + UsrName + "'  and PWD = N'" + Pwd + "' and rKey = '" + RegKey + "'", con);
                if (ChkOld > 0)
                {
                    string M_ = "Select Top(1) AID,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" + CounterName + "' and rKey = '" + RegKey + "'";
                    var result = GlobalClass.GetStringTo3Val(M_, con);
                    string AID = result[0];
                    string Mac = result[1];
                    string LogInStd = result[2];
                    if (AID != "0")
                    {
                        string upd = AID; // "Update TblCounter Set LogInStd ='1',Mac = N'" + GuidString + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
                        if (LogInStd == "1")
                        {
                            if (Mac != GuidString)
                            {
                                CtrStd = "";
                                msg = "ok!";
                            }
                            else
                            {
                                CtrStd = upd;
                            }
                        }
                        else
                        {
                            CtrStd = upd;
                        }
                    }
                    else
                    {
                        msg = "ကောင်တာအမည်မှားနေသည် Login ပြန်ဝင်ပါ။";
                        CtrStd = "";
                    }
                    //============
                    return Ok(new
                    {
                        std = 0,
                        message = msg,
                        qry = CtrStd
                    });
                    //============
                }

                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Wrong password!",
                        qry = ""
                    });
                }
            }

            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoAccountLogin(string db, [FromBody] JsonElement data)
        {
            try
            {
                /*          Dim UpdSql As String = "Update TblAccount Set LogInStd_79 = '1'" & UpdMac & ",RegPhNo1 = '" & RegPhNo & "',RegPhNo2 = '" & RegPhNo2 &
                       "',Device=N'Pc',SF_Version = N'" & Using_SF_Version & "' Where AID = '" & dt.Rows(0).Item("AID").ToString() & "' and rKey = '" & RegKey & "';"
                          UpdSql = UpdSql & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Account','" & LoginDate & "','" & Now.TimeOfDay().ToString() &
                          "',N'" & txtUName.Text & "','" & RegKey & "',N'" & txtUName.Text & "');"
                          UpdSql = UpdSql & "IF NOT EXISTS (SELECT Top(1) OutAmt FROM TblTopup"
                          UpdSql = UpdSql & " WHERE IDate = { fn CURDATE() } AND rKey= '" & RegKey & "' and AccNo = N'" & txtUName.Text &
                           "') BEGIN INSERT INTO TblTopup (IDate,InAmt,OutAmt,AccNo,Abt,Remark,rKey) values ({ fn CURDATE() }"
                          UpdSql = UpdSql & ",'0','0',N'" & txtUName.Text & "',N'နေ့စဉ်အသုံးပြုခြင်း','','" & RegKey & "') End;"
                          UpdSql = UpdSql & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 24, GETDATE()) and rKey = '" & RegKey & "';"
                          UpdSql = UpdSql & "Delete From TblStockUpd Where AcNo = '" & txtUName.Text & "' and rKey = '" & RegKey & "';" 'Update လုပ်တဲ့အခါဖျက်ရန်
                              */
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string UpdMac = data.GetProperty("UpdMac").GetString();
                string RegPhNo = data.GetProperty("RegPhNo").GetString();
                string RegPhNo2 = data.GetProperty("RegPhNo2").GetString();
                string Using_SF_Version = data.GetProperty("Using_SF_Version").GetString();
                string Device = data.GetProperty("Device").GetString();
                string AID = data.GetProperty("AID").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string txtUName = data.GetProperty("txtUName").GetString();
                //string AID = data.GetProperty("AID").GetString();

                string UpdSql = "Update TblAccount Set LogInStd_79 = '1'" + UpdMac + ",RegPhNo1 = '" + RegPhNo + "',RegPhNo2 = '" + RegPhNo2 +
          "',Device=N'" + Device + "',SF_Version = N'" + Using_SF_Version + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';" +
               "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Account','" + LoginDate +
               "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + txtUName + "','" + RegKey + "',N'" + txtUName + "');" +
               "IF NOT EXISTS (SELECT Top(1) OutAmt FROM TblTopup  WHERE IDate = { fn CURDATE() } AND rKey= '" + RegKey + "' and AccNo = N'" + txtUName +
                 "') BEGIN INSERT INTO TblTopup (IDate,InAmt,OutAmt,AccNo,Abt,Remark,rKey) values ({ fn CURDATE() }" +
                 ",'0','0',N'" + txtUName + "',N'နေ့စဉ်အသုံးပြုခြင်း','','" + RegKey + "') End;" +
                  "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 24, GETDATE()) and rKey = '" + RegKey + "';" +
              "Delete From TblStockUpd Where AcNo = '" + txtUName + "' and rKey = '" + RegKey + "';";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(UpdSql, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoStoreLogin(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string Ctr_ = data.GetProperty("Ctr_").GetString();
                string St_BackDateSale = data.GetProperty("St_BackDateSale").GetString();
                string St_ = data.GetProperty("St_").GetString();
                string GuidString = data.GetProperty("GuidString").GetString();
                string AID = data.GetProperty("AID").GetString();
                string TodayDate = data.GetProperty("TodayDate").GetString();
                // "Update TblCounter Set LogInStd ='1',Mac = N'" + GuidString + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
      
              string  Sq = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Cashier','" + LoginDate +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + Ctr_ + "');";
                        if (St_BackDateSale == "1")
                        {
                            Sq = Sq + "Update TblStore Set StoreDate = '" + TodayDate + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + St_ + "';";
                        }
                        if(AID != "0") Sq = Sq + "Update TblCounter Set LogInStd ='1',Mac = N'" + GuidString + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
        
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);       

                bool CompleteStd =  (GlobalClass.ExecuteNonQuery(Sq, con));
    if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoStoreLoginFromShopOpen(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string Ctr_ = data.GetProperty("Ctr_").GetString();
                string St_ = data.GetProperty("St_").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                string txtPrDefine = data.GetProperty("txtPrDefine").GetString();
                string GuidString = data.GetProperty("GuidString").GetString();
                string AID = data.GetProperty("AID").GetString();
                string Sq  = "Update TblStore Set StoreStd = 1,StoreDate = '" + txtDate + "',StartVrNo = N'" + txtPrDefine +
                    "',StartNum = 0 where rKey = '" + RegKey + "' and Store = N'" + St_ + "';";
                       Sq = Sq + "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Cashier and Shop Opening','" + txtDate +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + Ctr_ + ", Store: " + St_ + "');";
                if (AID != "0") Sq = Sq + "Update TblCounter Set LogInStd ='1',Mac = N'" + GuidString + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Sq, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }
        [HttpPost("[action]/{db}")]
        public IActionResult DoNewUsr(string db, [FromBody] JsonElement data)
        {
            try
            {
        //        Dim M_ As String = ""
        //M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
        //M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,SalePPrice,CashType,St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj)"
        //M_ = M_ & " values ('','2','0','0','0','0','0','0','" & RegKey & "','0','0') End;"

        //M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
        //M_ = M_ & " WHERE rKey= '" & RegKey & "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'ကောင်တာ ၁','" & RegKey & "') End;"

        //M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
        //M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','" & RegKey & "') End;"

        //Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
        //ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_Record_BPrice,pr_EditStkAdj,ps_Order"

        //M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
        //M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
        //M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
        //M_ = M_ & "p_Setting,ps_rePrint,ps_EdSale," + ad + ") values (N'"
        //M_ = M_ & "Admin" & "',N'1',N'PC','','0','" & RegKey & "','1','1','1','1','"
        //M_ = M_ & "1','1','1','1','1','1','1','"
        //M_ = M_ & "1','1','1','1','1','1','"
        //M_ = M_ & "1','1','1','1','1','1','1','1','"
        //M_ = M_ & "1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1') End;"
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();

                string M_ = "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett" +
         " WHERE  rKey= '" + RegKey + "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,SalePPrice,CashType," +
         "St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj)  values ('','2','0','0','0','0','0','0','" + RegKey + "','0','0') End;" +
        "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter  WHERE rKey= '" + RegKey +
        "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'ကောင်တာ ၁','" + RegKey + "') End;" +
          "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore  WHERE  rKey= '" + RegKey +
          "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','" + RegKey + "') End;" +
        "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin  WHERE  rKey= '" + RegKey +
        "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,p_Sale,ps_Sale,ps_Draft,ps_Transfer," +
        "p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out," +
        "pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ps_rePrint,ps_EdSale,pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C," +
        "pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid," +
        "p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_Record_BPrice,pr_EditStkAdj,ps_Order) values (N'Admin',N'1',N'PC','','0','" + RegKey + "','1','1','1','1','1','1','1','1','1','1','1','" +
  "1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1') End;";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult getStoreStd(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string LoginStore = data.GetProperty("Store").GetString();
                //"Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"
                string qry = "Select Top(1) StoreStd From TblStore Where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
            }
            catch
            {
                return Ok(0);
            }
        }
        
        [HttpPost("[action]/{db}")]
        public IActionResult DoLogout(string db, [FromBody] JsonElement data)
        {
            try
            {
         /*      Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
            Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
            Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Close Shop','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" &
                LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
            Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"
            Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" & LoginCounter &
                "' and SOpStd = '1';"
            Sq = Sq & "Update TblStore Set StoreStd = 0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
            Sq = Sq & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 48, GETDATE()) and rKey = '" & RegKey & "';" */
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();              
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();

                string Sq = "Update TblLogin Set LogInStd = 0 where rKey = '" + RegKey + "' and UserName = N'" + LoginUser + "';" +
              "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" + RegAcNo + "' and rKey = '" + RegKey + "';" +
             "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Close Shop','" + LoginDate +
             "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" +
                LoginUser + "','" + RegKey + "',N'" + LoginCounter + ", " + LoginStore + "');" +
            "Update TblCounter Set LogInStd ='0' Where Counter = N'" + LoginCounter + "' and rKey = '" + RegKey + "';" +
             "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" + RegKey + "' and CtrName = N'" + LoginCounter +
                "' and SOpStd = '1';Update TblStore Set StoreStd = 0 where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "';" +
         "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 48, GETDATE()) and rKey = '" + RegKey + "';" +
           "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark," +
           "CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
           "',N'" + LoginStore + "','0','0',N'ကောင်တာစာရင်းပိတ်ငွေ','',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'','CASH','" + RegKey +
           "','0','0','0','" + Ctr_Section_AID + "');";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Sq, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoClose_ShopFunction(string db, [FromBody] JsonElement data)
        {
            try
            {           
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                  /*
                   Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
               If Intr_Condi = True And btnCloseShop.Visible = False Then
                   If isStockAdjFinish = False Then
                       Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" &
                           LoginCounter & "' and SOpStd = '1';" ' Close Shop
                   Else
                       Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
                           "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
                   End If
               Else
                   Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
                       "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
               End If
               Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"

               Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
               Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Logout Counter','" & LoginDate & "','" & TimeOfDay() & "',N'" &
                   LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
               Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"
         */
                string RegKey = data.GetProperty("rkey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                bool isVisible = data.GetProperty("isVisible").GetBoolean();
                bool isStockAdjFinish = data.GetProperty("isStockAdjFinish").GetBoolean();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string CtrBlcAmt = data.GetProperty("CtrBlcAmt").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                //==========
                string Sq = "Update TblLogin Set LogInStd = 0 where rKey = '" + RegKey + "' and UserName = N'" + LoginUser + "';";
            if (isVisible) {
                    if (isStockAdjFinish == false) {
                        Sq = Sq +  "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark," +
                            "CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                            "',N'" + LoginStore + "','0','0',N'ကောင်တာစာရင်းပိတ်ငွေ','',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'','CASH','" +
                            RegKey + "','0','0','0','" + Ctr_Section_AID + "');Update TblCounterInOut Set SOpStd = '0' Where rKey = '" +
                            RegKey + "' and CtrName = N'" + LoginCounter + "' and SOpStd = '1';";
                }
                    else {
                        Sq = Sq + "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" + RegKey + "' and Store = N'" + LoginStore +
                            "' and CtrName = N'" + LoginCounter + "' and SOpStd = '1';" +
                               "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark," +
                               "CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                               "',N'" + LoginStore + "','0','0',N'ကောင်တာစာရင်းပိတ်ငွေ','',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'','CASH','" +
                               RegKey + "','1','0','" + CtrBlcAmt + "','" + Ctr_Section_AID + "');";
               }
                        }
                else {
                    Sq = Sq + "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" + RegKey + "' and Store = N'" + LoginStore +
                        "' and CtrName = N'" + LoginCounter + "' and SOpStd = '1';" +
                         "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark," +
                               "CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                               "',N'" + LoginStore + "','0','0',N'ကောင်တာစာရင်းပိတ်ငွေ','',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'','CASH','" +
                               RegKey + "','1','0','" + CtrBlcAmt + "','" + Ctr_Section_AID + "');";
                }
                //    Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"
                Sq = Sq + "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" + RegAcNo + "' and rKey = '" + RegKey + "';" +
                 "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Logout Counter','" + LoginDate +
                 "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + LoginCounter + ", " + LoginStore + "');" +
            "Update TblCounter Set LogInStd ='0' Where Counter = N'" + LoginCounter + "' and rKey = '" + RegKey + "';";              
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Sq, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Logout Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoCalculationLogout(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();

                string n_ = "Select ISNULL(InAmt,0) as InAmt,ISNULL(OutAmt,0) as OutAmt,ISNULL(OpAmt,0) as OpAmt,CashType From TblCounterInOut Where rKey = '" +
                    RegKey + "' and SOpStd = '1' and IDate = '" + LoginDate + "' and CtrName = N'" + LoginCounter + "' and  Store = N'" + LoginStore + "'";

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoAccountUpdateForOffDbDown(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string UserName = data.GetProperty("UserName").GetString();
                string getSLiteDb = data.GetProperty("getSLiteDb").GetString();
                string UpdSql = "UPDATE TblAccount SET getSLiteDb = '" + getSLiteDb + "' WHERE UserName = N'" + UserName + "' AND rKey ='" + RegKey +"';";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(UpdSql, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Update Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Fails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult getCheckDuplicateUsingAc(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();
                string UserName = data.GetProperty("UserName").GetString();
                string n_ = "SELECT TOP(1) Mac,ISNULL(getSLiteDb,'') AS db     FROM TblAccount  WHERE UserName = N'" + UserName +"' AND rKey = '" + RegKey +"'"; 
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));
            }
            catch (Exception ex)
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoLogoutAccount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();       
                string LoginDate = data.GetProperty("LoginDate").GetString();
         
                //"Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
                string Sq = "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" + RegAcNo + "' and rKey = '" + RegKey + "';" +
             "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Account Logout','" + LoginDate +
             "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" +
                LoginUser + "','" + RegKey + "',N'" + LoginCounter + ", " + LoginStore + "');" +
            "Update TblCounter Set LogInStd ='0' Where Counter = N'" + LoginCounter + "' and rKey = '" + RegKey + "';";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Sq, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Login Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "LoginFails!",
                        std = 1,
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoShopInSetCtrAmt(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("rkey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string cbo_Ctr = data.GetProperty("cbo_Ctr").GetString();
                string CboUName = data.GetProperty("CboUName").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Abt = data.GetProperty("Abt").GetString();
                string OAmt = data.GetProperty("OAmt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();

                string M_  = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark,CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('" +
             LoginDate + "',N'" + cbo_Ctr + "',N'" + CboUName + "',N'" + LoginStore + "','0','0',N'" + Abt + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'','','CASH','" +
                    RegKey + "','1','" + OAmt + "','0','" + Ctr_Section_AID + "');";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        message = "Complete",
                        std = 0,
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Fails!",
                        std = 1,
                    });
                }            
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult AddNewCounter(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string txtName = data.GetProperty("txtName").GetString();

                string M_ = "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter" +
        " WHERE Counter = N'" + txtName + "' AND rKey= '" + RegKey +
            "') BEGIN INSERT INTO TblCounter (Counter,LogInStd,rKey) values (N'" + txtName + "','0','" + RegKey + "') End;";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Create Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Create fail!"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1,
                });
            }
        }
    }
}

