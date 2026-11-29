using Azure.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReturnController : Controller
    {
        [HttpPost("[action]/{db}")]
        public IActionResult GetEditPPriceList(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();

                string M_ = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,Store,IDate,ROUND(Price,2) as Price," +
                       "ROUND(FPrice,2) As FPrice,CrRate,Qty from TblPurchase Where Barcode = N'" + Barcode +
                       "' and rKey = '" + RegKey + "' Order by AID DESC";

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
        public IActionResult DoEditSalePrice(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================      
                //string M_ = "";
                string RegKey = data.GetProperty("RegKey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();
                bool alStore = data.GetProperty("alStore").GetBoolean();
                string Store = data.GetProperty("Store").GetString();
                string P1 = data.GetProperty("P1").GetString();
                string P2 = data.GetProperty("P2").GetString();
                string P3 = data.GetProperty("P3").GetString();
                string P4 = data.GetProperty("P4").GetString();

                string PC1 = data.GetProperty("PC1").GetString();
                string PC2 = data.GetProperty("PC2").GetString();
                string PC3 = data.GetProperty("PC3").GetString();
                string PC4 = data.GetProperty("PC4").GetString();

                string pk1 = data.GetProperty("pk1").GetString();
                string pk2 = data.GetProperty("pk2").GetString();
                string pk3 = data.GetProperty("pk3").GetString();
                string pk4 = data.GetProperty("pk4").GetString();

                string fpk1 = data.GetProperty("fpk1").GetString();
                 string fpk2 = data.GetProperty("fpk2").GetString();
                string fpk3 = data.GetProperty("fpk3").GetString();
                string fpk4 = data.GetProperty("fpk4").GetString();                       
                string Qy = "Barcode = N'" + Barcode + "'";
                string SqStore = "";
                string Slite = "";

                if (alStore == false) {
                    SqStore = "and Store = N'" + Store + "'";
             Slite = "and UPPER(Store) = UPPER('" +   Store + "')";
                }

        string Str = "Update TblStock set SPrice1 = '" + P1 + "',SPrice2 = '" + P2 + "',SPrice3 = '" + P3 + "',SPrice4 = '" + P4 +
                    "',FSPrice1 = '" + PC1 + "',FSPrice2 = '" + PC2 + "',FSPrice3 = '" + PC3 + "',FSPrice4 = '" +    PC4 +
                    "',PkSale1 = '" + pk1 + "',PkSale2 = '" +   pk2 + "',PkSale3 = '" + pk3 + "',PkSale4 = '" + pk4 +
                    "',FPkSale1 = '" + fpk1 + "',FPkSale2 = '" + fpk2 + "',FPkSale3 = '" + fpk3 + "',FPkSale4 = '" + fpk4 +  
                    "' Where " + Qy + SqStore + " and rKey = '" + RegKey + "';";

                string Str_Sqlite = "Update TblStock set SPrice1 = '" + P1 + "',SPrice2 = '" + P2 + "',SPrice3 = '" + P3 + "',SPrice4 = '" + P4 +
                           "',FSPrice1 = '" + PC1 + "',FSPrice2 = '" + PC2 + "',FSPrice3 = '" + PC3 + "',FSPrice4 = '" + PC4 + "',PkSale1 = '" + pk1 +
                           "',PkSale2 = '" + pk2 + "',PkSale3 = '" + pk3 + "',PkSale4 = '" + pk4 + "',FPkSale1 = '" + fpk1 + "',FPkSale2 = '" + fpk2 +
                           "',FPkSale3 = '" + fpk3 + "',FPkSale4 = '" + fpk4 + "' WHERE UPPER(Barcode) = UPPER('" + Barcode + "')" + Slite + ";";
    //    If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd") 
    // Log ထည့်ရန်
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Str, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = Str_Sqlite
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Update fail!",
                        sqlite=""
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
        public IActionResult DoSetDiscount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string RegKey = data.GetProperty("RegKey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();        
                string Store = data.GetProperty("Store").GetString();
                string D1 = data.GetProperty("D1").GetString();
                string D2 = data.GetProperty("D2").GetString();
                string D3 = data.GetProperty("D3").GetString();
                string D4 = data.GetProperty("D4").GetString();

               // string Qy = "Barcode = N'" + Barcode + "'";
                string M_ = "Update TblStock set D1 = '" + D1 + "',D2 = '" + D2 + "',D3 = '" + D3 + "',D4 = '" + D4 +
                    "' Where Barcode = N'" + Barcode + "' and Store = N'" + Store + "' and rKey = '" + RegKey + "';";
        string Str_SqLite = "Update TblStock set D1 = '" + D1 + "',D2 = '" + D2 + "',D3 = '" + D3 + "',D4 = '" + D4 + "'" +
       " WHERE UPPER(Barcode) = UPPER('" + Barcode + "') and UPPER(Store) = UPPER('" + Store + "');";
      //  If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")
                // Log ထည့်ရန်
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = Str_SqLite
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Delete fail!",
                        sqlite = ""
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
        public IActionResult SearchStkAdj(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string cboDoType = data.GetProperty("cboDoType").GetString();
                string CboSerch = data.GetProperty("CboSerch").GetString();          

                string Sq = " Where rKey = '" + RegKey + "'";
                string Sc_ = " and Store = N'" + Store + "'";
                switch (cboDoType)
                {
                    case "Barcode":
                        Sq += " and Barcode = N'" + CboSerch + "'" + Sc_;
                        break;
                    case "အမျိုးအစား":
                        Sq += " and Catg = N'" + CboSerch + "'" + Sc_;
                        break;
                    case "နေရာ":
                        Sq += " and Store = N'" + CboSerch + "'";
                        break;
                    case "အမည်":
                        Sq += " and StockName = N'" + CboSerch + "'" + Sc_;
                        break;
                }
                string x_ = "Select ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,(Qty) as eQt," +
                    "Store,Barcode,Catg,UName,'' as Edit from TblStock As S " + Sq;

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoEditStock(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================       
                string RegKey = data.GetProperty("RegKey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();            
                string Store = data.GetProperty("Store").GetString();
                string Catg = data.GetProperty("Catg").GetString();
                string Unit = data.GetProperty("Unit").GetString();
                string ROrder = data.GetProperty("ROrder").GetString();
                string StName = data.GetProperty("StName").GetString();
                string pku = data.GetProperty("pku").GetString();
                string pz = data.GetProperty("pz").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();

                string Qy  = "Barcode = N'" + Barcode + "'";

                string Str = "Update TblStock set Catg = N'" + Catg + "',UName = N'" + Unit + "',Reorder = '" + ROrder +
            "',StockName = N'" + StName + "',PkUName = N'" + pku + "',PackSize ='" + pz + "' Where " + Qy +
         " and Store = N'" + Store + "' and rKey = '" + RegKey + "'; Update TblPurchase set Catg = N'" + Catg + "',UName = N'" + Unit +
         "',StockName = N'" + StName + "' Where " + Qy +  " and Store = N'" + Store + "' and rKey = '" + RegKey +
         "';Update TblSale set Catg = N'" + Catg + "',UName = N'" + Unit +  "',StockName = N'" + StName +
         "' Where " + Qy + " and Store = N'" + Store + "' and rKey = '" + RegKey + "';Update TblUsgDmg set Catg = N'" +
         Catg + "',UName = N'" + Unit + "',StockName = N'" + StName + "' Where " + Qy + " and Store = N'" + Store +
         "' and rKey = '" + RegKey + "';Update TblStockTranfer set Catg = N'" + Catg + "',UName = N'" + Unit +
          "',StockName = N'" + StName + "' Where " + Qy + " and rKey = '" + RegKey + "';" +
          "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Edit Stock',N'" + LoginUser + "','" + RegKey +
           "',N'အမည်၊ အမျိုးအစား၊ Unit, Reorder, Packing Size ပြင်ခြင်း, Change Packing Size to:  " + pz + ", Packing Name: " +
          pku + ", Barcode: " + Barcode + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                string Str_SqLite  = "Update TblStock set Catg = '" + Catg + "',UName = '" + Unit + "',Reorder = '" + ROrder + "',SrtSName = '" +
         GlobalClass.MMWords(StName) + "',StockName = '" + StName + "',PkUName = '" + pku + "',PackSize ='" + pz +
            "' Where  UPPER(Barcode) = UPPER('" + Barcode + "') and UPPER(Store) = UPPER('" + Store + "');";

                // Log ထည့်ရန်
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Str, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = Str_SqLite
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Delete fail!",
                        sqlite = ""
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
        public IActionResult DoDeleteStock(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================       
                string RegKey = data.GetProperty("RegKey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();
                string Store = data.GetProperty("Store").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();

            string Del_Srv  = "Delete From TblStock Where Barcode = N'" + Barcode + "' and Store = N'" + Store + "' and rKey = '" + RegKey + "';"+
                      "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Edit Stock',N'" + LoginUser + "','" + RegKey +
          "',N'Stock ဖျက်ခြင်း, " + ", Barcode: " + Barcode + "','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                string delStr = "Delete From TblStock Where UPPER(Barcode) = UPPER('" + Barcode + "') and UPPER(Store) = UPPER('" + Store + "');";              
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(Del_Srv, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = delStr
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Delete fail!",
                        sqlite = ""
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
        public IActionResult GetStockForEdit(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string cboDoType = data.GetProperty("cboDoType").GetString();
                string CboSerch = data.GetProperty("CboSerch").GetString();

                string Sq = " Where rKey = '" + RegKey + "'";
                string Sc_ = " and Store = N'" + LoginStore + "'";
            switch (cboDoType)
                {
                    case "Barcode":
                        Sq += " and Barcode = N'" + CboSerch + "'" + Sc_;
                        break;
                        case "အမျိုးအစား":
                        Sq += " and Catg = N'" + CboSerch + "'" + Sc_;
                        break;
                        case "နေရာ":
                        Sq += " and Store = N'" + CboSerch + "'";
                        break;
                        case "အမည်":
                        Sq += " and StockName = N'" + CboSerch + "'" + Sc_;
                        break;
                }   
                string Sq_ = "Select Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,ISNULL(PkUName,'') As PkUName,FSPrice1,FSPrice2,FSPrice3,FSPrice4," +
                       "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,ISNULL((PkSale1),0) As PkSale1,ISNULL((PkSale2),0) As PkSale2," +
                       "ISNULL((PkSale3),0) As PkSale3,ISNULL((PkSale4),0) As PkSale4,ISNULL((FPkSale1),0) As FPkSale1,ISNULL((FPkSale2),0) As FPkSale2," +
                       "ISNULL((FPkSale3),0) As FPkSale3,ISNULL((FPkSale4),0) As FPkSale4,ISNULL((PackSize),0) As PackSize," +
                       "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " +  Sq;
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
        public IActionResult DoStkAdj(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================
                string ins_ajd = "";
                string exq_c = "";
                string exq_l = ""; 
                string RegKey = data.GetProperty("rkey").GetString();   
                var addressArray = data.GetProperty("address").EnumerateArray();
                foreach (var add in addressArray)
                {
                    string eQty = add.GetProperty("eQty").GetString();
                    string Barcode = add.GetProperty("Barcode").GetString();
                    string Store = add.GetProperty("Store").GetString();
                    string StockName = add.GetProperty("StockName").GetString();
                    string Catg = add.GetProperty("Catg").GetString();
                    string Unit = add.GetProperty("Unit").GetString();
                    string oQty = add.GetProperty("oQty").GetString();
                    string defQty = add.GetProperty("defQty").GetString(); // (eQty - oQty) '
                    exq_c +=  "Update TblStock Set Qty ='" + eQty + "' Where Barcode = N'" + Barcode + "' and Store = N'" + Store + "' and rKey = '" + RegKey + "';";
                    ins_ajd += "Insert into TblStkAdj(IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty,dfQty,rKey) Values ((format(getdate(),'yyyy-MM-dd'))," +
                        "(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + Barcode + "',N'" + StockName + "',N'" + Catg + "',N'" + Store + "',N'" + Unit + "','" +
                        oQty + "','" + eQty + "','" + (defQty) + "','" + RegKey + "');";
                    exq_l = exq_l + "Update TblStock Set Qty ='" + eQty + "' Where UPPER(Barcode) = UPPER('" + Barcode + "') and UPPER(Store) = UPPER('" + Store + "');";
                }
                // Log ထည့်ရန်
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(exq_c + ins_ajd, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = exq_l
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Delete fail!",
                        sqlite = ""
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
        public IActionResult DoEditSalePricePercent(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================       
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string Catg = data.GetProperty("Catg").GetString();
                string pCent = data.GetProperty("pCent").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string cboDoType = data.GetProperty("cboDoType").GetString();

                string Qy  = " Where rKey = '" + RegKey + "' and Store = N'" + Store + "' and Catg = N'" + Catg + "';";
                string Slite = " Where  Store = '" + Store + "' and Catg = '" + Catg + "';";
                string updQy = "";
                if (cboDoType == "ဈေးတင်ရန်") {
                    updQy += "Update TblStock set SPrice1 = SPrice1 + ((SPrice1 * '" + pCent + "') / 100),SPrice2 = SPrice2 + ((SPrice2 * '" + pCent + "') / 100),SPrice3 = SPrice3 + ((SPrice3 * '" + 
                        pCent + "') / 100),SPrice4 = SPrice4 + ((SPrice4 * '" + pCent + "') / 100),FSPrice1 = FSPrice1 + ((FSPrice1 * '" + pCent + "') / 100),FSPrice2 = FSPrice2 + ((FSPrice2 * '" +
                        pCent + "') / 100),FSPrice3 = FSPrice3 + ((FSPrice3 * '" + pCent + "') / 100),FSPrice4 = FSPrice4 + ((FSPrice4 * '" + pCent + "') / 100),PkSale1 = PkSale1 + ((PkSale1 * '" +
                        pCent + "') / 100),PkSale2 = PkSale2 + ((PkSale2 * '" + pCent + "') / 100),PkSale3 = PkSale3 + ((PkSale3 * '" + pCent + "') / 100),PkSale4 = PkSale4 + ((PkSale4 * '" +
                        pCent + "') / 100),FPkSale1 = FPkSale1 + ((FPkSale1 * '" + pCent + "') / 100),FPkSale2 = FPkSale2 + ((FPkSale2 * '" + pCent + "') / 100),FPkSale3 =FPkSale3 + ((FPkSale3 * '" +
                        pCent + "') / 100),FPkSale4 = FPkSale4 + ((FPkSale4 * '" + pCent + "') / 100)";
                }
                else {
                    updQy += "Update TblStock set SPrice1 = SPrice1 - ((SPrice1 * '" + pCent + "') / 100),SPrice2 = SPrice2 - ((SPrice2 * '" + pCent + "') / 100),SPrice3 = SPrice3 - ((SPrice3 * '" +
                        pCent + "') / 100),SPrice4 = SPrice4 - ((SPrice4 * '" + pCent + "') / 100),FSPrice1 = FSPrice1 - ((FSPrice1 * '" + pCent + "') / 100),FSPrice2 = FSPrice2 - ((FSPrice2 * '" +
                        pCent + "') / 100),FSPrice3 = FSPrice3 - ((FSPrice3 * '" + pCent + "') / 100),FSPrice4 = FSPrice4 - ((FSPrice4 * '" + pCent + "') / 100),PkSale1 = PkSale1 - ((PkSale1 * '" +
                        pCent + "') / 100),PkSale2 = PkSale2 - ((PkSale2 * '" + pCent + "') / 100),PkSale3 = PkSale3 - ((PkSale3 * '" + pCent + "') / 100),PkSale4 = PkSale4 - ((PkSale4 * '" +
                        pCent + "') / 100),FPkSale1 = FPkSale1 - ((FPkSale1 * '" + pCent + "') / 100),FPkSale2 = FPkSale2 - ((FPkSale2 * '" + pCent + "') / 100),FPkSale3 =FPkSale3 - ((FPkSale3 * '" +
                        pCent + "') / 100),FPkSale4 = FPkSale4 - ((FPkSale4 * '" + pCent + "') / 100)";
                 }
                   string Str_Sqlite = updQy + Slite;
                string sql_qy = updQy + Qy;
                string Rmk = Store + "၊ " + Catg + "၊ " + cboDoType;
                string sq  = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'ဈေးနှုန်းပြင်ခြင်း','" + LoginDate + 
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "," + LoginUser + "','" + RegKey + "',N'" + Rmk + "');";
                // Log ထည့်ရန်
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(sql_qy + sq, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Update Complete!",
                        sqlite = Str_Sqlite
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        Update = "Delete fail!",
                        sqlite = ""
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
        public IActionResult DoEditSalePricePercentForPPrice(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================       
                string rkey = data.GetProperty("RegKey").GetString();
                string Catg = data.GetProperty("Catg").GetString();
                string Store = data.GetProperty("Store").GetString();
                string Amount = data.GetProperty("Amount").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                double Amt = 0;
                double.TryParse(Amount, out Amt);
                DataTable dt = new DataTable();
                //using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStockPrice_ByPercent_Filter", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // 🔹 Strong typed parameters (recommended)
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@Amount", SqlDbType.Float).Value = Amt;
                    cmd.Parameters.Add("@Store", SqlDbType.NVarChar).Value = Store;
                    cmd.Parameters.Add("@Catg", SqlDbType.NVarChar).Value = Catg;
                    cmd.Parameters.Add("@RegAcNo", SqlDbType.NVarChar).Value = RegAcNo;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return Ok(DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception ex)
            {
                // 🔥 never return null in API
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetFindPVrNo(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                string cboDoType = data.GetProperty("cboDoType").GetString();
                string TxtName = data.GetProperty("TxtName").GetString();

                string Sq_ = " Where S.rKey = '" + RegKey + "' and Qty > 0  and S.Store = N'" + cboStore + "' and S.IDate = '" + txtDate + "'";
                if (cboDoType != "") {
                    switch (cboDoType)
                    {
                        case "ဘောက်ချာနံပါတ်":
                            Sq_ = Sq_ + " and S.VNo Like N'" + TxtName + "%'";
                            break;
                        case "Barcode":
                            Sq_ = Sq_ + " and S.Barcode Like N'" + TxtName + "%'";
                            break;
                        case "အမျိုးအမည်":
                            Sq_ = Sq_ + " and S.StockName Like N'" + TxtName + "%'";
                            break;
                        case "ကုန်သွင်းသူ":
                            Sq_ = Sq_ + " and S.Ch_sup Like N'" + TxtName + "%'";
                            break;
                    }
                }

                string SupName = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID And rKey = '" + RegKey + "'),'') As SName,";
                string P_Std = "CASE WHEN ISNULL(FPrice,0) > 0 THEN ISNULL(FPrice,0) ELSE Price END As BPrice,";
                string x_ = "Select " + SupName + P_Std + "Price,FPrice,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt," +
              "(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S " + Sq_;

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetFindSVrNo(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                string cboDoType = data.GetProperty("cboDoType").GetString();
                string TxtName = data.GetProperty("TxtName").GetString();

                string Sq_ = " Where S.rKey = '" + RegKey + "' and Qty > 0  and S.Store = N'" + cboStore + "' and S.IDate = '" + txtDate + "'";
                if (cboDoType != "")
                {
                    switch (cboDoType)
                    {
                        case "ဘောက်ချာနံပါတ်":
                            Sq_ = Sq_ + " and S.VNo Like N'" + TxtName + "%'";
                            break;
                        case "Barcode":
                            Sq_ = Sq_ + " and S.Barcode Like N'" + TxtName + "%'";
                            break;
                        case "အမျိုးအမည်":
                            Sq_ = Sq_ + " and S.StockName Like N'" + TxtName + "%'";
                            break;
                        case "ဖေါက်သည်":
                            Sq_ = Sq_ + " and S.ChCustomer Like N'" + TxtName + "%'";
                            break;
                    }
                }      

                string SupName = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" + RegKey + "'),'') As CName,";
                string x_ = "Select " + SupName + "Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty * (Price - ISNULL(Discount,0))) as Total," +
           "(Price - ISNULL(Discount,0) + ISNULL(Tax,0)) As SRate from TblSale As S " + Sq_;

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult PurchaseEdit(string db, [FromBody] JsonElement data)//, string BStr, string QStr,string SStr,string RegKey,string pAidStr,string pQtyStr)
        {
            string BStr = data.GetProperty("BStr").GetString();
            string QStr = data.GetProperty("QStr").GetString();
            string SStr = data.GetProperty("SStr").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string pAidStr = data.GetProperty("pAidStr").GetString();
            string pQtyStr = data.GetProperty("pQtyStr").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            string bstr = GlobalClass.ConvertandSplit(BStr);
            if (SStr == "NULL") SStr = "";
            if (pAidStr == "NULL") pAidStr = "";
            string Sq = "SELECT  dbo.chk_pRtn_qty(N'" + bstr + "', '" + QStr + "', N'" + SStr + "','" + RegKey + "','" + pAidStr + "','" + pQtyStr + "','|') AS Result";
            return Ok(new
            {
                message = GlobalClass.ExecuteQueryReturnString(Sq, con)
            });

            // return Ok(GlobalClass.ExecuteQueryReturnString(Sq, con));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoCallPurchaseCancel(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);             

                string RegKey = data.GetProperty("rkey").GetString();
                string K_Store = data.GetProperty("K_Store").GetString();
                string b_Date = data.GetProperty("b_Date").GetString();
                string b_VNo = data.GetProperty("b_VNo").GetString();
                string B_Type = data.GetProperty("B_Type").GetString();
                int b_CurStd = data.GetProperty("b_CurStd").GetInt32();
                int b_SAID = data.GetProperty("b_SAID").GetInt32();
                bool DelStd = data.GetProperty("DelStd").GetBoolean();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string rmk = data.GetProperty("rmk").GetString();
                decimal Currency_Rate = data.GetProperty("Currency_Rate").GetDecimal();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string isPaidAmtQry = data.GetProperty("isPaidAmtQry").GetString();
                decimal DefAmt = 0;
                decimal DefAmtF = 0;
                //string Ex_Sqlite = "";
                string ExSq = "";
                string Act = "Purchase Return";
                //string StUpdSqLiteOth = "";
                var addressArray = data.GetProperty("address").EnumerateArray();
                foreach (var add in addressArray)
                {
                    decimal DefQty =Convert.ToDecimal( add.GetProperty("DefQty").GetString());
                    string K_BCode = add.GetProperty("K_BCode").GetString();
                    decimal K_Price = Convert.ToDecimal(add.GetProperty("K_Price").GetString()); //19
                    decimal K_FPrice = Convert.ToDecimal(add.GetProperty("K_FPrice").GetString());//20
                    string AID = add.GetProperty("AID").GetString();
                    decimal E_Price = Convert.ToDecimal(add.GetProperty("E_Price").GetString());//8
                    decimal EQty = Convert.ToDecimal(add.GetProperty("EQty").GetString());
                    decimal OrgQty14 = Convert.ToDecimal(add.GetProperty("OrgQty14").GetString());
                    if (DefQty > 0)
                    {
                        if (DelStd == false)
                        {
                            string TmpSq = " Where AID = N'" + AID + "' and rKey = '" + RegKey + "';";
                        if (b_CurStd == 0)
                            {
                                DefAmt += (OrgQty14 * K_Price) - (EQty * E_Price);
                                string UpdSq = ",Price = '" + E_Price + "',RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                                ExSq += "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" + DefQty + "/',RQty = RQty + '" + DefQty + "',Qty = Qty - '" +
                                    DefQty + "'" + UpdSq + ",rRemark = N'" + rmk + "' WHERE AID = '" + AID + "' and rKey = '" + RegKey + "';";
                            }
                            else
                            {
                                DefAmtF += (OrgQty14 * K_FPrice) - (EQty * E_Price);
                                string UpdSq = ",FPrice = '" + E_Price + "',RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                                ExSq += "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" + DefQty + "/',RQty = RQty + '" + DefQty + "',Qty = Qty - '" +
                                    DefQty + "'" + UpdSq + ",rRemark = N'" + rmk + "' WHERE AID = '" + AID + "' and rKey = '" + RegKey + "';";
                            }
                        }
                        else
                        {
                            if (b_CurStd == 0)
                            {
                                DefAmt += (DefQty * K_Price);
                                string UpdSq = ",RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                                ExSq += "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" + DefQty + "/',RQty = RQty + '" + DefQty + "',Qty = '0'" +
                                    UpdSq + ",rRemark = N'" + rmk + "' WHERE AID = '" + AID + "' and rKey = '" + RegKey + "';";
                            }
                            else
                            {
                                DefAmtF += (DefQty * K_FPrice);
                                string UpdSq = ",RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                                ExSq += "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" + DefQty + "/',RQty = RQty + '" + DefQty + "',Qty = '0'" +
                                    UpdSq + ",rRemark = N'" + rmk + "' WHERE AID = '" + AID + "' and rKey = '" + RegKey + "';";
                            }
                        }
                        ExSq += "UPDATE TblStock SET Qty = Qty - '" + DefQty + "' WHERE Barcode = N'" + K_BCode + "' and rKey = '" + RegKey + "' and Store = N'" + K_Store + "';";
                        //Ex_Sqlite = Ex_Sqlite + "UPDATE TblStock SET Qty = Qty - '" + DefQty + "' WHERE UPPER(Barcode) = UPPER('" + K_BCode + "') and UPPER(Store) = UPPER('" +
                        //    K_Store + "');";
                        //StUpdSqLiteOth = StUpdSqLiteOth + "UPDATE TblStock SET Qty = Qty - '" + DefQty + "' WHERE UPPER(Barcode) = UPPER('" + K_BCode +
                        //    "') and UPPER(Store) = UPPER('" + K_Store + "');";
                        ExSq = ExSq +  GetPPrice(K_BCode, DefQty, K_Store, K_Price,RegKey,con);
                    }
                    else
                    {
                        Act = "Edit Purchase Price";
                        if (b_CurStd == 0)
                        {
                            DefAmt += (K_Price - E_Price) * OrgQty14;//.Cells(14).Value
                            ExSq += "Update TblPurchase set Price = '" + E_Price + "',rRemark = N'" + rmk + "' Where AID = N'" + AID + "' and rKey = '" + RegKey + "';";
                            ExSq = ExSq + GetPPrice_EditPPrice(K_BCode, EQty, K_Store, E_Price, K_Price, RegKey, con);
                        }
                        else
                        {
                            DefAmtF += (K_FPrice - E_Price) * OrgQty14;//.Cells(14).Value
                            ExSq += "Update TblPurchase set FPrice = '" + E_Price + "',rRemark = N'" + rmk + "' Where AID = N'" + AID + "' and rKey = '" + RegKey + "';";
                             ExSq = ExSq + GetPPrice_EditPPrice(K_BCode, EQty, K_Store, (E_Price * Currency_Rate), (K_FPrice * Currency_Rate), RegKey, con);
                        }
                    }
                }
                //=============================
                decimal CashAmt = 0;
                if (ExSq != "")
                {
                    //string ForNoti = " Ks";
                    if (b_CurStd == 0)
                    {
                        CashAmt = Convert.ToDecimal(GlobalClass.ExecuteQueryReturnDouble("Select Top(1) OutAmt From TblBalance  Where IDate = '" + b_Date + "' and VNo = N'" + b_VNo +
                            "' and SAID = '" + b_SAID + "' and rKey = '" + RegKey + "'", con));
                    }
                    else
                    {
                        CashAmt = Convert.ToDecimal(GlobalClass.ExecuteQueryReturnDouble("Select Top(1) OutAmtC From TblBalance  Where IDate = '" + b_Date + "' and VNo = N'" + b_VNo +
                            "' and SAID = '" + b_SAID + "' and rKey = '" + RegKey + "'", con));
                        //    ForNoti = " " & Std_Currency
                    }
                    decimal Ctr_Upd = 0;
                    decimal Blc_Upd = 0;
                    string B_Upd = "";
                    if (b_CurStd == 0)
                    {
                        if (DefAmt < CashAmt)
                        {
                            B_Upd = "OutAmt =  OutAmt - '" + DefAmt.ToString() + "'";
                            Ctr_Upd = DefAmt;
                            Blc_Upd = DefAmt;
                        }
                        else
                        {
                            B_Upd = "OutAmt =  OutAmt - '" + CashAmt.ToString() + "'";
                            Blc_Upd = CashAmt;
                            Ctr_Upd = CashAmt;
                        }
                    }
                    else
                    {
                        if (DefAmtF < CashAmt)
                        {
                            B_Upd = "OutAmtC =  OutAmtC - '" + DefAmtF.ToString() + "'";
                            Ctr_Upd = Currency_Rate * DefAmtF;
                            Blc_Upd = DefAmtF;
                        }
                        else
                        {
                            B_Upd = "OutAmtC =  OutAmtC - '" + CashAmt.ToString() + "'";
                            Ctr_Upd = Currency_Rate * CashAmt;
                            Blc_Upd = CashAmt;
                        }
                    }

                    if (isPaidAmtQry != "")
                    {
                        ExSq = ExSq + "Update TblBalance set " + isPaidAmtQry + " Where IDate = '" + b_Date + "' and VNo = N'" + b_VNo +
                            "' and SAID = '" + b_SAID + "' and CrAID = '" + b_CurStd + "' and rKey = '" + RegKey + "';";
                        //    Dim d2 As Integer = MessageBox.Show("အဝယ်ဘောက်ချာအတွက် ပေးထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု ပြင်ဆင်ခြင်းအတွက် Amount: " & Blc_Upd & ForNoti & " ကိုပေးငွေစာရင်းမှ အပေါင်းအနုတ်လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        //If d2 = 6 Then
                        //    ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and CrAID = '" & b_CurStd & "' and rKey = '" & RegKey & "';"
                        //Else
                        //    Ctr_Upd = 0
                        //End If
                    }
                    string logRmk = "Vou. " + b_VNo;
                    ExSq = ExSq + "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'" + Act + "','" + LoginDate +
                            "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + logRmk + "');";
                    // 'TblBalance တွင် Update ဖြစ်တာကိုသာ အပေါင်း အနုတ်လုပ်ရန်
                    if (Ctr_Upd != 0)
                    {
                        //ExSq = ExSq + InOut_Qry(Ctr_Upd, 0, "ကုန်ဝယ် vr. no. " & b_VNo & " အဝယ်ပြန်ပို့ခြင်းမှ ပြန်ဝင်ငွေ", "", B_Type, b_VNo, STime)
                        ExSq = ExSq + "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                  "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                  "',N'" + K_Store + "','" + Ctr_Upd.ToString() + "','0',N'" + "ကုန်ဝယ် vr. no. " + b_VNo + " အဝယ်ပြန်ပို့ခြင်းမှ ပြန်ဝင်ငွေ" + "',N'','','',N'" + B_Type +
                  "',N'" + b_VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                    }
                    //                If Intr_Condi = True Then
                    //    If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
                    //End If
                    //If ExSq<> "" Then
                    //    If CreateTBL(ExSq) = True Then
                    //        If Ex_Sqlite<> "" Then CreateTBL_Off(Ex_Sqlite)
                    //        Dgv.DataSource = Nothing
                    //        MsgBox("အဝယ်ပြင်ပြီးပါပြီ။")
                    //        Button1.Enabled = False
                    //        Button2.Enabled = False
                    //        txtSearch.Text = ""
                    //    Else
                    //        MsgBox("Error")
                    //    End If
                    //End If

                    //===============================
                    // Log ထည့်ရန်
                    bool CompleteStd = (GlobalClass.ExecuteNonQuery(ExSq, con));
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
                            Update = "Delete fail!"
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "No data execute!"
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
        public IActionResult GetPurcahseVrPaidAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("rkey").GetString();
                string d_Date = data.GetProperty("d_Date").GetString();
                string d_VNo = data.GetProperty("d_VNo").GetString();
                string d_SAID = data.GetProperty("d_SAID").GetString();
                string AmtClm = data.GetProperty("AmtClm").GetString();
                string M_ = "Select Top(1) " + AmtClm + " From TblBalance  Where IDate = '" + d_Date + "' and VNo = N'" + d_VNo +
                                         "' and SAID = '" + d_SAID + "' and rKey = '" + RegKey + "'";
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
        public IActionResult GetPurchaseDataForReturn(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();
                string Sq_ = " Where rKey = '" + RegKey + "' and VNo = N'" + VNo + "' and Qty > 0 and Store = N'" + cboStore + "'";
                //Dim Sq As String = " Where rKey = '" & RegKey & "'"
                //    If GetPurchaseDataForReturn(Sq &" and VNo = N'" & txtSearch.Text & "' and Qty > 0 and Store = N'" & cboStore.Text & "'") = True Then
                //Dim Sq As String = " Where rKey = '" & RegKey & "'"
                //If GetPurchaseDataForReturn(Sq &" and VNo = N'" & txtSearch.Text & "' and Qty > 0 and Store = N'" & cboStore.Text & "'") = True Then

                string SupName = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" + RegKey + "'),'') As SName,";
                string P_Std = "CASE WHEN ISNULL(CrAID,0) > 0 THEN ISNULL(FPrice,0) ELSE ISNULL(Price,0) END As BPrice,";
                string Stro = "Catg,UName,Remark,ISNULL((SID),0) as SID,ISNULL(CrAID,0) As CrAID,'0' as EditStd,ISNULL(CrRate,0) As CrRate,";

                string RemQty = "ISNULL((Select (Qty) From TblStock As D Where D.Barcode = S.Barcode and rKey = '" + RegKey + "' and D.Store = S.Store),0) As RQty,";
                string x_ = "Select " + SupName + Stro + P_Std + RemQty + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,ISNULL(Price,0) As Price,ISNULL(FPrice,0) As FPrice," +
                    "Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty) As OrgQt,(Qty * ISNULL(Price,0)) as Total,(Qty * ISNULL(FPrice,0)) as FTotal,'' As BList,'' As BQty,AID," +
                    "ISNULL(CashType,'CASH') as CashType,'' as peStd,ISNULL(RQty,0) As RtnQty from TblPurchase As S " + Sq_;

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetRtnRcd_StkAdj(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string txtEDate = data.GetProperty("txtEDate").GetString();
                string cboValue = data.GetProperty("cboValue").GetString();
                string cboTrnDataType = data.GetProperty("cboTrnDataType").GetString();

                string Str = " Where IDate BETWEEN '" + txtSDate + "' and '" + txtEDate + "' and rKey = '" + RegKey + "'";

                if (cboValue != "") {
                    switch (cboTrnDataType)
                    {
                        case "Barcode":
                            Str = Str + " and Barcode = N'" + cboValue + "'";
                            break;
                        case "အမည်":
                            Str = Str + " and StockName = N'" + cboValue + "'";
                                   break;
                        case "အမျိုးအစား":
                            Str = Str + " and Catg = N'" + cboValue + "'";
                                   break;
                        case "နေရာ":
                            Str = Str + " and Store = N'" + cboValue + "'";
                            break;
                    }
                }
                string x_ = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,ITime,Barcode,StockName,Catg,Store,Unit,oQty,eQty from TblStkAdj  " + Str + " Order by AID";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetRtnRcd_History(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string bc_ = data.GetProperty("bc_").GetString();
                string st_ = data.GetProperty("st_").GetString();

                string Ord = " UNION ALL SELECT '0' AS InQty,N'အော်ဒါ' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblSSaveDraft AS tout WHERE  (BCode = N'" +
                    bc_ + "') AND (rKey = '" + RegKey + "') AND (OdType = '1') and (Store = N'" + st_ + "') ";

            string Qy = "SELECT Qty AS InQty, N'အဝယ်' AS ID,convert(varchar,IDate,101) as IDate, '0' AS OutQty,UName FROM TblPurchase AS p" +
                " WHERE  (Barcode = N'" + bc_ + "') AND (Store = N'" + st_ + "') AND (rKey = '" + RegKey + "') UNION ALL" +
                " SELECT Qty AS InQty,N'အပြောင်းအ‌ရွှေ့ အဝင်' AS Expr1,convert(varchar,IDate,101) as IDate,'0' AS OutQty,UName" +
                " FROM TblStockTranfer AS tin WHERE  (Barcode = N'" + bc_ + "') AND (ToStore = N'" + st_ + "') AND (rKey = '" + RegKey + "') UNION ALL" +
                " SELECT '0' AS InQty, N'အပြောင်းအ‌ရွှေ့ အထွက်' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblStockTranfer" +
                " AS tout WHERE  (Barcode = N'" + bc_ + "') AND (rKey = '" + RegKey + "') AND (FrmStore = N'" + st_ + "') UNION ALL" +
                " SELECT '0' AS InQty,N'အရောင်း' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblSale AS tout" +
                " WHERE  (Barcode = N'" + bc_ + "') AND (rKey = '" + RegKey + "') AND (Store = N'" + st_ + "') UNION ALL" +
                " SELECT   CASE   WHEN dfQty > 0 THEN  dfQty  ELSE '0'  END AS InQty,N'အရေအတွက်ညှိ' AS Expr1," +
                "convert(varchar,IDate,101) as IDate,CASE WHEN dfQty < 0 THEN ((-1) * dfQty)  ELSE '0'  END AS OutQty," +
                "Unit as UName FROM TblStkAdj AS tin WHERE  (Barcode = N'" + bc_ + "') AND (Store = N'" + st_ +                 "') AND (rKey = '" + RegKey + "') UNION ALL" +
                " SELECT '0' AS InQty,N'ဆိုင်သုံး' AS Expr1,convert(varchar,IDate,101) as IDate,Qty AS OutQty,UName FROM TblUsgDmg" +
                " AS tout WHERE  (Barcode = N'" + bc_ + "') AND (rKey = '" + RegKey + "') AND (U_Std = '1') and (Store = N'" + st_ + "') UNION ALL" +
                " SELECT '0' AS InQty,N'အပျက်' AS Expr1,convert(varchar,IDate,101) as IDate, Qty AS OutQty,UName FROM TblUsgDmg AS tout" +
                " WHERE  (Barcode = N'" + bc_ + "') AND (rKey = '" + RegKey + "') AND (U_Std = '2') and (Store = N'" + st_ + "') " + Ord + " ORDER BY IDate ASC";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Qy, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetRtnHistoryForQty(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("rkey").GetString();
                string bc_ = data.GetProperty("bc_").GetString();
                string st_ = data.GetProperty("st_").GetString();
                string M_ = "Select Qty From TblStock WHERE  (Barcode = N'" + bc_ + "') AND (Store = N'" + st_ + "') AND (rKey = '" + RegKey +   "')";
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
        public IActionResult GetRtnAllRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("RegKey").GetString();
                //string v1 = data.GetProperty("v1").GetString();
                string FindType = data.GetProperty("FindType").GetString();
                //string Sq_Tran = data.GetProperty("Sq_Tran").GetString();
                string Store = data.GetProperty("Store").GetString();
                string txtSDate = data.GetProperty("StartDate").GetString();
                string txtEDate = data.GetProperty("EndDate").GetString();

                string FilterType = data.GetProperty("FilterType").GetString();
                string FilterValue = data.GetProperty("FilterValue").GetString();
                string StoreFrom = data.GetProperty("StoreFrom").GetString();
                string StoreTo = data.GetProperty("StoreTo").GetString();

                string Sq = "";
                if (Store != "") Sq = " and Store = N'" + Store + "'";
                //အရောင်းပြန်ဝင် = 0
                //အဝယ်ပြန်ပို့ = 1
                //အပြောင်းအရွှေ့ = 2
                //အပျက်စာရင်း = 3
                //ဆိုင်သုံးစာရင်း = 4
                //API မှာ 
                string Sq_Tran = "";
                switch (FilterType)
                {
                    case "all":
                        break;

                    case "barcode":
                        Sq_Tran = " AND Barcode = N'" + FilterValue + "'";
                        break;

                    case "name":
                        Sq_Tran = " AND StockName = N'" + FilterValue + "'";
                        break;

                    case "category":
                        Sq_Tran = " AND Catg =  N'" + FilterValue + "'";
                        break;

                    case "store":
                        Sq_Tran = " AND Store =  N'" + FilterValue + "'";
                        break;

                    case "from_store" or "to_store":
              //      case "to_store":

                        if (!string.IsNullOrWhiteSpace(StoreFrom))
                            Sq_Tran += " AND FrmStore = N'" + StoreFrom + "'";

                        if (!string.IsNullOrWhiteSpace(StoreTo))
                            Sq_Tran += " AND ToStore = N'" + StoreTo + "'";
                        break;

                    default:
                        return BadRequest("Invalid FilterType");
                }

                string qry = "";
                switch (FindType)
                {
                    case "0":
                        {
                            qry = $@" SELECT   ISNULL((SELECT TOP (1) D1.CName FROM TblCProfile AS D1 WHERE D1.AID = S.CID AND D1.rKey = '{RegKey}'), '') AS SC_Name,
                                    Catg, UName, RQtyRcd, RDateRcd, Barcode,0 AS U_Std, 0 AS PPrice, AID,ROW_NUMBER() OVER (ORDER BY S.AID ASC) AS [Row],
                                    StockName, Store, RDate, VNo, RQty AS Qt,RQty * (Price - ISNULL(Discount, 0)) AS Total, ISNULL(Remark, '') AS Rmk
                                    FROM TblSale AS S WHERE RQty > 0    {Sq_Tran} {Sq}    AND S.rKey = '{RegKey}'    AND RDate BETWEEN '{txtSDate}' AND '{txtEDate}' ORDER BY S.AID";
                       //     Dgv_Rpt.Columns[9].HeaderText = $"ကျသင့်ငွေ ({Std_Currency})";
                            break;
                        }

                    case "1":
                        {
                            qry = $@"SELECT  ISNULL((SELECT TOP (1) D1.SName  FROM TblSProfile AS D1   WHERE D1.AID = S.SID AND D1.rKey = '{RegKey}'), '') AS SC_Name,
                                    Catg, UName, RQtyRcd, RDateRcd, Barcode,0 AS U_Std, 0 AS PPrice, AID,RQty * Price AS Total,RQty * FPrice AS TotalF,
                                    ROW_NUMBER() OVER (ORDER BY S.AID ASC) AS [Row],StockName, Store, RDate, VNo, RQty AS Qt,ISNULL(rRemark, '') AS Rmk
                                    FROM TblPurchase AS S WHERE RQty > 0    {Sq_Tran} {Sq}   AND S.rKey = '{RegKey}'   AND RDate BETWEEN '{txtSDate}' AND '{txtEDate}' ORDER BY S.AID";
                            break;
                        }
                    case "2":
                        {
                            qry = $@"SELECT ROW_NUMBER() OVER (ORDER BY AID ASC) AS [Row], IDate AS RDate, '' AS VNo, Barcode, StockName, Catg,UName AS Store, Qty AS Qt,
                                    FrmStore AS SC_Name, ToStore AS RDateRcd, Remark AS RQtyRcd,Qty * ISNULL(PPrice, 0) AS Total,0 AS TotalF, 0 AS U_Std, 0 AS PPrice, AID
                                    FROM TblStockTranfer WHERE rKey = '{RegKey}'  {Sq_Tran}  AND IDate BETWEEN '{txtSDate}' AND '{txtEDate}' ORDER BY AID";
                            break;
                        }

                    case "3" or "4":
                        int uStd = FindType == "3" ? 2 : 1;
                        qry = $@"SELECT  ROW_NUMBER() OVER (ORDER BY AID ASC) AS [Row],  IDate AS RDate, '' AS VNo, Barcode, StockName, Catg, Qty AS Qt,
                                    Store, Qty * SPrice AS Total, UName AS SC_Name, Remark AS RQtyRcd,0 AS TotalF, U_Std, PPrice, AID FROM TblUsgDmg
                                    WHERE U_Std = {uStd}   AND rKey = '{RegKey}'   {Sq_Tran} {Sq}   AND IDate BETWEEN '{txtSDate}' AND '{txtEDate}' ORDER BY AID";
                        break;
                }
                if (qry != ""){
                    return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
                      }
                            else
                                {
                                    return Ok("[]");
                                }                 
               }
            catch
            { 
                    return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoDeleteDmgUsg(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //=============================       
            //    string StUpdSqLiteOth = "";
                string ExSq = "";
              //  string Ex_Sqlite = "";
            //    string K_StName = "";
                // With DataGridView1.CurrentRow
                // Dim DefQty As Double = .Cells(7).Value
                string RegKey = data.GetProperty("RegKey").GetString();
                string K_Bcode = data.GetProperty("K_Bcode").GetString();
                string K_Store = data.GetProperty("K_Store").GetString();
                string K_Date = data.GetProperty("K_Date").GetString();
                string K_BPrice = data.GetProperty("K_BPrice").GetString();
                string AID = data.GetProperty("AID").GetString();
                string K_StName = data.GetProperty("K_StName").GetString();
                decimal DefQty =Convert.ToDecimal( data.GetProperty("DefQty").GetString());
                string Del_Section = data.GetProperty("Del_Section").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginUser = data.GetProperty("AID").GetString();

                if (DefQty != 0) { 
                    ExSq = ExSq + "Delete From TblUsgDmg  WHERE AID = N'" + AID + "' and rKey = '" + RegKey + "';";
                    if (K_Bcode != "") {
                        ExSq = ExSq + "Update TblStock Set Qty = Qty + '" + DefQty + "' Where Barcode = N'" + K_Bcode + "' and  Store = N'" + K_Store + "' and rKey = '" + RegKey + "';";
                    //    Ex_Sqlite = Ex_Sqlite + "Update TblStock Set Qty = Qty + '" + DefQty + "' Where UPPER(Barcode) = UPPER('" + K_Bcode + "') and  UPPER(Store) = UPPER('" + K_Store + "');";
                  //      StUpdSqLiteOth = StUpdSqLiteOth + "Update TblStock Set Qty = Qty + '" + DefQty + "' Where UPPER(Barcode) = UPPER('" +
                       //     K_Bcode + "') and  UPPER(Store) = UPPER('" + K_Store + "');";
                        ExSq = ExSq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" +
                         K_Bcode + "','" + DefQty + "','" + K_BPrice + "',N'" + K_Store + "','" + RegKey + "');";
                    }
                }
                ExSq = ExSq + "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'" + Del_Section + " ဖျက်ခြင်း','" + LoginDate +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" + LoginUser + "','" + RegKey + "',N'" + K_StName + "');";
                //if (Intr_Condi == true)
                //{
                //    if (isShowLocalQty) ExSq = ExSq + SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd");
                //}

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(ExSq, con));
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
                        Update = "Delete fail!"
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
        public IActionResult GetSaleReturnData(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();

            string Sq  = " Where rKey = '" + RegKey + "'  and VNo = N'" + VNo + "' and Qty <> 0 and Store = N'" + cboStore + "'"; 
              string SupName = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" + RegKey + "'),'') As CName,";
            string Stro = "ISNULL(PPrice,0) as PPrice,Catg,UName,SaleType,(Qty) as OrgQt,(CID) As C_AID,'' as BList,'' as BQty,'0' as EditStd,";
            string Sq_ = "Select " + SupName + Stro + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,AID,Barcode,StockName,Store,IDate,VNo,"+
                    "(Qty) As Qt,(Qty * (Price - ISNULL(Discount,0))) as Total,(Price - ISNULL(Discount,0) + ISNULL(Tax,0)) As SRate,CashType from TblSale As S " + Sq;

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
        public IActionResult DoCallSaleCancel(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                //==============================
                //string qtyList = "";
                //string aidList = "";
                string RegKey = data.GetProperty("rkey").GetString();
                string b_VNo = data.GetProperty("b_VNo").GetString();
                string K_Date = data.GetProperty("K_Date").GetString();
                bool DelStd = data.GetProperty("DelStd").GetBoolean();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string rmk = data.GetProperty("rmk").GetString();
                string b_SAID = data.GetProperty("b_SAID").GetString();
                string c_Type = data.GetProperty("c_Type").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string K_Store = data.GetProperty("K_Store").GetString(); 
                string isPaidAmtQry = data.GetProperty("isPaidAmtQry").GetString();
                //string StUpdSqLiteOth = "";
                decimal DefAmt = 0;
                 string ExSq = "";
            //string Ex_Sqlite = "";
                ///=============================               
                var addressArray = data.GetProperty("address").EnumerateArray();
                foreach (var add in addressArray)
                {
                    decimal DefQty =Convert.ToDecimal( add.GetProperty("DefQty").GetString());
                    string K_BCode = add.GetProperty("K_BCode").GetString();                  
                    decimal K_BPrice = Convert.ToDecimal(add.GetProperty("K_BPrice").GetString());
                    string AID = add.GetProperty("AID").GetString();
                    decimal OrgQty13 = Convert.ToDecimal(add.GetProperty("OrgQty13").GetString()); //.Cells(13).Value               
  
                    //qtyList = qtyList + DefQty.ToString() + "§";
                    //    aidList = aidList + AID + "§";
                    if (DefQty != 0) {
                        decimal E_Price8 = Convert.ToDecimal(add.GetProperty("E_Price8").GetString());// As Double = .Cells(8).Value
                        decimal EQty6 = Convert.ToDecimal(add.GetProperty("EQty6").GetString());//   Dim EQty As Double = .Cells(6).Value
                        if (DelStd == false) {
                            DefAmt += (OrgQty13 * E_Price8) - (EQty6 * E_Price8);// (.Cells(13).Value * .Cells(8).Value) - (EQty * E_Price)
                                string UpdSq = ",RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                            ExSq += "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" + DefQty.ToString() + "',RQty = RQty + '" +
                                DefQty.ToString() + "',Qty = Qty - '" + DefQty.ToString() + "'" + UpdSq + ",Remark = N'" + rmk + "' WHERE AID = N'" + AID + "' and rKey = '" + RegKey + "';";

                            if (K_BCode != "") {
                                ExSq += "Update TblStock Set Qty = Qty + '" + DefQty.ToString() + "' Where Barcode = N'" + K_BCode + "' and  Store = N'" + K_Store +
                                    "' and rKey = '" + RegKey + "';";
                                    //Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                                    //StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                                }
                           }
                        else {
                            DefAmt += (DefQty * E_Price8);
                                string UpdSq  = ",RDate = '" + LoginDate + "',RDateRcd = RDateRcd + '" + LoginDate + ",'";
                            ExSq += "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" + DefQty.ToString() + "',RQty = RQty + '" + DefQty.ToString() + "',Qty = '0'" + UpdSq +
                                ",Remark = N'" + rmk + "' WHERE AID = N'" + AID + "' and rKey = '" + RegKey + "';";
                            if (K_BCode != "")                            {
                                ExSq += "Update TblStock Set Qty = Qty + '" + DefQty.ToString() + "' Where Barcode = N'" + K_BCode + "' and  Store = N'" + K_Store + "' and rKey = '" + RegKey + "';";
                                    //Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                                    //StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
                              }
                        }
                        if (K_BCode != "") {
                            decimal PPQty = DefQty;
                            decimal CrStkQty = Convert.ToDecimal(GlobalClass.ExecuteQueryReturnDouble("Select Top(1) Qty From TblStock Where rKey = '" + RegKey +
                                "' and Barcode = N'" + K_BCode + "' and Store = N'" + K_Store + "'", con));
                            //double CrStkQty = GetString_to_Double("Select Top(1) Qty From TblStock Where rKey = '" + RegKey + "' and Barcode = N'" + K_Bcode + "' and Store = N'" + K_Store + "'");
                            if (CrStkQty < 0) {
                                PPQty = DefQty + CrStkQty;
                            }
                            if (PPQty > 0) {
                                ExSq = ExSq + "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'" + K_BCode + "','" + PPQty + "','" + K_BPrice + "',N'" + K_Store + "','" + RegKey + "');";
                             }
                        }
                }
                }
                //=============================
                if (ExSq != "")
                {
             //   Dim CashAmt As Double = GetString_to_Double("Select Top(1) InAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
             decimal     CashAmt = Convert.ToDecimal(GlobalClass.ExecuteQueryReturnDouble("Select Top(1) InAmt From TblBalance  Where IDate = '" + K_Date +
                 "' and VNo = N'" + b_VNo + "' and CAID = '" + b_SAID + "' and rKey = '" + RegKey + "'", con));
                    decimal Ctr_Upd = 0;
                    decimal Blc_Upd = 0;
                    string B_Upd = "";
                    if (DefAmt < CashAmt) {
                        B_Upd = "InAmt =  InAmt - '" + DefAmt.ToString() + "'";
                        Ctr_Upd = DefAmt;
                        Blc_Upd = DefAmt;
                    } else {
                        B_Upd = "InAmt =  InAmt - '" + CashAmt.ToString() + "'";
                        Blc_Upd = CashAmt;
                        Ctr_Upd = CashAmt;
                      }
                    if (isPaidAmtQry != "")
                    {
                        ExSq = ExSq + "Update TblBalance set " + isPaidAmtQry + " Where IDate = '" + K_Date + "' and VNo = N'" + b_VNo + "' and CAID = '" +
                            b_SAID + "' and rKey = '" + RegKey + "';";
                    }
                    //If Blc_Upd > 0 Then
                    //    Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " &
                    //                                        Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    //    If d2 = 6 Then
                    //        ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" &
                    //            b_SAID & "' and rKey = '" & RegKey & "';"
                    //    Else
                    //        Ctr_Upd = 0
                    //    End If
                    //End If

                    ExSq += "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Sale Return','" + LoginDate + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))),N'" +
                            LoginUser + "','" + RegKey + "',N'Vou." + b_VNo + "');";

                    if (Ctr_Upd > 0) {
                      //  ExSq = ExSq & InOut_Qry(0, Ctr_Upd, "ကုန်ရောင်း vr. no. " & b_VNo & " အရောင်းပြန်ဝင်မှ နုတ်ငွေ", "", c_Type, b_VNo, STime)
                                         ExSq = ExSq + "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                          "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                          "',N'" + K_Store + "','0','" + Ctr_Upd.ToString() + "',N'" + "ကုန်ဝယ် vr. no. " + b_VNo + " အဝယ်ပြန်ပို့ခြင်းမှ ပြန်ဝင်ငွေ" + "',N'','','',N'" + c_Type +
                          "',N'" + b_VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                    }
                    //If Intr_Condi = True Then
                    //    If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
                    //End If
                    if (DelStd) ExSq += "Delete From TblRePrint  Where VrNo =N'" + b_VNo + "' and rKey = '" + RegKey + "';"; 
                    //===============================
                    bool CompleteStd = (GlobalClass.ExecuteNonQuery(ExSq, con));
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
                            Update = "Delete fail!"
                        });
                    }
                }
                else
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "No data execute!"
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
        public IActionResult GetSaleVrPaidAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                string RegKey = data.GetProperty("rkey").GetString();
                string d_Date = data.GetProperty("d_Date").GetString();
                string d_VNo = data.GetProperty("d_VNo").GetString();
                string d_SAID = data.GetProperty("d_SAID").GetString();           
                string M_ = "Select Top(1) InAmt From TblBalance  Where IDate = '" + d_Date + "' and VNo = N'" + d_VNo + "' and CAID = '" + d_SAID + "' and rKey = '" + RegKey + "'";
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
        public IActionResult GetSupplierBalanceByOne(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string SName = data.GetProperty("SName").GetString();        
                string Sq_ = "Select ISNULL(OAmt,0) As Amt,ISNULL(FAmt,0) As FAmt From TblSProfile Where  rKey = '" + RegKey + "' and SName = N'" + SName + "'";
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
        public IActionResult GetCustomerBalanceByAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string SName = data.GetProperty("SName").GetString();  
                string M_ = "Select ISNULL(OAmt,0) As Amt From TblCProfile Where  rKey = '" + RegKey + "' and CName = N'" + SName + "'";
                double result = GlobalClass.ExecuteQueryReturnDouble(M_, con);
                return Ok(new
                {
                   // ဒီနေရာပြန်စစ်ရန်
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
        public IActionResult GetStockQty(string db, [FromBody] JsonElement data)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string RegKey = data.GetProperty("rkey").GetString();
                string Barcode = data.GetProperty("Barcode").GetString();
                string Store = data.GetProperty("Store").GetString();
                string M_ = "Select Qty From TblStock WHERE  (Barcode = N'" +
                                                             Barcode + "') AND (Store = N'" + Store + "') AND (rKey = '" + RegKey + "')";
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
        public IActionResult GetSupplierAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string S_Name = data.GetProperty("S_Name").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();

                string Stq1 = " +  ISNULL(S.OAmt,0)";
                string Stq2 = " +  ISNULL(S.FAmt,0)";
                if( cboStore != "" ){
                    Stq1 = "";
                    Stq2 = "";
                 }

        string Q1  = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + RegKey + "' Group By D.SID),0) " + Stq1 + ") " +
         " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)) As Amt,"+
         "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + RegKey + "' Group By D.SID),0)" + Stq2 + ") " +
       " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + RegKey + "' Group By D1.SAID),0)),0) As FrAmt";
                string Qry = "Select Top(1) AID,SName,PhNo,Address," + Q1 + " from TblSProfile As S Where rKey = '" + RegKey + "' and SName = N'" + S_Name + "' Order By AID DESC";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetCustomerAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string S_Name = data.GetProperty("S_Name").GetString();
                string cboStore = data.GetProperty("cboStore").GetString();

                string Stq = " +  ISNULL(S.OAmt,0)";
        if( cboStore != "" )  Stq = "";
                string Q1 = "((ISNULL((Select  Sum((D.Price - D.Discount) * D.Qty) As Amt from TblSale As D" +
                    " where D.CID = S.AID  and rKey = '" + RegKey + "' Group By D.CID),0)" + Stq + ")  - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt)" +
                    " from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Amt";
        string Qry = "Select Top(1) AID,CName,PhNo,Address," + Q1 + " from TblCProfile As S Where rKey = '" + RegKey + "' and CName = N'" + S_Name + "'";

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Qry, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetAllCustomerSupplier(string db, [FromBody] JsonElement data)
        {
            string cboStore = data.GetProperty("cboStore").GetString();
            string RegKey = data.GetProperty("RegKey").GetString();
            string v1 = data.GetProperty("v1").GetString();
            string str = data.GetProperty("str").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string Stq = "";
            string st_Oamt1 = " +  ISNULL(S.OAmt,0)";
            string st_Oamt2 = " +  ISNULL(S.FAmt,0)";
            if( cboStore != "" ) {
                Stq = " and D1.Store = N'" + cboStore + "'";
                st_Oamt1 = "";
                st_Oamt2 = "";
           }
            string sq = "";
            if (v1 == "RptAllSup_v2")
            {
                string PAmt = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + Stq + " Group By D1.SAID),0)";
                string BuyAmt = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + Stq + " Group by D1.SID),0)" + st_Oamt1 + ") - ";
                string PAmtC = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + Stq + " Group By D1.SAID),0)";
                string BuyAmtC = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + Stq + " Group by D1.SID),0)" + st_Oamt2 + ") - ";
                sq = "Select (" + BuyAmt + PAmt + ") As balance,(" + BuyAmtC + PAmtC + ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt," +
                    "Remark,'' as Town from TblSProfile As S  Where AID > 0 and rKey = '" + RegKey + "'" + str;
            }
            else
            {
                string Qz = "((ISNULL((Select  Sum((Price -  ISNULL(Discount,0)) *  Qty) As Amt from TblSale As D1 where D1.CID = S.AID " + Stq + " and rKey = '" + RegKey + "' Group By D1.CID),0)" + st_Oamt1 + ") " +
           " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID " + Stq + " and rKey = '" + RegKey + "' Group By D1.CAID),0)) As balance";
                sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Qz +
                    ",0 as Blc2,0 As FAmt,Remark,ISNULL(limitAmt,0) as limitAmt,ISNULL(Town,'') as Town From TblCProfile As S  Where AID > 0  and rKey = '" + RegKey + "'" + str;
            }
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

        //=============================
        [NonAction]
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }

        [NonAction]
        public string GetPPrice(string SName, decimal Qty, string BStore, decimal o_Price, string RegKey, SqlConnection c)
        {
            string Rtn = "";
            int hole_ = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID from TblPurchasePrice Where SName = N'" + SName + "' and rKey = '" + RegKey +
                "' and Store = N'" + BStore + "' and Qty = '" + Qty + "' and Price = '" + o_Price + "'", c);
            if (hole_ > 0)
            {
                return "Delete From TblPurchasePrice WHERE AID = N'" + hole_ + "' and rKey = '" + RegKey + "';";
            }
            decimal OQty = Qty;
            // ပထမအဆင့် — Price တူသော row များမှ နုတ်ရန်
            using (var da = new SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice " + "Where SName = N'" + SName + "' and rKey = '" + RegKey +
                "' and Store = N'" + BStore + "' and Qty > 0 and Price = '" + o_Price + "' Order By AID ASC", c))
            using (var ds = new DataSet())
            {
                da.Fill(ds, "F");
                foreach (DataRow row in ds.Tables["F"].Rows)
                {
                    if (OQty <= 0)
                    {
                        return Rtn;
                    }
                    decimal rowQty = Convert.ToDecimal(row["Qty"]);
                    string aid = row["AID"].ToString();
                    if (rowQty >= OQty)
                    {
                        if (rowQty == OQty)
                        {
                            Rtn +=
                                "Delete From TblPurchasePrice WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                        }
                        else
                        {
                            Rtn += "UPDATE TblPurchasePrice SET Qty = Qty - '" + OQty + "' WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                        }
                        return Rtn;
                    }
                    else
                    {
                        OQty -= rowQty;
                        Rtn += "Delete From TblPurchasePrice WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                    }
                }
            }
            // ဒုတိယအဆင့် — Price မခွဲဘဲ row များမှ နုတ်ရန်
            using (var da1 = new SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice " + "Where SName = N'" + SName +
                "' and rKey = '" + RegKey + "' and Store = N'" + BStore + "' and Qty > 0 Order By AID ASC", c))
            using (var ds1 = new DataSet())
            {
                da1.Fill(ds1, "F");
                foreach (DataRow row in ds1.Tables["F"].Rows)
                {
                    if (OQty <= 0)
                    {
                        return Rtn;
                    }
                    decimal rowQty = Convert.ToDecimal(row["Qty"]);
                    string aid = row["AID"].ToString();
                    if (rowQty >= OQty)
                    {
                        if (rowQty == OQty)
                        {
                            Rtn += "Delete From TblPurchasePrice WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                        }
                        else
                        {
                            Rtn += "UPDATE TblPurchasePrice SET Qty = Qty - '" + OQty + "' WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                        }
                        return Rtn;
                    }
                    else
                    {
                        OQty -= rowQty;
                        Rtn += "Delete From TblPurchasePrice WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                    }
                }
            }
            return Rtn;
        }

        [NonAction]
        private string GetPPrice_EditPPrice(string SName,decimal Qty,string BStore, decimal E_Price, decimal o_Price,string RegKey, SqlConnection c)
        {
            string Rtn = "";
            int hole_ = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID from TblPurchasePrice " + "Where SName = N'" + SName +
                "' and rKey = '" + RegKey + "' and Store = N'" + BStore + "' and Qty = '" + Qty + "' and Price = '" + o_Price + "'",c);
            if (hole_ > 0)
            {
                return "UPDATE TblPurchasePrice SET Price = '" + E_Price + "' WHERE AID = '" + hole_ + "' and rKey = '" + RegKey + "';";
            }
            decimal OQty = Qty;
            // ပထမအဆင့် — မူလ Price တူသော row များ
            using (var da = new SqlDataAdapter( "Select Qty,AID,Price from TblPurchasePrice " + "Where SName = N'" + SName +
                "' and rKey = '" + RegKey + "' and Store = N'" + BStore + "' and Qty > 0 and Price = '" + o_Price + "' Order By AID ASC", c))
            using (var ds = new DataSet())
            {
                da.Fill(ds, "F");
                foreach (DataRow row in ds.Tables["F"].Rows)
                {
                    if (OQty <= 0)
                    {
                        return Rtn;
                    }
                    decimal rowQty = Convert.ToDecimal(row["Qty"]);
                    string aid = row["AID"].ToString();
                    Rtn += "UPDATE TblPurchasePrice SET Price = '" + E_Price + "' WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                    if (rowQty >= OQty)
                    {
                        return Rtn;
                    }
                    OQty -= rowQty;
                }
            }
            // ဒုတိယအဆင့် — Price မခွဲဘဲ row များ
            using (var da1 = new SqlDataAdapter( "Select Qty,AID,Price from TblPurchasePrice " + "Where SName = N'" + SName +
                "' and rKey = '" + RegKey + "' and Store = N'" + BStore + "' and Qty > 0 Order By AID ASC", c))
            using (var ds1 = new DataSet())
            {
                da1.Fill(ds1, "F");
                foreach (DataRow row in ds1.Tables["F"].Rows)
                {
                    if (OQty <= 0)
                    {
                        return Rtn;
                    }
                    decimal rowQty = Convert.ToDecimal(row["Qty"]);
                    string aid = row["AID"].ToString();
                    Rtn += "UPDATE TblPurchasePrice SET Price = '" + E_Price + "' WHERE AID = N'" + aid + "' and rKey = '" + RegKey + "';";
                    if (rowQty >= OQty)
                    {
                        return Rtn;
                    }
                    OQty -= rowQty;
                }
            }
            return Rtn;
        }

    }
}
