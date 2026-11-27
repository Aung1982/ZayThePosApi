using ExMPosApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace ExMPosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RptDataController : Controller
    {
        [NonAction]
        public IActionResult Index()
        {
            return View();
        }
        //New
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{store}/{rkey}/{path_}")]
        [HttpGet]
        public IActionResult DownCsvToPc_API(string SrvName, string SrvPwd, string dbName, string store, string rkey, string path_)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.Add("AID", typeof(string));
            path_ = path_.Replace("^", "\\");
            string fileName = $"StockFromMyStore_{rkey}.txt";
            string pth = Path.Combine(path_, fileName);

            DataRow R = r_dt.NewRow();
            if (!Directory.Exists(path_))
            {
                r_dt.Rows.Add(AdDtRow(R, "File path not found!"));
                return Ok(DataTableToJSONWithJSONNet(r_dt));
            }
            /*       String qNew = "S.AID, S.Barcode, S.StockName, S.Catg, S.Qty, S.Reorder, S.UName, S.Store, S.PackSize, S.CrStd,S.SPrice1, S.SPrice2, S.SPrice3, S.SPrice4,"+
    "ISNULL(S.D1, 0) AS D1, ISNULL(S.D2, 0) AS D2, ISNULL(S.D3, 0) AS D3, ISNULL(S.D4, 0) AS D4,S.FSPrice1, S.FSPrice2, S.FSPrice3, S.FSPrice4,"+
    "S.PkSale1, S.PkSale2, S.PkSale3, S.PkSale4,S.FPkSale1, S.FPkSale2, S.FPkSale3, S.FPkSale4,ISNULL(P.Price, 0) AS Price, ISNULL(P.FPrice, 0) AS FPrice,"+
    "S.DSP1, S.DSP2, S.DSP3, S.DSP4, ISNULL(S.PkUName, '') AS PkUName FROM TblStock AS S OUTER APPLY(SELECT TOP 1 D.Price, D.FPrice" +
    " FROM TblPurchase AS D WHERE D.Barcode = S.Barcode  AND D.Store = S.Store  AND D.rKey = S.rKey ORDER BY D.AID DESC) AS P";
             */

            String qNew = "S.AID, S.Barcode, S.StockName, S.Catg, S.Qty, S.Reorder, S.UName, S.Store, S.PackSize, S.CrStd,S.SPrice1, S.SPrice2, S.SPrice3, S.SPrice4,"+
    "ISNULL(S.D1, 0) AS D1, ISNULL(S.D2, 0) AS D2, ISNULL(S.D3, 0) AS D3, ISNULL(S.D4, 0) AS D4,S.FSPrice1, S.FSPrice2, S.FSPrice3, S.FSPrice4,"+
    "S.PkSale1, S.PkSale2, S.PkSale3, S.PkSale4,S.FPkSale1, S.FPkSale2, S.FPkSale3, S.FPkSale4,0 AS Price,0 AS FPrice,"+
    "S.DSP1, S.DSP2, S.DSP3, S.DSP4, ISNULL(S.PkUName, '') AS PkUName FROM TblStock AS S ";

           //String q_    = "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and D.rKey = S.rKey Order By AID DESC),0) As Price";
           // string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd," +
           //             "SPrice1,SPrice2,SPrice3,SPrice4," +
           //             "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4," +
           //             "FSPrice1,FSPrice2,FSPrice3,FSPrice4," +
           //             "PkSale1,PkSale2,PkSale3,PkSale4," +
           //             "FPkSale1,FPkSale2,FPkSale3,FPkSale4," +
           //             q_ + ", 0 as FPrice," +
           //             "DSP1,DSP2,DSP3,DSP4,ISNULL(PkUName,'') as PkUName";

            try
            {
                //Prepare the combined command
                string fullCommand = $"chcp 65001 & sqlcmd -S {SrvName},1433 -U sa -P {SrvPwd} -d {dbName} " +
                                     $"-Q \"SET NOCOUNT ON; SELECT {qNew}  WHERE rKey = '{rkey}' AND Store = N'{store}'\" " +
                                     $"-W -w 700 -s \"'\"";

                //string fullCommand = $"chcp 65001 & sqlcmd -S {SrvName},1433 -U sa -P {SrvPwd} -d {dbName} " +
                //                 $"-Q \"SET NOCOUNT ON; SELECT {QQ} FROM TblStock As S WHERE rKey = '{rkey}' AND Store = N'{store}'\" " +
                //                 $"-W -w 700 -s \"'\"";
                // Set process info
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + fullCommand)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    string error = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();

                    if (proc.ExitCode == 0)
                    {
                        // Write output as UTF-8 without BOM
                      //  string output = proc.StandardOutput.ReadToEnd();
                        string cleanOutput = output.Replace("Active code page: 65001\r\n", "");
                  //      File.WriteAllText(pth, cleanOutput, new UTF8Encoding(false));

                        System.IO.  File.WriteAllText(pth, cleanOutput, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

                        // Optional: Zip file
                        string pth_zip = Path.Combine(path_, $"StockFromMyStore_{rkey}.zip");
                        if (System.IO.File.Exists(pth_zip))
                            System.IO.File.Delete(pth_zip);

                        using (FileStream zipToOpen = new FileStream(pth_zip, FileMode.Create))
                        using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Update))
                        {
                            archive.CreateEntryFromFile(pth, fileName);
                        }

                        r_dt.Rows.Add(AdDtRow(R, ""));
                    }
                    else
                    {
                        r_dt.Rows.Add(AdDtRow(R, "sqlcmd error: " + error));
                    }
                }
            }
            catch (Exception ex)
            {
                r_dt.Rows.Add(AdDtRow(R, "Exception: " + ex.Message));
            }

            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{path_}")]
        [HttpGet]
        public IActionResult DownCDataCsvToPc_API(string SrvName, string SrvPwd, string dbName, string rkey, string path_)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.Add("AID", typeof(string));
            path_ = path_.Replace("^", "\\");
            string fileName = $"CustomerInfoDown_{rkey}.txt";
            string pth = Path.Combine(path_, fileName);

            DataRow R = r_dt.NewRow();
            if (!Directory.Exists(path_))
            {
                r_dt.Rows.Add(AdDtRow(R, "File path not found!"));
                return Ok(DataTableToJSONWithJSONNet(r_dt));
            }
            //"Select AID,CName,PhNo,Address,OAmt,0 as Balance,ISNULL(limitAmt,0) as limitAmt,Town from TblCProfile As S Where rKey = '" & RegKey & "' Order By AID DESC"
                string n_ = "AID,CName,PhNo,Address,OAmt,0 as Balance,ISNULL(limitAmt,0) as limitAmt,Town from TblCProfile ";
    //        String qNew = "S.AID, S.Barcode, S.StockName, S.Catg, S.Qty, S.Reorder, S.UName, S.Store, S.PackSize, S.CrStd,S.SPrice1, S.SPrice2, S.SPrice3, S.SPrice4," +
    //"ISNULL(S.D1, 0) AS D1, ISNULL(S.D2, 0) AS D2, ISNULL(S.D3, 0) AS D3, ISNULL(S.D4, 0) AS D4,S.FSPrice1, S.FSPrice2, S.FSPrice3, S.FSPrice4," +
    //"S.PkSale1, S.PkSale2, S.PkSale3, S.PkSale4,S.FPkSale1, S.FPkSale2, S.FPkSale3, S.FPkSale4,0 AS Price,0 AS FPrice," +
    //"S.DSP1, S.DSP2, S.DSP3, S.DSP4, ISNULL(S.PkUName, '') AS PkUName FROM TblStock AS S ";
            try
            {
                //Prepare the combined command
                //string fullCommand = $"chcp 65001 & sqlcmd -S {SrvName},1433 -U sa -P {SrvPwd} -d {dbName} " +
                //                     $"-Q \"SET NOCOUNT ON; SELECT {n_}  WHERE rKey = '{rkey}'\"" +
                //                     $"-W -w 700 -s \"'\"";

                string f_ = $"chcp 65001 & sqlcmd -S {SrvName},1433 -U sa -P {SrvPwd} -d {dbName} " +
                     $"-Q \"SET NOCOUNT ON; SELECT {n_}  WHERE rKey = '{rkey}'\" " +
                     $"-W -w 700 -s \"'\"";
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + f_)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    string error = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();

                    if (proc.ExitCode == 0)
                    {
                        string cleanOutput = output.Replace("Active code page: 65001\r\n", "");
                        System.IO.File.WriteAllText(pth, cleanOutput, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

                        // Optional: Zip file
                        string pth_zip = Path.Combine(path_, $"CustomerInfoDown_{rkey}.zip");
                        if (System.IO.File.Exists(pth_zip))
                            System.IO.File.Delete(pth_zip);

                        using (FileStream zipToOpen = new FileStream(pth_zip, FileMode.Create))
                        using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Update))
                        {
                            archive.CreateEntryFromFile(pth, fileName);
                        }

                        r_dt.Rows.Add(AdDtRow(R, ""));
                    }
                    else
                    {
                        r_dt.Rows.Add(AdDtRow(R, "sqlcmd error: " + error));
                    }
                }
            }
            catch (Exception ex)
            {
                r_dt.Rows.Add(AdDtRow(R, "Exception: " + ex.Message));
            }

            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        //Edit Price
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{OldStore}/{NewStore}/{RegAcNo}")]
        [HttpGet]
        public IActionResult UpdateStoreProcedure(string SrvName, string SrvPwd, string dbName, string rkey, string OldStore, string NewStore, string RegAcNo)
        {
            try
            {
                // 🔹 Decode connection
                string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
                string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
                string connStr = $"DATA SOURCE={Srv},1433; DATABASE={db}; User Id=sa; Password={Pwd};";
                string OldStore_ = OldStore.Replace("^", "/").Replace("§", "+");
                string NewStore_ = NewStore.Replace("^", "/").Replace("§", "+");

                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStore", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // 🔹 Strong typed parameters (recommended)
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@OldStore", SqlDbType.NVarChar).Value = OldStore_;
                    cmd.Parameters.Add("@NewStore", SqlDbType.NVarChar).Value = NewStore_;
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
        //Edit Price
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{Catg}/{Store}/{RegAcNo}/{Amount}")]
        [HttpGet]
        public IActionResult UpdatePricePurchaseListByPer( string SrvName, string SrvPwd, string dbName, string rkey, string Catg, string Store,   string RegAcNo, string Amount)
        {
            try
            {
                // 🔹 Decode connection
                string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
                string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

                string connStr = $"DATA SOURCE={Srv},1433; DATABASE={db}; User Id=sa; Password={Pwd};";

                // 🔹 Replace values
                string Catg_ = Catg.Replace("^", "/").Replace("§", "+");
                string Store_ = Store.Replace("^", "/").Replace("§", "+");

                // 🔹 Safe convert
                double Amt = 0;
                double.TryParse(Amount, out Amt);

                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStockPrice_ByPercent_Filter", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 🔹 Strong typed parameters (recommended)
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@Amount", SqlDbType.Float).Value = Amt;
                    cmd.Parameters.Add("@Store", SqlDbType.NVarChar).Value = Store_;
                    cmd.Parameters.Add("@Catg", SqlDbType.NVarChar).Value = Catg_;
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
        //public IActionResult UpdatePricePurchaseListByPer(string SrvName, string SrvPwd, string dbName, string rkey, string Catg,string Store,string RegAcNo,string Amount)
        //{
        //    string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
        //    string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
        //    string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
        //    SqlConnection con = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

        //    string Catg_ = Catg.Replace("^", "/");
        //    Catg_ = Catg_.Replace("§", "+");

        //    string Store_ = Store.Replace("^", "/");
        //    Store_ = Store_.Replace("§", "+");

        //    double Amt = Convert.ToDouble(Amount);
        //    DataTable dt = new DataTable();
        //    //bool isOk = false;
        //    try
        //    {
        //        if (con.State != ConnectionState.Open)
        //            con.Open();
        //        using (SqlCommand cmd = new SqlCommand("sp_UpdateStockPrice_ByPercent_Filter", con)) //sp_UpdateStockPriceByPercent
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@rKey", rkey);
        //            cmd.Parameters.AddWithValue("@Amount", Amt);
        //            cmd.Parameters.AddWithValue("@Store", Store_);
        //            cmd.Parameters.AddWithValue("@Catg",Catg_);
        //            cmd.Parameters.AddWithValue("@RegAcNo", RegAcNo);

        //            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        //            {
        //                da.Fill(dt);
        //            }
        //            return Ok(DataTableToJSONWithJSONNet(dt);
        //            //SqlParameter pOut = new SqlParameter("@IsSuccess", SqlDbType.Bit);
        //            //pOut.Direction = ParameterDirection.Output;
        //            //cmd.Parameters.Add(pOut);
        //            //if (con.State != ConnectionState.Open)
        //            //    con.Open();
        //            //cmd.ExecuteNonQuery();
        //            //isOk = pOut.Value != DBNull.Value && Convert.ToBoolean(pOut.Value);     
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("ExcuteConsign_SRtn Error: " + ex.Message);
        //        //return false;
        //        return null;
        //    }
        //    finally
        //    {
        //        if (con.State == ConnectionState.Open)
        //            con.Close();
        //    }
        //    //if (isOk)
        //    //{
        //    //    return Ok(new
        //    //    {
        //    //        message = "Update Complete",
        //    //        std = 0
        //    //    });
        //    //}
        //    //else
        //    //{
        //    //    return Ok(new
        //    //    {
        //    //        message = "Update fail!",
        //    //        std = 1
        //    //    });
        //    //}
        //}         


        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{Store}")]
        [HttpGet]
        public IActionResult ClosingShopInAdjustStock( string SrvName, string SrvPwd, string dbName,  string rkey, string Store)
        {
            try
            {
                string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
                string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

                string connStr = $"DATA SOURCE={Srv},1433; DATABASE={db}; User Id=sa; Password={Pwd};";
                string Store_ = Store.Replace("^", "/").Replace("§", "+");
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_FixStockAndPrice_SAFE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300; // 🔥 important
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@Store", SqlDbType.NVarChar).Value = Store_;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return Ok(DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("[action]")] //ဒီ
        public IActionResult chk_Rtn_qty_std([FromBody] RtnQtyRequest req)
        {
            try
            {
                string Srv = GlobalClass.UnHideKey(req.SrvName).Replace("£", "/");
                string Pwd = GlobalClass.UnHideKey(req.SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(req.DbName).Replace("£", "/");
                string connStr = $"DATA SOURCE={Srv},1433; DATABASE={db}; User Id=sa; Password={Pwd};";

                //-----------------------------------
                // Build DataTable (TVP)
                //-----------------------------------
                DataTable dt_val = new DataTable();
                dt_val.Columns.Add("AID", typeof(int));
                dt_val.Columns.Add("Qty", typeof(double));
                dt_val.Columns.Add("rKey", typeof(string));

                string[] aidArray = req.IdList.Split('§');
                string[] qtyArray = req.QList.Split('§');

                for (int i = 0; i < aidArray.Length; i++)
                {
                    if (!string.IsNullOrEmpty(aidArray[i]) && !string.IsNullOrEmpty(qtyArray[i]))
                    {
                        dt_val.Rows.Add(
                            Convert.ToInt32(aidArray[i]),
                            Convert.ToDouble(qtyArray[i]),
                            req.rKey
                        );
                    }
                }

                //-----------------------------------
                // Execute SP
                //-----------------------------------
                string rtn = "";

                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("chk_Rtn_qty_std", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300;

                    var tvp = cmd.Parameters.AddWithValue("@SaleItems", dt_val);
                    tvp.SqlDbType = SqlDbType.Structured;

                    cmd.Parameters.AddWithValue("@RegKey", req.rKey);
                    cmd.Parameters.AddWithValue("@VNo", req.VNo);

                    SqlParameter pOut = new SqlParameter("@return_value", SqlDbType.NVarChar, -1);
                    pOut.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(pOut);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    rtn = pOut.Value?.ToString() ?? "";
                }

                //-----------------------------------
                // Return result
                //-----------------------------------
                return Ok(new
                {
                    success = string.IsNullOrEmpty(rtn),
                    message = rtn
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }



        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{Store}/{idate}")]
        [HttpGet]
        public IActionResult ClosingShopRptBalance_logout(string SrvName, string SrvPwd, string dbName, string rkey, string Store,string idate)
        {   
                string d_ = idate.Replace("^", "/");
                d_ = d_.Replace("§", "+");
                string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
                string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
                    //  cmd.Parameters.AddWithValue("@LoginStore", LoginStore);
                string connStr = $"DATA SOURCE={Srv},1433; DATABASE={db}; User Id=sa; Password={Pwd};";
                string Store_ = Store.Replace("^", "/").Replace("§", "+");
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_RptBalance_logout", con))                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300; // 🔥 important
                    cmd.Parameters.AddWithValue("@rKey", rkey);
                    cmd.Parameters.AddWithValue("@Store", Store_);
                    cmd.Parameters.AddWithValue("@IDate", d_);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return Ok(DataTableToJSONWithJSONNet(dt));   
        }

        //End Price
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{qy}/{rkey}")]
        [HttpGet]
        public IActionResult RptStock_Down(string SrvName, string SrvPwd, string dbName, string qy, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,";
            QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,";
            QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,";
            QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,";
            QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,";
            QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,";
            QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "' Order By AID DESC),0) As Price,";
            QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "'  Order By AID DESC),0) As FPrice,";
            QQ = QQ + "DSP1,DSP2,DSP3,DSP4,ISNULL(PkUName,'') as PkUName";
            string sq = "Select " + QQ + " From TblStock As S " + q_;
           // Dim str As String = "Select  " + QQ + " From TblStock As S Where rKey = '" & rkey & "'" + qySql;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //End
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{qy}")]
        [HttpGet]
        public IActionResult RptStock(string SrvName, string SrvPwd, string dbName,string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string Stro = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,";
            Stro = Stro + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,D1,D2,D3,D4,";
            Stro = Stro + "PkSale1,PkSale2,PkSale3,PkSale4,";
            Stro = Stro + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,";

            Stro = Stro + "(SPrice1 * Qty) As sp1,(SPrice2  * Qty) As sp2,(SPrice3 * Qty) As sp3,(SPrice4 * Qty) As sp4,";
            Stro = Stro + "(FSPrice1 * Qty) As fsp1,(FSPrice2 * Qty) As fsp2,(FSPrice3 * Qty) As fsp3,(FSPrice4 * Qty) As fsp4,";
            Stro = Stro + "(PkSale1 * Qty) As pksp1,(PkSale2 * Qty) As pksp2,(PkSale3 * Qty) As pksp3,(PkSale4  * Qty) As pksp4,";
            Stro = Stro + "(FPkSale1 * Qty) As fpksp1,(FPkSale2 * Qty) As fpksp2,(FPkSale3 * Qty) As fpksp3,(FPkSale4  * Qty) As fpksp4,";
            //End
            Stro = Stro + "CASE WHEN PackSize > 0 THEN CONVERT(varchar(10), (CONVERT(int, Qty) / CONVERT(int, PackSize))) ELSE '' END + N' ပါကင်' + ' ' +";
            Stro = Stro + " CASE WHEN PackSize > 0 THEN CONVERT(varchar(10), (CONVERT(int, Qty) % CONVERT(int, PackSize))) ELSE '' END + ' ' +  UName as pk,";
            string sq = "Select " + Stro + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " + q_;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{qy}")]
        [HttpGet]
        public IActionResult RptStock_V58(string SrvName, string SrvPwd, string dbName, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string d = "ISNULL(CASE  WHEN ISNULL(PackSize,0) > 0 AND CONVERT(INT, PackSize) > 0  THEN CONVERT(VARCHAR(10), CONVERT(INT, Qty) / NULLIF(CONVERT(INT, PackSize),0))   + ' ' + ISNULL(PkUName,'')   + ' '" +
 " + CONVERT(VARCHAR(10), CONVERT(INT, Qty) % NULLIF(CONVERT(INT, PackSize),0))   + ' ' + ISNULL(UName,'')   ELSE ''   END,'') AS pk,";
            String Stro  = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,ISNULL(PkUName,'') As PkUName,";
            Stro = Stro + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,D1,D2,D3,D4,";
            Stro = Stro + "PkSale1,PkSale2,PkSale3,PkSale4,";
            Stro = Stro + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,";
            Stro = Stro + "(SPrice1 * Qty) As sp1,(SPrice2  * Qty) As sp2,(SPrice3 * Qty) As sp3,(SPrice4 * Qty) As sp4,";
            Stro = Stro + "(FSPrice1 * Qty) As fsp1,(FSPrice2 * Qty) As fsp2,(FSPrice3 * Qty) As fsp3,(FSPrice4 * Qty) As fsp4,";
            Stro = Stro + "(PkSale1 * Qty) As pksp1,(PkSale2 * Qty) As pksp2,(PkSale3 * Qty) As pksp3,(PkSale4  * Qty) As pksp4,";
            Stro = Stro + "(FPkSale1 * Qty) As fpksp1,(FPkSale2 * Qty) As fpksp2,(FPkSale3 * Qty) As fpksp3,(FPkSale4  * Qty) As fpksp4," + d;
            //           Stro = Stro + "ISNULL(CASE WHEN PackSize > 0 THEN CONVERT(varchar(10), (CONVERT(int, Qty) / CONVERT(int, PackSize))) ELSE '' END + PkUName + ' ' + ";
            //Stro = Stro + "Case WHEN PackSize > 0 THEN CONVERT(varchar(10), (CONVERT(int, Qty) % CONVERT(int, PackSize))) + ' ' +  UName ELSE '' END,'')  as pk,";
                String sq  = "Select " + Stro + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " + q_ ;

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale(string SrvName, string SrvPwd, string dbName, string rkey,string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db+ "; User Id =sa; Password =" + Pwd + ";");
            string SupName = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" + rkey + "'),'') As CName,Counter,Cashier,(Qty * ((Price - Discount) - PPrice)) as gProfit,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,";
            sq = sq + "ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal,Catg,UName,SaleType,ISNULL(ChCustomer,'') As ChCustomer from TblSale As S " + newQy + q_ + " and Qty <> 0 Order By AID ASC";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSaleV72(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            q_ = q_.Replace("«", "%");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
           // string SupName = "ISNULL((Select Top(1) D1.CName + ',' + D1.PhNo + ',' + ISNULL(D1.Town,'')  from TblCProfile As D1 where D1.AID = S.CID and rKey = '" + rkey + "'),'') As CName,Counter,Cashier,ISNULL((Qty * ((Price - Discount) - ISNULL(PPrice,0))),0) as gProfit,";// (Qty * ((Price - Discount) - PPrice)) as gProfit,";
            string SupName = "'' as CName,Counter,Cashier,ISNULL((Qty * ((Price - Discount) - ISNULL(PPrice,0))),0) as gProfit,";// (Qty * ((Price - Discount) - PPrice)) as gProfit,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,";
            sq = sq + "ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal,Catg,UName,SaleType,ISNULL(ChCustomer,'') As ChCustomer,ISNULL(SPName,'') as SPName from TblSale As S " + newQy + q_ + " and Qty <> 0 Order By AID ASC";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}/{St_ProfitSys}")]
        [HttpGet]
        public IActionResult RptSaleV13(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy,string St_ProfitSys)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            q_ = q_.Replace("«", "%");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string edQry = q_;
            if (q_.Contains("and S.ChCustomer = N"))
            {
                int position = q_.IndexOf("and S.ChCustomer");
                //string part = text.Substring(0, 5); " and rKey = 'mPosReg7044' and Store = N'Main Store' and ChCustomer = N'ကိုစိုး'"
                if (position > 0)
                {
                    string part = q_.Substring(position);
                    string prv_qry = q_.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                        //if (g2.Contains(",%"))
                        //{
                        //Dim str As String = "N'ဒေါ်ပပ'"
                        //str = str.Substring(0, str.Length - 1) & "%'"

                        //string g3 = g2.Substring(0, g2.Length - 1) + "%'";
                        //edQry = prv_qry + "and  S.ChCustomer like " + g3 + "";

                        edQry = prv_qry + "AND LEFT(S.ChCustomer, CHARINDEX(',', S.ChCustomer + ',') -1) = " + g2;
                        //edQry = prv_qry + "and (ChCustomer like " + g2 + "  or  ChCustomer = " + g3 + ")";
                        //}
                    }
                }
            }
                        String Profit = "ISNULL((Qty * ((Price - Discount) - ISNULL(PPrice,0))),0) as gProfit,";
                if (St_ProfitSys=="1")      Profit = "ISNULL((Qty * ((Price - Discount) - ISNULL(PPriceLP,0))),0) as gProfit,";
            string SupName = "'' as CName,Counter,Cashier, " + Profit;

            //TblCProfile  CName
            string n_ = "(CASE WHEN ISNULL(ChCustomer,'') = '' THEN (Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" +
                rkey + "') ELSE ChCustomer END) As ChCustomer";

            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,"+
                "ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal,"+
                "Catg,UName,SaleType,ISNULL(SPName,'') as SPName,"+ n_  + " from TblSale As S " + newQy + //ISNULL(ChCustomer,'') As ChCustomer,
                edQry + " and Qty <> 0 Order By AID ASC";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale3(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string A1 = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo) As IDate,";
            string A2 = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo) As Store,";
            string A3 = "ISNULL((Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo),'') As CName,";
             string sq = "Select " + A1 + A2 + A3  + "ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,";
            sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal from TblSale As S " + newQy + q_ + " and Qty <> 0 Group By VNo";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale3V72(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");

            //New Adding
            string edQry = q_;
            if (q_.Contains("and S.ChCustomer = N"))
            {
                int position = q_.IndexOf("and S.ChCustomer");
                if (position > 0)
                {
                    string part = q_.Substring(position);
                    string prv_qry = q_.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                          string g3 = g2.Substring(0, g2.Length - 1) + "%'";
                        edQry = prv_qry + "and  S.ChCustomer like " + g3 + "";
                    }
                }
            }
            //End Adding
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            //string A1 = "(Select Top(1) D.IDate from TblSale As D where D.VNo = S.VNo) As IDate,";
            //string A2 = "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo) As Store,";
            //string A3 = "ISNULL((Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo),'') As CName,";
            //string A4 = "ISNULL((Select Top(1) D.SPName from TblSale As D where D.VNo = S.VNo),'') As SPName,";
            //string sq = "Select " + A1 + A2 + A3 + A4 + "ROW_NUMBER() OVER(ORDER BY Max(AID) ASC) AS Row,VNo,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,";
            //sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal from TblSale As S " + newQy + edQry + " and Qty <> 0 Group By VNo  Order by Max(AID) ASC";

            //New 
            string qry = "SELECT  ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,VNo,IDate,Store,CName,SPName,Qty,Total,DisTotal" +
" FROM (SELECT  MAX(AID) AS AID,VNo,MIN(IDate) AS IDate,MAX(Store) AS Store,MAX(ISNULL(ChCustomer, '')) AS CName," +
"MAX(ISNULL(SPName, '')) AS SPName,SUM(Qty) AS Qty,ROUND(SUM(Qty * (Price - Discount)),2) AS Total," +
"ROUND(SUM(Qty * ISNULL(Discount,0)),2) AS DisTotal   FROM TblSale AS S  " + newQy + edQry + "  AND Qty <> 0  GROUP BY VNo) T ORDER BY AID ASC;";
            //End

            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale4(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
           string SupName = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID),'') As CName,Counter,Cashier,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,CONVERT(varchar(10),IDate,103) As IDate,VNo,Qty,ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,";
            sq = sq + "ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal,Catg,UName,SaleType,ISNULL(ChCustomer,'') As ChCustomer from TblSale As S " + newQy + q_ + " and Qty <> 0 Order By AID ASC";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale4V72(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string SupName = "''  As CName,Counter,Cashier,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,CONVERT(varchar(10),IDate,103) As IDate,VNo,Qty,ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,";
            sq = sq + "ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal,Catg,UName,SaleType,ISNULL(ChCustomer,'') As ChCustomer,ISNULL(SPName,'') As SPName from TblSale As S " + newQy + q_ + " and Qty <> 0 Order By AID ASC";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale4V2026(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //" and S.rKey = 'mPosReg3126' and S.Store = N'Main Store' and S.ChCustomer = N'စု'"'

            //if (q_.Contains("and S.ChCustomer = N"))
            //{
            //    int position = q_.IndexOf("and S.ChCustomer");
            //    //string part = text.Substring(0, 5); " and rKey = 'mPosReg7044' and Store = N'Main Store' and ChCustomer = N'ကိုစိုး'"
            //    if (position > 0)
            //    {
            //        string part = q_.Substring(position);
            //        string prv_qry = q_.Replace(part, "");
            //        int p2 = part.IndexOf("N'");
            //        if (p2 > 0)
            //        {
            //            string g2 = part.Substring(p2);
            //            edQry = prv_qry + "AND LEFT(S.ChCustomer, CHARINDEX(',', S.ChCustomer + ',') -1) = " + g2;

            //        }
            //    }
            //}

            string n_ = "SELECT  ISNULL(C.CName,'') AS CName, S.Counter,S.Cashier,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row," +
                "S.Barcode, S.StockName,S.Store,CONVERT(varchar(10), S.IDate, 103) AS IDate,S.VNo,S.Qty,ROUND(S.Price,2) AS Price," +
                "ROUND((S.Qty * (S.Price - S.Discount)),2) AS Total,ROUND((S.Qty * ISNULL(S.Discount,0)),2) AS DisTotal,S.Catg, S.UName," +
                "S.SaleType,ISNULL(S.ChCustomer,'') AS ChCustomer,ISNULL(SPName,'') As SPName FROM TblSale AS S LEFT JOIN TblCProfile AS C  ON C.AID = S.CID " +
                "AND C.rKey = S.rKey " + newQy + q_ + " and Qty <> 0 Order By S.AID ASC";
            //"WHERE   S.rKey = @rKey AND S.Qty <> 0 ORDER BY    S.AID ASC; " +

            da = new SqlDataAdapter(n_, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale5(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string A1 = "ISNULL((Select top (1) D1.Qty From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),0) As SQty,";
            string A2 = "ISNULL((Select top (1) D1.StockName From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),'Services') As SName,";
            string A3 = "ISNULL((Select top (1) D1.Catg From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),'Services') As Cg,";
            string sq = "Select " + A1 + A2 + A3 + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,Barcode,Store,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,";
            sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal from TblSale As S " + newQy + q_ + " and Qty <> 0  and S.Barcode <> '' GROUP By S.Barcode,S.Store,S.rKey Order by S.Barcode ASC";
            //" WHERE   S.rKey = @rKey  AND S.Barcode <> ''" +
            //            string n_ = "SELECT  ISNULL(ST.Catg, 'Services') AS Cg, ISNULL(ST.StockName, 'Services') AS SName, ISNULL(ST.Qty, 0) AS SQty,ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row," +
            //"S.Barcode,S.Store,SUM(S.Qty) AS Qty,ROUND(SUM(S.Qty * (S.Price - S.Discount)),2) AS Total,ROUND(SUM(S.Qty * ISNULL(S.Discount,0)),2) AS DisTotal  " +
            //" FROM TblSale AS S LEFT JOIN TblStock AS ST ON ST.Barcode = S.Barcode   AND ST.Store   = S.Store  AND ST.rKey  = S.rKey " + newQy + q_ +
            //" GROUP BY S.Barcode,S.Store,S.rKey,ST.Catg,ST.StockName,ST.Qty ORDER BY  S.Barcode ASC;"; 
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptSale5v2026(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //string A1 = "ISNULL((Select top (1) D1.Qty From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),0) As SQty,";
            //string A2 = "ISNULL((Select top (1) D1.StockName From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),'Services') As SName,";
            //string A3 = "ISNULL((Select top (1) D1.Catg From TblStock As D1 Where D1.Barcode = S.Barcode and D1.Store =S.Store and D1.rKey = S.rKey),'Services') As Cg,";
            //string sq = "Select " + A1 + A2 + A3 + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,Barcode,Store,Sum(Qty) As Qty,ROUND(SUM((Qty * (Price - Discount))),2) as Total,";
            //sq = sq + "ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal from TblSale As S " + newQy + q_ + " and Qty <> 0  and S.Barcode <> '' GROUP By S.Barcode,S.Store,S.rKey Order by S.Barcode ASC";
            //" WHERE   S.rKey = @rKey  AND S.Barcode <> ''" +

            string n_ = "SELECT  ISNULL(ST.Catg, 'Services') AS Cg, ISNULL(ST.StockName, 'Services') AS SName, ISNULL(ST.Qty, 0) AS SQty,ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row," +
"S.Barcode,S.Store,SUM(S.Qty) AS Qty,ROUND(SUM(S.Qty * (S.Price - S.Discount)),2) AS Total,ROUND(SUM(S.Qty * ISNULL(S.Discount,0)),2) AS DisTotal  " +
" FROM TblSale AS S LEFT JOIN TblStock AS ST ON ST.Barcode = S.Barcode   AND ST.Store   = S.Store  AND ST.rKey  = S.rKey " + newQy + q_ +
" GROUP BY S.Barcode,S.Store,S.rKey,ST.Catg,ST.StockName,ST.Qty ORDER BY  S.Barcode ASC;";

            da = new SqlDataAdapter(n_, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{dt}/{qy}")]
        [HttpGet]
         public IActionResult RptSale_BSelItm(string SrvName, string SrvPwd, string dbName,string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string newQy = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select ROW_NUMBER() OVER(ORDER BY Sum(Qty) ASC) AS Row,Max(Barcode) As Barcode,Store,Max(StockName) As StockName,";
            sq = sq + "Max(Catg) As Catg,Max(UName) As UName,Sum(Qty) As Qty,Sum((Price - Discount) *  (Qty)) as Amt  From TblSale ";
            sq = sq + newQy + q_ + " And (Barcode Is Not NULL) And (Barcode <> '') and Qty <> 0  Group By Barcode,Store";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptPurchase(string SrvName, string SrvPwd, string dbName,string rkey,string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string dt_format = dt.Replace("^", "/");
           SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string SupName = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" + rkey + "'),'') As SName,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,FPrice,(Qty * Price) as Total,";
            sq = sq + "(Qty * ISNULL(FPrice,0)) as FTotal,Catg,UName,Remark,CrRate from TblPurchase As S " + dt_format + q_ + " and Qty <> 0 Order by AID ASC";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptPurchase6_2(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string dt_format = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string SupName = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" + rkey + "'),'') As SName,";
            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,FPrice,(Qty * Price) as Total,";
            sq = sq + "(Qty * ISNULL(FPrice,0)) as FTotal,Catg,UName,Remark,CrRate,ISNULL(Ch_sup,'') As Ch_sup from TblPurchase As S " + dt_format + q_ + " and Qty <> 0 Order by AID ASC";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptPurchase78(string SrvName, string SrvPwd, string dbName, string rkey, string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            string dt_format = dt.Replace("^", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //New Adding
            //and rKey = 'mPosReg9' and Store = N'Main Store' and S.Ch_sup = N'ရှန်းရှန်း'
           String edQry = q_;
            if (q_.Contains("and S.Ch_sup = N"))
            {
                int position = q_.IndexOf("and S.Ch_sup");
                //string part = text.Substring(0, 5);
                if (position > 0)
                {
                    string part = q_.Substring(position);
                    string prv_qry = q_.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                        string dr= "(Select Top(1) D1.AID from TblSProfile As D1 where D1.SName = " + g2 + " and rKey = '" + rkey + "')";
                        edQry = prv_qry + "and (S.Ch_sup = " + g2 + "  or  S.SID = " + dr + ")";
                        //if (g2.Contains(",%"))
                        //{
                        //    string g3 = g2.Replace(",%", "");
                        //    edQry = prv_qry + "and (ChCustomer like " + g2 + "  or  ChCustomer = " + g3 + ")";
                        //}
                    }
                }
            }
            //End Adding

            string n_ = "(CASE WHEN ISNULL(Ch_sup,'') = '' THEN (Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" + rkey + "') ELSE Ch_sup END) As Ch_sup";
                  string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,FPrice,(Qty * Price) as Total,";
            sq = sq + "(Qty * ISNULL(FPrice,0)) as FTotal,Catg,UName,Remark,CrRate," + n_ + " from TblPurchase As S " + dt_format + edQry + " and Qty <> 0 Order by AID ASC"; 

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult RptAllSup(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
             string PAmt = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "' Group By D1.SAID),0)";
            string BuyAmt = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" + rkey + "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - ";
            string PAmtC = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "' Group By D1.SAID),0)";
            string BuyAmtC = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID and rKey = '" + rkey + "' Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - ";
            string sq = "Select round((" + BuyAmt + PAmt + "),2) As Blc,round((" + BuyAmtC + PAmtC + "),2) As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,Address,AID,OAmt,FAmt,Remark from TblSProfile As S  Where  rKey = '" + rkey + "'" ;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult RptAllCust(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string Q1 = "round(((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)),2) As Blc";
            string sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,0 As FAmt,Remark from TblCProfile As S Where rKey = '" + rkey + "'" ;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult RptAllCustV15(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string Q1 = "round(((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)),2) As Blc";
            string sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,0 As FAmt,Remark,ISNULL(limitAmt,0) as limitAmt from TblCProfile As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{store}/{qry}")]
        [HttpGet]
        public IActionResult RptAllSup_v2(string SrvName, string SrvPwd, string dbName, string rkey, string store,string qry)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string Q_ = store.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            Q_ = Q_.Replace("£", "%");

            string Qy_ = qry.Replace("^", "/");
            Qy_ = Qy_.Replace("§", "+");
            Qy_ = Qy_.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
                       //New
            string Stq = "";
            string st_Oamt1 = " +  ISNULL(S.OAmt,0)";
            string st_Oamt2 = " +  ISNULL(S.FAmt,0)";
            if (Q_ != "")
            {
                Stq = " and D1.Store = N'" + Q_ + "'";
                st_Oamt1 = "";
                st_Oamt2 = "";
            }
            string PAmt = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + Stq + " Group By D1.SAID),0)";
            string BuyAmt = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + Stq + " Group by D1.SID),0)" + st_Oamt1 + ") - ";
            string PAmtC = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + Stq + " Group By D1.SAID),0)";
            string BuyAmtC = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + Stq + " Group by D1.SID),0)" + st_Oamt2 + ") - ";
           string sq = "Select (" + BuyAmt + PAmt + ") As Blc,(" + BuyAmtC + PAmtC + ") As Blc2,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,SName,PhNo,";
            sq = sq + "Address,AID,OAmt,FAmt,Remark from TblSProfile As S  Where AID > 0 and rKey = '" + rkey + "'" + Qy_;
            //End
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{store}/{qry}")]
        [HttpGet]
        public IActionResult RptAllSup_v2All(string SrvName, string SrvPwd, string dbName, string rkey, string store, string qry)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string Q_ = store.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            Q_ = Q_.Replace("£", "%");

            string Qy_ = qry.Replace("^", "/");
            Qy_ = Qy_.Replace("§", "+");
            Qy_ = Qy_.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //New
            string Stq = "";
            string st_Oamt1 = " +  ISNULL(S.OAmt,0)";
            if (Q_ != "")
            {
                Stq = " and D1.Store = N'" + Q_ + "'";
                st_Oamt1 = "";
            }
            string Q1 = "((ISNULL((Select  Sum((D1.Price - ISNULL(Discount,0)) * D1.Qty) As Amt from TblSale As D1 where D1.CID = S.AID " + Stq + " Group By D1.CID),0)" + st_Oamt1 + ") ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID " + Stq + " Group By D1.CAID),0)) As Blc";
            string sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,";
            sq = sq + "0 As FAmt,Remark,ISNULL(limitAmt,0) as limitAmt from TblCProfile As S  Where AID > 0  and rKey = '" + rkey + "'" + Qy_;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qry}")]
        [HttpGet]
        public IActionResult RptAllCust_v2(string SrvName, string SrvPwd, string dbName, string rkey, string qry)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string Q_ = qry.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string Q1 = "round(((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)),2) As Blc";
            string sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,0 As FAmt,Remark from TblCProfile As S Where rKey = '" + rkey + "'" + Q_;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qry}")]
        [HttpGet]
        public IActionResult RptAllCust_v2V15(string SrvName, string SrvPwd, string dbName, string rkey, string qry)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string Q_ = qry.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            Q_ = Q_.Replace("£", "%");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string Q1 = "round(((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)),2) As Blc";
            string sq = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,AID,(CName) as SName,PhNo,Address,OAmt," + Q1 + ",0 as Blc2,0 As FAmt,Remark,ISNULL(limitAmt,0) as limitAmt from TblCProfile As S Where rKey = '" + rkey + "'" + Q_;
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{SName}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptByCust(string SrvName, string SrvPwd, string dbName, string rkey,string SName,string dt,string qy)
        {
            string newQy = "";
            if (dt != "none")
            {
                newQy = dt.Replace("^", "/");
            }
            string q_ = qy.Replace("^", "/");
            string S_ = SName.Replace("^", "/");
            q_ = q_.Replace( "§", "+");
            S_ = S_.Replace("§", "+");

            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string SupName = " and (S.CID) = (Select Top(1) AID From TblCProfile Where CName = N'" + S_ + "'  and rKey = '" + rkey + "')";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,(Qty * (Price - Discount)) as Total,(Qty *  Discount) as Dis from TblSale As S ";
            sq = sq  + q_ + SupName + newQy;
            da = new SqlDataAdapter(sq + " and S.Qty <> 0", conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}/{SName}/{dt}")]
        [HttpGet]
        public IActionResult RptByCustSub(string SrvName, string SrvPwd, string dbName, string rkey, string qy, string SName,string dt)
        {
            string newQy = "";
            if (dt != "none")
            {
                newQy = dt.Replace("^", "/");
            }
            string q_ = qy.Replace("^", "/");
            string S_ = SName.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            S_ = S_.Replace("§", "+");
            //    da = New SqlDataAdapter(sq + " and (InAmt > 0 or DisAmt > 0 or OutAmt > 0)", conn)'
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string SupName = " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" + S_ + "' and rKey = '" + rkey + "')";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,InAmt,DisAmt,Abt,Remark,Store,AID,OutAmt from TblBalance As S ";
            sq = sq + q_ + SupName + newQy + " and (InAmt > 0 or DisAmt > 0 or OutAmt > 0)";
            da = new SqlDataAdapter(sq , conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{SName}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptBySup(string SrvName, string SrvPwd, string dbName, string rkey, string SName, string dt,string qy)
        {
            string newQy = "";
            if (dt != "none")
            {
                newQy = dt.Replace("^", "/");
            }
            string q_ = qy.Replace("^", "/");
            string S_ = SName.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            S_ = S_.Replace("§", "+");
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string SupName = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" + S_ + "'  and rKey = '" + rkey + "')";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,FPrice,(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S ";
            sq = sq + q_ + SupName + newQy;
            da = new SqlDataAdapter(sq + " and S.Qty <> 0", conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{SName}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptBySupSub(string SrvName, string SrvPwd, string dbName, string rkey, string SName, string dt, string qy)
        {
            string newQy = "";
            if (dt != "none")
            {
                newQy = dt.Replace("^", "/");
            }            
            string S_ = SName.Replace("^", "/");
            string q_ = qy.Replace("^", "/");
            q_ = q_.Replace("§", "+");
            S_ = S_.Replace("§", "+");
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
             string SupName = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" + S_ + "' and rKey = '" + rkey + "')";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store,AID from TblBalance As S ";
            sq = sq + q_ + SupName + newQy;
            //+ " and (OutAmt > 0 or OutAmtC > 0 or DisAmt > 0 or DisAmtC > 0)"
            da = new SqlDataAdapter(sq , conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{dt}/{qy}")]
        [HttpGet]
        public IActionResult RptInOut(string SrvName, string SrvPwd, string dbName,string dt, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string newQy = dt.Replace("^", "/");
            string Q_ = qy.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string Sq_ = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,Abt,(OutAmt - DisAmt) As OAmt,(OutAmtC - DisAmtC) As OAmtC,";
            Sq_ = Sq_ + "(InAmt - DisAmt) As IAmt,Remark,Store from TblBalance As S " + Q_ + newQy + " and Edit_Std = '0' and SAID = '0' and CAID = '0' Order By IDate";
            da = new SqlDataAdapter(Sq_, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{regKey}/{dt1}/{dt2}/{store}/{cury}")]
        [HttpGet]
         public IActionResult RptBalance(string SrvName, string SrvPwd, string dbName, string regKey, string dt1, string dt2, string store,string cury)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            string Dt = dt1.Replace("^", "/");
            string DtR = dt2.Replace("^", "/");
            string Sstore = store.Replace("^", "/");
            Sstore = Sstore.Replace("§", "+");
            string St = "";
            string Sub_Qry = "";
            string Grp_Store = "";
         if (Sstore != "none") 
             {
                St = " and Store = N'" + Sstore + "'";
                Sub_Qry = " and  D1.Store = S.Store";
                Grp_Store = " Group By Store ";
              }
         else
            {
                Sstore = "အားလုံး";
            }
            int i = 1;
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + pwd + ";");
            //Stock
            string Stro = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" + regKey + "'" + Sub_Qry + "),0) As RemAmt,";
            string P1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmt,";
            string BkP1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As bkPAmt,";
            string P2 = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQty,";
            string P1F = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmtF,";
            string P2F = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQtyF,";
            string S01 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH'),0) As CrdSAmt,";//Edit
            string S011 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH' and Barcode <> ''),0) As CrdSAmtNoSrv,"; //New Adding
            string S1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SAmt,";
            string S6 = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvAmt,";
            string BSale = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and CashType <> 'CASH'" + Dt + Sub_Qry + "),0) As BkSAmt,"; //Edit
            string S2 = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SQty,";
            string S3 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SDisc,";
            string S5 = "ISNULL((Select  Sum(Qty * ((Price - Discount) - PPrice)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SProfit,";
            string PR1 = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmt,";
            string PR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQty,";
            string PR3 = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmtF,";
            string PR4 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQtyF,";
            string SR1 = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRAmt,";
            string SR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRQty,";
            string Sq_ = "Select " + PR1 + PR2 + PR3 + PR4 + SR1 + SR2 + S01 + S011 + S1 + S2 + S3 + S5 + S6 + BSale + P1 + BkP1 + P2 + P1F + P2F + Stro + "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" + regKey + "'" + St + Grp_Store;
            da = new SqlDataAdapter(Sq_, conn_hr);
            DataRow R = r_dt.NewRow();
            da.Fill(ds, "E");
            for (int k = 0; k < ds.Tables["E"].Rows.Count ; k++)
            {
               // double dd = Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R,i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["RemAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R,i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQty"]), Sstore));
                //bank
                double PurAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmt"]);
                double Bkpur = Convert.ToDouble(ds.Tables["E"].Rows[k]["bkPAmt"]);
                if (Bkpur > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore));
                }
                //end bank
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore));
                i += 1;
                //Check Currency
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmtF"]), Sstore));
                    i += 1;
                    }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R,i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                double c_Sale = Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmtNoSrv"]);
             if (c_Sale <0 )
                {
                    c_Sale = 0;
                }
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", c_Sale, Sstore));
                // 'BkSAmt'
                double tSale = Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["SDisc"]);
                double bSale = Convert.ToDouble(ds.Tables["E"].Rows[k]["BkSAmt"]);
                if (bSale > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bSale, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bSale), Sstore));
                }
                //End
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R,i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", Convert.ToDouble(ds.Tables["E"].Rows[k]["SDisc"]), Sstore));
               
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables["E"].Rows[k]["SProfit"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                 R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRAmt"]), Sstore));
                i += 1;
            }
            //Customer

            double CAmt = 0;//Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
           string PAmt = " ISNULL((Select Sum((ISNULL(InAmt,0) + ISNULL(DisAmt,0)) - ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + regKey + "'" + St + " Group By D1.CAID),0)";
           string BuyAmt = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" + regKey + "'" + St + " Group by D1.CID),0) +  ISNULL(S.OAmt,0)) - ";
           string Sq_c = "Select ISNULL((" + BuyAmt + PAmt + "),0) As Blc from TblCProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_c, conn_hr);
            da.Fill(ds, "A");
            for (int j = 0; j < ds.Tables["A"].Rows.Count; j++)
            {
                CAmt += Convert.ToDouble(ds.Tables["A"].Rows[j]["Blc"]);
            }
             R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, ""));
            i += 1;

            string Sq_cIO = "Select ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(InAmt,0)),0)  As Blc from TblBalance As S Where rKey = '" + regKey + "' and CAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_cIO, conn_hr);
            da.Fill(ds, "B");
            for (int j = 0; j < ds.Tables["B"].Rows.Count; j++)
            {
                 R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["DAmt"]), Sstore));
                i += 1;
            }
            //Supplier
            double SupAmt = 0;
            double SupAmtF = 0;
            string PAmtS = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtS = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "' Group by D1.SID),0) +  ISNULL(S.OAmt,0)) - ";
            string PAmtCS = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtCS = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "'  Group by D1.SID),0) +  ISNULL(S.FAmt,0)) - ";
            string Sq_s = "Select (" + BuyAmtS + PAmtS + ") As Blc,(" + BuyAmtCS + PAmtCS + ") As Blc2 from TblSProfile As S Where rKey = '" + regKey + "'";
                da = new SqlDataAdapter(Sq_s, conn_hr);
            da.Fill(ds, "C");
            for (int j = 0; j < ds.Tables["C"].Rows.Count; j++)
            {
                SupAmt += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc"]);
                SupAmtF += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc2"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, ""));
            i += 1;
            if (cury != "None")
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" + cury + ")", SupAmtF, ""));
                i += 1;
            }
            //
             string Sq_sIO = "Select ISNULL(Sum(ISNULL(DisAmtC,0)),0) As DAmtC,ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As Blc,";
            Sq_sIO = Sq_sIO + "ISNULL(Sum(ISNULL(OutAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" + regKey + "' and SAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_sIO, conn_hr);
            da.Fill(ds, "D");
            for (int j = 0; j < ds.Tables["D"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc2"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmtC"]), Sstore));
                    i += 1;
                }
            }

            //Uasge
            string Sq_use = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 1";
            da = new SqlDataAdapter(Sq_use, conn_hr);
            da.Fill(ds, "F");
            for (int j = 0; j < ds.Tables["F"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables["F"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["F"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //Damage
            string Sq_Dmg = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 2";
            da = new SqlDataAdapter(Sq_Dmg, conn_hr);
            da.Fill(ds, "G");
            for (int j = 0; j < ds.Tables["G"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး အရေအတွက်", Convert.ToDouble(ds.Tables["G"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["G"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //InOut
            string Sq_IO = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" + regKey + "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" + Dt + St;
            da = new SqlDataAdapter(Sq_IO, conn_hr);
            da.Fill(ds, "H");
            for (int j = 0; j < ds.Tables["H"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" + cury + ")", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmtC"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["IAmt"]), Sstore));
                i += 1;
            }
            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{regKey}/{dt1}/{dt2}/{store}/{cury}")]
        [HttpGet]
        public IActionResult RptBalance_63(string SrvName, string SrvPwd, string dbName, string regKey, string dt1, string dt2, string store, string cury)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            string Dt = dt1.Replace("^", "/");
            string DtR = dt2.Replace("^", "/");
            string Sstore = store.Replace("^", "/");
            Sstore = Sstore.Replace("§", "+");
            string St = "";
            string Sub_Qry = "";
            string Grp_Store = "";
            if (Sstore != "none")
            {
                St = " and Store = N'" + Sstore + "'";
                Sub_Qry = " and  D1.Store = S.Store";
                Grp_Store = " Group By Store ";
            }
            else
            {
                Sstore = "အားလုံး";
            }
            int i = 1;
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + pwd + ";");
            //Stock
            string Stro = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" + regKey + "'" + Sub_Qry + "),0) As RemAmt,";
            string P1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmt,";
            string BkP1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As bkPAmt,";
            string P2 = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQty,";
            string P1F = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmtF,";
            string P2F = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQtyF,";
            string S01 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH'),0) As CrdSAmt,";//Edit
            string S011 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH' and Barcode <> ''),0) As CrdSAmtNoSrv,"; //New Adding
            string BSale = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and CashType <> 'CASH'" + Dt + Sub_Qry + "),0) As BkSAmt,"; //Edit
            string S2 = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SQty,";

            string PR1 = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmt,";
            string PR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQty,";
            string PR3 = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmtF,";
            string PR4 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQtyF,";
            string SR1 = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRAmt,";
            string SR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRQty,";
            //        'Sale/Discount/Profit/Service
            string S1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SAmt,";
            string S6 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvAmt,";
            string S3 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SDisc,";
            string S3_1 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvDisc,";
            string S5 = "ISNULL((Select  Sum(Qty * ((Price - Discount) - PPrice)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SProfit,";
            //End
            string Sq_ = "Select " + PR1 + PR2 + PR3 + PR4 + SR1 + SR2 + S01 + S011 + S1 + S2 + S3 + S3_1 + S5 + S6 + BSale + P1 + BkP1 + P2 + P1F + P2F + Stro + "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" + regKey + "'" + St + Grp_Store;
            da = new SqlDataAdapter(Sq_, conn_hr);
            DataRow R = r_dt.NewRow();
            da.Fill(ds, "E");
            for (int k = 0; k < ds.Tables["E"].Rows.Count; k++)
            {
                // double dd = Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["RemAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQty"]), Sstore));
                //bank
                double PurAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmt"]);
                double Bkpur = Convert.ToDouble(ds.Tables["E"].Rows[k]["bkPAmt"]);
                if (Bkpur > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore));
                }
                //end bank
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore));
                i += 1;
                //Check Currency
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                double c_Sale = Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmtNoSrv"]);
                if (c_Sale < 0)
                {
                    c_Sale = 0;
                }
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", c_Sale, Sstore));
                // 'BkSAmt'
                double tDis = Convert.ToDouble(ds.Tables["E"].Rows[k]["SDisc"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvDisc"]);
                double tSale = (Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"])) -  tDis;
                double bSale = Convert.ToDouble(ds.Tables["E"].Rows[k]["BkSAmt"]);
                double SrvAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]);
                if (bSale > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bSale, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bSale), Sstore));
                }
                //End
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", SrvAmt, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", tDis, Sstore));

                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables["E"].Rows[k]["SProfit"]) , Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRAmt"]), Sstore));
                i += 1;
            }
            //Customer
            string Stq1 = " +  ISNULL(S.OAmt,0)";
            string Stq2 = " +  ISNULL(S.FAmt,0)";
            if (store != "none")
            {
                Stq1 = "";
                Stq2 = "";
            }
            double CAmt = 0;//Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
            string PAmt = " ISNULL((Select Sum( (ISNULL(InAmt,0) + ISNULL(DisAmt,0)) -  ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + regKey + "'" + St + " Group By D1.CAID),0)";
            string BuyAmt = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" + regKey + "'" + St + " Group by D1.CID),0)" + Stq1 + ") - ";
            string Sq_c = "Select ISNULL((" + BuyAmt + PAmt + "),0) As Blc from TblCProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_c, conn_hr);
            da.Fill(ds, "A");
            for (int j = 0; j < ds.Tables["A"].Rows.Count; j++)
            {
                CAmt += Convert.ToDouble(ds.Tables["A"].Rows[j]["Blc"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, Sstore));
            i += 1;
            double CustPay = 0;
            string Sq_cIO = "Select ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(InAmt,0)),0)  As Blc,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As CustPay from TblBalance As S Where rKey = '" + regKey + "' and CAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_cIO, conn_hr);
            da.Fill(ds, "B");
            for (int j = 0; j < ds.Tables["B"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                CustPay = Convert.ToDouble(ds.Tables["B"].Rows[j]["CustPay"]);
            }
            //Supplier
            double SupAmt = 0;
            double SupAmtF = 0;
            string PAmtS = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtS = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "' Group by D1.SID),0)" + Stq1 + ") - ";
            string PAmtCS = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtCS = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "'  Group by D1.SID),0)" + Stq2 + ") - ";
            string Sq_s = "Select (" + BuyAmtS + PAmtS + ") As Blc,(" + BuyAmtCS + PAmtCS + ") As Blc2 from TblSProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_s, conn_hr);
            da.Fill(ds, "C");
            for (int j = 0; j < ds.Tables["C"].Rows.Count; j++)
            {
                SupAmt += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc"]);
                SupAmtF += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc2"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, Sstore));
            i += 1;
            if (cury != "None")
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" + cury + ")", SupAmtF, Sstore));
                i += 1;
            }
            //
            string Sq_sIO = "Select ISNULL(Sum(ISNULL(DisAmtC,0)),0) As DAmtC,ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As Blc,";
            Sq_sIO = Sq_sIO + "ISNULL(Sum(ISNULL(OutAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" + regKey + "' and SAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_sIO, conn_hr);
            da.Fill(ds, "D");
            for (int j = 0; j < ds.Tables["D"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc2"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmtC"]), Sstore));
                    i += 1;
                }
            }
            //CustPay
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ ပေးငွေ", CustPay, Sstore));
            i += 1;
            //Uasge
            string Sq_use = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 1";
            da = new SqlDataAdapter(Sq_use, conn_hr);
            da.Fill(ds, "F");
            for (int j = 0; j < ds.Tables["F"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables["F"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["F"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //Damage
            string Sq_Dmg = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 2";
            da = new SqlDataAdapter(Sq_Dmg, conn_hr);
            da.Fill(ds, "G");
            for (int j = 0; j < ds.Tables["G"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး အရေအတွက်", Convert.ToDouble(ds.Tables["G"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["G"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //InOut
            string Sq_IO = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" + regKey + "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" + Dt + St;
            da = new SqlDataAdapter(Sq_IO, conn_hr);
            da.Fill(ds, "H");
            for (int j = 0; j < ds.Tables["H"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" + cury + ")", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmtC"]), Sstore));
                    i += 1;
                }
                //R = r_dt.NewRow();
                //r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["IAmt"]), Sstore));
                //i += 1;
            }
            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{regKey}/{dt1}/{dt2}/{store}/{cury}")]
        [HttpGet]
        public IActionResult RptBalance_101(string SrvName, string SrvPwd, string dbName, string regKey, string dt1, string dt2, string store, string cury)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            string Dt = dt1.Replace("^", "/");
            string DtR = dt2.Replace("^", "/");
            string Sstore = store.Replace("^", "/");
            Sstore = Sstore.Replace("§", "+");
            string St = "";
            string Sub_Qry = "";
            string Grp_Store = "";
            if (Sstore != "none")
            {
                St = " and Store = N'" + Sstore + "'";
                Sub_Qry = " and  D1.Store = S.Store";
                Grp_Store = " Group By Store ";
            }
            else
            {
                Sstore = "အားလုံး";
            }
            int i = 1;
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + pwd + ";");
            //Stock
            string Stro = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchasePrice As D1 where  rKey = '" + regKey + "'" + Sub_Qry + "),0) As RemAmt,";
            string P1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmt,";
            string BkP1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As bkPAmt,";
            string P2 = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQty,";
            string P1F = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmtF,";
            string P2F = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQtyF,";
            string S01 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH'),0) As CrdSAmt,";//Edit
            string S011 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH' and Barcode <> ''),0) As CrdSAmtNoSrv,"; //New Adding
            string BSale = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and CashType <> 'CASH'" + Dt + Sub_Qry + "),0) As BkSAmt,"; //Edit
            string S2 = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SQty,";

            string PR1 = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmt,";
            string PR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQty,";
            string PR3 = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmtF,";
            string PR4 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQtyF,";
            string SR1 = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRAmt,";
            string SR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRQty,";
            //        'Sale/Discount/Profit/Service
            string S1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SAmt,";
            string S6 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvAmt,";
            string S3 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SDisc,";
            string S3_1 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvDisc,";
            string S5 = "ISNULL((Select  Sum(Qty * ((Price - Discount) - PPrice)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SProfit,";
            //End
            string Sq_ = "Select " + PR1 + PR2 + PR3 + PR4 + SR1 + SR2 + S01 + S011 + S1 + S2 + S3 + S3_1 + S5 + S6 + BSale + P1 + BkP1 + P2 + P1F + P2F + Stro + "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" + regKey + "'" + St + Grp_Store;
            da = new SqlDataAdapter(Sq_, conn_hr);
            DataRow R = r_dt.NewRow();
            da.Fill(ds, "E");
            for (int k = 0; k < ds.Tables["E"].Rows.Count; k++)
            {
                // double dd = Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["RemAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQty"]), Sstore));
                //bank
                double PurAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmt"]);
                double Bkpur = Convert.ToDouble(ds.Tables["E"].Rows[k]["bkPAmt"]);
                if (Bkpur > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore));
                }
                //end bank
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore));
                i += 1;
                //Check Currency
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                double c_Sale = Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmtNoSrv"]);
                if (c_Sale < 0)
                {
                    c_Sale = 0;
                }
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", c_Sale, Sstore));
                // 'BkSAmt'
                double tDis = Convert.ToDouble(ds.Tables["E"].Rows[k]["SDisc"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvDisc"]);
                double tSale = (Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"])) - tDis;
                double bSale = Convert.ToDouble(ds.Tables["E"].Rows[k]["BkSAmt"]);
                double SrvAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]);
                if (bSale > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bSale, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bSale), Sstore));
                }
                //End
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", SrvAmt, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", tDis, Sstore));

                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables["E"].Rows[k]["SProfit"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRAmt"]), Sstore));
                i += 1;
            }
            //Customer
            string Stq1 = " +  ISNULL(S.OAmt,0)";
            string Stq2 = " +  ISNULL(S.FAmt,0)";
            if (store != "none")
            {
                Stq1 = "";
                Stq2 = "";
            }
            double CAmt = 0;//Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
            string PAmt = " ISNULL((Select Sum( (ISNULL(InAmt,0) + ISNULL(DisAmt,0)) -  ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + regKey + "'" + St + " Group By D1.CAID),0)";
            string BuyAmt = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" + regKey + "'" + St + " Group by D1.CID),0)" + Stq1 + ") - ";
            string Sq_c = "Select ISNULL((" + BuyAmt + PAmt + "),0) As Blc from TblCProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_c, conn_hr);
            da.Fill(ds, "A");
            for (int j = 0; j < ds.Tables["A"].Rows.Count; j++)
            {
                CAmt += Convert.ToDouble(ds.Tables["A"].Rows[j]["Blc"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, Sstore));
            i += 1;
            double CustPay = 0;
            string Sq_cIO = "Select ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(InAmt,0)),0)  As Blc,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As CustPay from TblBalance As S Where rKey = '" + regKey + "' and CAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_cIO, conn_hr);
            da.Fill(ds, "B");
            for (int j = 0; j < ds.Tables["B"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                CustPay = Convert.ToDouble(ds.Tables["B"].Rows[j]["CustPay"]);
            }
            //Supplier
            double SupAmt = 0;
            double SupAmtF = 0;
            string PAmtS = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtS = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "' Group by D1.SID),0)" + Stq1 + ") - ";
            string PAmtCS = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtCS = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "'  Group by D1.SID),0)" + Stq2 + ") - ";
            string Sq_s = "Select (" + BuyAmtS + PAmtS + ") As Blc,(" + BuyAmtCS + PAmtCS + ") As Blc2 from TblSProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_s, conn_hr);
            da.Fill(ds, "C");
            for (int j = 0; j < ds.Tables["C"].Rows.Count; j++)
            {
                SupAmt += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc"]);
                SupAmtF += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc2"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, Sstore));
            i += 1;
            if (cury != "None")
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" + cury + ")", SupAmtF, Sstore));
                i += 1;
            }
            //
            string Sq_sIO = "Select ISNULL(Sum(ISNULL(DisAmtC,0)),0) As DAmtC,ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As Blc,";
            Sq_sIO = Sq_sIO + "ISNULL(Sum(ISNULL(OutAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" + regKey + "' and SAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_sIO, conn_hr);
            da.Fill(ds, "D");
            for (int j = 0; j < ds.Tables["D"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc2"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmtC"]), Sstore));
                    i += 1;
                }
            }
            //CustPay
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ ပေးငွေ", CustPay, Sstore));
            i += 1;
            //Uasge
            string Sq_use = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 1";
            da = new SqlDataAdapter(Sq_use, conn_hr);
            da.Fill(ds, "F");
            for (int j = 0; j < ds.Tables["F"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables["F"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["F"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //Damage
            string Sq_Dmg = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 2";
            da = new SqlDataAdapter(Sq_Dmg, conn_hr);
            da.Fill(ds, "G");
            for (int j = 0; j < ds.Tables["G"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး အရေအတွက်", Convert.ToDouble(ds.Tables["G"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["G"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //InOut
            string Sq_IO = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" + regKey + "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" + Dt + St;
            da = new SqlDataAdapter(Sq_IO, conn_hr);
            da.Fill(ds, "H");
            for (int j = 0; j < ds.Tables["H"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" + cury + ")", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmtC"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["IAmt"]), Sstore));
                i += 1;
            }
            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{regKey}/{dt1}/{dt2}/{store}/{cury}/{St_ProfitSys}")]
        [HttpGet]
        public IActionResult RptBalance_113(string SrvName, string SrvPwd, string dbName, string regKey, string dt1, string dt2, string store, string cury,string St_ProfitSys)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            
            string Dt = dt1.Replace("^", "/");
            string DtR = dt2.Replace("^", "/");
            string Sstore = store.Replace("^", "/");
            string abc_ = store.Replace("^", "/");
            Sstore = Sstore.Replace("§", "+");
            string St = "";
            string Sub_Qry = "";
            string Grp_Store = "";
            if (Sstore != "none")
            {
                St = " and Store = N'" + Sstore + "'";
                Sub_Qry = " and  D1.Store = S.Store";
                Grp_Store = " Group By Store ";
            }
            else
            {
                Sstore = "အားလုံး";
            }
            int i = 1;
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + pwd + ";");
            //Stock
            //string Stro = "(ISNULL(SUM(Qty),0) * ISNULL((Select  Top(1) Price   from TblPurchase As D1 where  rKey = '" + regKey + "'"  +  Sub_Qry + " Order By D1.AID DESC),0)) As RemAmt,";

            string P1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmt,";
            string BkP1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblPurchase As D1 where  CrAID = 0 and CashType <> 'CASH' and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As bkPAmt,";
            string P2 = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQty,";
            string P1F = "ISNULL((Select  Sum(Qty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 And rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PAmtF,";
            string P2F = "ISNULL((Select  Sum(Qty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As PQtyF,";
            string S01 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH'),0) As CrdSAmt,";//Edit
            string S011 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + " and CID > 0  and CashType = 'CASH' and Barcode <> ''),0) As CrdSAmtNoSrv,"; //New Adding
            string BSale = "ISNULL((Select  (Sum(Qty * Price) - Sum(Qty * Discount)) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and CashType <> 'CASH'" + Dt + Sub_Qry + "),0) As BkSAmt,"; //Edit
            string S2 = "ISNULL((Select  Sum(Qty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + Dt + Sub_Qry + "),0) As SQty,";

            string PR1 = "ISNULL((Select  Sum(RQty * Price) As Amt  from TblPurchase As D1 where CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmt,";
            string PR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID = 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQty,";
            string PR3 = "ISNULL((Select  Sum(RQty * FPrice) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRAmtF,";
            string PR4 = "ISNULL((Select  Sum(RQty) As Amt  from TblPurchase As D1 where  CrAID > 0 and rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As PRQtyF,";
            string SR1 = "ISNULL((Select  Sum(RQty * (Price -  ISNULL(Discount,0))) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRAmt,";
            string SR2 = "ISNULL((Select  Sum(RQty) As Amt  from TblSale As D1 where  rKey = '" + regKey + "'" + DtR + Sub_Qry + "),0) As SRQty,";

            string S1 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SAmt,";
            string S6 = "ISNULL((Select  Sum(Qty * Price) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvAmt,";
            string S3 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" + Dt + Sub_Qry + "),0) As SDisc,";
            string S3_1 = "ISNULL((Select  Sum(Qty * Discount) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode = ''" + Dt + Sub_Qry + "),0) As SrvDisc,";

            String lblProfit = "PPrice";
            if (St_ProfitSys == "1") lblProfit = "PPriceLP";
                string S5 = "ISNULL((Select  Sum(Qty * ((Price - Discount) - " + lblProfit + ")) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" +
                Dt + Sub_Qry + "),0) As SProfit,";
            //End
            string Sq_ = "Select " + PR1 + PR2 + PR3 + PR4 + SR1 + SR2 + S01 + S011 + S1 + S2 + S3 + S3_1 + S5 + S6 + BSale + P1 + BkP1 + P2 + P1F + P2F +  "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" +
                regKey + "'" + St + Grp_Store;
            da = new SqlDataAdapter(Sq_, conn_hr);
            DataRow R = r_dt.NewRow();
            da.Fill(ds, "E");
            for (int k = 0; k < ds.Tables["E"].Rows.Count; k++)
            {
                // double dd = Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]), Sstore));
                //New Adding 
                double RemAmt = GlobalClass.GeRemAmt(conn_hr, regKey, abc_);
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", RemAmt, Sstore));
                //string ppri = " ISNULL((Select  Top(1) Price   from TblPurchase As D1 where  rKey = '" + regKey + "'"  +  Sub_Qry + " and D1.Barcode =S.Barcode  Order By D1.AID DESC),0)";
                //string qRem = "Select (Qty * " + ppri + ") as RemAmt from TblStock As S Where rKey = '" + regKey + "'" + St + Grp_Store;
                //da = new SqlDataAdapter(qRem, conn_hr);
                //da.Fill(ds, "A1");
                //for (int j = 0; j < ds.Tables["A1"].Rows.Count; j++)
                //{
                //    RemAmt += Convert.ToDouble(ds.Tables["A1"].Rows[j]["RemAmt"]);
                //}
                //End Adding


                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQty"]), Sstore));
                //bank
                double PurAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmt"]);
                double Bkpur = Convert.ToDouble(ds.Tables["E"].Rows[k]["bkPAmt"]);
                if (Bkpur > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", Bkpur, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့် အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt - Bkpur, Sstore));
                }
                //end bank
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး", PurAmt, Sstore));
                i += 1;
                //Check Currency
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပစ္စည်း တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အကြွေးအရောင်း", Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                double c_Sale = Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) - Convert.ToDouble(ds.Tables["E"].Rows[k]["CrdSAmtNoSrv"]);
                if (c_Sale < 0)
                {
                    c_Sale = 0;
                }
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ငင်းအရောင်း", c_Sale, Sstore));
                // 'BkSAmt'
                double tDis = Convert.ToDouble(ds.Tables["E"].Rows[k]["SDisc"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvDisc"]);
                double tSale = (Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]) + Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"])) - tDis;
                double bSale = Convert.ToDouble(ds.Tables["E"].Rows[k]["BkSAmt"]);
                double SrvAmt = Convert.ToDouble(ds.Tables["E"].Rows[k]["SrvAmt"]);
                if (bSale > 0)
                {
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Bank ဖြင့်ရောင်းရငွေ", bSale, Sstore));

                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "Cash ဖြင့်ရောင်းရငွေ", (tSale - bSale), Sstore));
                }
                //End
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း အရောင်းပစ္စည်း တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SAmt"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ဝန်ဆောင်မှု တန်ဘိုး", SrvAmt, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လျော့ငွေ", tDis, Sstore));

                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "စုစုပေါင်း ရောင်းရငွေ", tSale, Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းအရောင်းမှ အမြတ်ငွေ", Convert.ToDouble(ds.Tables["E"].Rows[k]["SProfit"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ အရေအတွက် (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRQtyF"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အဝယ်ပြန်ပို့ တန်ဘိုး (" + cury + ")", Convert.ToDouble(ds.Tables["E"].Rows[k]["PRAmtF"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRQty"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အရောင်းပြန်ဝင် တန်ဘိုး", Convert.ToDouble(ds.Tables["E"].Rows[k]["SRAmt"]), Sstore));
                i += 1;
            }
            //Customer
            string Stq1 = " +  ISNULL(S.OAmt,0)";
            string Stq2 = " +  ISNULL(S.FAmt,0)";
            if (store != "none")
            {
                Stq1 = "";
                Stq2 = "";
            }
            double CAmt = 0;//Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
            string PAmt = " ISNULL((Select Sum( (ISNULL(InAmt,0) + ISNULL(DisAmt,0)) -  ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + regKey + "'" + St + " Group By D1.CAID),0)";
            string BuyAmt = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" + regKey + "'" + St + " Group by D1.CID),0)" + Stq1 + ") - ";
            string Sq_c = "Select ISNULL((" + BuyAmt + PAmt + "),0) As Blc from TblCProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_c, conn_hr);
            da.Fill(ds, "A");
            for (int j = 0; j < ds.Tables["A"].Rows.Count; j++)
            {
                CAmt += Convert.ToDouble(ds.Tables["A"].Rows[j]["Blc"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်ထံမှ စုစုပေါင်းရရန်ရှိ", CAmt, Sstore));
            i += 1;
            double CustPay = 0;
            string Sq_cIO = "Select ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(InAmt,0)),0)  As Blc,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As CustPay from TblBalance As S Where rKey = '" + regKey + "' and CAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_cIO, conn_hr);
            da.Fill(ds, "B");
            for (int j = 0; j < ds.Tables["B"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်မှ သွင်းငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ လျော့ပေးငွေ", Convert.ToDouble(ds.Tables["B"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                CustPay = Convert.ToDouble(ds.Tables["B"].Rows[j]["CustPay"]);
            }
            //Supplier
            double SupAmt = 0;
            double SupAmtF = 0;
            string PAmtS = " ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtS = "(ISNULL((Select Sum(Price * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "' Group by D1.SID),0)" + Stq1 + ") - ";
            string PAmtCS = " ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID " + St + " and rKey = '" + regKey + "' Group By D1.SAID),0)";
            string BuyAmtCS = "(ISNULL((Select Sum(FPrice * Qty) from TblPurchase As D1 where D1.SID = S.AID " + St + " and rKey = '" + regKey + "'  Group by D1.SID),0)" + Stq2 + ") - ";
            string Sq_s = "Select (" + BuyAmtS + PAmtS + ") As Blc,(" + BuyAmtCS + PAmtCS + ") As Blc2 from TblSProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_s, conn_hr);
            da.Fill(ds, "C");
            for (int j = 0; j < ds.Tables["C"].Rows.Count; j++)
            {
                SupAmt += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc"]);
                SupAmtF += Convert.ToDouble(ds.Tables["C"].Rows[j]["Blc2"]);
            }
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ", SupAmt, Sstore));
            i += 1;
            if (cury != "None")
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူ စုစုပေါင်းပေးရန်ရှိ (" + cury + ")", SupAmtF, Sstore));
                i += 1;
            }
            //
            string Sq_sIO = "Select ISNULL(Sum(ISNULL(DisAmtC,0)),0) As DAmtC,ISNULL(Sum(ISNULL(DisAmt,0)),0) As DAmt,ISNULL(Sum(ISNULL(OutAmt,0)),0)  As Blc,";
            Sq_sIO = Sq_sIO + "ISNULL(Sum(ISNULL(OutAmtC,0)),0) As Blc2 from TblBalance As S Where rKey = '" + regKey + "' and SAID > 0 " + St + Dt;
            da = new SqlDataAdapter(Sq_sIO, conn_hr);
            da.Fill(ds, "D");
            for (int j = 0; j < ds.Tables["D"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc"]), Sstore));
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူသို့ ပေးငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["Blc2"]), Sstore));
                    i += 1;
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "ကုန်သွင်းသူမှ လျော့ငွေ (" + cury + ")", Convert.ToDouble(ds.Tables["D"].Rows[j]["DAmtC"]), Sstore));
                    i += 1;
                }
            }
            //CustPay
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, i, "ဖေါက်သည်သို့ ပေးငွေ", CustPay, Sstore));
            i += 1;
            //Uasge
            string Sq_use = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 1";
            da = new SqlDataAdapter(Sq_use, conn_hr);
            da.Fill(ds, "F");
            for (int j = 0; j < ds.Tables["F"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး အရေအတွက်", Convert.ToDouble(ds.Tables["F"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပစ္စည်းယူသုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["F"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //Damage
            string Sq_Dmg = "Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(SPrice,0)),0) As Amt,ISNULL(Sum(Qty),0) As Qt   from TblUsgDmg  As S Where rKey = '" + regKey + "'" + Dt + St + " and U_Std = 2";
            da = new SqlDataAdapter(Sq_Dmg, conn_hr);
            da.Fill(ds, "G");
            for (int j = 0; j < ds.Tables["G"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး အရေအတွက်", Convert.ToDouble(ds.Tables["G"].Rows[j]["Qt"]), Sstore));
                i += 1;

                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "ပျက်စီးဆုံးရှုံး တန်ဘိုး", Convert.ToDouble(ds.Tables["G"].Rows[j]["Amt"]), Sstore));
                i += 1;
            }
            //InOut
            string Sq_IO = "Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmt,ISNULL(Sum(ISNULL(OutAmtC,0) - ISNULL(DisAmtC,0)),0) As OAmtC,ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As IAmt from TblBalance  As S Where rKey = '" + regKey + "' and Edit_Std = '0' and SAID = '0' and CAID = '0'" + Dt + St;
            da = new SqlDataAdapter(Sq_IO, conn_hr);
            da.Fill(ds, "H");
            for (int j = 0; j < ds.Tables["H"].Rows.Count; j++)
            {
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmt"]), Sstore));
                i += 1;
                if (cury != "None")
                {
                    R = r_dt.NewRow();
                    r_dt.Rows.Add(AdDtRow(R, i, "အခြားထွက်ငွေပေါင်း (" + cury + ")", Convert.ToDouble(ds.Tables["H"].Rows[j]["OAmtC"]), Sstore));
                    i += 1;
                }
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "အခြားဝင်ငွေပေါင်း", Convert.ToDouble(ds.Tables["H"].Rows[j]["IAmt"]), Sstore));
                i += 1;
            }
            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        //For Report Customer and Supplier
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{store}/{sName}")]
        [HttpGet]
        public IActionResult RptSupplier2Amt(string SrvName, string SrvPwd, string dbName, string rkey, string store,string sName)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string st_ = store.Replace("^", "/");
            st_ = st_.Replace("§", "+");
            st_ = st_.Replace("£", "%");

            string sn_ = sName.Replace("^", "/");
            sn_ = sn_.Replace("§", "+");
            sn_ = sn_.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string Stq1 = " +  ISNULL(S.OAmt,0)";
            string Stq2 = " +  ISNULL(S.FAmt,0)";
            if (st_ != "") {
                Stq1 = "";
            Stq2 = "";
            }
            string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + rkey + "' Group By D.SID),0) " + Stq1 + ") ";
            Q1 = Q1 + " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "' Group By D1.SAID),0)) As Amt,";
            Q1 = Q1 + "ISNULL(((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + rkey + "' Group By D.SID),0)" + Stq2 + ") ";
            Q1 = Q1 + " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "' Group By D1.SAID),0)),0) As FrAmt";
            string Qry = "Select Top(1) AID,SName,PhNo,Address," + Q1 + " from TblSProfile As S Where rKey = '" + rkey + "' and SName = N'" + sn_ + "' Order By AID DESC";
            //End
            da = new SqlDataAdapter(Qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{store}/{sName}")]
        [HttpGet]
        public IActionResult RptSupplierOpening2Amt(string SrvName, string SrvPwd, string dbName, string rkey,  string sName)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string sn_ = sName.Replace("^", "/");
            sn_ = sn_.Replace("§", "+");
            sn_ = sn_.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");          
            string Qry = "Select ISNULL(OAmt,0) As Amt,ISNULL(FAmt,0) As FAmt From TblSProfile Where  rKey = '" + rkey + "' and SName = N'" + sn_ + "'";
            da = new SqlDataAdapter(Qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{store}/{sName}")]
        [HttpGet]
        public IActionResult RptCustomer2Amt(string SrvName, string SrvPwd, string dbName, string rkey, string store, string sName)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string st_ = store.Replace("^", "/");
            st_ = st_.Replace("§", "+");
            st_ = st_.Replace("£", "%");

            string sn_ = sName.Replace("^", "/");
            sn_ = sn_.Replace("§", "+");
            sn_ = sn_.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string Stq1 = " +  ISNULL(S.OAmt,0)";
                     if (st_ != "") Stq1 = "";

            string Q1 = "((ISNULL((Select  Sum((D.Price - D.Discount) * D.Qty) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" + rkey + "' Group By D.CID),0)" + Stq1 + ") ";
            Q1 = Q1 + " - ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + rkey + "' Group By D1.CAID),0)) As Amt";
            string Qry  = "Select Top(1) AID,CName,PhNo,Address," + Q1 + " from TblCProfile As S Where rKey = '" + rkey + "' and CName = N'" + sn_ + "'";
            //End
            da = new SqlDataAdapter(Qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //For Balance API
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{store}/{dt1}/{dt2}/{fMonth}")]
        [HttpGet]
        public IActionResult RptGetProfit(string SrvName, string SrvPwd, string dbName, string store, string dt1, string dt2,int fMonth)//,string store_status)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string Dt_1 = dt1.Replace("^", "/");
            string Dt_2 = dt2.Replace("^", "/");

            string st_op = store.Replace("^", "/");
            st_op = st_op.Replace("§", "+");
            st_op = st_op.Replace("£", "%");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //#############
            double StRevenue = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' and Barcode !=''" + st_op, conn_hr);
            double SrvAmt = GetString_to_Double("Select SUM(Qty * (Price - ISNULL(Discount,0))) as Total From TblSale Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' and Barcode = ''" + st_op, conn_hr);
            double ProfitAmt = GetString_to_Double("Select Sum(Qty * ((Price - Discount) - PPrice)) As Amt From TblSale Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' and Barcode !=''" + st_op, conn_hr);
            double COGS = GetString_to_Double("Select Sum(Qty *  PPrice) As Amt From TblSale Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "'" + st_op + " and Barcode !=''", conn_hr);
            double Other_Cost = OtherCost("Select ISNULL(Sum(ISNULL(OutAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' and VcFc = '2'" + st_op + " and CAID = '0'", conn_hr);
            double U_D1 = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' And U_Std = 1" + st_op, conn_hr);
            double U_D2 = GetString_to_Double("Select ISNULL(SUM(ISNULL(Qty,0) * ISNULL(PPrice,0)),0) As Amt from TblUsgDmg   Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' And U_Std = 2" + st_op, conn_hr);
            double Other_Income = GetString_to_Double("Select ISNULL(Sum(ISNULL(InAmt,0) - ISNULL(DisAmt,0)),0) As OAmtC From TblBalance Where IDate Between '" + Dt_1 + "' and '" + Dt_2 + "' and InOutType = '7'" + st_op + " and CAID = '0'", conn_hr);
            double Fixed_Cost = Dept_Fix_PL(Dt_1, st_op, fMonth,conn_hr);
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            DataRow R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0,"", StRevenue, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", SrvAmt, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", ProfitAmt, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", COGS, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", Other_Cost, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", U_D1, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", U_D2, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", Other_Income, ""));
            R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", Fixed_Cost, ""));
            //#############
            return Ok(DataTableToJSONWithJSONNet(r_dt));
        }
        //End
        [NonAction]
        public DataRow AdDtRow(DataRow R,int no,string abt,double amt,string store)
        {
        //    DataRow R;
            R["No"] = no;
            R["Abt"] =abt;
            R["Amt"] =amt;
            R["Store"] = store;
            return R;
        }
        [NonAction]
        public double GetString_to_Double(string v1,SqlConnection conn)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da;
                da = new SqlDataAdapter(v1, conn);
                da.Fill(ds, "E");
                if (ds.Tables["E"].Rows.Count > 0)
                    return Convert.ToDouble( ds.Tables["E"].Rows[0][0]);
                else
                    return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        [NonAction]
        private double OtherCost(string Str,SqlConnection conn)
        {
            double Rtn = 0;
            DataSet ds = new DataSet();
            SqlDataAdapter da;
            da = new SqlDataAdapter(Str, conn);
            da.Fill(ds, "E");
            for (var J = 0; J <= ds.Tables["A"].Rows.Count - 1; J++)
            {
                double Amt_ = Convert.ToDouble(ds.Tables["A"].Rows[J]["OAmtC"]);
                if (Amt_ != 0)
                    Rtn += Amt_;
            }
            // Next
            return Rtn;
        }
        [NonAction]
        private double Dept_Fix_PL(string SDt, string StoStr, int NumMonth,SqlConnection conn)
        {
            double Rtn = 0;
            string Sq = "Select Title,ISNULL(PerAmt,0) As InAmt,AID,Store,Remark From TbFixedAccess Where LstDate >='" + SDt + "' and IDate <= '" + SDt + "'" + StoStr;
            DataSet ds = new DataSet();
            SqlDataAdapter da;
            da = new SqlDataAdapter(Sq, conn);
            da.Fill(ds, "E");
            //SqlClient.SqlDataAdapter da;
            //DataSet ds = new DataSet();
  
            //da = new SqlClient.SqlDataAdapter(Sq, conn);
            //da.Fill(ds, "A");
            for (var J = 0; J <= ds.Tables["A"].Rows.Count - 1; J++)
            {
                // ###
                int Multip_Month = 1;
                if (NumMonth == 12)
                {
                    Multip_Month = 0;
                    for (int k = 0; k <= 11; k++)
                    {
                        DateTime Ck_Date = Convert.ToDateTime( SDt);
                        DateTime New_Dt = Ck_Date.AddMonths(k);
                        if (GetString_to_ID("Select Top(1) AID From TbFixedAccess AS S Where LstDate >='" + New_Dt + "' and IDate <= '" + New_Dt + "'" + StoStr + " and AID = '" + ds.Tables["A"].Rows[J]["AID"] + "'",conn) > 0)
                            Multip_Month += 1;
                    }
                }
                // ###
                double Amt_ = Convert.ToDouble( ds.Tables["A"].Rows[J]["InAmt"]) * Multip_Month;
                Rtn += Amt_;
              //  if (Amt_ != 0)
                  //  string Dpc = ds.Tables("A").Rows[J]["Title").ToString + " (" + ds.Tables("A").Rows(J).Item("Remark").ToString + ") [  " + Multip_Month + " လအတွက် ]";
            }
            return Rtn;
        }
        [NonAction]
        public int GetString_to_ID(string v1,SqlConnection con)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da;
                da = new SqlDataAdapter(v1, con);
                da.Fill(ds, "E");
                if (ds.Tables["E"].Rows.Count > 0)
                    return Convert.ToInt16 (ds.Tables["E"].Rows[0][0]);
                else
                    return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rKey}/{sName}")]
        [HttpGet]
        public IActionResult ReportCust_OpAmt(string SrvName, string SrvPwd, string dbName, string rKey,string sName)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string Q_ = sName.Replace("^", "/");
            Q_ = Q_.Replace("§", "+");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            //GetString_to_Double("Select ISNULL(OAmt,0) As Amt From TblCProfile Where  rKey = '" & RegKey & "' and CName = N'" & SName & "'")
            string Sq_ = "Select ISNULL(OAmt,0) As Amt From TblCProfile Where  rKey = '" + rKey + "' and CName = N'" + Q_ + "'";
              double amt = GetString_to_Double(Sq_,   conn_hr);
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            DataRow R = r_dt.NewRow();
            r_dt.Rows.Add(AdDtRow(R, 0, "", amt, ""));

            da = new SqlDataAdapter(Sq_, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [NonAction]
        public DataRow AdDtRow(DataRow R, string no)
        {
            //    DataRow R;
            R["AID"] = no;
            return R;
        }
        public class RtnQtyRequest
        {
            public string SrvName { get; set; }
            public string SrvPwd { get; set; }
            public string DbName { get; set; }
            public string rKey { get; set; }
            public string VNo { get; set; }
            public string QList { get; set; }
            public string IdList { get; set; }
        }
        [NonAction]
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
       }
}
