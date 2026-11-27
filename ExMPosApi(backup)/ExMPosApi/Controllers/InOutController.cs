using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ExMPosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class InOutController : Controller
    {
        [HttpPost("[action]/{db}")]
        public IActionResult DoCEditByVr(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //    Select Case pAmt - OrgPAmt
                //    Case 0
                //    Case > 0
                //        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
                //        M_ = M_ & LoginDate & "',N'" & VNo & "','" & pAmt - OrgPAmt & "','0','0','0','0','0','0','" & caid_ & "',N'" & Abt & "',N'','0','0',N'" & LoginStore & "','0','7','" & RegKey & "','" & STime & "');"
                //        M_ = M_ & InOut_Qry(pAmt - OrgPAmt, 0, VNo & ", " & Abt, "", "CASH", "", STime)
                //    Case < 0
                //        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
                //        M_ = M_ & LoginDate & "',N'" & VNo & "','" & pAmt - OrgPAmt & "','0','0','0','0','0','0','" & caid_ & "',N'" & Abt & "',N'','0','0',N'" & LoginStore & "','0','7','" & RegKey & "','" & STime & "');"
                //        M_ = M_ & InOut_Qry(0, (OrgPAmt - pAmt), VNo & ", " & Abt, "", "CASH", "", STime)
                //End Select
                //M_ = M_ & "UPDATE TblSale SET VrPaid =  '" & pAmt & "' WHERE AID  IN "
                //M_ = M_ & "(SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text
                //M_ = M_ & "' and CID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"

                string RegKey = data.GetProperty("RegKey").GetString();
                decimal diff = data.GetProperty("diff").GetDecimal();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string caid_ = data.GetProperty("caid_").GetString();
                string Abt = data.GetProperty("Abt").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                //string STime = data.GetProperty("STime").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string pAmt = data.GetProperty("pAmt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();

                //decimal diff = pAmt - OrgPAmt;
                string M_ = "";
                if (diff > 0)
                {
                    M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('" +
                  LoginDate + "',N'" + VNo + "','"  + diff + "','0','0','0','0','0','0','" + caid_ + "',N'" + Abt + "',N'','0','0',N'" +
                  LoginStore + "','0','7','" + RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                   // M_ = M_ & InOut_Qry(pAmt - OrgPAmt, 0, VNo & ", " & Abt, "", "CASH", "", STime)
                    M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
                        "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" +LoginDate + "',N'" +
                            LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','" + diff + "','0',N'" + VNo + ", " + Abt + "',N'','','',N'CASH',N'" +
                         VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                    if (diff < 0)
                    {
                        M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark," +
                            "CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('" + LoginDate + "',N'" + VNo + "','" + diff +
                            "','0','0','0','0','0','0','" + caid_ + "',N'" + Abt + "',N'','0','0',N'" + LoginStore + "','0','7','" + RegKey +
                            "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                        // M_ = M_ & InOut_Qry(pAmt - OrgPAmt, 0, VNo & ", " & Abt, "", "CASH", "", STime)
                        //M_ = M_ & InOut_Qry(0, (OrgPAmt - pAmt), VNo & ", " & Abt, "", "CASH", "", STime)
                        M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime," +
                                     "LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" +
                                    LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + ((-1) * diff) + "',N'" +
                                    VNo + ", " + Abt + "',N'','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID +
                                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
        //                Dim M_ As String = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('"
        //M_ = M_ & LoginDate & "',N'" & LoginCounter & "',N'" & LoginUser & "',N'" & LoginStore & "','" & InAmt & "','" & OutAmt & "',N'" & Abt & "',N'" & Rmk & "','','',N'" & CaBk & "',N'" & VrNo
        //M_ = M_ & "','1','0','0','" & RegKey & "','" & Ctr_Section_AID & "','" & tm & "');"
                    }                 
                }
                M_ += "UPDATE TblSale SET VrPaid =  '" + pAmt + "' WHERE AID  IN  (SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" +
                  LoginDate + "' and VNo = N'" + VNo + "' and CID = '" + caid_ + "' and rKey = '" + RegKey + "' ORDER BY AID ASC);";        

                bool CompleteStd = true;
                if (M_ != "")
                {
                    CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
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

        [HttpPost("[action]/{db}")]
        public IActionResult GetInOutRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
 
                string RegKey = data.GetProperty("RegKey").GetString();              
                string sDate = data.GetProperty("sDate").GetString();
                string eDate = data.GetProperty("eDate").GetString();
                string CAID = data.GetProperty("CAID").GetString();
                string Store = data.GetProperty("Store").GetString();
                string CName = data.GetProperty("CName").GetString();        
                string qy = " Where S.rKey = '" + RegKey + "'";
           if(Store!= "")   qy += " and S.Store = N'" + Store + "'";       
                if (CName != "") qy += " and S.CID = (Select Top(1) AID From TblCProfile Where CName = N'" + CName + "' and rKey = '" + RegKey + "')";

                else if         (!string.IsNullOrWhiteSpace(CAID) && CAID != "0") qy += " and S.CID = '" + CAID + "'";
                //(CAID != "" || CAID != "0") qy += " and S.CID = '" + CAID + "'";
                 qy += " and S.IDate BETWEEN '" + sDate + "' AND '" + eDate + "'";   

                //string sq = "Select (Select Top(1) D.ChCustomer from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As CName," +
                //        "(Select Top(1) D.Store from TblSale As D where D.VNo = S.VNo and D.CID = S.CID) As Store,(Select Top(1) D.IDate from TblSale"+
                //        " As D where D.VNo = S.VNo and D.CID = S.CID) As IDate,ROW_NUMBER() OVER(ORDER BY S.VNo ASC) AS Row,VNo,CID,Sum(Qty) As Qty,"+
                //        "ROUND(SUM((Qty * (Price - Discount))),2) as Total,ROUND(SUM((Qty * ISNULL(Discount,0))),2) as DisTotal,SUM(ISNULL(VrPaid,0)) as paidAmt," +
                //        "ROUND(SUM((Qty * (Price - Discount))) -SUM(ISNULL(VrPaid,0)),2)  as BlcAmt from TblSale As S " + qy + " Group By VNo,CID Order by Max(AID) ASC";

                string x_ = ";WITH X AS (SELECT S.AID,S.VNo,S.CID,S.ChCustomer,S.Store,S.IDate," +
            " ROW_NUMBER() OVER(PARTITION BY S.VNo, S.CID ORDER BY S.AID ASC) AS rn,  SUM(S.Qty) OVER (PARTITION BY S.VNo, S.CID) AS Qty," +
           " ROUND(SUM(S.Qty * (S.Price - S.Discount)) OVER (PARTITION BY S.VNo, S.CID),2) AS Total," +
           " ROUND(SUM(S.Qty * ISNULL(S.Discount,0)) OVER (PARTITION BY S.VNo, S.CID), 2) AS DisTotal," +
           " SUM(ISNULL(S.VrPaid,0)) OVER (PARTITION BY S.VNo, S.CID) AS paidAmt,  ROUND(SUM(S.Qty * (S.Price - S.Discount)) OVER (PARTITION BY S.VNo, S.CID) -" +
              "  SUM(ISNULL(S.VrPaid,0)) OVER (PARTITION BY S.VNo, S.CID), 2) AS BlcAmt, MAX(S.AID) OVER ( PARTITION BY S.VNo, S.CID ) AS MaxAID    FROM dbo.TblSale AS S " + qy + ")" +
    " SELECT  X.ChCustomer AS CName,X.Store,X.IDate,ROW_NUMBER() OVER" +
    " (ORDER BY X.VNo ASC) AS [Row],X.VNo,X.CID,X.Qty,X.Total,X.DisTotal,X.paidAmt,X.BlcAmt  FROM X WHERE X.rn = 1 ORDER BY X.MaxAID ASC;";         

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);

                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoCPaidByVr(string db, [FromBody] JsonElement data)
        {
            try
            {
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string Amt = data.GetProperty("Amt").GetString();
                string caid_ = data.GetProperty("caid_").GetString();
                string Abt = data.GetProperty("Abt").GetString();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string SvStore = data.GetProperty("SvStore").GetString();
                string txtSDt = data.GetProperty("txtSDt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();

                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_=  "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt," +
                    "Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('" + txtDate + "',N'" + VNo + "','" + Amt +
                    "','0','0','0','0','0','0','" + caid_ + "',N'" + Abt + "',N'" + txtRemark + "','0','0',N'" + SvStore + "','0','7','" + RegKey +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                M_ += "UPDATE TblSale SET VrPaid = VrPaid + '" + Amt + "' WHERE AID  IN " +
               "(SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" + txtSDt + "' and VNo = N'" + VNo +
               "' and CID = '" + caid_ + "' and rKey = '" + RegKey + "' ORDER BY AID ASC);";

                //  M_ = M_ + InOut_Qry(Amt, 0, VNo + ", " + Abt, txtRemark.Text, "CASH", "", STime)
                // Public Function InOut_Qry(ByVal InAmt As Double, ByVal OutAmt As Double, ByVal Abt As String, ByVal Rmk As String, ByVal CaBk As String, ByVal VrNo As String, ByVal tm As String) As String  
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime,CashType," +
                    "VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter + "',N'" + LoginUser +
                    "',N'" + SvStore + "','" + Amt + "','0',N'" + Abt + "',N'" + txtRemark + "','','',N'CASH',N'" + VNo +
         "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                //=============================
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_ , con));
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
        public IActionResult GetIO_FixedRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                //   Public Sub FindInOutRecord(ByVal sDate As String, ByVal eDate As String, ByVal CAID As String, ByVal Store As String, ByVal CName As String)
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string sDate = data.GetProperty("sDate").GetString();
                string eDate = data.GetProperty("eDate").GetString();

                string Sq = " Where rKey = '" + RegKey + "' and IDate BETWEEN '" + sDate + "' AND '" + eDate + "'";
                if (Store != "") Sq += " and Store = N'" + Store + "'";
                //Uc_InAmt.ReportSellByDate(Sq + " and IDate BETWEEN '" + txtSDate.Text + "' AND '" + txtEDate.Text + "'")
                string x_ = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,Store,Title,PrdMonth,LstDate,Amount," +
                      "PerAmt,Remark,rKey,AID from TbFixedAccess As S " + Sq + " Order By AID";

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult GetIO_InRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string sDate = data.GetProperty("sDate").GetString();
                string eDate = data.GetProperty("eDate").GetString();
                string CName = data.GetProperty("CName").GetString();
                bool isCustomer = data.GetProperty("isCustomer").GetBoolean();
                string caid_ = data.GetProperty("caid_").GetString();
                
                string Sq = " Where S.rKey = '" + RegKey + "' and S.IDate BETWEEN '" + sDate + "' AND '" + eDate + "' and  S.InOutType = 7 and  SAID = '0'";
                if (Store != "") Sq += " and S.Store = N'" + Store + "'";             
                //if (isCustomer) 
                //    Sq += "  and S.CAID > 0";
                //else
                //    Sq += "  and S.CAID = 0";
                if (CName != "")
                {
                    if (isCustomer)
                    {
                        Sq += " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" + CName + "' and rKey = '" + RegKey + "')";
                    }
                    else {
                        Sq += "  and S.Abt = N'" + CName + "'";
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(caid_) && caid_ != "0") Sq += " and S.CAID = '" + caid_ + "'";
                    //if (caid_ != "" || caid_ != "0") Sq += " and S.CAID = '" + caid_ + "'";
                }             
                //Uc_InAmt.ReportSellByDate(Sq + " and IDate BETWEEN '" + txtSDate.Text + "' AND '" + txtEDate.Text + "'") 
                //Uc_InAmt.FindInAmtRcd(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and  S.InOutType = 7 and  SAID = '0'")
                string x_ = "Select ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" + RegKey +
                        "'),'') As CName,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,InAmt,DisAmt,CAID,Abt,Remark,Store,AID,Edit_Std,OutAmt" +
                        " from TblBalance As S " + Sq + " Order By AID";   

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult FindIO_OutRecord(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string Store = data.GetProperty("Store").GetString();
                string sDate = data.GetProperty("sDate").GetString();
                string eDate = data.GetProperty("eDate").GetString();
                string SName = data.GetProperty("SName").GetString();
                string OthQry = data.GetProperty("OthQry").GetString(); //and  (OutAmt <> 0  or OutAmtC <> 0)  InOutType = 5 ဒါမျိုးတွေထည့်ရန်
                string said_ = data.GetProperty("said_").GetString();
                bool isSupplier= data.GetProperty("isSupplier").GetBoolean();

                string sq = " Where rKey = '" + RegKey + "' and IDate Between '" + sDate + "' and '" + eDate + "'";
       if(Store!="") sq = sq + " and Store = N'" + Store + "'";
                if (SName != "")
                {
                    if (isSupplier)
                    {
                        sq += " andS.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" + SName + "' and rKey = '" + RegKey + "')";
                    }
                    else
                    {
                        sq   += "  and S.Abt = N'" + SName + "'";
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(said_) && said_ != "0") sq += " and S.SAID = '" + said_ + "'";
                   // if (said_ != "" || said_ != "0") sq += " and S.SAID = '" + said_ + "'";
                }
                sq += OthQry;
              
           string x_ = "Select ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SAID and rKey = '" + RegKey +
                    "'),'') As CName,ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,VNo,OutAmt,DisAmt,OutAmtC,DisAmtC,SAID,"+
                    "Abt,Remark,Store,AID,CrAID,Edit_Std from TblBalance As S " + sq + " Order By AID";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoInEditAmt(string db, [FromBody] JsonElement data)
        {
            try
            {            
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_ = "";

                string RegKey = data.GetProperty("RegKey").GetString();
                bool isCustomer = data.GetProperty("isCustomer").GetBoolean();
                decimal OutAmt = data.GetProperty("OutAmt").GetDecimal();
                decimal DefAmt = data.GetProperty("DefAmt").GetDecimal();
                int aid_ = data.GetProperty("aid_").GetInt32();
                string VNo = data.GetProperty("VNo").GetString();
                string CboAbt = data.GetProperty("CboAbt").GetString();
                string txtByVr = data.GetProperty("txtByVr").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                decimal Disc = data.GetProperty("Disc").GetDecimal();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                string cboStation = data.GetProperty("cboStation").GetString();

                if (OutAmt > 0) {
                    //DefAmt = ChangeNumber(txtOrgAmt.Text) - OutAmt
             if (DefAmt > 0) {
                        //M_ += InOut_Qry(DefAmt, 0, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                            "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','" + DefAmt.ToString() + "','0',N'" + CboAbt + "',N'ဝင်ငွေပြင်ဆင်ခြင်းမှ','','',N'CASH',N'" + VNo +
                  "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                    }
                    else {
                      //  M_ = M_ & InOut_Qry(0, (-1 * DefAmt), CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
                            //InAmt, OutAmt, Abt, Rmk, CaBk, VrNo ,  tm
                     M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                            "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + (-1 * DefAmt).ToString() + "',N'" + CboAbt + "',N'ဝင်ငွေပြင်ဆင်ခြင်းမှ','','',N'CASH',N'" + VNo +
                            "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
             }
           }
                else {
                    if (DefAmt > 0) {
                   // M_ = M_ & InOut_Qry(0, DefAmt, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
                    M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                            "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + DefAmt.ToString() + "',N'" + CboAbt + "',N'ဝင်ငွေပြင်ဆင်ခြင်းမှ','','',N'CASH',N'" + VNo +
                            "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                    } else {
                    //M_ = M_ & InOut_Qry((-1 * DefAmt), 0, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
                     M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                            "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','" + (-1 * DefAmt).ToString() + "','0',N'" + CboAbt + "',N'ဝင်ငွေပြင်ဆင်ခြင်းမှ','','',N'CASH',N'" + VNo +
                            "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                    }
            }  
                if (isCustomer) {
                    M_ += "Update TblBalance Set InAmt = '" + Amt.ToString() + "',DisAmt = '" + Disc.ToString() + "',OutAmt='" + OutAmt.ToString() +
                        "',Remark = N'" + txtRemark + "',Store = N'" + cboStation + "',IDate = '" + txtDate + "' Where rKey = '" + RegKey + "' and AID = '" + aid_ + "';";
                } else {
                    M_ += "Update TblBalance Set InAmt = '" + Amt.ToString() + "',DisAmt = '" + Disc.ToString() + "',OutAmt='" + OutAmt.ToString() +
                        "',Abt = N'" + CboAbt + "',Remark = N'" + txtRemark + "',Store = N'" + cboStation + "',IDate = '" + txtDate + "' Where rKey = '" + RegKey + "' and AID = '" + aid_.ToString() + "';";
               }
                if (DefAmt > 0) {
                    if (txtByVr == "By Vr Cash" && aid_ > 0 && VNo != "") {
                        M_ += ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" + VNo +
                 "' and CID = '" + aid_.ToString() + "' and rKey = '" + RegKey + "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid + '" + DefAmt.ToString() + "';";
                    }
            }
                else {
                    if (txtByVr == "By Vr Cash" && aid_ > 0 && VNo != "") {
                        M_ += ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" + VNo +
                          "' and CID = '" + aid_.ToString() + "' and rKey = '" + RegKey + "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid - '" +
                          DefAmt.ToString() + "';";
                    }
             }
                //=============================
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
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
        public IActionResult DoOutEditAmt(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_ = "";
                string RegKey = data.GetProperty("RegKey").GetString();
                bool isSupplier = data.GetProperty("isSupplier").GetBoolean();
                decimal DefAmt = data.GetProperty("DefAmt").GetDecimal();
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                decimal Disc = data.GetProperty("Disc").GetDecimal();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string cboStation = data.GetProperty("cboStation").GetString();
                string AID = data.GetProperty("AID").GetString();
                string txtDate = data.GetProperty("txtDate").GetString();
                decimal AmtC = data.GetProperty("AmtC").GetDecimal();
                decimal DiscC = data.GetProperty("DiscC").GetDecimal();
                string CboAbt = data.GetProperty("CboAbt").GetString();
                string lbl = data.GetProperty("lbl").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
 
                if (isSupplier) {
                M_ += "Update TblBalance Set OutAmt = '" + Amt.ToString() + "',DisAmt = '" + Disc.ToString() + "',Remark = N'" + txtRemark + "',Store = N'" + cboStation +
                           "',OutAmtC = '" + AmtC.ToString() + "',DisAmtC = '" + DiscC.ToString() + "',IDate = '" + txtDate + "' Where rKey = '" + RegKey + "' and AID = '" + AID + "';";
                  }
               else {
                M_ += "Update TblBalance Set OutAmt = '" + Amt.ToString() + "',DisAmt = '" + Disc.ToString() + "',Abt = N'" + CboAbt + "',Remark = N'" + txtRemark + "',Store = N'" + 
                        cboStation + "',OutAmtC = '" + AmtC.ToString() + "',DisAmtC = '" + DiscC.ToString() + "',IDate = '" + txtDate + "' Where rKey = '" + RegKey + "' and AID = '" + AID + "';";
             }
            if (DefAmt > 0) {
                    //M_ = M_ & InOut_Qry(DefAmt, 0, CboAbt.Text, "ထွက်ငွေပြင်ဆင်ခြင်းမှ " & lbl, "CASH", "", STime)
                   //InAmt, OutAmt, Abt, Rmk, CaBk, VrNo ,  tm
                    M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                           "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                           "',N'" + LoginUser + "',N'" + LoginStore + "','" + DefAmt.ToString() + "','0',N'" + CboAbt + "',N'ထွက်ငွေပြင်ဆင်ခြင်းမှ " + lbl +
                           "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                } else {
                //M_ = M_ & InOut_Qry(0, (-1 * DefAmt), CboAbt.Text, "ထွက်ငွေပြင်ဆင်ခြင်းမှ " & lbl, "CASH", "", STime)
                      M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                           "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                           "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + (-1 * DefAmt).ToString() + "',N'" + CboAbt + "',N'ထွက်ငွေပြင်ဆင်ခြင်းမှ " + lbl +
                           "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                }
                //=============================
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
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
        public IActionResult DoDeleteFixedAmt(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_ = "";
                string RegKey = data.GetProperty("RegKey").GetString();
                string  AID= data.GetProperty("AID").GetString();           
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string CboAbt = data.GetProperty("CboAbt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string IDate = data.GetProperty("IDate").GetString();
                string Store = data.GetProperty("Store").GetString();
 
                M_ = "Delete From TbFixedAccess Where AID = '" + AID + "' and rKey = '" + RegKey + "';";
                //Dim STime As String = Now.TimeOfDay().ToString()
               // Dim Sqlite_Qry As String = InOut_Qry(Amt, 0, Dgv_Fix.CurrentRow.Cells(3).Value.ToString, "ပုံသေကုန်ကျစားရိတ် ဖျက်ခြင်းမှ", "CASH", "", STime)
                         //M_ = M_ & InOut_Qry(DefAmt, 0, CboAbt.Text, "ထွက်ငွေပြင်ဆင်ခြင်းမှ " & lbl, "CASH", "", STime)
                         //InAmt, OutAmt, Abt, Rmk, CaBk, VrNo ,  tm
             M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                         "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                          "',N'" + LoginUser + "',N'" + LoginStore + "','" + Amt.ToString() + "','0',N'" + CboAbt + "',N'ပုံသေကုန်ကျစားရိတ် ဖျက်ခြင်းမှ" + 
                          "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

             M_ += "Delete From TblBalance Where rKey = '" + RegKey + "' and InOutType = 8 and VNo = 'Depreciation' and Abt =N'ပုံသေကုန်ကျစားရိတ်' and Store = N'" +
                    Store + "' and OutAmt = '" + Amt.ToString() + "' and IDate = '" + IDate + "';";
               // Del = Del & Sqlite_Qry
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
        public IActionResult FindCustomerByCAID(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string CAID_ = data.GetProperty("CAID_").GetString();          

                string x_ = "Select Top(1) AID,CName,PhNo,Address from TblCProfile As S Where rKey = '" +
                                 RegKey + "' and AID = N'" + CAID_ + "'";
            
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoDeleteInAmt(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_ = "";
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                decimal Amt_out = data.GetProperty("Amt_out").GetDecimal();
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string CboAbt = data.GetProperty("CboAbt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string VNo = data.GetProperty("VNo").GetString();

                // Del = Del & Sqlite_Qry
                if (Amt_out > 0) {
                //    Sqlite_Qry = InOut_Qry(Amt_out, 0, Dgv_Cust.CurrentRow.Cells(8).Value.ToString, "ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ", "CASH", "", STime)
                    M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                            "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                             "',N'" + LoginUser + "',N'" + LoginStore + "','" + Amt_out.ToString() + "','0',N'" + CboAbt + "',N'ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ" +
                             "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                } else {
                    //   Sqlite_Qry = InOut_Qry(0, Amt, Dgv_Cust.CurrentRow.Cells(8).Value.ToString, "ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ", "CASH", "", STime)
                    M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                           "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + Amt.ToString() + "',N'" + CboAbt + "',N'ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ" +
                            "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                }
                    M_ += "Delete From TblBalance Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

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
        public IActionResult DoInsertInOutAmount(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================    
                string RegKey = data.GetProperty("RegKey").GetString();
                string DoSle = data.GetProperty("DoSle").GetString();
                string cboType = data.GetProperty("cboType").GetString();         
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                decimal Disc = data.GetProperty("Disc").GetDecimal();
                string aid_ = data.GetProperty("AID").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string Abt = data.GetProperty("Abt").GetString();
                string Rmk = data.GetProperty("Rmk").GetString();
                string SvStore = data.GetProperty("SvStore").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();           
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string VNo = data.GetProperty("VNo").GetString();

                decimal In_Amt = 0;
                decimal Out_Amt = 0;
                string Clm = "";

                if (DoSle == "Customer")
                {
                    switch (cboType)
                    {
                        case "ပေးရန်ရှိ(သွင်း)":
                            In_Amt = Amt;
                            Clm = "'" + Amt.ToString() + "','" + Disc.ToString() + "','0'";
                            break;

                            case "အကြွေး(ရ) ငွေ" :
                            In_Amt = Amt;
                            Clm = "'" + Amt.ToString() + "','" + Disc.ToString() + "','0'";
                               break;

                            case "စရံ(ရ)" :
                            In_Amt = Amt;
                            Clm = "'" + Amt.ToString() + "','" + Disc.ToString() + "','0'";
                            break;

                        case "ပေးရန်ရှိ(ပေး)":
                            Out_Amt = Amt;
                            Clm = "'0','" + Disc.ToString() + "','" + Amt.ToString() + "'";
                               break;

                        case "ရရန်ရှိ(သွင်း)":
                            Out_Amt = Amt;
                            Clm = "'0','" + Disc.ToString() + "','" + Amt.ToString() + "'";
                break;
                    }
                }
                else
                {
                    In_Amt = Amt;
                    Clm = "'" + Amt.ToString() + "','0','0'";
                }

                string M_ = "INSERT INTO TblBalance (IDate,VNo,InAmt,DisAmt,OutAmt,InAmtC,OutAmtC,DisAmtC,SAID,CAID,Abt,Remark," +
                    "CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('" + txtSDate + "',N'" + VNo + "'," + Clm + ",'0','0','0','0','" +
                    aid_ + "',N'" + Abt + "',N'" + Rmk + "','0','0',N'" + SvStore + "','0','7','" + RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                   // Dim Sqlite_Q As String = InOut_Qry(In_Amt, Out_Amt, VNo, Rmk, "CASH", "", STime)
                                 M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                           "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                            "',N'" + LoginUser + "',N'" + LoginStore + "','" + In_Amt.ToString() + "','" + Out_Amt.ToString() + "',N'" + Abt + "',N'ဝင်ငွေ/ထွက်ငွေဖျက်ခြင်းမှ" +
                            "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "fail!"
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
        public IActionResult FindCustomerByNameWithBalance(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string CName = data.GetProperty("CName").GetString();

                string x_ = "Select ((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty)) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" +
                    RegKey + "' Group By D.CID),0) +  ISNULL(S.OAmt, 0))  -ISNULL((Select Sum((InAmt + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" +
                    RegKey + "' Group By D1.CAID),0)) As Amt, AID From TblCProfile AS S Where CName = N'" + CName + "' and rKey = '" + RegKey + "'";

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult FindSupplierBySAID(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string CAID_ = data.GetProperty("CAID_").GetString();

                string x_ = "Select AID,SName,PhNo,Address from TblSProfile As S Where rKey = '" + RegKey + "' and AID = N'" + CAID_ +
                   "' Order By AID DESC";

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoDeleteOutAmt(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================      
                string M_ = "";
                string RegKey = data.GetProperty("RegKey").GetString();
                string AID = data.GetProperty("AID").GetString();
                decimal DefAmt = data.GetProperty("DefAmt").GetDecimal(); 
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Abt = data.GetProperty("Abt").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                string lbl = data.GetProperty("lbl").GetString();

               // Dim Sqlite_Qry As String = InOut_Qry(DefAmt, 0, Dgv_Sup.CurrentRow.Cells(9).Value.ToString, "ထွက်ငွေဖျက်ခြင်းမှ" & lbl, "CASH", "", STime)
                    //InOut_Qry(InAmt, OutAmt  ,  Abt  ,  Rmk  ,  CaBk  ,  VrNo  ,  tm  ) 
                    //If CreateTBL("Delete From TblBalance Where AID = '" & Qty & "';" & Sqlite_Qry) = True Then

                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                          "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                           "',N'" + LoginUser + "',N'" + LoginStore + "','" + DefAmt.ToString() + "','0',N'" + Abt + "',N'ထွက်ငွေဖျက်ခြင်းမှ" + lbl +
                           "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                M_ += "Delete From TblBalance Where AID = '" + AID + "' and rKey = '" + RegKey + "';";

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
        public IActionResult DoPaidToSupplier(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================    
                string RegKey = data.GetProperty("RegKey").GetString();                   
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                decimal Amt = data.GetProperty("Amt").GetDecimal();
                decimal AmtC = data.GetProperty("AmtC").GetDecimal();
                decimal Disc = data.GetProperty("Disc").GetDecimal();
                decimal DiscC = data.GetProperty("DiscC").GetDecimal();
                string aid_ = data.GetProperty("AID").GetString();
                string Abt = data.GetProperty("Abt").GetString();           
                string Currency_AID = data.GetProperty("Currency_AID").GetString();
                decimal Currency_Rate = data.GetProperty("Currency_Rate").GetDecimal();
                string SvStore = data.GetProperty("SvStore").GetString();
                decimal DefAmt = data.GetProperty("DefAmt").GetDecimal();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                string SRmk = data.GetProperty("SRmk").GetString();
                string lbl = data.GetProperty("lbl").GetString();

                string M_ = "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark," +
                    "CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('" + txtSDate + "',N'" + VNo + "','0','" + Amt + "','0','" + AmtC + "','" +
                    Disc + "','" + DiscC + "','" + aid_ + "','0',N'" + Abt + "',N'" + SRmk + "','" + Currency_AID + "','" + Currency_Rate + "',N'" +
                    SvStore + "','0','3','" + RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";         
                //Dim Sqlite_Qry As String = InOut_Qry(0, DefAmt, VNo & ", " & Abt, SRmk & lbl, "CASH", "", STime)
   
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
          "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
           "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + DefAmt.ToString() + "',N'" + VNo + ", " + Abt + "',N'" + SRmk + " ," + lbl +
           "','','',N'CASH',N'" + VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "fail!"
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
        public IActionResult DoInsertExpense(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================    
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtODate = data.GetProperty("txtODate").GetString();
                string VNo = data.GetProperty("VNo").GetString();
                decimal Amt = data.GetProperty("Amt").GetDecimal();        
                string Abt = data.GetProperty("Abt").GetString();
                string Rmk = data.GetProperty("Rmk").GetString();
                string SvStore = data.GetProperty("SvStore").GetString();
                string C_Type = data.GetProperty("C_Type").GetString();                 
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();               

                string M_ = "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark," +
                    "CrAID,CrRate,Store,Edit_Std,InOutType,VcFc,Hr,rKey,sTime) values ('" + txtODate + "',N'" + VNo + "','0','" + Amt +
                    "','0','0','0','0','0','0',N'" + Abt + "',N'" + Rmk + "','0','0',N'" + SvStore + "','0','" + C_Type + "','2','0','" + RegKey +
                    "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

     //   Dim Sqlite_Qry As String = InOut_Qry(0, Amt, Abt & ", " & VNo, Rmk, "CASH", "", STime)
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
          "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
           "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + Amt.ToString() + "',N'" + VNo + ", " + Abt + "',N'" + Rmk + "','','',N'CASH',N'" +
           VNo + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "fail!"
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
        public IActionResult FindSupplierByNameWithBalance(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string RegKey = data.GetProperty("RegKey").GetString();
                string CName = data.GetProperty("CName").GetString();

                string Q1 = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) " +
            " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt," +
           "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) " +
              " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt";

                    string x_ = "Select Top(1) AID,SName,PhNo,Address," + Q1 + " From TblSProfile AS S Where SName = N'" + CName + "' and rKey = '" + RegKey + "'";

                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(GlobalClass.ExecuteQueryDataTable(x_, con)));
            }
            catch
            {
                return Ok("[]");
            }
        }

        [HttpPost("[action]/{db}")]
        public IActionResult DoInsertFixed(string db, [FromBody] JsonElement data)
        {
            try
            {
                GlobalClass.mySrvIpAdd = "150.95.88.201";
                string conStr = $"DATA SOURCE={GlobalClass.mySrvIpAdd},1433; User Id=sa; DATABASE={db}; Password={GlobalClass.mySrvDbPwd}; Encrypt=True;TrustServerCertificate=True;";
                SqlConnection con = new SqlConnection(conStr);
                //=============================    
                string RegKey = data.GetProperty("RegKey").GetString();
                string txtSDate = data.GetProperty("txtSDate").GetString();
                string cboStation = data.GetProperty("cboStation").GetString();     
                string PerMonth = data.GetProperty("PerMonth").GetString();
                string EDate = data.GetProperty("EDate").GetString();
                string Amt = data.GetProperty("Amt").GetString();
                string NetAmt = data.GetProperty("NetAmt").GetString();
                string txtRemark = data.GetProperty("txtRemark").GetString();
                string LoginDate = data.GetProperty("LoginDate").GetString();
                string LoginCounter = data.GetProperty("LoginCounter").GetString();
                string LoginUser = data.GetProperty("LoginUser").GetString();
                string LoginStore = data.GetProperty("LoginStore").GetString();
                string Ctr_Section_AID = data.GetProperty("Ctr_Section_AID").GetString();
                //===================== 
                string M_ = "INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('" +
                    txtSDate + "',N'" + cboStation + "',N'Depreciation','" + PerMonth + "','" + EDate + "','" + Amt + "','" + NetAmt +
                    "',N'" + txtRemark + "','" + RegKey + "');";

                M_ += "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate," +
                            "Store,Edit_Std,InOutType,rKey,sTime) values ('" + txtSDate + "',N'Depreciation','0','" + Amt + "','0','0','0','0','0','0',N'ပုံသေကုန်ကျစားရိတ်',N'" +
                            txtRemark + "','0','0',N'" + cboStation + "','0','8','" + RegKey + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";
     //   Dim Sqlite_Q As String = InOut_Qry(0, Amt, "ပုံသေကုန်ကျစားရိတ်", txtRemark.Text, "CASH", "", STime)
                M_ += "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime," +
                    "CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('" + LoginDate + "',N'" + LoginCounter +
                     "',N'" + LoginUser + "',N'" + LoginStore + "','0','" + Amt.ToString() + "',N'ပုံသေကုန်ကျစားရိတ်',N'" + txtRemark + "','','',N'CASH',N'" +
                    "" + "','1','0','0','" + RegKey + "','" + Ctr_Section_AID + "',(CONVERT([varchar](8),dateadd(minute,(-30),getdate()),(108))));";

                bool CompleteStd = (GlobalClass.ExecuteNonQuery(M_, con));
                if (CompleteStd)
                {
                    return Ok(new
                    {
                        std = 0,
                        message = "Complete!"
                    });
                }
                else
                {
                    return Ok(new
                    {
                        std = 1,
                        message = "fail!"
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
