using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using static ExMPosApi.Controllers.RptDataController;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExMPosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UpdatedController : Controller
    {

        [HttpPost("[action]/{db}")]
        public IActionResult Get_SpleshData(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.Sp_SpleshData_dt(RegKey, con)));
        }

        //==================================
        [HttpGet("[action]/{db}/{rkey}")]
        [ResponseCache(NoStore = true,   Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Get_SpleshData_Json(    string db,    string rkey,    CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(db) || string.IsNullOrWhiteSpace(rkey))
                {
                    return BadRequest(new
                    {
                        std = -1,
                        message = "Database နှင့် RegKey ပြည့်စုံစွာပို့ပါ။"
                    });
                }

                string database = db.Trim();
                string conStr =GlobalClass.GetSqlConnectionString(database);
                await using SqlConnection con =new SqlConnection(conStr);
                string? json =
                    await GlobalClass.Sp_SpleshData_JsonAsync(rkey.Trim(),con,cancellationToken);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return StatusCode(500, new
                    {
                        std = -1,
                        message = "Splash data မရရှိပါ။"
                    });
                }

                return Content(json,"application/json; charset=utf-8");
            }
            catch (OperationCanceledException)
            {
                return StatusCode(408, new
                {
                    std = -1,
                    message = "Splash data request ပယ်ဖျက်ခဲ့သည်။"
                });
            }
            catch (SqlException ex)
            {
                Console.WriteLine(
                    "Get_SpleshData SQL Error: " + ex.Message);

                return StatusCode(500, new
                {
                    std = -1,
                    message = "Database မှ Splash data ရယူ၍မရပါ။"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Get_SpleshData Error: " + ex.Message);

                return StatusCode(500, new
                {
                    std = -1,
                    message = "Splash data ရယူရာတွင် အမှားဖြစ်နေပါသည်။"
                });
            }
        }
 

        [HttpPost("[action]/{db}")]
        public IActionResult get_AboutTitle(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string sq = "Select DISTINCT Abt from TblBalance As S Where rKey = '" + RegKey + "' and InAmt > 0 and  CAID = 0 and SAID = 0 and Edit_Std = 0";

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult get_AboutTitleOut(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string sq = "Select DISTINCT Abt from TblBalance  Where rKey = '" + RegKey + "' and (OutAmt > 0 or  OutAmtC > 0) and  CAID =0 and SAID =0 and Edit_Std = 0";
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

 
        [HttpPost("[action]/{db}")]
        public IActionResult RptByCust(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string SName = data.GetProperty("SName").GetString();
            string Store = data.GetProperty("Store").GetString();
                 string txtSDate = data.GetProperty("txtSDate").GetString();
                 string txtEDate = data.GetProperty("txtEDate").GetString();
                bool chkAll = data.GetProperty("chkAll").GetBoolean();

            string Sto_ = "";
            if (Store != "") Sto_ = " and Store = N'" + Store + "'";
            string query = " Where rKey = '" + RegKey + "'" + Sto_;

            string Dte = "";
            if (chkAll == false)
            {
                Dte = " and S.IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";
            }

            string SupName = " and (S.CID) = (Select Top(1) AID From TblCProfile Where CName = N'" + SName + "'  and rKey = '" + RegKey + "') ";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,(Qty * (Price - Discount)) as Total," +
                "(Qty *  Discount) as Dis from TblSale As S ";
            sq = sq + query + SupName + Dte + " and S.Qty <> 0";
 
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));

        }

         [HttpPost("[action]/{db}")]
        public IActionResult RptByCustSub(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();   
            string Store = data.GetProperty("Store").GetString();
            string SName = data.GetProperty("SName").GetString();
            string txtSDate = data.GetProperty("txtSDate").GetString();
            string txtEDate = data.GetProperty("txtEDate").GetString();
            bool chkAll = data.GetProperty("chkAll").GetBoolean();

            string Sto_ = "";
            if (Store != "") Sto_ = " and Store = N'" + Store + "'";
            string wh = " Where rKey = '" + RegKey + "'" + Sto_;

            string Dte = "";
            if (chkAll == false)
            {
                Dte = " and S.IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";
            }

            //string newQy = "";
            //if (dt != "none")
            //{
            //    newQy = dt.Replace("^", "/");
            //}

            string SupName = " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" + SName + "' and rKey = '" + RegKey + "') ";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,InAmt,DisAmt,Abt,Remark,Store,AID,OutAmt from TblBalance As S ";
            sq = sq + wh + SupName + Dte + " and (InAmt > 0 or DisAmt > 0 or OutAmt > 0)";  

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

          [HttpPost("[action]/{db}")]
        public IActionResult RptBySup(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string SName = data.GetProperty("SName").GetString();
            string Store = data.GetProperty("Store").GetString();
            string txtSDate = data.GetProperty("txtSDate").GetString();
            string txtEDate = data.GetProperty("txtEDate").GetString();
            bool chkAll = data.GetProperty("chkAll").GetBoolean();

            string Sto_ = "";
            if (Store != "") Sto_ = " and Store = N'" + Store + "'";
            string wh = " Where rKey = '" + RegKey + "'" + Sto_;

            string Dte = "";
            if (chkAll == false)
            {
                Dte = " and S.IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";
            }


            //string newQy = "";
            //if (dt != "none")
            //{
            //    newQy = dt.Replace("^", "/");
            //}

            //Dim Sq As String = " Where rKey = '" & RegKey & "'" & Stq
            //    Dim Dt_ As String = "none"
            //    If chkAll.Checked = False Then
            //        Dt_ = " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'"
            //    End If

            string SupName = " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName + "'  and rKey = '" + RegKey + "') ";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,Store,IDate,VNo,Barcode,StockName,Qty,Price,FPrice,(Qty * Price) as Total,(Qty * ISNULL(FPrice,0)) as FTotal from TblPurchase As S ";
            sq = sq + wh + SupName + Dte + " and S.Qty <> 0";

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptBySupSub(string db, [FromBody] JsonElement data)
        {
                  string RegKey = data.GetProperty("RegKey").GetString();
            string SName = data.GetProperty("SName").GetString();
            string Store = data.GetProperty("Store").GetString();
            string txtSDate = data.GetProperty("txtSDate").GetString();
            string txtEDate = data.GetProperty("txtEDate").GetString();
            bool chkAll = data.GetProperty("chkAll").GetBoolean();

            string Sto_ = "";
            if (Store != "") Sto_ = " and Store = N'" + Store + "'";
            string wh = " Where rKey = '" + RegKey + "'" + Sto_;

            string Dte = "";
            if (chkAll == false)
            {
                Dte = " and S.IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";
            }

            //string newQy = "";
            //if (dt != "none")
            //{
            //    newQy = dt.Replace("^", "/");
            //}

            string SupName = " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName + "' and rKey = '" + RegKey + "') ";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.IDate ASC) AS Row,IDate,OutAmt,OutAmtC,DisAmt,DisAmtC,Abt,Remark,Store,AID from TblBalance As S ";
            sq = sq + wh + SupName + Dte;         
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult ClosingShopRptBalance_logout(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string Store_ = data.GetProperty("Store").GetString();
            string IDate = data.GetProperty("IDate").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);

            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_RptBalance_logout", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;  
                cmd.Parameters.AddWithValue("@rKey", RegKey);
                cmd.Parameters.AddWithValue("@Store", Store_);
                cmd.Parameters.AddWithValue("@IDate", IDate);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult getLogin_79_2(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string uname = data.GetProperty("uname").GetString();
            string pwd = data.GetProperty("pwd").GetString();
            bool IsDeliRmk = data.GetProperty("IsDeliRmk").GetBoolean();

            DateTime dt = new DateTime(2024, 6, 1);
            //string u_Name = uname.Replace("^", "/");
            //string pwd_ = pwd.Replace("^", "/");
            string rmk_sale = "'' as DeliRmk,";
            if (IsDeliRmk)
            {
                rmk_sale = "ISNULL((Select Top(1) x_VrIn3inRemark From TblRePrint As D Where D.rKey = S.rKey Order By D.AID  DESC),'') as DeliRmk,";
            }  

            string AcBlc = "ISNULL((Select SUM(InAmt - OutAmt) As Blc From TblTopup As D Where D.rKey = S.rKey Group By D.rKey),0) as Blc,";
            string qry = "Select  " + rmk_sale + AcBlc + "AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey,ISNULL(PrttStore,'') as PrttStore "+
                "From TblAccount As S Where UserName = N'" + uname + "' and Pwd = N'" + pwd + "' and rKey = '" + RegKey + "'";

            //SqlDataAdapter da;
            //DataSet ds = new DataSet();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string exq = "Update TblTopup Set OutAmt ='0' Where OutAmt = '300' and IDate >= '" + dt + "';";
            bool CompleteStd = (GlobalClass.ExecuteNonQuery(exq, con));
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
            //CreateTBL("Update TblTopup Set OutAmt ='0' Where OutAmt = '300' and IDate >= '" + dt + "';", Srv, Pwd, db);
            //da = new SqlDataAdapter(qry, conStr);
            //da.Fill(ds, "E");
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult getAccount(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string qry = "Select AID,UserName,Pwd,RegPhNo1,RegPhNo2,PrttStore as LoginType From TblAccount Where rKey = '" + RegKey + "'";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));                   
        }
 
        [HttpPost("[action]/{db}")]
        public IActionResult RptBalance_113(string db, [FromBody] JsonElement data)
        {
            DataTable r_dt = new DataTable();
            r_dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("No",typeof(int)),
                new DataColumn("Abt",typeof(string)),
               new DataColumn("Amt",typeof(double)),
              new DataColumn("Store",typeof(string))
            });
            string regKey = data.GetProperty("RegKey").GetString();
            string Dt1 = data.GetProperty("Dt1").GetString();
            string Dt2 = data.GetProperty("Dt2").GetString();
            string Sstore = data.GetProperty("Sstore").GetString();
            string cury = data.GetProperty("cury").GetString();
            string St_ProfitSys = data.GetProperty("St_ProfitSys").GetString();

            string Dt  = " and IDate Between '" + Dt1 + "' and '" + Dt2 + "'";
            string DtR = " and RDate Between '" + Dt1 + "' and '" + Dt2 + "'";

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

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);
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

            string lblProfit = "PPrice";
            if (St_ProfitSys == "1") lblProfit = "PPriceLP";
            string S5 = "ISNULL((Select  Sum(Qty * ((Price - Discount) - " + lblProfit + ")) As Amt  from TblSale As D1 where  rKey = '" + regKey + "' and Barcode <> ''" +
            Dt + Sub_Qry + "),0) As SProfit,";
            //End
            string Sq_ = "Select " + PR1 + PR2 + PR3 + PR4 + SR1 + SR2 + S01 + S011 + S1 + S2 + S3 + S3_1 + S5 + S6 + BSale + P1 + BkP1 + P2 + P1F + P2F + "ISNULL(SUM(Qty),0) As Qt from TblStock As S Where rKey = '" +
                regKey + "'" + St + Grp_Store;

            da = new SqlDataAdapter(Sq_, con);
            DataRow R = r_dt.NewRow();
            da.Fill(ds, "E");
            for (int k = 0; k < ds.Tables["E"].Rows.Count; k++)
            {
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း အရေအတွက်", Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]), Sstore));
                //New Adding 
                double RemAmt = GlobalClass.GeRemAmt(con, regKey, Sstore);
                i += 1;
                R = r_dt.NewRow();
                r_dt.Rows.Add(AdDtRow(R, i, "လက်ကျန်ပစ္စည်း တန်ဘိုး", RemAmt, Sstore));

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
            if (Sstore != "none")
            {
                Stq1 = "";
                Stq2 = "";
            }
            double CAmt = 0;//Convert.ToDouble(ds.Tables["E"].Rows[k]["Qt"]);
            string PAmt = " ISNULL((Select Sum( (ISNULL(InAmt,0) + ISNULL(DisAmt,0)) -  ISNULL(OutAmt,0)) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" + regKey + "'" + St + " Group By D1.CAID),0)";
            string BuyAmt = "(ISNULL((Select (Sum((ISNULL(Price,0) - ISNULL(Discount,0)) * ISNULL(Qty,0)) ) from TblSale As D1 where D1.CID = S.AID and rKey = '" + regKey + "'" + St + " Group by D1.CID),0)" + Stq1 + ") - ";
            string Sq_c = "Select ISNULL((" + BuyAmt + PAmt + "),0) As Blc from TblCProfile As S Where rKey = '" + regKey + "'";
            da = new SqlDataAdapter(Sq_c, con);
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
            da = new SqlDataAdapter(Sq_cIO, con);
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
            da = new SqlDataAdapter(Sq_s, con);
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
            da = new SqlDataAdapter(Sq_sIO, con);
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
            da = new SqlDataAdapter(Sq_use, con);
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
            da = new SqlDataAdapter(Sq_Dmg, con);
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
            da = new SqlDataAdapter(Sq_IO, con);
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
            return Ok(GlobalClass. DataTableToJSONWithJSONNet(r_dt));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptInOut(string db, [FromBody] JsonElement data)
        {
            //string qy = data.GetProperty("v1").GetString();
            //string dt = data.GetProperty("dt").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string RegKey = data.GetProperty("RegKey").GetString();
            string cboStore = data.GetProperty("cboStore").GetString();
            string DoSle = data.GetProperty("DoSle").GetString();
            string cboAbt = data.GetProperty("cboAbt").GetString();
            string txtSDate = data.GetProperty("txtSDate").GetString();
            string txtEDate = data.GetProperty("txtEDate").GetString();

            string Sq = " Where rKey = '" + RegKey + "'";
        if (cboStore != "") 
        {
            Sq = Sq + " and Store = N'" + cboStore + "'";
        }
 
        if (DoSle == "In")
        {
            Sq = Sq + " and (InAmt > 0)";
        }
        else
        {
            DoSle = "Out";
            Sq = Sq + " and (OutAmt > 0 or OutAmtC > 0)";

        }
        if (cboAbt != "")
        {
            Sq = Sq + " and Abt = N'" + cboAbt + "'";
        }
        string dt = " and S.IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";

            string Sq_ = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,Abt,(OutAmt - DisAmt) As OAmt,(OutAmtC - DisAmtC) As OAmtC,";
            Sq_ = Sq_ + "(InAmt - DisAmt) As IAmt,Remark,Store from TblBalance As S " + Sq + dt + " and Edit_Std = '0' and SAID = '0' and CAID = '0' Order By IDate";
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(Sq_, con)));
        } 
        [HttpPost("[action]/{db}")]
        public IActionResult RptStock_V58(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("rkey").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (Sq, Sq2) = BuildStockFilter(data, cmd, RegKey);

            string d = "ISNULL(CASE  WHEN ISNULL(PackSize,0) > 0 AND CONVERT(INT, PackSize) > 0  THEN CONVERT(VARCHAR(10), CONVERT(INT, Qty) / NULLIF(CONVERT(INT, PackSize),0))   + ' ' + ISNULL(PkUName,'')   + ' '" +
 " + CONVERT(VARCHAR(10), CONVERT(INT, Qty) % NULLIF(CONVERT(INT, PackSize),0))   + ' ' + ISNULL(UName,'')   ELSE ''   END,'') AS pk,";
            string Stro = "Catg,Reorder,SPrice1,SPrice2,SPrice3,SPrice4,UName,ISNULL(PkUName,'') As PkUName,";
            Stro = Stro + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,D1,D2,D3,D4,";
            Stro = Stro + "PkSale1,PkSale2,PkSale3,PkSale4,";
            Stro = Stro + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,PackSize,";
            Stro = Stro + "(SPrice1 * Qty) As sp1,(SPrice2  * Qty) As sp2,(SPrice3 * Qty) As sp3,(SPrice4 * Qty) As sp4,";
            Stro = Stro + "(FSPrice1 * Qty) As fsp1,(FSPrice2 * Qty) As fsp2,(FSPrice3 * Qty) As fsp3,(FSPrice4 * Qty) As fsp4,";
            Stro = Stro + "(PkSale1 * Qty) As pksp1,(PkSale2 * Qty) As pksp2,(PkSale3 * Qty) As pksp3,(PkSale4  * Qty) As pksp4,";
            Stro = Stro + "(FPkSale1 * Qty) As fpksp1,(FPkSale2 * Qty) As fpksp2,(FPkSale3 * Qty) As fpksp3,(FPkSale4  * Qty) As fpksp4," + d;
            string sq = "Select " + Stro + "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,StockName,(Qty) As Qt,Store,Barcode from TblStock As S " + Sq + Sq2;
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
            cmd.CommandText = sq;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptPurchase78(string db, [FromBody] JsonElement data)
        {
            string rkey = data.GetProperty("rkey").GetString();
            //string dt = data.GetProperty("dt").GetString();
            //string qy = data.GetProperty("qy").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (dt_t, qy) = BuildPurchaseFilter(data, cmd, rkey);

            string edQry = qy;
            if (qy.Contains("and S.Ch_sup = N"))
            {
                int position = qy.IndexOf("and S.Ch_sup");
                //string part = text.Substring(0, 5);
                if (position > 0)
                {
                    string part = qy.Substring(position);
                    string prv_qry = qy.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                        string dr = "(Select Top(1) D1.AID from TblSProfile As D1 where D1.SName = " + g2 + " and rKey = '" + rkey + "')";
                        edQry = prv_qry + "and (S.Ch_sup = " + g2 + "  or  S.SID = " + dr + ")";
                    }
                }
            }
            string n_ = "(CASE WHEN ISNULL(Ch_sup,'') = '' THEN (Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" + rkey + "') ELSE Ch_sup END) As Ch_sup";
            string sq = "Select  ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty,Price,FPrice,(Qty * Price) as Total,";
            sq = sq + "(Qty * ISNULL(FPrice,0)) as FTotal,Catg,UName,Remark,CrRate," + n_ + " from TblPurchase As S " + dt_t + edQry + " and Qty <> 0 Order by AID ASC";
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
            cmd.CommandText = sq;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
        }


        [HttpPost("[action]/{db}")]
        public IActionResult RptSale_BSelItm(string db, [FromBody] JsonElement data)
        {
            string RegKey = data.GetProperty("RegKey").GetString();
            string Store = data.GetProperty("Store").GetString();
            string Sorting = data.GetProperty("Sorting").GetString();
            string txtSDate = data.GetProperty("txtSDate").GetString();
            string txtEDate = data.GetProperty("txtEDate").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string dt = " Where rKey = '" + RegKey + "'  and IDate BETWEEN '" + txtSDate + "' AND '" + txtEDate + "'";
            if(Store !="") dt += "  And Store = N'" + Store   + "'";
            //'ReportSell_BSelItm(" where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'", Sq_spl, "Qty DESC")

            string sq = "Select ROW_NUMBER() OVER(ORDER BY Sum(Qty) ASC) AS Row,Max(Barcode) As Barcode,Store,Max(StockName) As StockName,";
            sq = sq + "Max(Catg) As Catg,Max(UName) As UName,Sum(Qty) As Qty,Sum((Price - Discount) *  (Qty)) as Amt  From TblSale ";
            sq = sq + dt  + " And (Barcode Is Not NULL) And (Barcode <> '') and Qty <> 0  Group By Barcode,Store";

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));
            //da = new SqlDataAdapter(sq, conn_hr);
            //da.Fill(ds, "E");
            //return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptSaleV13(string db, [FromBody] JsonElement data)
        {

            //string dt = data.GetProperty("dt").GetString();
            string rkey = data.GetProperty("rkey").GetString();
            //string qy = data.GetProperty("qy").GetString();
            string St_ProfitSys = data.GetProperty("St_ProfitSys").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (dt_t, qy) = BuildSaleFilter(data, cmd, rkey);

            string edQry = qy;
            if (qy.Contains("and S.ChCustomer = N"))
            {
                int position = qy.IndexOf("and S.ChCustomer");
                if (position > 0)
                {
                    string part = qy.Substring(position);
                    string prv_qry = qy.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                        edQry = prv_qry + "AND LEFT(S.ChCustomer, CHARINDEX(',', S.ChCustomer + ',') -1) = " + g2;
                    }
                }
            }
            string Profit = "ISNULL((Qty * ((Price - Discount) - ISNULL(PPrice,0))),0) as gProfit,";
            if (St_ProfitSys == "1") Profit = "ISNULL((Qty * ((Price - Discount) - ISNULL(PPriceLP,0))),0) as gProfit,";
            string SupName = "'' as CName,Counter,Cashier, " + Profit;

            //TblCProfile  CName
            string n_ = "(CASE WHEN ISNULL(ChCustomer,'') = '' THEN (Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" +
                rkey + "') ELSE ChCustomer END) As ChCustomer";

            string sq = "Select " + SupName + "ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,Barcode,StockName,Store,IDate,VNo,Qty," +
                "ROUND(Price,2) As Price,ROUND((Qty * (Price - Discount)),2) as Total,ROUND((Qty * ISNULL(Discount,0)),2) as DisTotal," +
                "Catg,UName,SaleType,ISNULL(SPName,'') as SPName," + n_ + " from TblSale As S " + dt_t +  
                edQry + " and Qty <> 0 Order By AID ASC";

            cmd.CommandText = sq;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(sq, con)));

        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptSale3V72(string db, [FromBody] JsonElement data)
        {

            string rkey = data.GetProperty("rkey").GetString();
            //string dt = data.GetProperty("dt").GetString();
            //string qy = data.GetProperty("qy").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (dt_t, qy) = BuildSaleFilter(data, cmd, rkey);

            string edQry = qy;
            if (qy.Contains("and S.ChCustomer = N"))
            {
                int position = qy.IndexOf("and S.ChCustomer");
                if (position > 0)
                {
                    string part = qy.Substring(position);
                    string prv_qry = qy.Replace(part, "");
                    int p2 = part.IndexOf("N'");
                    if (p2 > 0)
                    {
                        string g2 = part.Substring(p2);
                        string g3 = g2.Substring(0, g2.Length - 1) + "%'";
                        edQry = prv_qry + "and  S.ChCustomer like " + g3 + "";
                    }
                }
            }

            string qry = "SELECT  ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,VNo,IDate,Store,CName,SPName,Qty,Total,DisTotal" +
" FROM (SELECT  MAX(AID) AS AID,VNo,MIN(IDate) AS IDate,MAX(Store) AS Store,MAX(ISNULL(ChCustomer, '')) AS CName," +
"MAX(ISNULL(SPName, '')) AS SPName,SUM(Qty) AS Qty,ROUND(SUM(Qty * (Price - Discount)),2) AS Total," +
"ROUND(SUM(Qty * ISNULL(Discount,0)),2) AS DisTotal   FROM TblSale AS S  " + dt_t + edQry + "  AND Qty <> 0  GROUP BY VNo) T ORDER BY AID ASC;";
            //End
            cmd.CommandText = qry;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }

        [HttpPost("[action]/{db}")]
        public IActionResult RptSale4V2026(string db, [FromBody] JsonElement data)
        {

            string rkey = data.GetProperty("rkey").GetString();
            //string dt = data.GetProperty("dt").GetString();
            //string qy = data.GetProperty("qy").GetString();

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (dt_f, v1) = BuildSaleFilter(data, cmd, rkey);

            string n_ = "SELECT  ISNULL(C.CName,'') AS CName, S.Counter,S.Cashier,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row," +
                "S.Barcode, S.StockName,S.Store,CONVERT(varchar(10), S.IDate, 103) AS IDate,S.VNo,S.Qty,ROUND(S.Price,2) AS Price," +
                "ROUND((S.Qty * (S.Price - S.Discount)),2) AS Total,ROUND((S.Qty * ISNULL(S.Discount,0)),2) AS DisTotal,S.Catg, S.UName," +
                "S.SaleType,ISNULL(S.ChCustomer,'') AS ChCustomer,ISNULL(SPName,'') As SPName FROM TblSale AS S LEFT JOIN TblCProfile AS C  ON C.AID = S.CID " +
                "AND C.rKey = S.rKey " + dt_f + v1 + " and Qty <> 0 Order By S.AID ASC";

            cmd.CommandText = n_;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(n_, con)));

        }
          
        [HttpPost("[action]/{db}")]
        public IActionResult RptSale5v2026(string db, [FromBody] JsonElement data)
        {
            string rkey = data.GetProperty("rkey").GetString();
            //string dt = data.GetProperty("dt").GetString();
            //string qy = data.GetProperty("qy").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            using SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            var (dt_f, v1) = BuildSaleFilter(data, cmd, rkey);

            string n_ = "SELECT  ISNULL(ST.Catg, 'Services') AS Cg, ISNULL(ST.StockName, 'Services') AS SName, ISNULL(ST.Qty, 0) AS SQty,ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row," +
"S.Barcode,S.Store,SUM(S.Qty) AS Qty,ROUND(SUM(S.Qty * (S.Price - S.Discount)),2) AS Total,ROUND(SUM(S.Qty * ISNULL(S.Discount,0)),2) AS DisTotal  " +
" FROM TblSale AS S LEFT JOIN TblStock AS ST ON ST.Barcode = S.Barcode   AND ST.Store   = S.Store  AND ST.rKey  = S.rKey " + dt_f + v1 +
" GROUP BY S.Barcode,S.Store,S.rKey,ST.Catg,ST.StockName,ST.Qty ORDER BY  S.Barcode ASC;";

            cmd.CommandText = n_;
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
        }

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertSalePersonName(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "";
                string json = "";
                int Upd_AID = 0;
                if (AID == "")
                {
                    M_ = "IF NOT EXISTS (SELECT Top(1) SPName FROM TblSaleInSP" +
           " WHERE SPName = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblSaleInSP (SPName,rKey) values (N'" +
           txtName + "','" + RegKey + "') End;";

                    //    "Insert Into TblSaleInSP (SPName) Values ('" & txtName.Text & "');"
                    var saved = new
                    {
                        SPName = txtName
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblSaleInSP", "INSERT", data: saved);
                }
                else
                {
                    Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblSaleInSP  Where  SPName = N'" + txtName + "' and rKey = '" + RegKey + "'", con);

                    M_ = "Update TblSaleInSP Set SPName = N'" + txtName + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';" +
           "Update TblSale Set SPName  = N'" + txtName + "' Where SPName  = N'" + txtOName + "' and rKey = '" + RegKey + "';";
                    //"Update TblSaleInSP Set SPName = '" & txtName.Text & "' Where AID = '" & Std & "';"
                    json = GlobalClass.getSendJsonDate(RegKey, "TblSaleInSP", "UPDATE", where: new { SPName = txtName, OldSPName = txtOName },
                    data: new { Counter = txtName }); //ဒီ နေရာက update ၂ ကြောင်း
                }

                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "PkUnitInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertInOutTitle(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
        //        TblName = "Update TblBalance Set Abt = N'" & txtName.Text & "' Where Abt = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
        //Upd_AID = GetString_to_ID("Select Top(1) AID From TblBalance  Where  Abt = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")

                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();

                int Upd_AID = GlobalClass.ExecuteQueryReturnInt("Update TblBalance Set Abt = N'" + txtName + "' Where Abt = N'" +
                    txtOName + "' and rKey = '" + RegKey + "';", con);

                string M_ = "Update TblBalance Set Abt = N'" + txtName + "' Where Abt = N'" + txtOName + "' and rKey = '" + RegKey + "';";
                //Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtName.Text & "' Where AID = '" & Std & "';"
                //Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtName.Text & "' Where UName = '" & txtOName.Text & "';"

                string json = GlobalClass.getSendJsonDate(RegKey, "TblBalance", "UPDATE", where: new { Abt = txtName },
                    data: new { Counter = txtName }); //ဒီ နေရာက update ၂ ကြောင်း              

                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "InOutTitleUpdate", json);
                    return Ok(new
                    {
                        message = "Update Complete",
                        sqlite = "",
                        std = 0
                    });
                }
                else
                {
                    return Ok(new
                    {
                        message = "Update Fail!",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertPkUnit(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "";
                string json = "";
                int Upd_AID = 0;
                if (AID == "")
                {

                    M_ = "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit  WHERE UName = N'" + txtName + "' AND rKey= '" + RegKey + 
                        "' and Std = 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" + txtName + "','" + RegKey + "','Pk') End;";

                    //     Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName,Std) Values ('" & txtName.Text & "','');"
                    var saved = new
                    {
                        UName = txtName,
                        Std = ""
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "INSERT", data: saved);
                }
                else
                {
                    Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblUnit  Where  UName = N'" + txtName + "' and rKey = '" + 
                        RegKey + "' and Std = 'Pk'", con);

                    M_ = "Update TblUnit Set UName = N'" + txtName + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';" +
            "Update TblStock Set PkUName = N'" + txtName + "' Where PkUName = N'" + txtOName + "' and rKey = '" + RegKey + "';";

            //Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtName.Text & "' Where AID = '" & Std & "';"
            //Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtName.Text & "' Where UName = '" & txtOName.Text & "';"

                    json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "UPDATE", where: new { UName = txtName, OldCatg = txtOName },
                    data: new { Counter = txtName }); //ဒီ နေရာက update ၂ ကြောင်း
                }

                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "PkUnitInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertUnit(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "";
                string json = "";
                int Upd_AID = 0;
                if (AID == "")
                {
                    M_ = "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit WHERE UName = N'" + txtName + "' AND rKey= '" + RegKey + 
                        "' and Std <> 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'" +  txtName + "','" + RegKey + "','') End;";

                    //   Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName,Std) Values ('" & txtName.Text & "','');"
                    var saved = new 
                    {
                        UName = txtName,
                        Std = ""
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "INSERT", data: saved);
                }
                else
                {
                    Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblUnit  Where  UName = N'" + txtName + "' and rKey = '" + RegKey +  "' and Std <> 'Pk'", con);

                    M_ = "Update TblUnit Set UName = N'" + txtName + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';" +
       "Update TblPurchase Set UName = N'" + txtName + "' Where UName = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
         "Update TblSale Set UName = N'" + txtName + "' Where UName = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
            "Update TblStock Set UName = N'" + txtName + "' Where UName = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
             "Update TblUsgDmg Set UName = N'" + txtName + "' Where UName = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
          "Update TblStockTranfer Set UName = N'" + txtName + "' Where UName = N'" + txtOName + "' and rKey = '" + RegKey + "';";

            //        Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtName.Text & "' Where AID = '" & Std & "';"
            //Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtName.Text & "' Where UName = '" & txtOName.Text & "';"

                    json = GlobalClass.getSendJsonDate(RegKey, "TblUnit", "UPDATE", where: new { UName = txtName, OldCatg = txtOName },
                    data: new { Counter = txtName }); //ဒီ နေရာက update ၂ ကြောင်း
                }

                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "UnitInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertCategories(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string txtOName = data.GetProperty("txtOName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "";
                string json = "";
                int Upd_AID = 0;
                if (AID == "")
                {
                    M_ = "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg" +
             " WHERE Catg = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" + txtName + "','" + RegKey + "') End;";
                    var saved = new //Insert
                    {
                        Catg = txtName
                    };
                    json = GlobalClass.getSendJsonDate(RegKey, "TblCatg", "INSERT", data: saved);
                }
                else
                {
                    Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCatg  Where  Catg = N'" + txtName + "' and rKey = '" + RegKey + "'", con);

                    M_ = "Update TblCatg Set Catg = N'" + txtName + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';" +
              "Update TblPurchase Set Catg = N'" + txtName + "' Where Catg = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
              "Update TblSale Set Catg = N'" + txtName + "' Where Catg = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
            "Update TblStock Set Catg = N'" + txtName + "' Where Catg = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
              "Update TblUsgDmg Set Catg = N'" + txtName + "' Where Catg = N'" + txtOName + "' and rKey = '" + RegKey + "';" +
              "Update TblStockTranfer Set Catg = N'" + txtName + "' Where Catg = N'" + txtOName + "' and rKey = '" + RegKey + "';";

            //        Sq_Lite = Sq_Lite & "Update TblCatg Set Catg = '" & txtName.Text & "' Where AID = '" & Std & "';"
            //Sq_Lite = Sq_Lite & "Update TblStock Set Catg = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "';"

                    json = GlobalClass.getSendJsonDate(RegKey, "TblCatg", "UPDATE", where: new { Catg = txtName,OldCatg = txtOName }, 
                    data: new { Counter = txtName }); //ဒီ နေရာက update ၂ ကြောင်း
                }

                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "CategoriesInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertStore(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string StName = data.GetProperty("StName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore" +
                    " WHERE Store = N'" + StName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'" + StName + "','" + RegKey + "') End;";

                int Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblStore  Where  Store = N'" + StName + "' and rKey = '" + RegKey + "'",con);
                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {
                    //string quyType = "CustomerUpdate";
                    /*        var saved = new //Insert
                            {
                                AID = 105,
                                CName = "ဦးအောင်",
                                PhNo = "09xxxxxxxxx",
                                Address = "ရန်ကုန်",
                                OAmt = 15000m,
                                limitAmt = 100000m,
                                Town = "လှိုင်",
                                Remark = "လက်ကားဝယ်သူ"
                            };
                            string json = GlobalClass.getSendJsonDate(RegKey,"TblCProfile","INSERT",data: saved);
                            await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "CustomerInsert", json);*/
                    /*    string json = GlobalClass.getSendJsonDate(  RegKey,"TblUnit","UPDATE",  where: new { UnitID = 1, ShopID = 2, BranchID = 3 }, //Update
        data: new { UnitName = "BOX", Description = "Box Unit", IsActive = true }); */
                    /*  string json = GlobalClass.getSendJsonDate(RegKey,"TblUnit", "DELETE",   where: new { UnitID = 5, ShopID = 2, BranchID = 3 }); //Delete */
                    var saved = new //Insert
                    {
                        Store = StName,
                        rKey = RegKey                
                    };
                    string json = GlobalClass.getSendJsonDate(RegKey, "TblStore", "INSERT", data: saved);
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "StoreInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> InsertCounter(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            { 
                string conStr = GlobalClass.GetSqlConnectionString(db);
                using SqlConnection con = new SqlConnection(conStr);
                string AID = data.GetProperty("AID").GetString();
                string txtName = data.GetProperty("txtName").GetString();
                string RegKey = data.GetProperty("RegKey").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string M_ = "";
                string json = "";
               int Upd_AID= 0;
                if (AID == "") {
                    M_ = "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter" +
           " WHERE Counter = N'" + txtName + "' AND rKey= '" + RegKey + "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'" + txtName + "','" + RegKey + "') End;";

                    var saved = new //Insert
                    {
                        Counter = txtName
                    };
                      json = GlobalClass.getSendJsonDate(RegKey, "TblCounter", "INSERT", data: saved);

                } else {
                    Upd_AID = GlobalClass.ExecuteQueryReturnInt("Select Top(1) AID From TblCounter  Where  Counter = N'" + txtName + "' and rKey = '" + RegKey + "'", con);
                    M_ = "Update TblCounter Set Counter = N'" + txtName + "' Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

                     json = GlobalClass.getSendJsonDate(RegKey, "TblCounter", "UPDATE", where: new { AID = AID }, 
                     data: new { Counter = txtName });
                }
                if(Upd_AID != 0){
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }
                if (GlobalClass.ExecuteNonQuery(M_, con))
                {                            
                    await GlobalClass.SendSqliteCommandAsync(stockHub, db, RegKey, RegAcNo, "StoreInsert", json);
                    return Ok(new
                    {
                        message = "Save Complete",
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> UpdateStoreProcedure(string db, [FromBody] JsonElement data, [FromServices] IHubContext<StockHub> stockHub)
        {
            try
            {
                string rkey = data.GetProperty("rkey").GetString();
                string OldStore = data.GetProperty("OldStore").GetString();
                string NewStore = data.GetProperty("NewStore").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string Std = data.GetProperty("Std").GetString();
                string conStr = GlobalClass.GetSqlConnectionString(db);

                using SqlConnection con_ = new SqlConnection(conStr);
                int Upd_AID = await GlobalClass.ExecuteQueryReturnIntAsync("Select Top(1) AID From TblStore  Where  Store = N'" + NewStore + "' and rKey = '" + rkey + "'", con_);
                if (Upd_AID != 0)
                {
                    return Ok(new
                    {
                        message = "နာမည်တူရှိနေပါသည်။",
                        sqlite = "",
                        std = 1
                    });
                }

                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStore", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@OldStore", SqlDbType.NVarChar).Value = OldStore;
                    cmd.Parameters.Add("@NewStore", SqlDbType.NVarChar).Value = NewStore;
                    cmd.Parameters.Add("@RegAcNo", SqlDbType.NVarChar).Value = RegAcNo;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                //New
                //string sqliteqry = "";  
                    //Dim Std As String = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & OldStore.Text & "' LIMIT 1")

                    //sqliteqry = "Update TblStore Set Store = '" + NewStore + "' Where AID = '" + Std + "';" +
                    //     "Update TblCounterInOut Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';" +
                    //     "Update TblCtrBlc Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';" +
                    //    "Update TblPurchasePrice Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';" +
                    //    "Update TblSOpening Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';" +
                    //     "Update TblSSaveDraft Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';" +
                    //     "Update TblStock Set Store = '" + NewStore + "' Where Store = '" + OldStore + "';";

                //Store Update ကို ချွင်းချက် အနေနဲ့ frontend မှာ ပြန်ရေးရမယ်
                string json = GlobalClass.getSendJsonDate(rkey,    "TblStore",    "UPDATE",    where: new { AID = Convert.ToInt64(Std), Store = OldStore },
    data: new { Store = NewStore });
                await GlobalClass.SendSqliteCommandAsync(stockHub, db, rkey, RegAcNo, "StoreRename", json);

                //End
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception ex)
            {
                // 🔥 never return null in API
                return Ok("[]");
            }
        }

        //[HttpPost("[action]/{db}")]
        // public IActionResult UpdateStoreProcedure(string db, [FromBody] JsonElement data)
        // {
        //     try
        //     {
        //         string rkey = data.GetProperty("rkey").GetString();
        //         string OldStore = data.GetProperty("OldStore").GetString();
        //         string NewStore = data.GetProperty("NewStore").GetString();
        //         string RegAcNo = data.GetProperty("RegAcNo").GetString();

        //         string conStr = GlobalClass.GetSqlConnectionString(db);
        //         DataTable dt = new DataTable();
        //         using (SqlConnection con = new SqlConnection(conStr))
        //         using (SqlCommand cmd = new SqlCommand("sp_UpdateStore", con))
        //         {
        //             cmd.CommandType = CommandType.StoredProcedure;
        //             cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
        //             cmd.Parameters.Add("@OldStore", SqlDbType.NVarChar).Value = OldStore;
        //             cmd.Parameters.Add("@NewStore", SqlDbType.NVarChar).Value = NewStore;
        //             cmd.Parameters.Add("@RegAcNo", SqlDbType.NVarChar).Value = RegAcNo;
        //             using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        //             {
        //                 da.Fill(dt);
        //             }
        //         }
        //         return Ok(GlobalClass. DataTableToJSONWithJSONNet(dt));
        //     }
        //     catch (Exception ex)
        //     {
        //         // 🔥 never return null in API
        //         return Ok("[]");
        //     }
        // }


        [HttpPost("[action]/{db}")]
        public IActionResult getStock(string db, [FromBody] JsonElement data)
        {
            string rkey = data.GetProperty("rkey").GetString();
            string qy = data.GetProperty("qy").GetString();
            string conStr = GlobalClass.GetSqlConnectionString(db);
            using SqlConnection con = new SqlConnection(conStr);

            string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,";
            QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,";
            QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,";
            QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,";
            QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,";
            QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,";
            QQ = QQ + "0 As Price,";
            QQ = QQ + "0 As FPrice,";
               QQ = QQ + "DSP1,DSP2,DSP3,DSP4";
            string qry = "Select  " + QQ + " From TblStock As S " + qy;
            return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
        }


        [HttpPost("[action]/{db}")]
        public IActionResult UpdatePricePurchaseListByPer(string db, [FromBody] JsonElement data)
        {
            try
            {
                // 🔹 Decode connection
                //string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
                //string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
                //string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
                string rkey = data.GetProperty("rkey").GetString();
                string Catg = data.GetProperty("Catg").GetString();
                string Store = data.GetProperty("Store").GetString();
                string RegAcNo = data.GetProperty("RegAcNo").GetString();
                string Amount = data.GetProperty("Amount").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);
                //SqlConnection con = new SqlConnection(conStr);
                // 🔹 Replace values
                //string Catg_ = Catg.Replace("^", "/").Replace("§", "+");
                //string Store_ = Store.Replace("^", "/").Replace("§", "+");
                // 🔹 Safe convert
                double Amt = 0;
                double.TryParse(Amount, out Amt);
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(conStr))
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
                //return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(qry, con)));
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception ex)
            {
                // 🔥 never return null in API
                return Ok("[]");
            }
        }


        [HttpPost("[action]/{db}")]
        public IActionResult ClosingShopInAdjustStock(string db, [FromBody] JsonElement data)
        {
            try
            {
                string rkey = data.GetProperty("rkey").GetString();
                string Store = data.GetProperty("Store").GetString();

                string conStr = GlobalClass.GetSqlConnectionString(db);

                //string Store_ = Store.Replace("^", "/").Replace("§", "+");
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_FixStockAndPrice_SAFE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300; // 🔥 important
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar).Value = rkey;
                    cmd.Parameters.Add("@Store", SqlDbType.NVarChar).Value = Store;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return Ok(GlobalClass. DataTableToJSONWithJSONNet(dt));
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
        [Route("[action]")] 
        public IActionResult chk_Rtn_qty_std([FromBody] RtnQtyRequest_update req)
        {
            try
            {
                //string Srv = GlobalClass.UnHideKey(req.SrvName).Replace("£", "/");
                //string Pwd = GlobalClass.UnHideKey(req.SrvPwd).Replace("£", "/");
                string db = GlobalClass.UnHideKey(req.DbName).Replace("£", "/");
                string conStr = GlobalClass.GetSqlConnectionString(db);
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

                using (SqlConnection con = new SqlConnection(conStr))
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

        [HttpPost("[action]/{db}")]
        public async Task<IActionResult> getStockChanges(   string db,    [FromBody] StockChangesRequest request,    CancellationToken cancellationToken)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.RKey) ||
                string.IsNullOrWhiteSpace(request.Store))
            {
                return BadRequest("rkey and store are required.");
            }
            // ဒီ action ကို လက်ရှိ POS session policy နဲ့ ချိတ်ပါ။
            // Connection မဖွင့်မီ session က ဒီ db, rKey, Store ကို
            // အသုံးပြုခွင့်ရှိကြောင်း လက်ရှိ authorization logic က စစ်ရပါမယ်။

            string conStr = GlobalClass.GetSqlConnectionString(db);
            using var con = new SqlConnection(conStr);
            using var cmd = new SqlCommand("dbo.usp_GetStockChanges", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@rKey", System.Data.SqlDbType.NVarChar, 100).Value = request.RKey;
            cmd.Parameters.Add("@Store", System.Data.SqlDbType.NVarChar, 200).Value = request.Store;
            cmd.Parameters.Add("@LastVersion", System.Data.SqlDbType.BigInt).Value = (object?)request.LastVersion ?? DBNull.Value;
            await con.OpenAsync(cancellationToken);
            var result = await cmd.ExecuteScalarAsync(cancellationToken);
            if (result is not string json || string.IsNullOrEmpty(json))
                return StatusCode(500, "Stock sync returned no response.");
            return Content(json, "application/json", System.Text.Encoding.UTF8);
        }

        [NonAction]
        public DataRow AdDtRow(DataRow R, int no, string abt, double amt, string store)
        {
            //    DataRow R;
            R["No"] = no;
            R["Abt"] = abt;
            R["Amt"] = amt;
            R["Store"] = store;
            return R;
        }
        public static (string Sq, string Sq2) BuildStockFilter(    JsonElement data, SqlCommand cmd, string RegKey)
        {
            string Get(string name) =>
                data.GetProperty(name).GetString() ?? "";

            string store = Get("Store");
            string doType = Get("DoType");
            string search = Get("Search");
            bool rmQty = data.GetProperty("RmQty").GetBoolean();

            string Sq = " WHERE rKey = @RegKey";
            string Sq2 = "";

            cmd.Parameters.AddWithValue("@RegKey", RegKey);

            if (store != "")
            {
                Sq += " AND Store = @Store";
                cmd.Parameters.AddWithValue("@Store", store);
            }

            if (rmQty)
            {
                Sq += " AND Qty > 0";
            }

            string column = "";

            switch (doType)
            {
                case "Barcode":
                    column = "Barcode";
                    break;

                case "အမည်":
                    column = "StockName";
                    break;

                case "အမျိုးအစား":
                    column = "Catg";
                    break;

                case "အနည်းဆုံးလက်ကျန်အောက်":
                    Sq += " AND (ISNULL(Qty, 0) <= ISNULL(Reorder, 0))";
                    break;

                case "အများဆုံးလက်ကျန်":
                    Sq2 = " ORDER BY Qty DESC";
                    break;

                case "အနည်းဆုံးလက်ကျန်":
                    Sq2 = " ORDER BY Qty ASC";
                    break;

                case "လက်ကျန်မရှိသောစာရင်း":
                    Sq += " AND Qty <= 0";
                    Sq2 = " ORDER BY Qty ASC";
                    break;

                case "Discount %":
                    Sq += " AND (D1 > 0 OR D2 > 0 OR D3 > 0 OR D4 > 0)";
                    break;
            }

            if (column != "" && search != "")
            {
                Sq += " AND " + column + " = @Search";
                cmd.Parameters.AddWithValue("@Search", search);
            }

            return (Sq, Sq2);
        }
        public static (string dt_f, string v1) BuildPurchaseFilter( JsonElement data, SqlCommand cmd, string RegKey)
        {
            string Get(string name) =>
                data.GetProperty(name).GetString() ?? "";

            string store = Get("Store");
            string doType = Get("DoType");
            string search = Get("Search");

            DateTime startDate = DateTime.ParseExact(
                Get("StartDate"), "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);

            DateTime endDate = DateTime.ParseExact(
                Get("EndDate"), "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);

            if (endDate < startDate)
                throw new ArgumentException("Invalid date range.");

            string dt_f = " WHERE S.IDate >= @StartDate " +
                          "AND S.IDate < DATEADD(DAY,1,@EndDate)";

            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate;

            string v1 = " AND S.rKey = @RegKey";

            cmd.Parameters.AddWithValue("@RegKey", RegKey);

            if (store != "")
            {
                v1 += " AND S.Store = @Store";
                cmd.Parameters.AddWithValue("@Store", store);
            }

            string column = "";

            switch (doType)
            {
                case "Barcode":
                    column = "S.Barcode";
                    break;

                case "အမည်":
                    column = "S.StockName";
                    break;

                case "အမျိုးအစား":
                    column = "S.Catg";
                    break;

                case "ဘောက်ချာနံပါတ်":
                    column = "S.VNo";
                    break;

                case "ကုန်သွင်းသူအမည်":
                    column = "S.Ch_sup";
                    break;

                case "လက်ငင်းအဝယ်":
                    v1 += " AND (S.SID = 0 OR S.SID IS NULL)";
                    column = "S.Ch_sup";
                    break;

                case "အကြွေးအဝယ်":
                    v1 += " AND S.SID > 0";
                    column = "S.Ch_sup";
                    break;

                case "အားလုံးရှာရန်":
                    break;
            }

            if (column != "" && search != "")
            {
                v1 += " AND " + column + " = @Search";
                cmd.Parameters.AddWithValue("@Search", search);
            }

            return (dt_f, v1);
        }
        public static (string dt_f, string v1) BuildSaleFilter(   JsonElement data, SqlCommand cmd, string RegKey)
        {
            string Get(string name) => data.GetProperty(name).GetString() ?? "";

            string store = Get("Store");
            string doType = Get("DoType");
            string search = Get("Search");

            DateTime startDate = DateTime.ParseExact(Get("StartDate"), "yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture);
            DateTime endDate = DateTime.ParseExact(Get("EndDate"), "yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture);

            if (endDate < startDate)
                throw new ArgumentException("Invalid date range.");

            string dt_f = " WHERE S.IDate >= @StartDate " + "AND S.IDate < DATEADD(DAY,1,@EndDate)";

            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate;
            string v1 = " AND S.rKey = @RegKey";

            cmd.Parameters.AddWithValue("@RegKey", RegKey);

            if (store != "")
            {
                v1 += " AND S.Store = @Store";
                cmd.Parameters.AddWithValue("@Store", store);
            }

            string column = "";

            switch (doType)
            {
                case "Barcode":
                    column = "S.Barcode";
                    break;

                case "အမည်":
                    column = "S.StockName";
                    break;

                case "အမျိုးအစား":
                    column = "S.Catg";
                    break;

                case "ဘောက်ချာနံပါတ်":
                    column = "S.VNo";
                    break;

                case "ဝယ်သူအမည်":
                    column = "LEFT(S.ChCustomer, CHARINDEX(',', S.ChCustomer + ',') - 1)";
                    break;

                case "အရောင်းဝန်ထမ်း":
                    column = "S.SPName";
                    break;

                case "ကောင်တာ":
                    column = "S.Counter";
                    break;

                case "အသုံးပြုသူအမည်":
                    column = "S.Cashier";
                    break;

                case "မြို့အမည်":
                    column = "S.Town";
                    break;

                case "လက်လီ":
                case "လက်ကား ၁":
                case "လက်ကား ၂":
                case "လက်ကား ၃":
                case "လက်ဆောင်":
                    column = "S.SaleType";
                    search = doType;
                    break;

                case "လက်ငင်းအရောင်း":
                    v1 += " AND (S.CID = 0 OR S.CID IS NULL)";
                    column = "S.ChCustomer";
                    break;

                case "အကြွေးအရောင်း":
                    v1 += " AND S.CID > 0";
                    column = "S.ChCustomer";
                    break;
            }

            if (column != "" && search != "")
            {
                v1 += " AND " + column + " = @Search";
                cmd.Parameters.AddWithValue("@Search", search);
            }

            return (dt_f, v1);
        }

    }
    public class RtnQtyRequest_update
    {
        //public string SrvName { get; set; }
        //public string SrvPwd { get; set; }
        public string DbName { get; set; }
        public string rKey { get; set; }
        public string VNo { get; set; }
        public string QList { get; set; }
        public string IdList { get; set; }
    }
    public sealed class StockChangesRequest
    {
        public string RKey { get; set; } = "";
        public string Store { get; set; } = "";
        public long? LastVersion { get; set; }
    }
    }
