using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingController : Controller
    {
        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> DoDeleteShopOtherTable(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string Tbl = data.GetProperty("Tbl").GetString();
                string PrttStore = data.GetProperty("PrttStore").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string Name_ = data.GetProperty("Name_").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string DoAction = data.GetProperty("DoAction").GetString();
                string AID_SqLite = data.GetProperty("AID_SqLite").GetString();
                
                string M_ = "Delete From " + Tbl + " Where AID = '" + AID + "' and rKey = '" + RegKey + "'";
                if(PrttStore!="")
                {
                    M_ += "Update TblAccount Set PrttStore = '' Where rKey = '" + RegKey + "';";
                }
                M_ += "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Delete " + Tbl + "','" + LoginDate + 
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'');";

                //sqliteqry = "Delete From " + Tbl + " Where AID = '" + AID  + "'";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    //string sqLite_ = "";
                    string json = "";
                    switch (DoAction)
                    {
                        case "TblBankAcc":
                            //sqLite_ = "Delete From " + Tbl + " where AID = '" + AID_SqLite + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, Tbl, "DELETE", where: new { AID = AID_SqLite });
                            break;
                        case "TblCounter":
                            //sqLite_ = "Delete From " + Tbl + " where AID = '" + AID_SqLite + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, Tbl, "DELETE", where: new { AID = AID_SqLite });
                            break;
                        case "TblStore":
                            //sqLite_ = "Delete From " + Tbl + " where AID = '" + AID_SqLite + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, Tbl, "DELETE", where: new { AID = AID_SqLite });
                            break;
                        case "TblCatg":
                            //sqLite_ = "Delete From " + Tbl + " where AID = '" + AID_SqLite + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, Tbl, "DELETE", where: new { AID = AID_SqLite });
                            break;
                        case "Unit":
                            //sqLite_ = "Delete From TblUnit where UName = '" + Name_ + "' and Std <> 'Pk'";
                            json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "DELETE", where: new { UName = Name_ });
                            break;
                        case "UnitPk":
                            //sqLite_ = "Delete From TblUnit where UName = '" + Name_ + "' and Std = 'Pk'";
                            json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "DELETE", where: new { UName = Name_ , Std = "Pk" });
                            break;
                        case "Service":
                            //sqLite_ = "Delete From TblServices where SName = '" + Name_ + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, "TblServices", "DELETE", where: new { SName = Name_ });
                            break;
                        case "SPName":
                            //sqLite_ = "Delete From TblSaleInSP where SPName = '" + Name_ + "'";
                            json = GlobalClass.getSendJsonDate(RegKey, "TblSaleInSP", "DELETE", where: new { SPName = Name_ });
                            break;
                    }
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "CustomerDelete", json);
                    //if (sqLite_ != "") await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "OtherDelete", sqLite_);
                    return Ok(new
                    {
                        std = 0,
                        message = "Delete Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Delete fail!"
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
        public async Task<IActionResult> AddBankAccount(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtAcNo = data.GetProperty("txtAcNo").GetString();
                string txtBName = data.GetProperty("txtBName").GetString();
                string txtAmount = data.GetProperty("txtAmount").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string Std = data.GetProperty("Std").GetString();
              
                //====================
                string M_ = "";
                string json = "";
                if (AID == "")
                {
                    M_ += "IF NOT EXISTS (SELECT Top(1) BName FROM TblBankAcc" +
                     " WHERE AccNo = N'" + txtAcNo + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblBankAcc (BName,AccNo,OAmt,rKey) values (N'" +
                     txtBName + "',N'" + txtAcNo + "','" + txtAmount + "','" + RegKey + "') End;";

                    //sqLite_ = "INSERT INTO TblBankAcc (BName, AccNo, OAmt) values (N'" + txtBName + "',N'" + txtAcNo + "',N'" + txtAmount +"');";
                    var saved = new
                    {
                        BName = txtBName,
                        AccNo = txtAcNo,
                        OAmt = txtAmount
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblBankAcc", "INSERT", data: saved);
                }
                else
                {
                    M_ += "Update TblBankAcc Set BName = N'" + txtBName + "',OAmt = '" + txtAmount + "',AccNo = N'" + txtAcNo +
                        "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
                    //sqLite_ = "Update TblBankAcc Set BName = '" + txtBName + "',OAmt = '" + txtAmount + "',AccNo = '" + txtAcNo + "' Where AccNo = '" + Std + "';";

                    json = GlobalClass.getSendJsonDate(RegKey, "TblBankAcc", "UPDATE", where: new { AccNo = Std },
                 data: new { BName = txtBName, OAmt = txtAmount, AccNo = txtAcNo});
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {                   
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "BankInsertUpdate", json);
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
        //public IActionResult AddBankAccount(string db, [FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        string conStr = GlobalClass.GetSqlConnectionString(db);
        //        using SqlConnection con = new SqlConnection(conStr);
        //        string AID = data.GetProperty("AID").GetString();              
        //        string RegKey = data.GetProperty("RegKey").GetString();
        //        string txtAcNo = data.GetProperty("txtAcNo").GetString();
        //        string txtBName = data.GetProperty("txtBName").GetString();
        //        string txtAmount = data.GetProperty("txtAmount").GetString();
        //            string sqLiteUpdate = "";
        //        //====================
        //        string M_ = "";
        //        //string M_Lite = "";
        //        if (AID == "") {
        //            M_ += "IF NOT EXISTS (SELECT Top(1) BName FROM TblBankAcc" +
        //             " WHERE AccNo = N'" + txtAcNo + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblBankAcc (BName,AccNo,OAmt,rKey) values (N'" +
        //             txtBName + "',N'" + txtAcNo + "','" + txtAmount + "','" + RegKey + "') End;";
        //        }
        //        else {
        //            M_ += "Update TblBankAcc Set BName = N'" + txtBName + "',OAmt = '" + txtAmount + "',AccNo = N'" + txtAcNo +
        //                "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
        //             }

        //  //      if (txtOName == "") {
        //  //          M_Lite = "INSERT INTO TblBankAcc (BName,OAmt,AccNo) values ('" +
        //  //            txtBName + "','" + txtAmount + "','" + txtAcNo + "');";
        //  //     }
        //  //      else {
        //  //          Dim Std As String = GetID_to_String_off("SELECT AccNo FROM TblBankAcc  WHERE AccNo = '" & txtOName.Text & "' LIMIT 1")
        //  //  M_Lite = "Update TblBankAcc Set BName = '" & txtBName.Text & "',OAmt = '" & ChangeNumber(txtAmount.Text) & "',AccNo = '" & txtAcNo.Text & "' Where AccNo = '" & Std & "';"
        //  //}

        //        //===================
        //        if (GlobalClass.ExecuteNonQuery(M_, con))
        //        {
        //            //=============
        //            return Ok(new
        //            {
        //                message = " Save Complete",
        //                sqlite = sqLiteUpdate,
        //                std = 0
        //            });
        //            //=============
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
        public IActionResult GetSpEdit(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            //string Qury = data.GetProperty("Qury").GetString();
            string DoAction = data.GetProperty("DoAction").GetString();

            const string selectRow = "SELECT ROW_NUMBER() OVER (ORDER BY AID ASC) AS [Row], ";
             string byRegKey = " WHERE rKey = '" + RegKey + "'";

            string Rnt = DoAction switch
            {
                "Store" => selectRow + "Store AS gName, AID, rKey FROM TblStore" + byRegKey,
                "Counter" => selectRow + "Counter AS gName, AID, rKey FROM TblCounter" + byRegKey,
                "Catg" => selectRow + "Catg AS gName, AID, rKey FROM TblCatg" + byRegKey,
                "Unit" => selectRow + "UName AS gName, AID, rKey FROM TblUnit" + byRegKey + " AND Std <> 'pk'",
                "UnitPk" => selectRow + "UName AS gName, AID, rKey FROM TblUnit" + byRegKey + " AND Std = 'pk'",
                "Service" => selectRow + "SName AS gName, Price, UName, AID, rKey FROM TblServices" + byRegKey,
                "Bank" => selectRow + "BName AS gName, OAmt AS Price, AccNo AS UName, AID, rKey FROM TblBankAcc" + byRegKey,
                "SPName" => selectRow + "SPName AS gName, AID, rKey FROM TblSaleInSP" + byRegKey,
                _ => string.Empty
            };

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);          
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Rnt, con)));
        }

        [HttpPost("[action]/{db}")]
        [RequirePosSession]
        [RequirePosTenant]
        public IActionResult GetLoadExpTitle(string db,[FromBody] JsonElement data)
        {
            try
            {
                // Get verified session
                var session = (ApiSession)
                    HttpContext.Items[typeof(ApiSession)];
                // Connect to verified database
                using SqlConnection con =GlobalClass.CreateSqlConnection(session.DbName);
                const string sql = @"SELECT DISTINCT Abt FROM TblBalance WHERE rKey = @RegKey AND CAID = 0 AND SAID = 0 AND Edit_Std = 0 AND Abt <> '';";
                using SqlCommand cmd =new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@RegKey", session.RegKey);
                using SqlDataAdapter da =new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    std = -1,
                    message = "Unable to load expense titles."
                });
            }
        }        

        [HttpPost("[action]/{db}")]
        public IActionResult UpdateExpenseTitle(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string upd = "Update TblBalance Set Abt = N'" + txtName + "' Where Abt = N'" + txtOName + "' and rKey = '" + RegKey + "';";
                int Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblBalance  Where  Abt = N'" + txtName + "' and rKey = '" + RegKey + "'",con);
                if (Upd_AID != 0)
                {
                    //MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည် ပြင်မရပါ။",
                        std = 1
                    });
                }
                else
                {
                    //============
                    bool std = GlobalClass.ExecuteNonQuery(upd, con);
                    if (std)
                    {
                        return Ok(new
                        {
                            message = "Update Complete",
                            std = 0
                        });
                    }
                    else
                    {
                        return Ok(new
                        {
                            message = "Update Fail!",
                            std = 1
                        });
                    }
                }
                //====================
            }
            catch
            {
                return Ok(new
                {
                    message = "Fail!",
                    std = 1
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetLogTitle(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();            
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string g_ = "Select DISTINCT Action From TblLog Where  rKey = '" + RegKey + "' and Action <>''";
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(g_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> UpdateServiceName(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtPrice = data.GetProperty("txtPrice").GetString();
                string cboUnit = data.GetProperty("cboUnit").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string Std = data.GetProperty("Std").GetString();
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string M_ = "";
                string json = "";

                if (AID == "")
                {
                    M_ = "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices" +
             " WHERE SName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'" +
              txtName + "','" + txtPrice + "',N'" + cboUnit + "','" + RegKey + "') End;";

                    //sqliteqry = "INSERT INTO TblServices (SName,Price,UName) values ('" + txtName + "','" + txtPrice + "','" + cboUnit + "');";
                    var saved = new
                    {
                        SName = txtName,
                        Price = txtPrice,
                        UName = cboUnit
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblServices", "INSERT", data: saved);
                }
                else
                {
                    M_ = "Update TblServices Set SName = N'" + txtName + "',Price = '" + txtPrice + "',UName = N'" + cboUnit +
                        "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";         
                    //sqliteqry = "Update TblServices Set SName = '" + txtName + "',Price = '" + txtPrice + "',UName = '" + cboUnit + "' Where SName = '" + Std + "';";
                    json = GlobalClass.getSendJsonDate(RegKey, "TblServices", "UPDATE", where: new { AccNo = Std },
          data: new { SName = txtName, Price = txtPrice, UName = cboUnit });
                }
                bool std = GlobalClass.ExecuteNonQuery(M_, con);
                if (std)
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "ServiceUpdate", json);
                    return Ok(new
                    {
                        message = "Update Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Update Fail!",
                        std = 1
                    });
                }
            }
            catch
            {
                return Ok("[]");
            }
        }

        //[HttpPost("[action]/{db}")]
        //public IActionResult UpdateServiceName(string db, [FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        string RegKey = data.GetProperty("RegKey").GetString();
        //        string AID = data.GetProperty("AID").GetString();
        //        string txtName = data.GetProperty("txtName").GetString();
        //        string txtPrice = data.GetProperty("txtPrice").GetString();
        //        string cboUnit = data.GetProperty("cboUnit").GetString();

        //        string conStr = GlobalClass.GetSqlConnectionString(db);
        //        using SqlConnection con = new SqlConnection(conStr);
        //        string M_ = "";

        //        if (AID == "") {
        //            M_ = "IF NOT EXISTS (SELECT Top(1) SName FROM TblServices" +
        //     " WHERE SName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblServices (SName,Price,UName,rKey) values (N'" +
        //      txtName + "','" + txtPrice + "',N'" + cboUnit + "','" + RegKey + "') End;";
        //         }else {
        //            M_ = "Update TblServices Set SName = N'" + txtName + "',Price = '" + txtPrice + "',UName = N'" + cboUnit + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
        //        }
        //            bool std = GlobalClass.ExecuteNonQuery(M_, con);
        //            if (std)
        //            {
        //                return Ok(new
        //                {
        //                    message = "Update Complete",
        //                    std = 0
        //                });
        //            }
        //            else
        //            {
        //                return Ok(new
        //                {
        //                    message = "Update Fail!",
        //                    std = 1
        //                });
        //            }
        //    }
        //    catch
        //    {
        //        return Ok("[]");
        //    }
        //}

        [HttpPost("[action]/{db}")]
        public IActionResult UpdatePermissionStore(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string sq = data.GetProperty("sq").GetString();
                string m_ = "Update TblAccount Set PrttStore = N'" + sq + "'  Where  AID = '" + AID + "';";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);           
                bool std = GlobalClass.ExecuteNonQuery(m_, con);
                if (std)
                {
                    return Ok(new
                    {
                        message = "Update Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Update Fail!",
                        std = 1
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    message = ex.Message,
                    std = 1
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult CreateAccount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtPwd = data.GetProperty("txtPwd").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();

                string M_ = "";
                if (AID == "") {
                    M_ = "IF NOT EXISTS (SELECT Top(1) UserName FROM TblAccount" +
            " WHERE UserName = N'" + txtName + "') BEGIN INSERT INTO TblAccount (UserName,Pwd,LoginType,Mac,LogInStd_79,rKey) values (N'" +
             txtName + "',N'" + txtPwd + "','PC','','0','" + RegKey + "') End;";
                  }
                else {
                    M_ = "Update TblAccount Set UserName = N'" + txtName + "',Pwd = N'" + txtPwd + "' Where AID = '" + AID + "';";
                 }
                string log_ = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Create /Update Account','" + LoginDate +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "',N'" + RegAcNo + "','" + RegKey +
               "',N'UserName: " + txtName + "');";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                bool std = GlobalClass.ExecuteNonQuery(M_ + log_, con);
                if (std)
                {
                    return Ok(new
                    {
                        message = "Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Fail!",
                        std = 1
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    message = ex.Message,
                    std = 1
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult SetSettingAdding(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string cboCurrency = data.GetProperty("cboCurrency").GetString();
                string cboSalePrice = data.GetProperty("cboSalePrice").GetString();
                string itm2 = data.GetProperty("itm2").GetString();
                string St_SaleD = data.GetProperty("St_SaleD").GetString();
                string St_VrIn = data.GetProperty("St_VrIn").GetString();
                string CashType = data.GetProperty("CashType").GetString();
                string SalePPrice = data.GetProperty("SalePPrice").GetString();
                string StockPM = data.GetProperty("StockPM").GetString();
                string StSaleInSP = data.GetProperty("StSaleInSP").GetString();
                string StkAdj = data.GetProperty("StkAdj").GetString();
                string ProfitSys = data.GetProperty("ProfitSys").GetString();
                string Act = data.GetProperty("Act").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string M_ = "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett" +
       " WHERE  rKey= '" + RegKey + "') BEGIN INSERT INTO TblAppSett (IDate,Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,CashType,SalePPrice," +
        "St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj,St_ProfitSys)  values ('" + LoginDate + "','" + cboCurrency + "','" + cboSalePrice + "','" + itm2 + "','" + St_SaleD + "','" +
            St_VrIn + "','" + CashType + "','" + SalePPrice + "','" + StockPM + "','" + RegKey + "','" + StSaleInSP + "','" + StkAdj + "','" + ProfitSys + "') End ELSE " +
     "Update TblAppSett Set IDate = '" + LoginDate + "',Currency = '" + cboCurrency + "',NumSale = '" + cboSalePrice + "',NoItmBCode = '" + itm2 +
         "',St_SaleInDis = '" + St_SaleD + "',St_VrInDis = '" + St_VrIn + "',CashType = '" + CashType + "',SalePPrice = '" + SalePPrice + "',St_StockQtyNoSale = '" +
            StockPM + "',St_SaleInSP = '" + StSaleInSP + "',St_StockAdj = '" + StkAdj + "',St_ProfitSys = '" + ProfitSys + "' Where rKey = '" + RegKey + "';";

               // string Act = "Action. " + strPk + strStm + StrCry + StrSp + PrSys;
                M_ += "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'ဖြည့်စွတ်အသုံးပြုခြင်း','" + LoginDate 
                    + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + Act + "');";

                bool std = GlobalClass.ExecuteNonQuery(M_, con);
                if (std)
                {
                    return Ok(new
                    {
                        message = "Update Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Update Fail!",
                        std = 1
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    message = ex.Message,
                    std = 1
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSettingTopup(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string dt1 = data.GetProperty("dt1").GetString();
                string dt2 = data.GetProperty("dt2").GetString();
                string sq = "";
                if (dt2 != "") {
                    sq = " and IDate = '" + dt1 + "'";
                }
                else
                {
                    sq = " and IDate Between '" + dt1 + "'  and '" + dt2 + "'";
                }
                //   ReportSellByDate(" and IDate Between '" & txtSDate.Text & "'  and '" & txtEDate.Text & "'")'
                string Sq_ = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,IDate,InAmt,OutAmt,AccNo,Remark,Abt,rKey from TblTopup" +
      " Where rKey = '" +    RegKey + "'" + sq+ " Order By AID DESC";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetTopupBalance(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string Sq = "Select (Sum(InAmt) - Sum(OutAmt)) As Blc from TblTopup Where rKey = '" + RegKey + "' Group By rKey";
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(Sq, con)
            });
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoDeleteLoginAcc(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
   
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();

                string M_ = "Delete From TblLogin Where AID = '" + AID + "' and rKey = '" + RegKey + "'";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Delete Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Delete fail!"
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
        public IActionResult GetSettingPermissionData(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string ad = "ISNULL(p_SC_IO,0) as p_SC_IO,pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL," +
              "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,ISNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt," +
                "ISNULL(pr_Record_BPrice,1) as pr_Record_BPrice,ISNULL(pr_EditStkAdj,0) as pr_EditStkAdj,ISNULL(ps_Order,1) as ps_Order";
                string Sq_ = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,PWD,LoginType,Mac,LogInStd,rKey," +
              "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier," +
              "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix," +
             "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) As ps_EdSale," + ad +
                " from TblLogin Where rKey = '" + RegKey + "' Order By AID";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult UpdatPermissionLogin(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string txtCName = data.GetProperty("txtCName").GetString();
                string txtPwd = data.GetProperty("txtPwd").GetString();
                string ChkSale = data.GetProperty("ChkSale").GetString();
                string ChkSale_Sale = data.GetProperty("ChkSale_Sale").GetString();
                string ChkSale_Draft = data.GetProperty("ChkSale_Draft").GetString();
                string ChkSale_Trans = data.GetProperty("ChkSale_Trans").GetString();
                string chkPurchase = data.GetProperty("chkPurchase").GetString();
                string chkPur_Purchase = data.GetProperty("chkPur_Purchase").GetString();
                string chkPur_Draft = data.GetProperty("chkPur_Draft").GetString();
                string chkPur_Sup = data.GetProperty("chkPur_Sup").GetString();
                string chkRtn_Edit = data.GetProperty("chkRtn_Edit").GetString();
                string chkRtn_Rcd = data.GetProperty("chkRtn_Rcd").GetString();
                string chkInOut = data.GetProperty("chkInOut").GetString();
                string chkInOut_In = data.GetProperty("chkInOut_In").GetString();
                string chkInOut_Out = data.GetProperty("chkInOut_Out").GetString();
                string chkInOut_Fix = data.GetProperty("chkInOut_Fix").GetString();
                string chkBalance = data.GetProperty("chkBalance").GetString();
                string chkBalance_SP = data.GetProperty("chkBalance_SP").GetString();
                string chkRtn = data.GetProperty("chkRtn").GetString();
                string chkRtn_Sale = data.GetProperty("chkRtn_Sale").GetString();
                string chkRtn_Pur = data.GetProperty("chkRtn_Pur").GetString();
                string chkBalance_CS = data.GetProperty("chkBalance_CS").GetString();
                string chkBalance_IO = data.GetProperty("chkBalance_IO").GetString();
                string chkBalance_PL = data.GetProperty("chkBalance_PL").GetString();
                string chkSetting = data.GetProperty("chkSetting").GetString();
                string ChkSale_rePrint = data.GetProperty("ChkSale_rePrint").GetString();
                string ChkSale_EditSale = data.GetProperty("ChkSale_EditSale").GetString();
                string chkB_SP_S = data.GetProperty("chkB_SP_S").GetString();
                string chkB_SP_P = data.GetProperty("chkB_SP_P").GetString();
                string chkB_SP_St = data.GetProperty("chkB_SP_St").GetString();
                string chkB_CS_C = data.GetProperty("chkB_CS_C").GetString();
                string chkB_CS_S = data.GetProperty("chkB_CS_S").GetString();
                string chkB_IO_In = data.GetProperty("chkB_IO_In").GetString();
                string chkB_IO_Out = data.GetProperty("chkB_IO_Out").GetString();
                string chkB_PL_PL = data.GetProperty("chkB_PL_PL").GetString();
                string chkB_PL_BL = data.GetProperty("chkB_PL_BL").GetString();
                string chkSet_Info = data.GetProperty("chkSet_Info").GetString();
                string chkSet_Ac = data.GetProperty("chkSet_Ac").GetString();
                string chkSet_Add = data.GetProperty("chkSet_Add").GetString();
                string chkSet_Ptr = data.GetProperty("chkSet_Ptr").GetString();
                string chkSet_Log = data.GetProperty("chkSet_Log").GetString();
                string chkSet_Paid = data.GetProperty("chkSet_Paid").GetString();
                string chkSet_Per = data.GetProperty("chkSet_Per").GetString();
                string ChkSCInOut = data.GetProperty("ChkSCInOut").GetString();
                string chkB_SP_S_Prt = data.GetProperty("chkB_SP_S_Prt").GetString();
                string chkRtn_EditStkAdj = data.GetProperty("chkRtn_EditStkAdj").GetString();
                string ChkSale_Order = data.GetProperty("ChkSale_Order").GetString();
                string chkEdit_Tran_BPrice = data.GetProperty("chkEdit_Tran_BPrice").GetString();
                string M_ = "";
                if (AID=="") {
                    string ad = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL," +
                     "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_Record_BPrice,pr_EditStkAdj,ps_Order";
                    M_ = "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin" +
                    " WHERE UserName = N'" + txtCName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey," +
                   "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL," +
                     "p_Setting,ps_rePrint,ps_EdSale," + ad + ") values (N'" +
                    txtCName + "',N'" + txtPwd + "',N'PC','','0','" + RegKey + "','" + ChkSale + "','" + ChkSale_Sale + "','" + ChkSale_Draft + "','" + ChkSale_Trans + "','" +
                    chkPurchase + "','" + chkPur_Purchase + "','" + chkPur_Draft + "','" + chkPur_Sup + "','" + chkRtn + "','" + chkRtn_Sale + "','" + chkRtn_Pur + "','" +
                     chkRtn_Edit + "','" + chkRtn_Rcd + "','" + chkInOut + "','" + chkInOut_In + "','" +
                chkInOut_Out + "','" + chkInOut_Fix + "','" + chkBalance + "','" + chkBalance_SP + "','" + chkBalance_CS + "','" + chkBalance_IO +
                "','" + chkBalance_PL + "','" + chkSetting + "','" + ChkSale_rePrint + "','" + ChkSale_EditSale + "','" +
                     chkB_SP_S + "','" + chkB_SP_P + "','" + chkB_SP_St + "','" + chkB_CS_C + "','" + chkB_CS_S + "','" +
                  chkB_IO_In + "','" + chkB_IO_Out + "','" + chkB_PL_PL + "','" + chkB_PL_BL + "','" +
                    chkSet_Info + "','" + chkSet_Ac + "','" + chkSet_Add + "','" + chkSet_Ptr + "','" +
                    chkSet_Log + "','" + chkSet_Paid + "','" + chkSet_Per + "','" + ChkSCInOut + "','" +
                chkB_SP_S_Prt + "','1','" + chkRtn_EditStkAdj + "','" + ChkSale_Order + "') End;";
                } else {
                    M_ = "Update TblLogin Set UserName = N'" + txtCName + "',PWD = N'" + txtPwd + "',p_Sale = '" + ChkSale + "',ps_Sale = '" + ChkSale_Sale +
                        "',ps_Draft = '" + ChkSale_Draft + "',ps_Transfer = '" + ChkSale_Trans + "'," +"p_Purchase = '" + chkPurchase + "',pp_Purchase = '" +
                        chkPur_Purchase + "',pp_Draft = '" + chkPur_Draft + "',pp_Supplier = '" + chkPur_Sup + "',p_Return = '" + chkRtn + "',pr_Sale = '" + chkRtn_Sale +
            "',pr_Purchase = '" + chkRtn_Pur + "',pr_Edit = '" + chkRtn_Edit + "',pr_Record = '" + chkRtn_Rcd + "'," + "p_InOut = '" + chkInOut +
            "',pio_In = '" + chkInOut_In + "',pio_Out = '" + chkInOut_Out + "',pio_Fix = '" + chkInOut_Fix + "',p_Balance = '" + chkBalance +
            "',pb_SP = '" + chkBalance_SP + "',pb_CS = '" + chkBalance_CS + "',pb_IO = '" + chkBalance_IO + "',pb_PL = '" + chkBalance_PL +
            "',p_Setting = '" + chkSetting + "',ps_rePrint = '" + ChkSale_rePrint + "'," + "ps_EdSale = '" + ChkSale_EditSale + "',pb_SP_S = '" + chkB_SP_S +
            "',pb_SP_P = '" + chkB_SP_P + "',pb_SP_St = '" + chkB_SP_St + "'," + "pb_CS_C = '" + chkB_CS_C + "',pb_CS_S = '" + chkB_CS_S +
            "',pb_IO_In = '" + chkB_IO_In + "',pb_IO_Out = '" + chkB_IO_Out + "'," + "pb_PL_PL = '" + chkB_PL_PL + "',pb_PL_BL = '" + chkB_PL_BL + "'," +
             "p_Set_Info = '" + chkSet_Info + "',p_Set_Ac = '" + chkSet_Ac + "',p_Set_Add = '" + chkSet_Add + "',p_Set_Ptr = '" + chkSet_Ptr + "'," +
            "p_Set_Log = '" + chkSet_Log + "',p_Set_Paid = '" + chkSet_Paid + "',p_Set_Per = '" + chkSet_Per +
            "',p_SC_IO = '" + ChkSCInOut + "',pb_SP_S_Prt = '" + chkB_SP_S_Prt + "',pr_Record_BPrice = '" + chkEdit_Tran_BPrice + "'," +
                "pr_EditStkAdj = '" + chkRtn_EditStkAdj + "',ps_Order='" + ChkSale_Order + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
}
                bool std = GlobalClass.ExecuteNonQuery(M_, con);
                if (std)
                {
                    return Ok(new
                    {
                        message = "Update Complete",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Update Fail!",
                        std = 1
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    message = ex.Message,
                    std = 1
                });
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCounterInOut(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string BName = "CASE WHEN LogInStd = 1 then N'Online' Else N'Offline' End As  Status,";
                string S_Qry = "Select " + BName + "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter,AID,Mac,LogInStd From TblCounter Where rKey = '" + RegKey + "'";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(S_Qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetLogInOut(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string txtEDate = data.GetProperty("txtEDate").GetString();
                string act_ = data.GetProperty("Action").GetString();

                string ftr = " Where Date BETWEEN '" + txtSDate + "' AND '" + txtEDate + "' and rKey = '" + RegKey + "'";
                if (act_ != "") ftr += " and Action = N'" + act_ + "'";

                string S_Qry = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Action,Date,DTime,Remark,Usr from TblLog " + ftr + " Order By AID DESC";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(S_Qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCounterRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string txtEDate = data.GetProperty("txtEDate").GetString();
                string FindClm = data.GetProperty("FindClm").GetString();
                string FindDta = data.GetProperty("FindDta").GetString();

                string wtr = " Where IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "' and rKey = '" + RegKey + "'";
                    //if (adding != "") wtr += adding;

                string m_ = FindClm switch
                {
                    "ဆိုင်/ဆိုင်ခွဲ" => " AND Store = @filterValue",
                    "ကောင်တာ" => " AND CtrName = @filterValue",
                    "အသုံးပြုသူ" => " AND CasName = @filterValue",
                    _ => string.Empty
                };
                wtr += m_;

    string A1 = "(Select Top(1) IDate From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As IDate,";
                string A2 = "(Select Top(1) LoginTime From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID  and LoginTime IS NOT NULL and LoginTime !='') As LoginTime,";
                string A3 = "(Select Top(1) LogoutTime From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID  and LogoutTime IS NOT NULL and LogoutTime !='') As LogoutTime,";
                string A4 = "(Select Top(1) Store From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As Store,";
            string A5 = "(Select Top(1) CtrName From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As CtrName,";
                string A6 = "(Select Top(1) CasName From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As CasName,";

                string qy = "Select " + A1 + A2 + A3 + A4 + A5 + A6 + "ROW_NUMBER() OVER(ORDER BY Ctr_Section_AID ASC) AS Row,Sum(InAmt) As InAmt,SUM(OutAmt) As OutAmt,"+
                "SUM(OpAmt) As OpAmt,SUM(ExtAmt) as BlAmt,Ctr_Section_AID From TblCounterInOut As S " + wtr+ " and Ctr_Section_AID IS NOT NULL and SOpStd IS NOT NULL  Group By Ctr_Section_AID,rKey";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qy, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetBankRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string txtEDate = data.GetProperty("txtEDate").GetString();
                string Bank = data.GetProperty("Bank").GetString();
                string Store = data.GetProperty("Store").GetString();
                string wtr = " Where IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "' and rKey = '" + RegKey + "'";
                //if (adding != "") wtr += adding;
                        if (!string.IsNullOrEmpty(Bank))
                {
                    wtr += " AND CashType = N'" + Bank + "'";               
                }

                if (!string.IsNullOrEmpty(Store))
                {
                    wtr += " AND Store = N'" + Store + "";
                }

                //  ReportBank(" Where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & Bk)'
                string BName = "ISNULL((Select Top(1) BName From TblBankAcc As S Where S.AccNo = D.CashType),'') As BName,";
                string S_Qry = "Select " + BName + "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,CashType,InAmt,OutAmt,AID,Abt,Remark,Store From TblBalance As D " + wtr + " and CashType != 'CASH' Order By AID";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(S_Qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetUserAccount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                   string PrtStore = "REPLACE(PrttStore, '£', ',') as prtStore,";
                string Sq_ = "Select " + PrtStore + "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey from TblAccount As S Where rKey = '" +
                     RegKey + "' Order By AID";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoDeleteUserAccount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string LoginAcc = data.GetProperty("LoginAcc").GetString();
                //  If CreateTBL("Delete From TblAccount where AID = '" & Dgv_Sale.CurrentRow.Cells(5).Value & "';") = True Then
                string M_ = "Delete From TblAccount Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
                string log_ = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Delete Account','" + LoginDate +
            "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "',N'" + RegAcNo + "','" + RegKey +
       "',N'Account Name: " + LoginAcc + "');";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_ + log_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Delete Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "Delete fail!"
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
        public IActionResult DoLogoutCounter(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string AID = data.GetProperty("AID").GetString();
                //   If CreateTBL("Update TblCounter Set LogInStd = '0' Where AID = '" & DgvCtrOut.CurrentRow.Cells(4).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
                string Sq = "Update TblCounter Set LogInStd ='0' Where AID = N'" + AID + "' and rKey = '" + RegKey + "';";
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
        public IActionResult GetIDToString(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string qry = data.GetProperty("query").GetString();             
                double result = GlobalClass.ExecuteQueryReturnInt(qry, con);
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
        public IActionResult DoUpdCurrentStock_Stj(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //string Store_, string bCode, string RegKey,string St_StockAdj,
                string RegKey = data.GetProperty("rkey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string Barcode = data.GetProperty("bCode").GetString();
                string StStockAdj = data.GetProperty("St_StockAdj").GetString();
                bool CompleteStd = GlobalClass.DoUpdCurrentStock(Store, Barcode, RegKey, StStockAdj, con);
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
        public IActionResult GetCounterStatus(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string ctrName = data.GetProperty("ctrName").GetString();
                //          Dim sq As String = "Select Top(1) AID,Counter,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" & ctrName & "' and rKey = '" & RegKey & "'"
                string Sq_ = "Select Top(1) AID,Counter,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" + ctrName + "' and rKey = '" + RegKey + "'";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetStockAID(string db, [FromBody] JsonElement data)
        {
            try
            {               

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string Catg = data.GetProperty("Catg").GetString();
                string qry = "Select Top(1) AID From TblStock Where Store = N'" + Store + "' and Catg = N'" + Catg + "' and rKey = '" + RegKey + "'";
                double result = GlobalClass.ExecuteQueryReturnInt(qry, con);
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
        public IActionResult GetStockAIDByStore(string db, [FromBody] JsonElement data)
        {
            try
            {

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();
                string ClmName = data.GetProperty("ClmName").GetString();
                string ClmValue = data.GetProperty("ClmValue").GetString();
                string TblName = data.GetProperty("TblName").GetString();
                //"Select Top(1) AID From TblStock Where Store = N'" & Name_ & "' and rKey = '" & RegKey & "'"'
                //"Select Top(1) AID From TblStock Where Catg = N'" & Name_ & "' and rKey = '" & RegKey & "'"
                string qry = "Select Top(1) AID From " + TblName + " Where " + ClmName + " = N'" + ClmValue + "' and rKey = '" + RegKey + "'";
                double result = GlobalClass.ExecuteQueryReturnInt(qry, con);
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
        public IActionResult GetStkAdjAID(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("RegKey").GetString();

                string qry = "Select Top(1) AID From TblStkAdj Where rKey = '" + RegKey + "'";
                double result = GlobalClass.ExecuteQueryReturnInt(qry, con);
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

    }
}
