using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using static System.Net.Mime.MediaTypeNames;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaleController : Controller
    {

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> Add_CustomerSub(string db,[FromBody] JsonElement data,[FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtPhNo = data.GetProperty("txtPhNo").GetString();
                string txtAddress = data.GetProperty("txtAddress").GetString();
                string SvAmt = data.GetProperty("SvAmt").GetString();
                string txtLAmt = data.GetProperty("txtLAmt").GetString();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string cboTown = data.GetProperty("cboTown").GetString();
                string txtOrgName = data.GetProperty("txtOrgName").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();

                //string sqLiteUpdate = "";
                string json = "";
              string M_ = "";
                //====================
                if (AID == "")
                {
                    int ChkName = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
                    if (ChkName > 0)
                    {
                        return Ok(new
                        {
                            message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                            sqlite = "",
                            std = 1
                        });
                    }
                    M_ += "IF NOT EXISTS (SELECT Top(1) CName FROM TblCProfile" +
                       " WHERE CName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt,Town) values (N'"
                          + txtName + "',N'" + txtPhNo + "',N'" + txtAddress + "',N'" + SvAmt + "','" + RegKey + "',N'" + txtRemark + "','" +
                        (txtLAmt) + "',N'" + cboTown + "') End;";
                }
                else
                {
                    if (txtOrgName != txtName)
                    {
                        int ChkName = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
                        if (ChkName > 0)
                        {
                            return Ok(new
                            {
                                message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                                sqlite = "",
                                std = 1
                            });
                        }
                        M_ += "Update TblCProfile Set CName = N'" + txtName + "',PhNo = N'" + txtPhNo + "',Address = N'" +
                               txtAddress + "',OAmt = '" + SvAmt + "',Remark = N'" + txtRemark + "',limitAmt = '" + (txtLAmt) +
                               "',Town = N'" + cboTown + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                        //sqLiteUpdate = "Update TblCProfile Set CName = '" + txtName + "',PhNo = '" + txtPhNo + "',Address = '" +
                        //       txtAddress + "',OAmt = '" + SvAmt + "',Remark = '" + txtRemark + "',limitAmt = '" + (txtLAmt) +
                        //       "',Town = '" + cboTown + "' Where AID = '" + AID + "';";

                        json = GlobalClass.getSendJsonDate(RegKey, "TblCProfile", "UPDATE", where: new { AID = AID },
                 data: new { CName= txtName, PhNo = txtPhNo, Address = txtAddress, OAmt = SvAmt, Remark = txtRemark, limitAmt = txtLAmt, Town = cboTown });
                    }
                    else
                    {

                        M_ += "Update TblCProfile Set PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress + "',OAmt = '" + SvAmt +
                                  "',Remark = N'" + txtRemark + "',limitAmt = '" + (txtLAmt) + "',Town = N'" + cboTown + "' Where AID = '" + AID +
                                  "' and rKey = '" + RegKey + "';";

                        //sqLiteUpdate = "Update TblCProfile Set PhNo = '" + txtPhNo + "',Address = '" + txtAddress + "',OAmt = '" + SvAmt +
                        //           "',Remark = '" + txtRemark + "',limitAmt = '" + (txtLAmt) + "',Town = '" + cboTown + "' Where AID = '" + AID + "';";

                         json = GlobalClass.getSendJsonDate(RegKey, "TblCProfile", "UPDATE", where: new { AID = AID }, 
                     data: new { PhNo = txtPhNo, Address = txtAddress, OAmt = SvAmt , Remark = txtRemark, limitAmt = txtLAmt, Town = cboTown });
                    }

                    M_ += "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Update Customer',N'" + LoginUser + "','" + RegKey +
                            "',N'ဝယ်သူအမည်၊ " + txtName + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                }
                //===================
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    //string quyType = "CustomerUpdate";
                    if (AID == "")
                    {
                        int NewAID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + (RegKey) + "'", con);
                        if (NewAID > 0)
                        {
                            //sqLiteUpdate = "INSERT INTO TblCProfile (AID,CName,PhNo,Address,OAmt,limitAmt,Town) SELECT '" + NewAID + "','" +
                            //    txtName + "','" + txtPhNo + "','" + txtAddress + "','" + SvAmt + "','" + txtLAmt + "','" + cboTown + "' " +
                            //    "WHERE NOT EXISTS " + "(SELECT 1 FROM TblCProfile " + "WHERE AID = '" + NewAID + "');";
                            var saved = new 
                            {
                                AID = NewAID,
                                CName = txtName,
                                PhNo = txtPhNo,
                                Address = txtAddress,
                                OAmt = SvAmt,
                                limitAmt = txtLAmt,
                                Town = cboTown
                            };
                             json = GlobalClass.getSendJsonDate(RegKey, "TblCProfile", "INSERT", data: saved);
   
                        }                   
                    }
                    // SignalR - Send SQLite Raw Query
                 await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "CustomerInsert", json);

                    return Ok(new
                    {
                        message = " Save Complete",
                        sqlite = "",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = " Fail!",
                        sqlite = "",
                        std = 1
                    });
                }            
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, std = -1 });
            }
        }
        //[HttpPost("[action]/{db}")]
        //public IActionResult Add_CustomerSub(string db, [FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        string conStr = GlobalClass.GetSqlConnectionString(db);
        //        using SqlConnection con = new SqlConnection(conStr);
        //        string AID = data.GetProperty("AID").GetString();
        //        string txtName = data.GetProperty("txtName").GetString();
        //        string RegKey = data.GetProperty("RegKey").GetString();
        //        string txtPhNo = data.GetProperty("txtPhNo").GetString();
        //        string txtAddress = data.GetProperty("txtAddress").GetString();
        //        string SvAmt = data.GetProperty("SvAmt").GetString();
        //        string txtLAmt = data.GetProperty("txtLAmt").GetString();
        //        string txtRemark = data.GetProperty("txtRemark").GetString();
        //        string cboTown = data.GetProperty("cboTown").GetString();
        //        string txtOrgName = data.GetProperty("txtOrgName").GetString();
        //        string LoginUser = data.GetProperty("LoginUser").GetString();
        //        string LoginDate = data.GetProperty("LoginDate").GetString();

        //        string sqLiteUpdate = "";
        //        string M_ = "";
        //        ====================
        //        if (AID == "")
        //        {
        //            int ChkName = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
        //            if (ChkName > 0)
        //            {
        //                return Ok(new
        //                {
        //                    message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
        //                    sqlite = "",
        //                    std = 1
        //                });
        //                MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
        //                txtName.Focus()
        //                Exit Sub
        //      }
        //            M_ += "IF NOT EXISTS (SELECT Top(1) CName FROM TblCProfile" +
        //               " WHERE CName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt,Town) values (N'"
        //                  + txtName + "',N'" + txtPhNo + "',N'" + txtAddress + "',N'" + SvAmt + "','" + RegKey + "',N'" + txtRemark + "','" +
        //                (txtLAmt) + "',N'" + cboTown + "') End;";
        //        }
        //        else
        //        {
        //            if (txtOrgName != txtName)
        //            {
        //                int ChkName = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
        //                if (ChkName > 0)
        //                {
        //                    return Ok(new
        //                    {
        //                        message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
        //                        sqlite = "",
        //                        std = 1
        //                    });
        //                    MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
        //                        txtName.Focus()
        //                        Exit Sub
        //                    }

        //                M_ += "Update TblCProfile Set CName = N'" + txtName + "',PhNo = N'" + txtPhNo + "',Address = N'" +
        //                       txtAddress + "',OAmt = '" + SvAmt + "',Remark = N'" + txtRemark + "',limitAmt = '" + (txtLAmt) +
        //                       "',Town = N'" + cboTown + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

        //                sqLiteUpdate = "Update TblCProfile Set CName = '" + txtName + "',PhNo = '" + txtPhNo + "',Address = '" +
        //                       txtAddress + "',OAmt = '" + SvAmt + "',Remark = '" + txtRemark + "',limitAmt = '" + (txtLAmt) +
        //                       "',Town = '" + cboTown + "' Where AID = '" + AID + "';";
        //            }
        //            else
        //            {

        //                M_ += "Update TblCProfile Set PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress + "',OAmt = '" + SvAmt +
        //                          "',Remark = N'" + txtRemark + "',limitAmt = '" + (txtLAmt) + "',Town = N'" + cboTown + "' Where AID = '" + AID +
        //                          "' and rKey = '" + RegKey + "';";

        //                sqLiteUpdate = "Update TblCProfile Set PhNo = '" + txtPhNo + "',Address = '" + txtAddress + "',OAmt = '" + SvAmt +
        //                           "',Remark = '" + txtRemark + "',limitAmt = '" + (txtLAmt) + "',Town = '" + cboTown + "' Where AID = '" + AID + "';";
        //            }

        //            M_ += "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Update Customer',N'" + LoginUser + "','" + RegKey +
        //                    "',N'ဝယ်သူအမည်၊ " + txtName + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
        //        }
        //        ===================
        //        if (GlobalClass.ExecuteNonQuery(M_, con))
        //        {
        //            =============
        //            if (AID == "")
        //            {
        //                int NewAID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCProfile Where CName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
        //                sqLiteUpdate = "INSERT INTO  TblCProfile (AID,CName,PhNo,Address,OAmt,limitAmt,Town) values ('" + NewAID + "','" +
        //                    txtName + "','" + txtPhNo + "','" + txtAddress + "','" + SvAmt + "','" +
        //                    (txtLAmt) + "','" + cboTown + "');";
        //            }
        //            return Ok(new
        //            {
        //                message = " Save Complete",
        //                sqlite = sqLiteUpdate,
        //                std = 0
        //            });
        //            =============
        //        }
        //        else
        //        {
        //            return Ok(new
        //            {
        //                message = " Fail!",
        //                sqlite = "",
        //                std = 1
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message, std = -1 });
        //    }

        //}

        [HttpPost("[action]/{db}")]
        public IActionResult GetCustomerProfile(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string CName = data.GetProperty("CName").GetString();

                string M_ = "Select Top(1) ISNULL(limitAmt,0) as limitAmt,AID,CName,PhNo,Address,OAmt,Remark,ISNULL(Town,'') as Town From TblCProfile As S Where CName = N'" +
                                            CName + "' and rKey = '" + RegKey + "'";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> Del_Profile_Customer(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string AID = data.GetProperty("AID").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string CustName = data.GetProperty("CustName").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();

                //string sqliteqry = "";
                //===============================
                string QQ = "((ISNULL((Select  Sum(((D.Price - ISNULL(Discount,0)) * D.Qty)) As Amt" +
             " from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID),0) + S.OAmt) " +
                      " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Balance";
                string qry = "Select " + QQ + " from TblCProfile As S Where rKey = '" + RegKey + "' and AID = N'" + AID + "'";
                double Amt_ = GlobalClass.ExecuteQueryReturnDouble(qry, con);
                if (Amt_ == 0)
                {
                    string log_ = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Delete Customer','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" +
                        LoginUser + "','" + RegKey + "',N'ဝယ်သူအမည်၊ " + CustName + "');";
                    string exQry = "Delete from TblCProfile Where AID = '" + AID + "' and rKey = '" + RegKey + "';" + log_;
                    //sqliteqry += "Delete from TblCProfile Where AID = '" + AID + "';";
                    if (GlobalClass.ExecuteNonQuery(exQry, con))
                    {
                        string json = GlobalClass.getSendJsonDate(RegKey, "TblCProfile", "DELETE", where: new { AID = AID });
                         await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "CustomerDelete", json);
                        return Ok(new
                        {
                            message = "Delete Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = "Fail",
                            std = 1
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        message = "ငွေလက်ကျန် (" + Amt_.ToString() + ") ရှိနေသဖြင့် ဖျက်မရပါ!",
                        std = -2
                    });
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1
                });
            }
        }
/*
        [HttpPost("[action]/{db}")]
        public IActionResult Del_Profile_Customer(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string AID = data.GetProperty("AID").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string CustName = data.GetProperty("CustName").GetString();
                //===============================
                string QQ  = "((ISNULL((Select  Sum(((D.Price - ISNULL(Discount,0)) * D.Qty)) As Amt" +
             " from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID),0) + S.OAmt) "+
                      " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Balance";
                string qry = "Select " + QQ + " from TblCProfile As S Where rKey = '" + RegKey + "' and AID = N'" + AID + "'";
                double Amt_ = GlobalClass.ExecuteQueryReturnDouble (qry,con);
                if (Amt_ == 0) {
                    string log_ = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Delete Customer','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" +
                        LoginUser + "','" + RegKey + "',N'ဝယ်သူအမည်၊ " + CustName + "');";
                 //   string Del = "Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';";
                    string exQry = "Delete from TblCProfile Where AID = '" + AID + "' and rKey = '" + RegKey + "';" + log_ ;
                    //        Dim oth_ As String = ""
                    //   If SrvCloud = "c" Then oth_ = SqLiteUpdateStock("Customer©" & Del, "TblStockUpd")
                    //=============
                    if (GlobalClass.ExecuteNonQuery(exQry, con))
                    {
                        return Ok(new
                        {
                            message = " Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = "Fail",
                            std = 1
                        });
                    }
                }
                else {
                    return Ok(new
                    {
                        message = "ငွေလက်ကျန် (" + Amt_.ToString() + ") ရှိနေသဖြင့် ဖျက်မရပါ!",
                        std = -2
                    });
                    //MsgBox("ငွေလက်ကျန် (" & Amt_ & ") ရှိနေသဖြင့် ဖျက်မရပါ!")
                }    
            
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    std = -1
                });
            }
        }
        */
        [HttpPost("[action]/{db}")]
        public IActionResult GetSaleVrForReprint(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtsDate = data.GetProperty("txtsDate").GetString();
                string txteDate = data.GetProperty("txteDate").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();
                string St = " Where rKey = '" + RegKey + "' and IDate Between '" + txtsDate + "' and '" + txteDate + "'";
                if (cboStore != "") St = St + " and Store = N'" + cboStore + "'";

                string A1 = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo) As IDate,";
                string A2 = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo) As Store,";
                string A3 = "ISNULL((Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo),'') As CName,";
                string sq = "Select " + A1 + A2 + A3 + "VNo,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total" +
                  " from TblSale As S " + St + " and Qty <> 0 Group By VNo Order by Max(AID) ASC";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCustomerProfileInSale(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();

                string Stq = " +  ISNULL(S.OAmt,0)";
                string Q1 = "((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty)) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" + RegKey + "' Group By D.CID),0)" + Stq + ") " +
               " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Amt";
                string M_ = "Select Top(1) AID,CName,PhNo,Address," + Q1 + ",ISNULL(limitAmt,0) as limitAmt,ISNULL(Town,'') as Town From TblCProfile AS S Where AID = '" + AID +
                    "' and rKey = '" + RegKey + "'";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSaleChkExitsQty(string db, [FromBody] JsonElement data)
        {
            string b_Code = data.GetProperty("b_Code").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string st = data.GetProperty("st").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string qt = "Select Top(1) Qty From TblStock Where  Barcode = N'" + b_Code + "' and Store = N'" + st + "' and rKey = '" + RegKey + "'";
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(qt, con)
            });
        }

        [HttpPost("[action]/{db}")]
        public IActionResult CheckQtyForSale(string db, [FromBody] JsonElement data) 
        {
            string BStr = data.GetProperty("BStr").GetString();
            string QStr = data.GetProperty("QStr").GetString();
            string SStr = data.GetProperty("SStr").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string bstr = GlobalClass.ConvertandSplit(BStr);
            if (SStr == "NULL") SStr = "";
            string Sq = "SELECT  dbo.chk_sale_qty(N'" + BStr + "', '" + QStr + "', N'" + SStr + "','" + RegKey + "', '|') AS Result";
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(Sq, con)
            });
        }

        [HttpPost("[action]/{db}")]
        public IActionResult SaveDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string VID = data.GetProperty("VID").GetString();
                string CID_ = data.GetProperty("CID_").GetString();           
                string CName = data.GetProperty("CName").GetString();
                int drfType = Convert.ToInt32(data.GetProperty("drfType").GetString());

                var addressArray = data.GetProperty("address1").EnumerateArray();
                string off_m = "";
                foreach (var addr in addressArray)
                {
                    off_m += "INSERT INTO TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time," +
                        "CID,CrStd,pSize,DpyQty,Total,DpyPrice,CName,rKey,SUName,OdType) values ('" +
                      LoginDate + "',N'" + VID + "',N'" + addr.GetProperty("StockName").GetString() + "','" + addr.GetProperty("Qty").GetString() + "',N'" + addr.GetProperty("BCode").GetString() + "',N'" +
                      addr.GetProperty("Catg").GetString() + "','" + addr.GetProperty("Discount").GetString() + "','" + addr.GetProperty("Price").GetString() + "',N'" + addr.GetProperty("Store").GetString() + "',N'" +
                      addr.GetProperty("SaleType").GetString() + "',N'" + addr.GetProperty("UName").GetString() + "',N'" + addr.GetProperty("Services").GetString() + 
                      "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'" + CID_ + "','" + addr.GetProperty("CrStd").GetString() + "','" + addr.GetProperty("pSize").GetString() +
                      "','" + addr.GetProperty("DpyQty").GetString() + "','" + addr.GetProperty("Total").GetString() + "','" + addr.GetProperty("DpyPrice").GetString() +
                     "',N'" + CName + "','" + RegKey +"',N'" + addr.GetProperty("SUName").GetString() + "','" + drfType.ToString() + "');";  
                    if (drfType == 1)
                    {
                        off_m += "UPDATE TblStock SET Qty= Qty - '" + addr.GetProperty("Qty").GetString() + "' WHERE Barcode = N'" + addr.GetProperty("BCode").GetString() +
                            "' and Store = N'" + addr.GetProperty("Store").GetString() + "' and rKey = '" + RegKey + "' and CrStd = '" + addr.GetProperty("CrStd").GetString() + "';";                     
                    }
                }
                if (!string.IsNullOrEmpty(off_m))
                {
                    if (GlobalClass.ExecuteNonQuery(off_m, con))
                    {
                        return Ok(new
                        {
                            message = " Save Draft Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = " Fails!",
                            std = 1
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, std = -1 });
            }
            return Ok();
        }

        [HttpPost("[action]/{db}")]
        public IActionResult UsgDmg(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string Rmk = data.GetProperty("Rmk").GetString();
                string Std = data.GetProperty("Std").GetString();
                var addressArray = data.GetProperty("address1").EnumerateArray();
                string M_ = "";
                foreach (var addr in addressArray)
                {
                    if (addr.GetProperty("BCode").GetString() != "") {
                        string[] result = (string[])GetPPrice(addr.GetProperty("BCode").GetString(),GlobalClass.ChangeNumber( addr.GetProperty("Qty").GetString()), addr.GetProperty("Store").GetString(), RegKey,con);
                   M_ += "INSERT INTO TblUsgDmg (IDate,Barcode,StockName,Catg,Qty,SPrice,Store,PPrice,UName,Remark,U_Std,rKey) values ('" +
                   LoginDate + "',N'" + addr.GetProperty("BCode").GetString() + "',N'" + addr.GetProperty("StockName").GetString() + "',N'" + addr.GetProperty("Catg").GetString() + "','" +
                   addr.GetProperty("Qty").GetString() + "','" + addr.GetProperty("Price").GetString() + "',N'" + addr.GetProperty("Store").GetString() + "','" +  result[0] + "',N'" + addr.GetProperty("UName").GetString() +
                   "',N'" + Rmk + "','" + Std + "','" + RegKey + "');";
                        M_ += result[1];
                        M_ += "UPDATE TblStock SET Qty= Qty - '" + addr.GetProperty("Qty").GetString() + "' WHERE Barcode = N'" + addr.GetProperty("BCode").GetString() +
                            "' and Store = N'" + addr.GetProperty("Store").GetString() + "' and rKey = '" + RegKey + "' and CrStd = '" + addr.GetProperty("CrStd").GetString()  + "';";
                     }
                }
                if (!string.IsNullOrEmpty(M_))
                {
                    if (GlobalClass.ExecuteNonQuery(M_, con))
                    {
                        return Ok(new
                        {
                            message = "Save Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = "Save Fails!",
                            std = 1
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, std = -1 });
            }
            return Ok();
        }

        [HttpPost("[action]/{db}")]
        public IActionResult StoreTransfer(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string ToStore = data.GetProperty("ToStore").GetString();
                string FrmStore = data.GetProperty("FrmStore").GetString();
                int P_Std = data.GetProperty("P_Std").GetInt32();
                string Rmk = data.GetProperty("Rmk").GetString();
                var addressArray = data.GetProperty("address1").EnumerateArray();
                string M_ = "";
                foreach (var addr in addressArray)
                {
                    if (addr.GetProperty("BCode").GetString() != "")
                    {
                        string[] result = (string[])GetPPrice(addr.GetProperty("BCode").GetString(), GlobalClass.ChangeNumber(addr.GetProperty("Qty").GetString()), addr.GetProperty("Store").GetString(), RegKey, con);
   
                        M_ += "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" +     // Purchase price ထဲက နုတ်တာ မပါသေး
                          addr.GetProperty("BCode").GetString() + "','" + addr.GetProperty("Qty") + "','" + result[0] + "',N'" + ToStore + "','" + RegKey + "');";

                        M_ += "INSERT INTO TblStockTranfer (IDate,Barcode,StockName,Catg,Qty,UName,Remark,FrmStore,ToStore,rKey,PPrice) values ('" +
                          LoginDate + "',N'" + addr.GetProperty("BCode").GetString() + "',N'" + addr.GetProperty("StockName").GetString() + "',N'" + addr.GetProperty("Catg").GetString() +
                          "','" + addr.GetProperty("Qty") + "',N'" + addr.GetProperty("DpyQty").GetString() + " " + addr.GetProperty("UName").GetString() + "',N'" + Rmk + "',N'" +
                          FrmStore + "',N'" + ToStore + "','" + RegKey + "','" + result[0] + "');";

                        M_ += "UPDATE TblStock SET Qty= Qty - '" + addr.GetProperty("Qty").GetString() + "' WHERE Barcode = N'" + addr.GetProperty("BCode").GetString() +
                            "' and Store = N'" + addr.GetProperty("Store").GetString() + "' and rKey = '" + RegKey + "' and CrStd = '" + addr.GetProperty("CrStd").GetString() + "';" + result[1]; ;                
                        M_ += result[1];
        
                    string StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,"+
                            "FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) " +
                      "Select Top(1) Barcode,StockName,Catg,'" + addr.GetProperty("Qty").GetString() + "' as Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,N'" + ToStore +
                      "' as Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey,PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName  From TblStock " +
                      "Where Barcode = N'" + addr.GetProperty("BCode").GetString() + "' and Store = N'" + FrmStore + "' and rKey = '" + RegKey + "'";

                        string uPrice = "";
                        if (P_Std==1) {
                            uPrice = TrnStr_ChPrice(addr.GetProperty("BCode").GetString(), FrmStore,RegKey,con);
                      }

                        string StUpd = "Update TblStock set Qty= Qty + '" + addr.GetProperty("Qty").GetString() + "'" + uPrice + " Where Barcode = N'" + addr.GetProperty("BCode").GetString() + "' and rKey = '" +
                        RegKey + "' and Store = N'" + ToStore + "' and CrStd = '" + addr.GetProperty("CrStd").GetString() + "';";
                    M_ += "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock" +
                      " WHERE Barcode = N'" + addr.GetProperty("BCode").GetString() + "' AND rKey= '" + RegKey + "' and Store = N'" + ToStore + "' and CrStd = '" + addr.GetProperty("CrStd").GetString() + "') BEGIN " +
                     StQry + "  End ELSE " + StUpd;


                    }
                }
                if (!string.IsNullOrEmpty(M_))
                {
                    if (GlobalClass.ExecuteNonQuery(M_, con))
                    {
                        return Ok(new
                        {
                            message = "Transfer Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = "Transfer Fails!",
                            std = 1
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, std = -1 });
            }
            return Ok();
        }

        [HttpPost("[action]/{db}")]
         public IActionResult GetCallSaveDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string val = data.GetProperty("VrNo").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string OdType = data.GetProperty("OdType").GetString();
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string Sq = "SELECT * FROM TblSSaveDraft As S Where VrNo = N'" + val + "' and rKey = '" + RegKey + "'";
                DataTable dt = GlobalClass.ExecuteQueryDataTable(Sq, con);
                if (dt.Rows.Count > 0)
                {
                    string qy = "Delete From TblSSaveDraft Where VrNo = N'" + val + "' and rKey = '" + RegKey + "';";
                    if (OdType == "1")
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                        qy = qy + "UPDATE TblStock SET Qty= Qty + '" + dt.Rows[i]["pQty"].ToString() + "' WHERE Barcode = N'" +
                                dt.Rows[i]["BCode"].ToString() + "' and Store = N'" + dt.Rows[i]["Store"].ToString() +
                                "' and rKey = '" + RegKey + "' and CrStd = '" + dt.Rows[i]["CrStd"].ToString() + "';";
                        }
                    }
                    if (GlobalClass.ExecuteNonQuery(qy, con))
                    {
                        return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = " Fails!",
                            std = 1
                        });
                    }
                }
                return Ok("[]"); // safe return
            }
            catch
            {
                return Ok("[]"); // safe return
            }
        }

        [HttpPost("[action]/{db}")]
        public ActionResult GetVrNo_2(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();

                //Dim a As String = "Select Top(1) StartNum,CONVERT(varchar(10), GETDATE(), 23) AS FormattedDateTime  From  TblStore  Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'"

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string M_ = "Select Top(1) StartNum,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime  From  TblStore  Where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));

                //var result = GlobalClass.GetStringTo2Val(M_, con);
                //return Ok(result);
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult SaveSale(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string RegKey = data.GetProperty("RegKey").GetString();       
            int DoDisEnter =Convert.ToInt32( data.GetProperty("DoDisEnter").GetString());
            string x_VrIn3inRemarkStr = data.GetProperty("x_VrIn3inRemarkStr").GetString();
            double Currency_Rate = data.GetProperty("Currency_Rate").GetDouble();
            int CrdPurchase = data.GetProperty("CrdPurchase").GetInt32();
            double InAmt_ = data.GetProperty("InAmt_").GetDouble();
            string LoginDate = data.GetProperty("LoginDate").GetString();
            string CashType = data.GetProperty("CashType").GetString();
            string LoginCounter = data.GetProperty("LoginCounter").GetString();
            string LoginUser = data.GetProperty("LoginUser").GetString();
            string Selected_SalePerson = data.GetProperty("Selected_SalePerson").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
            
            string Online_Sale = "";
            List<string> P_lbl = new List<string>();
            List<string> P_Dta = new List<string>();
            List<string> P_Vr = new List<string>();
            //************************
            if (data.TryGetProperty("P_lbllist", out JsonElement pLblList))
            {
                foreach (JsonElement item in pLblList.EnumerateArray())
                {
                    string label = item.GetProperty("Label").GetString();
                    P_lbl.Add(label);
                }
            }
            if (data.TryGetProperty("P_Dtalist", out JsonElement P_Dtalist))
            {
                foreach (JsonElement item in P_Dtalist.EnumerateArray())
                {
                    string label = item.GetProperty("Label").GetString();
                    P_Dta.Add(label);
                }
            }
            if (data.TryGetProperty("P_Vrlist", out JsonElement P_Vrlist))
            {
                foreach (JsonElement item in P_Vrlist.EnumerateArray())
                {
                    string label = item.GetProperty("Label").GetString();
                    P_Vr.Add(label);
                }
            }
            int i = 0;
            var addressArray = data.GetProperty("address").EnumerateArray();       
            foreach (var add in addressArray)
            {
                string M_ = "";
                double Price = Convert.ToDouble(add.GetProperty("Price").GetString());
                double Qty = Convert.ToDouble(add.GetProperty("Qty").GetString());
                double Discount = Convert.ToDouble(add.GetProperty("Discount").GetString());
                //double DlyDRate = ((add.GetProperty("Price") * GlobalClass.ChangeNumber(add.GetProperty("Discount").ToString())) / 100);
                double DlyDRate = ((Price * Discount) / 100);
                string DlyTotal = "";
                //string DlyDisAmt = (DlyDRate * add.GetProperty("Qty"));
                string DlyDisAmt = (DlyDRate * Qty).ToString();
                if (DoDisEnter==1) {
                    //DlyTotal = Tp(add.GetProperty("Price") * add.GetProperty("Qty"));
                    DlyTotal = (Price * Qty).ToString();
                }
                else {
                    //DlyTotal = Tp(add.GetProperty("Total") - (DlyDRate * add.GetProperty("Qty")));
                    DlyTotal = (Convert.ToDouble(add.GetProperty("Total").GetString()) - (DlyDRate * Qty)).ToString();
                }
            
                M_ += "INSERT INTO TblRePrint (Description,Qty,Price,Amount,VrNo,DTime,CName,CAddress,CPh,STotal,Discount,Tax,Services,Total,Cash,Reamin,PrvAmt" +
                  ",L_STotal,L_Discount,L_Tax,L_Services,L_Total,L_Cash,L_Reamin,L_PrvAmt,Cashier,L_TRemAmt,TRemAmt,DisAmt,Change,L_Change,rpType,rKey,x_VrIn3inRemark) values (N'" +
                add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("DpyQty").GetString() + "',N'" + add.GetProperty("DpyPrice").GetString() + "',N'" +
                  DlyTotal + "',N'" + P_Vr[3] + "',N'" + P_Vr[4] + "',N'" + P_Vr[0] + "',N'" + P_Vr[1] + "',N'" + P_Vr[2] + "',N'" +
                 P_Dta[0] + "',N'" + P_Dta[1] + "',N'" + P_Dta[2] + "',N'" + P_Dta[3] + "',N'" + P_Dta[4] + "',N'" + P_Dta[5] + "',N'" + P_Dta[6] + "',N'" + P_Dta[7] + "',N'" +
                 P_lbl[0] + "',N'" + P_lbl[1] + "',N'" + P_Vr[6] + "',N'" + add.GetProperty("UName").GetString() + "',N'" + P_lbl[4] + "',N'" + P_lbl[5] + "',N'" + P_lbl[6] + "',N'" + P_lbl[7] + "',N'" + P_Vr[5] +
                 "',N'" + P_lbl[8] + "',N'" + P_Dta[8] + "','" + DlyDisAmt + "',N'" + P_Dta[9] + "',N'" + P_lbl[9] + "','Pc','" + RegKey + "',N'" + x_VrIn3inRemarkStr + "');";

                //string[] result = (string[])GetPPrice(addr.GetProperty("BCode").ToString(), GlobalClass.ChangeNumber(addr.GetProperty("Qty").ToString()), addr.GetProperty("Store").ToString(), RegKey, con);
                string[] Get_PPrice = new string[2];
                string gPPriceLP = "";
                if (add.GetProperty("BCode").GetString() != "") {
                    gPPriceLP = "(Select Top(1) Case When Price > 0 Then Price else FPrice * " + Currency_Rate +
                        " END  From TblPurchase Where  Barcode = N'" + add.GetProperty("BCode").GetString() +
                        "' and rKey = '" + RegKey + "'  Order By AID DESC)";
                        //If SaleType = 1 Or SrvCloud = "f" Then
                            Get_PPrice = (string[]) GetPPrice(add.GetProperty("BCode").GetString(), Qty, add.GetProperty("Store").GetString(), RegKey, con);
                    //Else
                    //    Get_PPrice = GetPPrice_off(add.GetProperty("BCode").ToString, add.GetProperty("Qty"), add.GetProperty("Store").ToString)
                    //End If
                } else {
                //    ReDim Get_PPrice(2)
                   Get_PPrice[0] = "0";
                    Get_PPrice[1] = "";
                    gPPriceLP = "'0'";
                   }
                //Price,Qty,Discount,Total,StockName,DpyQty,DpyPrice,UName,BCode,Store,Catg,SaleType,CrStd
                string gPPrice = "'" + Get_PPrice[0] + "'";
                if (GlobalClass.ChangeNumber(Get_PPrice[0]) == 0 && add.GetProperty("BCode").GetString() != "") {
                    gPPrice = "(Select Top(1) Case When Price > 0 Then Price else FPrice * " + Currency_Rate +
                        " END  From TblPurchase Where  Barcode = N'" + add.GetProperty("BCode").GetString() +
                        "' and rKey = '" + RegKey + "' Order By AID DESC)";
                    }

                double DRate = ((Price * Discount) / 100);
                double TxRate = 0;            
                string OUnit_ = add.GetProperty("SUName").GetString();          
                double s_paid_c = 0;
                if (CrdPurchase > 0 && i == 0 && InAmt_ > 0) s_paid_c = InAmt_;
                    M_ = M_ + "INSERT INTO TblSale (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,CID,Discount,SaleType,PPrice,Tax,UName,RQty,RQtyRcd,RDateRcd," +
                        "CashType,ChCustomer,Counter,Cashier,rKey,SPName,VrPaid,Town,PPriceLP) values ('" + LoginDate + "',N'" + P_Vr[3] + "',N'" + add.GetProperty("BCode").GetString() +
                        "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Qty") + "','" + add.GetProperty("Price") +
               "',N'" + add.GetProperty("Store").GetString() + "','" + CrdPurchase + "','" + DRate + "',N'" + add.GetProperty("SaleType").GetString() + "'," + gPPrice + ",'" +
                      TxRate + "',N'" + OUnit_ + "','0','','',N'" + CashType + "',N'" + P_Vr[0]+ ", " + P_Vr[2] + ", " + P_Vr[8] + "',N'" + LoginCounter +
                        "',N'" + LoginUser + "','" + RegKey + "',N'" + Selected_SalePerson + "','" + s_paid_c + "',N'" + P_Vr[8] + "'," + gPPriceLP + ");" +
                     "Update TblSale Set VrPaid = '0'  Where Counter IS NULL and rKey = '" + RegKey + "';";

                if (add.GetProperty("Services").GetString() == "1") {
                    M_ += "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices" +
                         " WHERE SName = N'" + add.GetProperty("StockName").GetString() + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'" +
                         add.GetProperty("StockName").GetString() + "','" + add.GetProperty("Price").GetString() + "',N'" + add.GetProperty("UName").GetString() + "','" + RegKey + "') End;";
       
                    }
                 
                       Online_Sale = Online_Sale + M_ +
                    "UPDATE TblStock SET Qty= Qty - '" + Qty + "' WHERE Barcode = N'" + add.GetProperty("BCode").GetString() + "' and Store = N'" + add.GetProperty("Store").GetString() + "' and rKey = '" + RegKey +
                    "' and CrStd = '" + add.GetProperty("CrStd").GetString() + "';" + Get_PPrice[1];
                    i += 1;
            }

            string Abt = "ကုန်ရောင်းမှ ရငွေ";
            string O_ = "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('" +
            LoginDate + "',N'" + P_Vr[3] + "','" + InAmt_ + "','0','0','0','0','0','0','" + CrdPurchase + "',N'" + Abt + "','','0','0','1','2',N'" + LoginStore + "',N'" + CashType + "','" + RegKey +
            "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));" +
             "Update TblStore Set StartNum = StartNum + '1' where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "';";

         
            if (Selected_SalePerson != "")            {
                          O_ = O_ + "IF NOT EXISTS (SELECT Top(1) SPName FROM TblSaleInSP" +
                  " WHERE SPName = N'" + Selected_SalePerson + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblSaleInSP (SPName,rKey) values (N'" +
                Selected_SalePerson + "','" + RegKey + "') End;";
                
            }

            Online_Sale += O_;
            //Online_Sale = Online_Sale & InOut_Qry(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(3), "", CashType, P_Vr(3), STime)
                   Online_Sale += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                  "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                  "',N'" + LoginStore + "','" + InAmt_.ToString() + "','0',N'" + "ကုန်ရောင်း vr. no. " + P_Vr[3] + "',N'','','',N'" + CashType +
                  "',N'" + P_Vr[3] + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            //Offline_Sale = Offline_Sale & O_
            //Offline_Sale = Offline_Sale & InOut_Qry(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(3), "", CashType, P_Vr(3), STime)

            bool CompleteStd = false;
            CompleteStd = GlobalClass.DoSaleProcedure(Online_Sale, P_Vr[3], RegKey, con);
            if (CompleteStd)
            {
                return Ok(new
                {
                    message = " Sale Complete",
                    sqlite = "",
                    std = CompleteStd
                });
            }
            else
            {
                return Ok(new
                {
                    message = " Sale Fails!",
                    sqlite = Online_Sale,
                    std = CompleteStd
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetStockQtyInSaleDgv(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string bcode = data.GetProperty("bcode").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();              
                string M_ = "Select Qty from TblStock   where Barcode = N'" + bcode + "' and rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
                double result = GlobalClass.ExecuteQueryReturnDouble(M_, con);
                return Ok(new
                {
                    message = result.ToString()
                });
            }
            catch
            {
                return Ok(new
                {
                    message = "0"
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCallDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();          
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string odType = data.GetProperty("odType").GetString();
                string CName = data.GetProperty("CName").GetString();
                string qy = "";
                if (CName != "") qy = " and CName = N'" + CName + "'";

                //      CallDraft("1", " and CName = N'" & cboSearch.Text & "'")
                string S_SName = "ISNULL(Max(OdType),0) As OdType,Max(Time) As Tim,Max(IDate) As Dt,Max(CID) As S_AID,Max(CName) As CName,";
                string Sq = "SELECT " + S_SName + "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (Price - ((Discount * Price) / 100))) as total," +
             "Sum(Qty) As Qt FROM TblSSaveDraft As S Where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "' and OdType ='" +
                odType + "'" + qy + "  group by VrNo";
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCustomerFromDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string M_ = "Select DISTINCT CName From TblSSaveDraft Where CName !='' and rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
             
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult UCDraft_Delete(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string RegKey = data.GetProperty("rkey").GetString();
            string Val = data.GetProperty("Val").GetString();
            string vno = data.GetProperty("vno").GetString();   
            string RegAcNo = data.GetProperty("RegAcNo").GetString();
            string LoginDate = data.GetProperty("LoginDate").GetString();

            string qy = "DELETE From TblSSaveDraft Where VrNo = N'" + vno + "' and rKey = '" + RegKey + "';";
            string lg = "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Order',N'" + RegAcNo + "','" + RegKey + "',N'is Order: " + Val + " / Vou: " + vno +
                "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            if (Val == "1")
            {
                string Sq_ = "Select BCode,Qty,Store,CrStd  from TblSSaveDraft Where rKey = '" + RegKey + "' and VrNo = N'" + vno + "' and OdType = '1'";
                DataTable dt = new DataTable();
                dt = GlobalClass.ExecuteQueryDataTable(Sq_, con);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        qy = qy + "UPDATE TblStock SET Qty= Qty + '" + dt.Rows[i]["Qty"].ToString() + "' WHERE Barcode = N'" +
                        dt.Rows[i]["BCode"].ToString() + "' and Store = N'" + dt.Rows[i]["Store"].ToString() +
                 "' and rKey = '" + RegKey + "';";
                    }
                    if (!string.IsNullOrEmpty(qy + lg))
                    {
                        bool std = GlobalClass.ExecuteNonQuery(qy, con);
                        if (std)
                        {
                            return Ok(new
                            {
                                message = "Delete Complete",
                                std = 0
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                message = "Delete Fail!",
                                std = 1
                            });
                        }
                    }
                }

            }
            else
            {
                string q_ = "DELETE From TblSSaveDraft Where VrNo = N'" + vno + "' and rKey = '" + RegKey + "';";
                q_ += "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Draft',N'" + RegAcNo + "','" + RegKey + "',N'is Order: " + Val + " / Vou: " + vno +
    "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                bool std = GlobalClass.ExecuteNonQuery(q_ + lg, con);
                if (std)
                {
                    return Ok(new
                    {
                        message = "Delete Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Delete Fail!",
                        std = 1
                    });
                }
            }
            return Ok();
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetAllDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string CName = data.GetProperty("CName").GetString();

                string St = " Where rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
                if (CName != "") St = St + " and CName = N'" + CName + "'";

                string tp = "CASE WHEN ISNULL(OdType,0) = 0 THEN N'ခဏသိမ်း' ELSE N'အော်ဒါကောက်' END As tp,";
                string M_ = "SELECT " + tp + "BCode,StockName,DpyQty,UName,DpyPrice,Price,Discount,Qty,Total,CName FROM TblSSaveDraft As S " + St + " Order by VrNo";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetForSaleVou(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string M_ = "SELECT * from TblRePrint  Where VrNo =N'" + VNo + "' and rKey = '" + RegKey + "' order by aid ASC";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetPackingUnitName(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string BCode = data.GetProperty("BCode").GetString();
                string Store = data.GetProperty("Store").GetString();
                string M_ = "Select Top(1) PkUName From TblStock Where Barcode = N'" +BCode + "' and Store = N'" + Store + "' and rKey = '" + RegKey + "'";
                string result = GlobalClass.ExecuteQueryReturnString(M_, con);
                return Ok(new
                {
                    message = result.ToString()
                });
            }
            catch
            {
                return Ok("");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetStockDataInSale(string db, [FromBody] JsonElement data)
        {
            try
            {
                string v1 = data.GetProperty("v1").GetString();

                string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,SPrice1,SPrice2,SPrice3,SPrice4," +
            "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,FSPrice1,FSPrice2,FSPrice3,FSPrice4," +
            "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,0 As Price,0 as FPrice,DSP1,DSP2,DSP3,DSP4";
                string qry = "Select " + QQ + " From TblStock As S " + v1;

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        //==============================================
        [NonAction]
        private string TrnStr_ChPrice(string bCode, string fStore,string RegKey,SqlConnection conn)
        {
            string rtn = "";
            SqlDataAdapter da;
            DataSet ds = new DataSet();

            string Sq = "SELECT Top(1) SPrice1,SPrice2,SPrice3,SPrice4,FSPrice1,FSPrice2,FSPrice3,FSPrice4," +
                        "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4 FROM TblStock " +
                        "Where Barcode = N'" + bCode + "' and Store = N'" + fStore +
                        "' and rKey = '" + RegKey + "'";

            da = new SqlDataAdapter(Sq, conn);
            da.Fill(ds, "E");

            if (ds.Tables["E"].Rows.Count > 0)
            {
                DataRow row = ds.Tables["E"].Rows[0];

                rtn = rtn + ",SPrice1 = '" + row["SPrice1"] +
                            "',SPrice2 = '" + row["SPrice2"] +
                            "',SPrice3 = '" + row["SPrice3"] +
                            "',SPrice4 = '" + row["SPrice4"];

                rtn = rtn + "',FSPrice1 = '" + row["FSPrice1"] +
                            "',FSPrice2 = '" + row["FSPrice2"] +
                            "',FSPrice3 = '" + row["FSPrice3"] +
                            "',FSPrice4 = '" + row["FSPrice4"];

                rtn = rtn + "',PkSale1 = '" + row["PkSale1"] +
                            "',PkSale2 = '" + row["PkSale2"] +
                            "',PkSale3 = '" + row["PkSale3"] +
                            "',PkSale4 = '" + row["PkSale4"];

                rtn = rtn + "',FPkSale1 = '" + row["FPkSale1"] +
                            "',FPkSale2 = '" + row["FPkSale2"] +
                            "',FPkSale3 = '" + row["FPkSale3"] +
                            "',FPkSale4 = '" + row["FPkSale4"] + "'";
            }

            return rtn;
        }
        [NonAction]
        private Array GetPPrice(string SName, double Qty, string Sro,string RegKey, SqlConnection conn)
        {
            string[] RtnLst = new string[2];
            string Rtn = "Delete From TblPurchasePrice Where Qty <= 0 and rKey = '" + RegKey + "';";
            double RtnPrice = 0;
            double LoopCount = 0;
            double OQty = Qty;

            SqlDataAdapter da1;
            DataSet ds1 = new DataSet();

            string Sq_ = "Select Qty,AID,ISNULL(Price,0) as Price from TblPurchasePrice Where SName = N'"
                         + SName + "' and rKey = '" + RegKey+ "' and Store = N'" + Sro + "' Order By AID ASC";
            da1 = new SqlDataAdapter(Sq_, conn);
            da1.Fill(ds1, "F");
            if (ds1.Tables["F"].Rows.Count > 0)
            {
                for (int i = 0; i < ds1.Tables["F"].Rows.Count; i++)
                {
                    if (OQty > 0)
                    {
                        if (Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]) >= OQty)
                        {
                            RtnPrice += Convert.ToDouble(ds1.Tables["F"].Rows[i]["Price"]) * OQty;
                            LoopCount += OQty;

                            if (Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]) == OQty)
                            {
                                Rtn = Rtn + "Delete From TblPurchasePrice  WHERE AID = '"+ ds1.Tables["F"].Rows[i]["AID"]+ "' and rKey = '" + RegKey + "';";
                            }

                            if (Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]) > OQty)
                            {
                                Rtn = Rtn + "UPDATE TblPurchasePrice SET Qty = Qty - '"+ OQty + "' WHERE AID = '"
                                      + ds1.Tables["F"].Rows[i]["AID"]+ "' and rKey = '" + RegKey + "';";
                            }
                            if (LoopCount != 0)
                            {
                                RtnLst[0] = (RtnPrice / LoopCount).ToString();
                            }
                            else
                            {
                                RtnLst[0] = RtnPrice.ToString();
                            }
                            RtnLst[1] = Rtn;
                            return RtnLst;
                        }
                        else
                        {
                            if (Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]) > 0)
                            {
                                RtnPrice += Convert.ToDouble(ds1.Tables["F"].Rows[i]["Price"])
                                            * Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]);
                                LoopCount += Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]);
                                OQty = OQty - Convert.ToDouble(ds1.Tables["F"].Rows[i]["Qty"]);
                            }
                            Rtn = Rtn + "Delete From TblPurchasePrice  WHERE AID = '"+ ds1.Tables["F"].Rows[i]["AID"]+ "' and rKey = '" + RegKey + "';";
                        }
                    }
                    else
                    {
                        if (LoopCount != 0)
                        {
                            RtnLst[0] = (RtnPrice / LoopCount).ToString();
                        }
                        else
                        {
                            RtnLst[0] = RtnPrice.ToString();
                        }
                        return RtnLst;
                    }
                }
            }
            else
            {
                RtnLst[0] =GlobalClass.ExecuteQueryReturnDouble (
                    "Select Top(1) Price From TblPurchase Where  Barcode = N'"
                    + SName + "' and rKey = '" + RegKey
                    + "' and Price > 0 Order By AID DESC",conn
                ).ToString();
                RtnLst[1] = Rtn;
                return RtnLst;
            }
            if (OQty > 0)
            {
                if (RtnPrice == 0)
                {
                    RtnPrice = GlobalClass.ExecuteQueryReturnDouble(
                        "Select Top(1) Price From TblPurchase Where  Barcode = N'"
                        + SName + "' and rKey = '" + RegKey
                        + "' and Price > 0 Order By AID DESC",conn
                    );
                }
                if (LoopCount != 0)
                {
                    RtnLst[0] = (RtnPrice / LoopCount).ToString();
                }
                else
                {
                    RtnLst[0] = RtnPrice.ToString();
                }
                RtnLst[1] = Rtn;
            }
            return RtnLst;
        }

    }
}
