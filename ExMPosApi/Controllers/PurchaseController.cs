using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Emit;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : Controller
    {
        [HttpPost("[action]/{db}")]
        public IActionResult GetBarcodePrint_StockData(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtBarcode = data.GetProperty("txtBarcode").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();

                string M_ = "SELECT StockName,SPrice1,Qty FROM TblStock WHERE Barcode = N'" + txtBarcode + "' and rKey = '" + RegKey + "' and Store = N'" + LoginStore + "'";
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
        public IActionResult SetExRate(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string Currency_Rate = data.GetProperty("Currency_Rate").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string M_ = "INSERT INTO TblCurrency (Amt,rKey) values ('" + Currency_Rate + "','" + RegKey + "');";
            bool CompleteStd = GlobalClass.ExecuteNonQuery(M_, con);
            if (CompleteStd)
            {
                double[] c = new double[2];
                c = GlobalClass.GetDoubleTo2Val("Select Top(1) Amt, AID From TblCurrency Order by AID DESC", con);
                return Ok(new
                {
                    message = "Save Complete",
                    std = 0,
                    crate = c[0],
                    cAid = c[1]
                });
            }
            else
            {
                return Ok(new { message = "Save Failed", std = 1 });
            }

        }

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> Del_Profile_Supplier(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string SupName = data.GetProperty("SupName").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                //===============================
                double[] c = new double[2];  
                string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) " +
               " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt," +
                 "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) " +
              " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt";
                string M_ = "Select " + Q1 + " from TblSProfile As S Where  rKey = '" + RegKey + "' and AID = N'" + AID + "'";
                c = GlobalClass.GetDoubleTo2Val(M_, con);

                double Amt_ = c[0];
                double Amt_f = c[1];
                if (Amt_ == 0 && Amt_f == 0)
                {
                    string log_ = "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Supplier',N'" +
                             LoginUser + "','" + RegKey + "',N'ကုန်သွင်းသူအမည်၊ " + SupName + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                      //string sqliteqry = "Delete from TblSProfile Where AID = '" + AID + "';";
                    //   Dim oth_ As String = SqLiteUpdateStock("Supplier©" & Del, "TblStockUpd") 
                    string Del = "Delete from TblSProfile Where AID = '" + AID + "';" + log_;
                    //=============
                    if (GlobalClass.ExecuteNonQuery(Del, con))
                    {
                        string json = GlobalClass.getSendJsonDate(RegKey, "TblSProfile", "DELETE", where: new { AID = AID });
                        await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "SupplierDelete", json);       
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

        //[HttpPost("[action]/{db}")]
        //public IActionResult Del_Profile_Supplier(string db, [FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        string conStr = GlobalClass.GetSqlConnectionString(db);
        //        using SqlConnection con = new SqlConnection(conStr); 
        //        string AID = data.GetProperty("AID").GetString();
        //        string RegKey = data.GetProperty("RegKey").GetString();
        //        string LoginUser = data.GetProperty("LoginUser").GetString();
        //        string LoginDate = data.GetProperty("LoginDate").GetString();
        //        string SupName = data.GetProperty("SupName").GetString();
        //        //===============================
        //        double[] c = new double[2];              
        //        //Dim r01() As String
        //        string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) " +
        //       " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt," +
        //         "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) " +
        //      " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt";
        //        string M_ = "Select " + Q1 + " from TblSProfile As S Where  rKey = '" + RegKey + "' and AID = N'" + AID + "'";
        //        c = GlobalClass.GetDoubleTo2Val(M_, con);

        //        double Amt_ = c[0];
        //        double Amt_f = c[1];
        //        if (Amt_ == 0 && Amt_f == 0) {
        //            string log_ = "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Supplier',N'" +
        //                     LoginUser + "','" + RegKey + "',N'ကုန်သွင်းသူအမည်၊ " + SupName + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

        //            //    string Del = "Delete from TblSProfile Where AID = '" + AID + "';";
        //            //   Dim oth_ As String = SqLiteUpdateStock("Supplier©" & Del, "TblStockUpd") 
        //            string Del = "Delete from TblSProfile Where AID = '" + AID + "';" + log_;
        //            //=============
        //            if (GlobalClass.ExecuteNonQuery(Del ,con))
        //            {
        //                return Ok(new
        //                {
        //                    message = " Complete",
        //                    std = 0
        //                });
        //            }
        //            else
        //            {
        //                return Ok(new
        //                {
        //                    message = "Fail",
        //                    std = 1
        //                });
        //            }
        //            //==============

        //        }
        //        else
        //        {
        //            return Ok(new
        //            {
        //                message = "ငွေလက်ကျန် (" + Amt_.ToString() + ") ရှိနေသဖြင့် ဖျက်မရပါ!",
        //                std = -2
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            message = ex.Message,
        //            std = -1
        //        });
        //    }
        //}

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierProfile(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string SName = data.GetProperty("SName").GetString();
                 string M_ = "Select Top(1) AID,SName,PhNo,Address,OAmt,FAmt,Remark  From TblSProfile As S Where SName = N'" + SName + "' and rKey = '" + RegKey + "'";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpGet("[action]/{db}/{RegKey}")]
        public IActionResult VrAID(string db, string RegKey)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string qry = "Select Top(1) AVrID  From  TblPurchase Where rKey = '" + RegKey + "' Order By AID DESC";
                double result = GlobalClass.ExecuteQueryReturnInt(qry, con);
                return Ok(result);
            }
            catch
            {
                return Ok(0);
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult SaveDraft(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string RegKey = data.GetProperty("rkey").GetString();
            string LoginDate = data.GetProperty("LoginDate").GetString();
            string VID = data.GetProperty("VID").GetString();
            string pCury = data.GetProperty("pCury").GetString();
            string SelectedCurrency = data.GetProperty("SelectedCurrency").GetString();
            string pName = data.GetProperty("pName").GetString();  
            var addressArray = data.GetProperty("address").EnumerateArray();
            string M_ = "";
            foreach (var add in addressArray)
            {

                M_ = M_ + "INSERT INTO TblPSaveDraft (IDate,VrNo,Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2," +
                    "SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station,Time,SID,SelectedCurrency,rKey,PkSale1,PkSale2,PkSale3,PkSale4,PackingSize,CrStd,Total," +
                    "SName,PkUName,pCury) values ('" + LoginDate + "',N'" + VID + "',N'" + add.GetProperty("Barcode").GetString() + "',N'" + add.GetProperty("StockName").GetString() +
                    "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Reorder") + "',N'" + add.GetProperty("UName").GetString() + "','" + add.GetProperty("BPrice") +
                    "','" + add.GetProperty("BDisPer") + "','" + add.GetProperty("BDis") + "','" + add.GetProperty("SPD1") + "','" + add.GetProperty("SPrice1") + "','" + add.GetProperty("SPD2") +
                    "','" + add.GetProperty("SPrice2") + "','" + add.GetProperty("SPD3") + "','" + add.GetProperty("SPrice3") + "','" + add.GetProperty("SPD4") + "','" + 
                    add.GetProperty("SPrice4") + "','" + add.GetProperty("Qty") + "',N'" + add.GetProperty("Remark").GetString() + "',N'" + add.GetProperty("Station").GetString() +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),'0',N'" + SelectedCurrency + "','" + RegKey + "','" + add.GetProperty("PkSale1") + "','" + add.GetProperty("PkSale2") + "','" +
                    add.GetProperty("PkSale3") + "','" + add.GetProperty("PkSale4") + "','" + add.GetProperty("PackingSize") + "','" + add.GetProperty("CrStd") + "','" +   add.GetProperty("Total") +
                    "',N'" + pName + "',N'" + add.GetProperty("PkUName").GetString() + "','" + pCury + "');";             
            }
            bool std = GlobalClass.ExecuteNonQuery(M_, con);
            return Ok(new
            {
                Std = std
            });

        }

        [HttpPost("[action]/{db}")]
        public IActionResult CallSaveDraft_2(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string VrNo = data.GetProperty("VrNo").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string qry = "SELECT * FROM TblPSaveDraft As S Where S.rKey = '" + RegKey + "' and VrNo = '" + VrNo + "'";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult Purchase_NoItmBCode_BEnter(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string txtBCode = data.GetProperty("txtBCode").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString(); 
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
//                string M_ = "SELECT TOP (1) S.AID,S.Barcode,S.StockName,S.Catg,S.Qty,S.Reorder,S.UName," +
//"S.Store,ISNULL(S.PackSize,0) AS PackSize,S.CrStd,ISNULL(S.SPrice1,0) AS SPrice1,ISNULL(S.SPrice2,0) AS SPrice2," +
//"ISNULL(S.SPrice3,0) AS SPrice3,SNULL(S.SPrice4,0) AS SPrice4, ISNULL(S.D1,0) AS D1,ISNULL(S.D2,0) AS D2,ISNULL(S.D3,0) AS D3," +
//"ISNULL(S.D4,0) AS D4,ISNULL(S.FSPrice1,0) AS FSPrice1,ISNULL(S.FSPrice2,0) AS FSPrice2,ISNULL(S.FSPrice3,0) AS FSPrice3," +
//"ISNULL(S.FSPrice4,0) AS FSPrice4,ISNULL(S.PkSale1,0) AS PkSale1,ISNULL(S.PkSale2,0) AS PkSale2,ISNULL(S.PkSale3,0) AS PkSale3," +
//"ISNULL(S.PkSale4,0) AS PkSale4,ISNULL(S.FPkSale1,0) AS FPkSale1,ISNULL(S.FPkSale2,0) AS FPkSale2,ISNULL(S.FPkSale3,0) AS FPkSale3, " +
//"ISNULL(S.FPkSale4,0) AS FPkSale4,ISNULL(P.Price,0) AS Price,ISNULL(P.FPrice,0) AS FPrice,ISNULL(S.DSP1,0) AS DSP1,ISNULL(S.DSP2,0) AS DSP2," +
//"ISNULL(S.DSP3,0) AS DSP3, ISNULL(S.DSP4,0) AS DSP4,ISNULL(S.PkUName,'') AS PkUName FROM dbo.TblStock AS S OUTER APPLY " +
//"(SELECT TOP (1) D.Price,D.FPrice FROM dbo.TblPurchase AS D  WHERE D.rKey = S.rKey  AND D.Barcode = S.Barcode " +
//"ORDER BY D.AID DESC  ) AS P WHERE S.rKey = '" + RegKey + "'   AND S.Barcode = N'" + txtBCode + "' AND S.Store = N'" + LoginStore + "'  ORDER BY S.AID DESC;";

                string M_ = "SELECT TOP (1)  S.*, ISNULL(P.Price,0) AS Price,ISNULL(P.FPrice,0) AS FPrice FROM dbo.TblStock AS S OUTER APPLY " +
    "(SELECT TOP (1) D.Price,D.FPrice  FROM dbo.TblPurchase AS D   WHERE D.rKey = S.rKey   AND D.Barcode = S.Barcode " +
    "   ORDER BY D.AID DESC) AS P WHERE S.rKey = '" + RegKey + "'   AND S.Barcode = N'" + txtBCode + "'   AND S.Store = N'" + LoginStore + "' ORDER BY S.AID DESC;";

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(M_, con)));
            }
            catch
            {
                return Ok("[0]");
            }
        }

        [HttpGet("[action]/{db}/{RegKey}")]
        public ActionResult<string[]> GetVrNo(string db, string RegKey)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string p = "SELECT   ISNULL(p.AVrID,0) as AVrID,  FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime FROM (SELECT 1 AS dummy) d " +
                                "OUTER APPLY ( SELECT TOP (1) AVrID  FROM TblPurchase WHERE rKey =  '" + RegKey + "'  ORDER BY AID DESC) p;";
            //string M_ = "Select Top(1) AVrID,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime  From TblPurchase Where rKey = '" + RegKey + "' Order By AID DESC";                
            var result = GlobalClass.GetStringTo2Val(p, con);
            return Ok(result);
        }

        [HttpPost("[action]/{db}")]
        public ActionResult GetVrNo_2(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string p = "SELECT   ISNULL(p.AVrID,0) as AVrID,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime FROM (SELECT 1 AS dummy) d " +
                            "OUTER APPLY ( SELECT TOP (1) AVrID  FROM TblPurchase WHERE rKey =  '" + RegKey + "'  ORDER BY AID DESC) p;";                          
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(p, con)));
                //var result = GlobalClass.GetStringTo2Val(M_, con);
                //return Ok(result);
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult SaveToPurchaseV2Async(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string SelectedCurrency = data.GetProperty("SelectedCurrency").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginDate = data.GetProperty("LoginDate").GetString();
            string CashType = data.GetProperty("CashType").GetString(); 
            string LoginUser = data.GetProperty("LoginUser").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            double Out_Amt = data.GetProperty("Out_Amt").GetDouble();
            string RegAcNo = data.GetProperty("RegAcNo").GetString();
            int VrAID = data.GetProperty("VrAID").GetInt32();
            int S_AID = data.GetProperty("CustID").GetInt32();
            string ch_sup = data.GetProperty("ch_sup").GetString();
            int Currency_AID = data.GetProperty("Currency_AID").GetInt32();
            double Currency_Rate = data.GetProperty("Currency_Rate").GetDouble();

            List<string> P_lbl = new List<string>();
            List<string> P_Dta = new List<string>();
            List<string> P_Vr = new List<string>();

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
        
            var addressArray = data.GetProperty("address").EnumerateArray();
       
            string M_ = "";          
            foreach (var add in addressArray) {         
                    string BCode = add.GetProperty("Barcode").GetString();                
                         if (add.GetProperty("CrStd").GetString() == "0") {
                    string StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey," +
                        "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() +
                        "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Qty").GetString() + "','" + add.GetProperty("SPrice1").GetString() + "','" + add.GetProperty("SPrice2").GetString() + "','" +
                        add.GetProperty("SPrice3").GetString() + "','" + add.GetProperty("SPrice4").GetString() + "','" + add.GetProperty("SPD1").GetString() + "','" + add.GetProperty("SPD2").GetString() +
                        "','" + add.GetProperty("SPD3").GetString() + "','" + add.GetProperty("SPD4").GetString() + "','" + add.GetProperty("Reorder").GetString() + "',N'" + add.GetProperty("Station").GetString() +
                        "',N'" + add.GetProperty("UName").GetString() + "','0','0','0','0','0','" + RegKey + "','" + add.GetProperty("PkSale1").GetString() + "','" + add.GetProperty("PkSale2").GetString() +
                        "','" + add.GetProperty("PkSale3").GetString() + "','" + add.GetProperty("PkSale4").GetString() + "','0','0','0','0','" + add.GetProperty("PackingSize").GetString() +
                   "',N'" + add.GetProperty("PkUName").GetString() + "')";
                 
                    string StUpd = "Update TblStock set Qty = Qty + '" + add.GetProperty("Qty").GetString() + "',Catg=N'" + add.GetProperty("Catg").GetString() + "',SPrice1 = '" + add.GetProperty("SPrice1").GetString() +
                        "',SPrice2 = '" + add.GetProperty("SPrice2").GetString() + "',SPrice3 = '" + add.GetProperty("SPrice3").GetString() + "',SPrice4 = '" + add.GetProperty("SPrice4").GetString() + "',DSP1 = '" + 
                        add.GetProperty("SPD1").GetString() + "',DSP2 = '" + add.GetProperty("SPD2").GetString() + "',DSP3 = '" + add.GetProperty("SPD3").GetString() + "',DSP4 = '" + add.GetProperty("SPD4").GetString() +
                          "',Reorder = '" + add.GetProperty("Reorder").GetString() + "',UName= N'" + add.GetProperty("UName").GetString() + "',PkUName = N'" + add.GetProperty("PkUName").GetString() +
                        "',PkSale1 = '" + add.GetProperty("PkSale1").GetString() + "',PkSale2 = '" + add.GetProperty("PkSale2").GetString() + "',PkSale3 = '" + add.GetProperty("PkSale3").GetString() +
                        "',PkSale4 = '" + add.GetProperty("PkSale4").GetString() + "'";

                    M_ += "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock" +
                   " WHERE Barcode = N'" + BCode + "' AND rKey= '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "') BEGIN " +
                    StQry + "  End ELSE " + StUpd + " Where Barcode = N'" + BCode + "' and rKey = '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "';";
                  }
                else {
                    string StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,rKey," +
                         "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'" +
                          BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Qty").GetString() + "','" + add.GetProperty("SPrice1").GetString() + "','" +
                         add.GetProperty("SPrice2").GetString() + "','" + add.GetProperty("SPrice3").GetString() + "','" + add.GetProperty("SPrice4").GetString() + "','" + add.GetProperty("SPD1").GetString() + "','" +
                         add.GetProperty("SPD2").GetString() + "','" + add.GetProperty("SPD3").GetString() + "','" + add.GetProperty("SPD4").GetString() + "','" + add.GetProperty("Reorder").GetString() + "',N'" +
                         add.GetProperty("Station").GetString() + "',N'" + add.GetProperty("UName").GetString() + "','0','0','0','0','1','" + RegKey + "','0','0','0','0','" + add.GetProperty("PkSale1").GetString() +
                         "','" + add.GetProperty("PkSale2").GetString() + "','" + add.GetProperty("PkSale3").GetString() + "','" + add.GetProperty("PkSale4").GetString() + "','" + add.GetProperty("PackingSize").GetString() +
                         "',N'" + add.GetProperty("PkUName").GetString() + "')";

                                     string StUpd = "Update TblStock set Qty = Qty + '" + add.GetProperty("Qty").GetString() + "',Catg=N'" + add.GetProperty("Catg").GetString() + "',FSPrice1 = '" + add.GetProperty("SPrice1").GetString() +
                        "',FSPrice2 = '" + add.GetProperty("SPrice2").GetString() + "',FSPrice3 = '" + add.GetProperty("SPrice3").GetString() + "',FSPrice4 = '" + add.GetProperty("SPrice4").GetString() + "',DSP1 = '" +
                        add.GetProperty("SPD1").GetString() + "',DSP2 = '" + add.GetProperty("SPD2").GetString() + "',DSP3 = '" + add.GetProperty("SPD3").GetString() + "',DSP4 = '" + add.GetProperty("SPD4").GetString() +
                        "',Reorder = '" + add.GetProperty("Reorder").GetString() + "',UName= N'" + add.GetProperty("UName").GetString() + "',PkUName = N'" + add.GetProperty("PkUName").GetString() +
                        "' ,FPkSale1 = '" + add.GetProperty("PkSale1").GetString() + "',FPkSale2 = '" + add.GetProperty("PkSale2").GetString() + "',FPkSale3 = '" + add.GetProperty("PkSale3").GetString() +
                        "',FPkSale4 = '" + add.GetProperty("PkSale4").GetString() + "'";

                    M_ += "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock" +
                      " WHERE Barcode = N'" + BCode + "' AND rKey= '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "') BEGIN " +
                        StQry + " End ELSE " +
                       StUpd + " Where Barcode = N'" + BCode + "' and rKey = '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "';";
                   }

                         double qty = GlobalClass.ChangeNumber(add.GetProperty("Qty").GetString());
                double PPQty = qty;
                double CrStkQty = GlobalClass.ExecuteQueryReturnDouble("Select Top(1) Qty From TblStock Where rKey = '" + RegKey + "' and Barcode = N'" + BCode + "' and Store = N'" + add.GetProperty("Station").GetString() + "'",con);
                if (CrStkQty < 0) PPQty = qty + CrStkQty;

                //  If SelectedCurrency = "" Then
                if (string.IsNullOrEmpty(SelectedCurrency)) {
                    M_ += "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," +
                            "CashType,rKey,Ch_sup) values ('" + LoginDate + "',N'" + P_Vr[3] + "',N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" +
                         add.GetProperty("Qty") + "','" + (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + VrAID + "',N'" +
                         add.GetProperty("UName").GetString() + "',N'" + add.GetProperty("Remark").GetString() + "','" + S_AID + "','0','0','0','0','','',N'" + CashType + "','" + RegKey + "',N'" + ch_sup + "');";

                        if (PPQty > 0) {
                        M_ += "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" + BCode + "','" + PPQty + "','" +
                            (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + RegKey + "');";
                            //'SqLite_Sq = SqLite_Sq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                            //'SqLite_Sq = SqLite_Sq + BCode + "','" + PPQty + "','" + (add.GetProperty("BPrice") - add.GetProperty("BDis")) + "','" + add.GetProperty("Station").GetString() + "'); "
                        }
                   } else {
                    M_ += "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," +
                        "CashType,rKey,Ch_sup) values ('" + LoginDate + "',N'" + P_Vr[3] + "',N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" +
                          add.GetProperty("Qty") + "','0',N'" + add.GetProperty("Station").GetString() + "','" + VrAID + "',N'" +
                        add.GetProperty("UName").GetString() + "',N'" + add.GetProperty("Remark").GetString() + "','" + S_AID + "','" +
                        (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "','" + Currency_AID + "','" +
                         Currency_Rate + "','0','','',N'CASH','" + RegKey + "',N'" + ch_sup + "');";

                        if (PPQty > 0) {
                        M_ += "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" + BCode + "','" + PPQty + "','" +
                            ((Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())) * Currency_Rate).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + RegKey + "');";
                            //'SqLite_Sq = SqLite_Sq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                            //'SqLite_Sq = SqLite_Sq + BCode + "','" + PPQty + "','" + (add.GetProperty("BPrice") - add.GetProperty("BDis")) * Currency_Rate + "','" + add.GetProperty("Station").GetString() + "'); "
                       }
                  }

                          M_ += "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg" +
                  " WHERE Catg = N'" + add.GetProperty("Catg").GetString() + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" + add.GetProperty("Catg").GetString() + "','" + RegKey + "') End;";

                M_ += "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit" +
                 " WHERE UName = N'" + add.GetProperty("UName").GetString() + "' AND rKey= '" + RegKey + "' and Std <> 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" +
                      add.GetProperty("UName").GetString() + "','" + RegKey + "','') End;";

                M_ += "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit" +
                  " WHERE UName = N'" + add.GetProperty("PkUName").GetString() + "' AND rKey= '" + RegKey + "' and Std = 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" +
                  add.GetProperty("PkUName").GetString() + "','" + RegKey + "','Pk') End;";
      }
           
            string LoginCounter = data.GetProperty("LoginCounter").GetString();
            //string pAmt = data.GetProperty("pAmt").GetString();
            int Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetInt32();
            string Abt = "ကုန်ဝယ်အတွက် ပေးငွေ";
            if (string.IsNullOrEmpty(SelectedCurrency))
            {
                M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('" +
                   LoginDate + "',N'" + P_Vr[3] + "','0','" + Out_Amt + "','0','0','0','0','" + S_AID + "','0',N'" + Abt + "','','0','0','1','1',N'" + LoginStore + "',N'" + CashType + "','" + RegKey +
                   "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                //InOut_Qry(0, Out_Amt, "ကုန်ဝယ် vrno. " + P_Vr[3], "by ks", CashType, VrNo, STime);

                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
                     "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" +
                         LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + Out_Amt +"',N'ကုန်ဝယ် vrno. " + P_Vr[3] + ", " + Abt + "',N'','','',N'CASH',N'" +
                      P_Vr[3] + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID.ToString() + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            }
            else {
                M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('" +
                  LoginDate + "',N'" + P_Vr[3] + "','0','0','0','" + Out_Amt + "','0','0','" + S_AID + "','0',N'" + Abt + "','','" + Currency_AID + "','" + Currency_Rate + "','1','1',N'" + LoginStore + "',N'CASH','" +
                  RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                //InOut_Qry(0, Out_Amt * Currency_Rate, "ကုန်ဝယ် vrno. " + P_Vr[3], "by " + SelectedCurrency, "CASH", VrNo, STime);
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
        "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" +
            LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + (Out_Amt * Currency_Rate).ToString() + "',N'ကုန်ဝယ် vrno. " + P_Vr[3] + ", " + Abt + "',N'','','',N'CASH',N'" +
         P_Vr[3] + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID.ToString() + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            }

            M_ = M_ + "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'အဝယ်','" + LoginDate +
    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "," + LoginUser + "','" + RegKey + "',N'ဘောင်ချာနံပါတ်၊ " + P_Vr[3] + "');";

            bool CompleteStd = false;
            //DoPurchaseProcedure(M_, P_Vr[3], RegKey, LoginDate, LoginStore, CustID, NetPurchaseAmt, CreditAmount, CurrencyCode, FxRate, payments, con)
            CompleteStd = GlobalClass.DoPurchaseProcedure(M_, P_Vr[3], RegKey, con);
            if (CompleteStd)
            {
                return Ok(new
                {
                    message = " Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> SaveToPurchase(string db, [FromBody] JsonElement data, [FromServices] StockNotifier stockNotifier)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string SelectedCurrency = data.GetProperty("SelectedCurrency").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginDate = data.GetProperty("LoginDate").GetString();
            string CashType = data.GetProperty("CashType").GetString();
            string LoginUser = data.GetProperty("LoginUser").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            double Out_Amt = data.GetProperty("Out_Amt").GetDouble();
            string RegAcNo = data.GetProperty("RegAcNo").GetString();
            int VrAID = data.GetProperty("VrAID").GetInt32();
            int S_AID = data.GetProperty("CustID").GetInt32();
            string ch_sup = data.GetProperty("ch_sup").GetString();
            int Currency_AID = data.GetProperty("Currency_AID").GetInt32();
            double Currency_Rate = data.GetProperty("Currency_Rate").GetDouble();

            List<string> P_lbl = new List<string>();
            List<string> P_Dta = new List<string>();
            List<string> P_Vr = new List<string>();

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

            var addressArray = data.GetProperty("address").EnumerateArray();
            //New ==============
            var affectedStores = new HashSet<string>(StringComparer.Ordinal);
            foreach (var add in addressArray)
            {
                string station = add.GetProperty("Station").GetString()!;
                affectedStores.Add(station);
                // ဒီအောက်မှာ လက်ရှိ Purchase code ဆက်ထားပါ။
            }
            // End ==============
            string M_ = "";
            foreach (var add in addressArray)
            {
                string BCode = add.GetProperty("Barcode").GetString();
                if (add.GetProperty("CrStd").GetString() == "0")
                {
                    string StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,SPrice1,SPrice2,SPrice3,SPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,FSPrice1,FSPrice2,FSPrice3,FSPrice4,CrStd,rKey," +
                        "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() +
                        "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Qty").GetString() + "','" + add.GetProperty("SPrice1").GetString() + "','" + add.GetProperty("SPrice2").GetString() + "','" +
                        add.GetProperty("SPrice3").GetString() + "','" + add.GetProperty("SPrice4").GetString() + "','" + add.GetProperty("SPD1").GetString() + "','" + add.GetProperty("SPD2").GetString() +
                        "','" + add.GetProperty("SPD3").GetString() + "','" + add.GetProperty("SPD4").GetString() + "','" + add.GetProperty("Reorder").GetString() + "',N'" + add.GetProperty("Station").GetString() +
                        "',N'" + add.GetProperty("UName").GetString() + "','0','0','0','0','0','" + RegKey + "','" + add.GetProperty("PkSale1").GetString() + "','" + add.GetProperty("PkSale2").GetString() +
                        "','" + add.GetProperty("PkSale3").GetString() + "','" + add.GetProperty("PkSale4").GetString() + "','0','0','0','0','" + add.GetProperty("PackingSize").GetString() +
                   "',N'" + add.GetProperty("PkUName").GetString() + "')";

                    string StUpd = "Update TblStock set Qty = Qty + '" + add.GetProperty("Qty").GetString() + "',Catg=N'" + add.GetProperty("Catg").GetString() + "',SPrice1 = '" + add.GetProperty("SPrice1").GetString() +
                        "',SPrice2 = '" + add.GetProperty("SPrice2").GetString() + "',SPrice3 = '" + add.GetProperty("SPrice3").GetString() + "',SPrice4 = '" + add.GetProperty("SPrice4").GetString() + "',DSP1 = '" +
                        add.GetProperty("SPD1").GetString() + "',DSP2 = '" + add.GetProperty("SPD2").GetString() + "',DSP3 = '" + add.GetProperty("SPD3").GetString() + "',DSP4 = '" + add.GetProperty("SPD4").GetString() +
                          "',Reorder = '" + add.GetProperty("Reorder").GetString() + "',UName= N'" + add.GetProperty("UName").GetString() + "',PkUName = N'" + add.GetProperty("PkUName").GetString() +
                        "',PkSale1 = '" + add.GetProperty("PkSale1").GetString() + "',PkSale2 = '" + add.GetProperty("PkSale2").GetString() + "',PkSale3 = '" + add.GetProperty("PkSale3").GetString() +
                        "',PkSale4 = '" + add.GetProperty("PkSale4").GetString() + "'";

                    M_ += "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock" +
                   " WHERE Barcode = N'" + BCode + "' AND rKey= '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "') BEGIN " +
                    StQry + "  End ELSE " + StUpd + " Where Barcode = N'" + BCode + "' and rKey = '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "';";
                }
                else
                {
                    string StQry = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,FSPrice1,FSPrice2,FSPrice3,FSPrice4,DSP1,DSP2,DSP3,DSP4,Reorder,Store,UName,SPrice1,SPrice2,SPrice3,SPrice4,CrStd,rKey," +
                         "PkSale1,PkSale2,PkSale3,PkSale4,FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,PkUName) values (N'" +
                          BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" + add.GetProperty("Qty").GetString() + "','" + add.GetProperty("SPrice1").GetString() + "','" +
                         add.GetProperty("SPrice2").GetString() + "','" + add.GetProperty("SPrice3").GetString() + "','" + add.GetProperty("SPrice4").GetString() + "','" + add.GetProperty("SPD1").GetString() + "','" +
                         add.GetProperty("SPD2").GetString() + "','" + add.GetProperty("SPD3").GetString() + "','" + add.GetProperty("SPD4").GetString() + "','" + add.GetProperty("Reorder").GetString() + "',N'" +
                         add.GetProperty("Station").GetString() + "',N'" + add.GetProperty("UName").GetString() + "','0','0','0','0','1','" + RegKey + "','0','0','0','0','" + add.GetProperty("PkSale1").GetString() +
                         "','" + add.GetProperty("PkSale2").GetString() + "','" + add.GetProperty("PkSale3").GetString() + "','" + add.GetProperty("PkSale4").GetString() + "','" + add.GetProperty("PackingSize").GetString() +
                         "',N'" + add.GetProperty("PkUName").GetString() + "')";

                    string StUpd = "Update TblStock set Qty = Qty + '" + add.GetProperty("Qty").GetString() + "',Catg=N'" + add.GetProperty("Catg").GetString() + "',FSPrice1 = '" + add.GetProperty("SPrice1").GetString() +
       "',FSPrice2 = '" + add.GetProperty("SPrice2").GetString() + "',FSPrice3 = '" + add.GetProperty("SPrice3").GetString() + "',FSPrice4 = '" + add.GetProperty("SPrice4").GetString() + "',DSP1 = '" +
       add.GetProperty("SPD1").GetString() + "',DSP2 = '" + add.GetProperty("SPD2").GetString() + "',DSP3 = '" + add.GetProperty("SPD3").GetString() + "',DSP4 = '" + add.GetProperty("SPD4").GetString() +
       "',Reorder = '" + add.GetProperty("Reorder").GetString() + "',UName= N'" + add.GetProperty("UName").GetString() + "',PkUName = N'" + add.GetProperty("PkUName").GetString() +
       "' ,FPkSale1 = '" + add.GetProperty("PkSale1").GetString() + "',FPkSale2 = '" + add.GetProperty("PkSale2").GetString() + "',FPkSale3 = '" + add.GetProperty("PkSale3").GetString() +
       "',FPkSale4 = '" + add.GetProperty("PkSale4").GetString() + "'";

                    M_ += "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock" +
                      " WHERE Barcode = N'" + BCode + "' AND rKey= '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "') BEGIN " +
                        StQry + " End ELSE " +
                       StUpd + " Where Barcode = N'" + BCode + "' and rKey = '" + RegKey + "' and Store = N'" + add.GetProperty("Station").GetString() + "';";
                }

                double qty = GlobalClass.ChangeNumber(add.GetProperty("Qty").GetString());
                double PPQty = qty;
                double CrStkQty = GlobalClass.ExecuteQueryReturnDouble("Select Top(1) Qty From TblStock Where rKey = '" + RegKey + "' and Barcode = N'" + BCode + "' and Store = N'" + add.GetProperty("Station").GetString() + "'", con);
                if (CrStkQty < 0) PPQty = qty + CrStkQty;

                //  If SelectedCurrency = "" Then
                if (string.IsNullOrEmpty(SelectedCurrency))
                {
                    M_ += "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," +
                            "CashType,rKey,Ch_sup) values ('" + LoginDate + "',N'" + P_Vr[3] + "',N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" +
                         add.GetProperty("Qty") + "','" + (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + VrAID + "',N'" +
                         add.GetProperty("UName").GetString() + "',N'" + add.GetProperty("Remark").GetString() + "','" + S_AID + "','0','0','0','0','','',N'" + CashType + "','" + RegKey + "',N'" + ch_sup + "');";

                    if (PPQty > 0)
                    {
                        M_ += "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" + BCode + "','" + PPQty + "','" +
                            (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + RegKey + "');";
                        //'SqLite_Sq = SqLite_Sq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                        //'SqLite_Sq = SqLite_Sq + BCode + "','" + PPQty + "','" + (add.GetProperty("BPrice") - add.GetProperty("BDis")) + "','" + add.GetProperty("Station").GetString() + "'); "
                    }
                }
                else
                {
                    M_ += "INSERT INTO TblPurchase (IDate,VNo,Barcode,StockName,Catg,Qty,Price,Store,AVrID,UName,Remark,SID,FPrice,CrAID,CrRate,RQty,RQtyRcd,RDateRcd," +
                        "CashType,rKey,Ch_sup) values ('" + LoginDate + "',N'" + P_Vr[3] + "',N'" + BCode + "',N'" + add.GetProperty("StockName").GetString() + "',N'" + add.GetProperty("Catg").GetString() + "','" +
                          add.GetProperty("Qty") + "','0',N'" + add.GetProperty("Station").GetString() + "','" + VrAID + "',N'" +
                        add.GetProperty("UName").GetString() + "',N'" + add.GetProperty("Remark").GetString() + "','" + S_AID + "','" +
                        (Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())).ToString() + "','" + Currency_AID + "','" +
                         Currency_Rate + "','0','','',N'CASH','" + RegKey + "',N'" + ch_sup + "');";

                    if (PPQty > 0)
                    {
                        M_ += "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" + BCode + "','" + PPQty + "','" +
                            ((Convert.ToDouble(add.GetProperty("BPrice").GetString()) - Convert.ToDouble(add.GetProperty("BDis").GetString())) * Currency_Rate).ToString() + "',N'" + add.GetProperty("Station").GetString() + "','" + RegKey + "');";
                        //'SqLite_Sq = SqLite_Sq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store) values ('"
                        //'SqLite_Sq = SqLite_Sq + BCode + "','" + PPQty + "','" + (add.GetProperty("BPrice") - add.GetProperty("BDis")) * Currency_Rate + "','" + add.GetProperty("Station").GetString() + "'); "
                    }
                }

                M_ += "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg" +
        " WHERE Catg = N'" + add.GetProperty("Catg").GetString() + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" + add.GetProperty("Catg").GetString() + "','" + RegKey + "') End;";

                M_ += "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit" +
                 " WHERE UName = N'" + add.GetProperty("UName").GetString() + "' AND rKey= '" + RegKey + "' and Std <> 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" +
                      add.GetProperty("UName").GetString() + "','" + RegKey + "','') End;";

                M_ += "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit" +
                  " WHERE UName = N'" + add.GetProperty("PkUName").GetString() + "' AND rKey= '" + RegKey + "' and Std = 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" +
                  add.GetProperty("PkUName").GetString() + "','" + RegKey + "','Pk') End;";
            }

            string LoginCounter = data.GetProperty("LoginCounter").GetString();
            //string pAmt = data.GetProperty("pAmt").GetString();
            int Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetInt32();
            string Abt = "ကုန်ဝယ်အတွက် ပေးငွေ";
            if (string.IsNullOrEmpty(SelectedCurrency))
            {
                M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('" +
                   LoginDate + "',N'" + P_Vr[3] + "','0','" + Out_Amt + "','0','0','0','0','" + S_AID + "','0',N'" + Abt + "','','0','0','1','1',N'" + LoginStore + "',N'" + CashType + "','" + RegKey +
                   "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                //InOut_Qry(0, Out_Amt, "ကုန်ဝယ် vrno. " + P_Vr[3], "by ks", CashType, VrNo, STime);

                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
                     "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" +
                         LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + Out_Amt + "',N'ကုန်ဝယ် vrno. " + P_Vr[3] + ", " + Abt + "',N'','','',N'CASH',N'" +
                      P_Vr[3] + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID.ToString() + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            }
            else
            {
                M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Edit_Std,InOutType,Store,CashType,rKey,sTime) values ('" +
                  LoginDate + "',N'" + P_Vr[3] + "','0','0','0','" + Out_Amt + "','0','0','" + S_AID + "','0',N'" + Abt + "','','" + Currency_AID + "','" + Currency_Rate + "','1','1',N'" + LoginStore + "',N'CASH','" +
                  RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                //InOut_Qry(0, Out_Amt * Currency_Rate, "ကုန်ဝယ် vrno. " + P_Vr[3], "by " + SelectedCurrency, "CASH", VrNo, STime);
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
        "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" +
            LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + (Out_Amt * Currency_Rate).ToString() + "',N'ကုန်ဝယ် vrno. " + P_Vr[3] + ", " + Abt + "',N'','','',N'CASH',N'" +
         P_Vr[3] + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID.ToString() + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
            }

            M_ = M_ + "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'အဝယ်','" + LoginDate +
    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "," + LoginUser + "','" + RegKey + "',N'ဘောင်ချာနံပါတ်၊ " + P_Vr[3] + "');";

            bool CompleteStd = false;
            //DoPurchaseProcedure(M_, P_Vr[3], RegKey, LoginDate, LoginStore, CustID, NetPurchaseAmt, CreditAmount, CurrencyCode, FxRate, payments, con)
            CompleteStd = GlobalClass.DoPurchaseProcedure(M_, P_Vr[3], RegKey, con);
            if (CompleteStd)
            {
                await stockNotifier.PurchaseCommittedAsync(db, RegKey, RegAcNo);
                return Ok(new
                {
                    message = " Save Complete",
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

        [HttpPost("[action]/{db}")]
        public IActionResult GetCallDraft(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string S_SName  = "Max(Time) As Tim,Max(IDate) As Dt,Max(SID) As S_AID,Max(SelectedCurrency) As Cury,Max(SName) As SName,";
                        string qry = "SELECT " + S_SName + "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (BPrice - BDis)) as total,Sum(Qty) As Qt FROM TblPSaveDraft As S Where S.rKey = '" +
                                    RegKey + "' and Station = N'" + LoginStore + "' group by VrNo";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetPSaveDraftName(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string qry = "Select DISTINCT SName From TblPSaveDraft Where SName != '' and Station = N'" + LoginStore + "' and rKey = '" + RegKey + "'";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DeleteDraft(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string VrNo = data.GetProperty("VrNo").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();

                string M_ = "DELETE From TblPSaveDraft Where VrNo = N'" + VrNo + "' and rKey = '" + RegKey + "';";
                string log_ = "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Purchase Draft',N'" +
                       LoginUser + "','" + RegKey + "',N'Draft No. " + VrNo + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                    if (GlobalClass.ExecuteNonQuery(M_ + log_, con))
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
                    //==============           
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

        [HttpPost("[action]/{db}")]
        public IActionResult DeleteCallSaveDraft_2(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string VrNo = data.GetProperty("VrNo").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();

                string M_ = "DELETE From TblPSaveDraft Where VrNo = N'" + VrNo + "' and rKey = '" + RegKey + "';";
                if (GlobalClass.ExecuteNonQuery(M_ , con))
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
                        message = "Fail",
                        std = 1
                    });
                }
                //==============           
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

        [HttpPost("[action]/{db}")]
        public IActionResult GetCallDraftByAllItem(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            string cboSearch = data.GetProperty("cboSearch").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string nSq = "Where rKey = '" + RegKey + "' and Station = N'" + LoginStore + "'";
            if(cboSearch!="") nSq += " and SName = N'" + cboSearch + "'";   
  
            string qry = "SELECT Barcode,StockName,Qty,UName,BPrice,(Qty * (BPrice - BDis)) as total,Qty,SName,(BDis * Qty) as tDis FROM TblPSaveDraft As S " +
                nSq + " Order by AID";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetAllSupplierByList(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string PAmt = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)";
            string BuyAmt = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" + RegKey + "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - ";
            string PAmtC = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)";
            string BuyAmtC = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" + RegKey + "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - ";
            string Sq_ = "Select (" + BuyAmt + PAmt + ") As Blc,(" + BuyAmtC + PAmtC + ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt from TblSProfile As S Where  rKey = '" + RegKey + "'" ;

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierNameByOne(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string S_Name = data.GetProperty("S_Name").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + RegKey + "' Group By D.SID),0) + S.OAmt) " +
          " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)) As Amt," +
         "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + RegKey + "' Group By D.SID),0) + S.FAmt) " +
         " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)),0) As FrAmt";
        string Qry = "Select Top(1) AID,SName,PhNo,Address," + Q1 + " from TblSProfile As S Where rKey = '" + RegKey + "' and SName = N'" + S_Name + "' Order By AID DESC";

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierNameByList(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string S_Name = data.GetProperty("S_Name").GetString();
            string valDate = data.GetProperty("valDate").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string SupName = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" + S_Name + "' and rKey = '" + RegKey + "')";
            string Sq = " Where  rKey = '" + RegKey + "'";
            string Sq_ = "Select  ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,Max(Store) Store,Max(IDate) as IDate,VNo,Sum(Qty * Price) as Total,Sum(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S "+
              Sq + valDate + SupName + " Group By VNo";

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierOpeningAmount(string db, [FromBody] JsonElement data)
        {
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string RegKey = data.GetProperty("RegKey").GetString();
            string S_Name = data.GetProperty("S_Name").GetString();

            string p = "Select ISNULL(OAmt,0) As Amt, ISNULL(FAmt, 0) As FAmt From TblSProfile Where rKey = '" + RegKey + "' and SName = N'" + S_Name + "'";

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(p, con)));

        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierNameByListForRight(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string SName_ = data.GetProperty("SName_").GetString();
            string valDate_ = data.GetProperty("valDate_").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string SupName = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName_ + "' and rKey = '" + RegKey + "')";
            string Sq = " Where  rKey = '" + RegKey + "'";
            string Sq_ = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store from TblBalance As S " +
             Sq + valDate_ + SupName;

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSupplierAIDByOne(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string AID = data.GetProperty("AID").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) " +
            " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt," +
          "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) " +
           " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt";

                string Qry = "Select Top(1)  SName,PhNo,Address,AID," + Q1 + " From TblSProfile As S Where AID = N'" + AID + "'";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSockListForSerch(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string v1 = data.GetProperty("v1").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd," +
         "SPrice1,SPrice2,SPrice3,SPrice4," +
                "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4," +
               "FSPrice1,FSPrice2,FSPrice3,FSPrice4," +
                "PkSale1,PkSale2,PkSale3,PkSale4," +
                "FPkSale1,FPkSale2,FPkSale3,FPkSale4," +
                "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + RegKey + "' Order By AID DESC),0) As Price," +
                "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + RegKey + "'  Order By AID DESC),0) As FPrice," +
                "DSP1,DSP2,DSP3,DSP4";
            string qry = "Select Top(40) " + QQ + " From TblStock As S Where rKey = '" + RegKey + "'" + v1;

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSockListForSerch_Price(string db, [FromBody] JsonElement data) 
        {
            string bcode = data.GetProperty("bcode").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();
            string Clm = data.GetProperty("Clm").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

          string sq    =  "Select Top(1) " + Clm + " from TblPurchase   where Barcode = N'" + bcode + "' and rKey = '" + RegKey + "' and Store = N'" + LoginStore + "' Order By AID DESC";
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(sq, con)
            });
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetSockListForSerch_Qty(string db, [FromBody] JsonElement data)
        {
            string bcode = data.GetProperty("bcode").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string LoginStore = data.GetProperty("LoginStore").GetString();  
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string qt= "Select Qty from TblStock   where Barcode = N'" + bcode + "' and rKey = '" + RegKey +
                                                                   "' and Store = N'" + LoginStore + "'";        
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(qt, con)
            });
        }

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> Add_SupplierSub(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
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
                string PAmt = data.GetProperty("PAmt").GetString();
                string YAmt = data.GetProperty("YAmt").GetString();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string txtOrgName = data.GetProperty("txtOrgName").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                //string sqLiteUpdate = "";   
                string json = "";
                string M_ = "";
                if (AID == "") {
                    int ChkName  = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName + 
                        "' and rKey = '" + RegKey + "'",con);
               if (ChkName > 0) {
                        return Ok(new
                        {
                            message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                            sqlite = "",
                            std = 1
                        });
                           }
                    M_ += "IF NOT EXISTS (SELECT Top(1) SName FROM TblSProfile" +
                      " WHERE SName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblSProfile (SName,PhNo,Address,OAmt,FAmt,rKey,Remark) values (N'" +
                      txtName + "',N'" + txtPhNo + "',N'" + txtAddress + "',N'" + PAmt + "','" + YAmt + "','" + RegKey + "',N'" + txtRemark + "') End;";
                      }
                else {
                    if (txtOrgName != txtName) {
                        int ChkName =GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName + "' and rKey = '" + RegKey + "'",con);
                if (ChkName > 0) {
                          return Ok(new
                                    {
                                            message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                                            sqlite = "",
                                            std = 1
                             });                 
                        }
                M_ += "Update TblSProfile Set SName = N'" + txtName + "',PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress +
                                "',OAmt = '" + PAmt + "',FAmt = '" + YAmt + "',Remark = N'" + txtRemark + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                //sqLiteUpdate = "Update TblSProfile Set SName = '" + txtName + "',PhNo = '" + txtPhNo + "',Address = '" +
                //    txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" + YAmt + "',Remark = '" + txtRemark + "' Where AID = '" + AID + "';";

                        json = GlobalClass.getSendJsonDate(RegKey, "TblSProfile", "UPDATE", where: new { AID = AID },
        data: new { SName= txtName, PhNo = txtPhNo, Address = txtAddress, OAmt = PAmt, FAmt = YAmt, Remark = txtRemark });

                    } else {
                 M_ += "Update TblSProfile Set PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" +
                                  YAmt + "',Remark = N'" + txtRemark + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

              //  sqLiteUpdate = "Update TblSProfile Set PhNo = '" + txtPhNo + "',Address = '" + txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" +
              //YAmt + "',Remark = '" + txtRemark + "' Where AID = '" + AID + "';";

                        json = GlobalClass.getSendJsonDate(RegKey, "TblSProfile", "UPDATE", where: new { AID = AID },
                    data: new { PhNo = txtPhNo, Address = txtAddress, OAmt = PAmt, FAmt = YAmt, Remark = txtRemark });
                    }
            }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    if (AID == "")
                    {
                        int NewAID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName +
                            "' and rKey = '" + RegKey + "'", con);
                        if (NewAID > 0)
                        {
                            //sqLiteUpdate = "INSERT INTO TblSProfile (AID,SName,PhNo,Address,OAmt,FAmt,Remark) SELECT '" +
                            //    NewAID + "','" + txtName + "','" + txtPhNo + "','" + txtAddress + "','" + PAmt + "','" + YAmt + "','" + txtRemark +
                            //    "' HERE NOT EXISTS  (SELECT 1 FROM TblSProfile " + "WHERE AID = '" + NewAID + "');";
                            var saved = new
                            {
                                AID = NewAID,
                                SName = txtName,
                                PhNo = txtPhNo,
                                Address = txtAddress,
                                OAmt = PAmt,
                                FAmt = YAmt,
                                Remark = txtRemark
                            };
                            json = GlobalClass.getSendJsonDate(RegKey, "TblSProfile", "INSERT", data: saved);
                        }
                    }
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "SupplierInsert", json);
                    return Ok(new
                    {
                        message = "Complete",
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

        /*
         *         [HttpPost("[action]/{db}")]
        public IActionResult Add_SupplierSub(string db, [FromBody] JsonElement data)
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
                string PAmt = data.GetProperty("PAmt").GetString();
                string YAmt = data.GetProperty("YAmt").GetString();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string txtOrgName = data.GetProperty("txtOrgName").GetString();
                string sqLiteUpdate = "";   
                string M_ = "";
                if (AID == "") {
                    int ChkName  = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName + "' and rKey = '" + RegKey + "'",con);
            if (ChkName > 0) {
                        return Ok(new
                        {
                            message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                            sqlite = "",
                            std = 1
                        });
            }
                    M_ += "IF NOT EXISTS (SELECT Top(1) SName FROM TblSProfile" +
                      " WHERE SName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblSProfile (SName,PhNo,Address,OAmt,FAmt,rKey,Remark) values (N'" +
                      txtName + "',N'" + txtPhNo + "',N'" + txtAddress + "',N'" + PAmt + "','" + YAmt + "','" + RegKey + "',N'" + txtRemark + "') End;";
        }
                else {
                    if (txtOrgName != txtName) {
                        int ChkName =GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName + "' and rKey = '" + RegKey + "'",con);
                if (ChkName > 0) {
                          return Ok(new
                                    {
                                            message = " နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။",
                                            sqlite = "",
                                            std = 1
                             });                 
                        }
                M_ += "Update TblSProfile Set SName = N'" + txtName + "',PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress +
                                "',OAmt = '" + PAmt + "',FAmt = '" + YAmt + "',Remark = N'" + txtRemark + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                sqLiteUpdate = "Update TblSProfile Set SName = '" + txtName + "',PhNo = '" + txtPhNo + "',Address = '" +
                    txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" + YAmt + "',Remark = '" + txtRemark + "' Where AID = '" + AID + "';";
            } else {
                 M_ += "Update TblSProfile Set PhNo = N'" + txtPhNo + "',Address = N'" + txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" +
                                  YAmt + "',Remark = N'" + txtRemark + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                sqLiteUpdate = "Update TblSProfile Set PhNo = '" + txtPhNo + "',Address = '" + txtAddress + "',OAmt = '" + PAmt + "',FAmt = '" +
              YAmt + "',Remark = '" + txtRemark + "' Where AID = '" + AID + "';";
            }
            }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    if (AID == "")
                    {
                        int NewAID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSProfile Where SName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
                        sqLiteUpdate = "INSERT INTO TblSProfile (AID,SName,PhNo,Address,OAmt,FAmt,Remark) values ('" +
                            NewAID + "','" + txtName + "','" + txtPhNo + "','" + txtAddress + "','" + PAmt + "','" + YAmt + "','" +txtRemark + "');";
                    }
                        return Ok(new
                    {
                        message = " Save Complete",
                        sqlite = sqLiteUpdate,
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
        }*/
      
        [HttpPost("[action]/{db}")]
        public IActionResult GetCatgDataInPurchase(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string QQ = "Select Catg From TblCatg Where rKey = '" + RegKey + "'";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(QQ, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetUnitDataInPurchase(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string QQ = "Select UName From TblUnit Where Std <> 'Pk' and rKey = '" + RegKey + "'";
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(QQ, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

    }
}
