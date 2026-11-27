using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ExMPosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GlobalController : Controller
    {
         [NonAction]
        public IActionResult Index()
        {
            return View();
        }    
 
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getAppSetting(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select Top(1) Currency,NumSale,NoItmBCode,ISNULL(St_SaleInDis,0) as St_SaleInDis,ISNULL(St_VrInDis,0) as St_VrInDis,ISNULL(CashType,0) As CashType,ISNULL(SalePPrice,0) As SalePPrice From TblAppSett Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getAppSettingV6(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select Top(1) Currency,NumSale,NoItmBCode,ISNULL(St_SaleInDis,0) as St_SaleInDis,ISNULL(St_VrInDis,0) as St_VrInDis,ISNULL(CashType,0) As CashType,";
                sq = sq + "ISNULL(SalePPrice,0) As SalePPrice,ISNULL(St_StockQtyNoSale,0) As St_StockQtyNoSale From TblAppSett Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getAppSettingV72(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select Top(1) Currency,NumSale,NoItmBCode,ISNULL(St_SaleInDis,0) as St_SaleInDis,ISNULL(St_VrInDis,0) as St_VrInDis,ISNULL(CashType,0) As CashType,";
            sq = sq + "ISNULL(SalePPrice,0) As SalePPrice,ISNULL(St_StockQtyNoSale,0) As St_StockQtyNoSale,ISNULL(St_SaleInSP,0) as St_SaleInSP From TblAppSett Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult getAppSettingPro(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select Top(1) Currency,NumSale,NoItmBCode,ISNULL(St_SaleInDis,0) as St_SaleInDis,ISNULL(St_VrInDis,0) as St_VrInDis,ISNULL(CashType,0) As CashType,";
            sq = sq + "ISNULL(SalePPrice,0) As SalePPrice,ISNULL(St_StockQtyNoSale,0) As St_StockQtyNoSale,ISNULL(TypeOfShop,1) As TypeOfShop,ISNULL(St_SaleInSP,0) as St_SaleInSP From TblAppSett Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{regAcNo}")]
        [HttpGet]
        public IActionResult getStockUpdate(string SrvName, string SrvPwd, string dbName, string rkey, string regAcNo)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "SELECT AID,Qry FROM dbo.TblStockUpd WHERE rKey = '" + rkey + "' and AcNo = '" + regAcNo + "' order by AID ASC";
             da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult loadPermission(string SrvName, string SrvPwd, string dbName, string rkey,string uname,string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string u_name = uname.Replace("£", "/");
            string pwd_ = pwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,";
            sq = sq + "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,";
            sq = sq + "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,";
            sq = sq + "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) as ps_EdSale from TblLogin Where rKey = '" + rkey + "' and UserName = N'" + u_name + "'  and PWD = N'" + pwd_ + "'";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult loadPermissionV15(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string u_name = uname.Replace("£", "/");
            string pwd_ = pwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string ad = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,";
            ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per";
            string sq = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,";
            sq = sq + "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,";
            sq = sq + "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,";
            sq = sq + "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) as ps_EdSale," + ad + " from TblLogin Where rKey = '" + rkey + "' and UserName = N'" + u_name + "'  and PWD = N'" + pwd_ + "'";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult loadPermissionV159(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string u_name = uname.Replace("£", "/");
            string pwd_ = pwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string ad = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,";
            ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,ISNULL(p_SC_IO,0) As p_SC_IO";
            string sq = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,";
            sq = sq + "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,";
            sq = sq + "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,";
            sq = sq + "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) as ps_EdSale," + ad + " from TblLogin Where rKey = '" + rkey + "' and UserName = N'" + u_name + "'  and PWD = N'" + pwd_ + "'";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult loadPermissionV71(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string u_name = uname.Replace("£", "/");
            string pwd_ = pwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string ad = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,";
            ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,ISNULL(p_SC_IO,0) As p_SC_IO,ISNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt";
            string sq = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,";
            sq = sq + "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,";
            sq = sq + "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,";
            sq = sq + "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) as ps_EdSale," + ad + " from TblLogin Where rKey = '" + rkey + "' and UserName = N'" + u_name + "'  and PWD = N'" + pwd_ + "'";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{uname}/{pwd}")]
        [HttpGet]
        public IActionResult loadPermissionV10(string SrvName, string SrvPwd, string dbName, string rkey, string uname, string pwd)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            string u_name = uname.Replace("£", "/");
            string pwd_ = pwd.Replace("£", "/");
            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string ad = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,";
            ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,ISNULL(p_SC_IO,0) As p_SC_IO,ISNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt,ISNULL(pr_Record_BPrice,1) as pr_Record_BPrice";
            string sq = "Select Top(1) AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,";
            sq = sq + "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,";
            sq = sq + "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,";
            sq = sq + "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) as ps_EdSale," + ad + " from TblLogin Where rKey = '" + rkey + "' and UserName = N'" + u_name + "'  and PWD = N'" + pwd_ + "'";

            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult loadNitification(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");

            string sq = "Select cLogAcc,cLogCtr,cShpCtrIn,cShpAccAmt,cSleEditSPrice,cSleFoc,cSleDist,cSleSaleCrd,cSleTrans,cSleDmge,cSleUse,cSleUndROrd,cSleQtyZro,cSleCrRate,cSpClSaleAmt,cSpClCtrAmt,";
            sq = sq + "cPurcCrd,cRtnESPrice,cRtnEOrdLvl,cRtnDist,cRtnPRtn,cRtnSRtn,cRtnDelStk,cIOGetCrd,cIOOutCrd,cIOOthIn,cIOOutOth,cIOOutFix";
            sq = sq + " from TblNotiSetting Where rKey = '" + rkey + "'";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }

        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult get_AboutTitle(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select DISTINCT Abt from TblBalance As S Where rKey = '" + rkey + "' and InAmt > 0 and  CAID = 0 and SAID = 0 and Edit_Std = 0";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
        }
        [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}")]
        [HttpGet]
        public IActionResult get_AboutTitleOut(string SrvName, string SrvPwd, string dbName, string rkey)
        {
            string Srv = GlobalClass.UnHideKey(SrvName).Replace("£", "/");
            string Pwd = GlobalClass.UnHideKey(SrvPwd).Replace("£", "/");
            string db = GlobalClass.UnHideKey(dbName).Replace("£", "/");

            SqlDataAdapter da;
            DataSet ds = new DataSet();
            SqlConnection conn_hr = new SqlConnection("DATA SOURCE=" + Srv + ",1433; DATABASE=" + db + "; User Id =sa; Password =" + Pwd + ";");
            string sq = "Select DISTINCT Abt from TblBalance  Where rKey = '" + rkey + "' and (OutAmt > 0 or  OutAmtC > 0) and  CAID =0 and SAID =0 and Edit_Std = 0";
            da = new SqlDataAdapter(sq, conn_hr);
            da.Fill(ds, "E");
            return Ok(DataTableToJSONWithJSONNet(ds.Tables["E"]));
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
