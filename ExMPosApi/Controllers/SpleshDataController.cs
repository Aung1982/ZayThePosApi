using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text.Unicode;
using System.Text.Json;

namespace ExMPosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpleshDataController : Controller
    {
        [NonAction]
        public IActionResult Index()
        {
            return View();
        }
        [Route("[action]/{SrvName}/{SrvPwd}")]
        [HttpGet]
        public IActionResult TestApi(string SrvName, string SrvPwd)
        {
            string Srv =SrvName.Replace("£", "/");
            string Pwd = SrvPwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacyServerConnection(Pwd);
            string sq = "SELECT name FROM sys.databases WHERE database_id > 4 AND name <> N'DBRegExPOS' AND HAS_DBACCESS(name) = 1";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            foreach (DataRow row in ds.Tables["E"].Rows.Cast<DataRow>().ToArray())
                if (!GlobalClass.IsDatabaseAllowed(Convert.ToString(row["name"]) ?? ""))
                    ds.Tables["E"].Rows.Remove(row);
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        //'/getStore/:SrvName/:SrvPwd/:dbName/:rkey'
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getStore(string SrvName,string SrvPwd,string dbName,string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string sq = "Select AID,Store,StoreStd,StoreDate,StartVrNo,StartNum from TblStore As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr );
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}")]
        [HttpGet]
        public IActionResult getStock(string SrvName, string SrvPwd, string dbName, string rkey,string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string QQ = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,";
            QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,";
            QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,";
            QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,";
            QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,";
            QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,";
            QQ = QQ + "0 As Price,";
            QQ = QQ + "0 As FPrice,";
            //QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + rkey + "' Order By AID DESC),0) As Price,";
            //QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + rkey + "'  Order By AID DESC),0) As FPrice,";
            QQ = QQ + "DSP1,DSP2,DSP3,DSP4";
            string qry = "Select  " + QQ + " From TblStock As S " + qy;
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
            /*
             *             Dim str_new As String = "SELECT  
                S.AID, S.Barcode, S.StockName, S.Catg, S.Qty, S.Reorder, S.UName, S.Store,
                S.PackSize, S.CrStd,
                S.SPrice1, S.SPrice2, S.SPrice3, S.SPrice4,
                ISNULL(S.D1, 0) AS D1, ISNULL(S.D2, 0) AS D2, ISNULL(S.D3, 0) AS D3, ISNULL(S.D4, 0) AS D4,
                S.FSPrice1, S.FSPrice2, S.FSPrice3, S.FSPrice4,
                S.PkSale1, S.PkSale2, S.PkSale3, S.PkSale4,
                S.FPkSale1, S.FPkSale2, S.FPkSale3, S.FPkSale4,
                0 AS Price,0 AS FPrice,S.DSP1, S.DSP2, S.DSP3, S.DSP4,
                ISNULL(S.PkUName, '') AS PkUName
            FROM TblStock AS S  WHERE S.rKey = '" + rkey + "'
              AND S.Store = N'" & st & "';"
             */
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}")]
        [HttpGet]
        public IActionResult getCProfile(string SrvName, string SrvPwd, string dbName, string rkey, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string QQ = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            QQ = QQ + " - ISNULL((Select Sum(InAmt  + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)) As Balance";
            string qry = "Select  AID,CName,PhNo,Address,OAmt," + QQ + " from TblCProfile As S " + qy + " Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}")]
        [HttpGet]
        public IActionResult getCProfileV15(string SrvName, string SrvPwd, string dbName, string rkey, string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string QQ = "((ISNULL((Select  Sum((D.Price - ISNULL(Discount,0)) * D.Qty) As Amt from TblSale As D where D.CID = S.AID and rKey = '" + rkey + "' Group By D.CID),0) + S.OAmt) ";
            QQ = QQ + " - ISNULL((Select Sum(InAmt  + DisAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + rkey + "' Group By D1.CAID),0)) As Balance";
            string qry = "Select AID,CName,PhNo,Address,OAmt," + QQ + ",ISNULL(limitAmt,0) as limitAmt from TblCProfile As S " + qy + " Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getPPrice(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,SName,Qty,Price,Store From TblPurchasePrice Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getTopup(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select '" + System.DateTime.Today.Date + "' as IDate,Sum(InAmt) As InAmt,Sum(OutAmt) as OutAmt,'Start' as AccNo,'' as Remark,'' as Abt From TblTopup As S Where rKey = '" + rkey + "' Group By rKey";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getServices(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
           using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select SName,Max(UName) As UName,Max(Price) as Price From TblServices As S Where rKey = '" + rkey + "' Group By SName";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCatg(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string  qry = "Select Catg from TblCatg  Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCurrency(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
          using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select Top(1) AID,Amt From TblCurrency Where rKey = '" + rkey + "' Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getUnit(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select UName from TblUnit As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getUnit_v58(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select UName,Std from TblUnit As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult Get_SpleshData(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            return Ok(DataTableToJSONWithJSONNet(GlobalClass.Sp_SpleshData_dt(rkey, conn_hr)));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCounter(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select DISTINCT Counter from TblCounter As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getPump(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select DISTINCT pName from TblPump As S Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getAccount(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
             using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,UserName,Pwd,RegPhNo1,RegPhNo2,PrttStore as LoginType From TblAccount Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

       [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getLogin(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,UserName,PWD,ISNULL(ps_EdSale,0) as ps_EdSale From TblLogin Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //'TblBankAcc (BName,AccNo,OAmt
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getBankAcc(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,BName,AccNo,OAmt From TblBankAcc Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //'TblSaleInSP (AID int IDENTITY,SPName nvarchar(200),rKey nvarchar(50))
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getSPName(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,SPName From TblSaleInSP Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}")]
        [HttpGet]
        public IActionResult getSProfile(string SrvName, string SrvPwd, string dbName, string rkey,string qy)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + rkey + "'  Group By D.SID),0) + S.OAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "'  Group By D1.SAID),0)) As Amt,";
            Q1 = Q1 + "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID and rKey = '" + rkey + "'  Group By D.SID),0) + S.FAmt) ";
            Q1 = Q1 + " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID and rKey = '" + rkey + "'  Group By D1.SAID),0)) As FrAmt";
            string qry = "Select Remark,AID,SName,PhNo,Address,OAmt,FAmt," + Q1 + " from TblSProfile As S " + qy + " Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        //For Web Report
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getSProfile4Report(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet(); //Supplier_Table SName,PhNo,Address,AID
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
                      string qry = "Select AID,SName,PhNo,Address from TblSProfile Where rKey = '" + rkey + "' Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCProfile4Report(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select AID,CName,PhNo,Address from TblCProfile Where rKey = '" + rkey + "' Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E"); //TblCProfile AID,CName,PhNo,Address 
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCashSup4Report(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select DISTINCT Ch_sup From TblPurchase Where rKey = '" + rkey + "' Order By AID DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E"); //"Select DISTINCT Ch_sup From TblPurchase Where rKey = '" & RegKey & "'"
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getCashCust4Report(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select ChCustomer From TblSale Where rKey = '" + rkey + "' GROUP BY ChCustomer ORDER BY MAX(AID) DESC";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E"); //"Select DISTINCT Ch_sup From TblPurchase Where rKey = '" & RegKey & "'"
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{qy}")]
        [HttpGet]
        public IActionResult getStock4Report(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            string qry = "Select  Barcode,StockName From TblStock Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(qry, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult getLogin(string SrvName, string SrvPwd, string dbName, string rkey,string uname,string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string u_Name = uname.Replace("^", "/");
            string pwd_ = pwd.Replace("^", "/");
            string AcBlc = "ISNULL((Select SUM(InAmt - OutAmt) As Blc From TblTopup As D Where D.rKey = S.rKey Group By D.rKey),0) as Blc,";
            string qry = "Select  " + AcBlc + "AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd,rKey,PrttStore From TblAccount As S Where UserName = @UserName and Pwd = @Password and rKey = @RegKey";
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            return Ok(DataTableToJSONWithJSONNet(
                GlobalClass.ReadLegacyLogin(qry, conn_hr, rkey, u_Name, pwd_)));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult getLogin_79(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string u_Name = uname.Replace("^", "/");
            string pwd_ = pwd.Replace("^", "/");
                string AcBlc = "ISNULL((Select SUM(InAmt - OutAmt) As Blc From TblTopup As D Where D.rKey = S.rKey Group By D.rKey),0) as Blc,";
            string qry = "Select  " + AcBlc + "AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey,PrttStore From TblAccount As S Where UserName = @UserName and Pwd = @Password and rKey = @RegKey";
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            return Ok(DataTableToJSONWithJSONNet(
                GlobalClass.ReadLegacyLogin(qry, conn_hr, rkey, u_Name, pwd_)));
        }
       
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}/{IsDeliRmk}")]
        [HttpGet]
        public IActionResult getLogin_79_2(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd,Boolean IsDeliRmk)
        {

            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            string u_Name = uname.Replace("^", "/");
            string pwd_ = pwd.Replace("^", "/");
            string rmk_sale = "'' as DeliRmk,";
            if (IsDeliRmk) {
                rmk_sale = "ISNULL((Select Top(1) x_VrIn3inRemark From TblRePrint As D Where D.rKey = S.rKey Order By D.AID  DESC),'') as DeliRmk,";
            }
            string AcBlc = "ISNULL((Select SUM(InAmt - OutAmt) As Blc From TblTopup As D Where D.rKey = S.rKey Group By D.rKey),0) as Blc,";
            string qry = "Select  " + rmk_sale  + AcBlc + "AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey,ISNULL(PrttStore,'') as PrttStore From TblAccount As S Where UserName = @UserName and Pwd = @Password and rKey = @RegKey";
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(db, Pwd);
            return Ok(DataTableToJSONWithJSONNet(
                GlobalClass.ReadLegacyLogin(qry, conn_hr, rkey, u_Name, pwd_)));
        }
        [NonAction]
        public bool CreateTBL(string v1, string SrvName, string SrvPwd, string dbName)
        {
            SqlCommand cmd;
            using SqlConnection conn_hr = GlobalClass.CreateLegacySqlConnection(dbName, SrvPwd);
            try
            {
                cmd = new SqlCommand(v1, conn_hr);
                if (conn_hr.State == ConnectionState.Closed)
                    conn_hr.Open();
                cmd.ExecuteNonQuery();
                if (conn_hr.State == ConnectionState.Open)
                    conn_hr.Close();
                return true;
            }
            catch (Exception ex)
            {
                if (conn_hr.State == ConnectionState.Open)
                    conn_hr.Close();
                return false;
            }
        }
        [NonAction]
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString =JsonConvert.SerializeObject(table);
            return JSONString;
           }

          //[HttpPost("createUser")]
        //public IActionResult CreateUser([FromBody] User user)
        //{
        //    if (user == null)
        //    {
        //        return BadRequest("User data is null.");
        //    }

        //    return Ok($"User {user.Name} from {user.Address.City} was created.");
        //}
    }
    //Example for Json para

    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
    }

    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Address Address { get; set; }
    }
          }
