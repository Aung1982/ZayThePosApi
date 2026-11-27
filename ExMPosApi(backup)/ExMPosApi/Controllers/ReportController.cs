using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExMPosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("profit-report/{db}")]
        public async Task<IActionResult> GetReportProfit(
            string db,
            [FromQuery] string year,
            [FromQuery] int month,
            [FromQuery] string store = "",
            [FromQuery] int stProfitSys = 0,
            [FromQuery] string _regKey = "")
        {
            try
            {
                // Dynamic Connection String ဖန်တီးခြင်း
                string conStr = $"Data Source={GlobalClass.mySrvIpAdd},1433; Initial Catalog={db}; User ID=sa; Password={GlobalClass.mySrvDbPwd}; Encrypt=True; TrustServerCertificate=True;";
                // 1. Store & Condition Setup
                string storeStOpening = " and rKey = @RegKey";
                string stStore = "အားလုံး";
                int fMonth = 1;

                if (!string.IsNullOrEmpty(store))
                {
                    storeStOpening += " and store = N'" + store.Replace("'", "''") + "'";
                    stStore = store;
                }

                // 2. Date Calculation
                DateTime dyOpening = default;
                DateTime dyCurrent = default;

                if (!string.IsNullOrEmpty(year) && month != 0)
                {
                    int mt = (month == 1) ? 13 : month;
                    int yr = (month == 1) ? int.Parse(year) - 1 : int.Parse(year);

                    dyOpening = new DateTime(yr, mt > 12 ? 12 : mt, 1);
                    dyCurrent = new DateTime(int.Parse(year), month, 1).AddMonths(1).AddDays(-1);
                }
                else if (month == 0)
                {
                    int yr = int.Parse(year);
                    dyOpening = new DateTime(yr, 1, 1);
                    dyCurrent = new DateTime(yr, 12, 31);
                    fMonth = 12;
                }

                string lblProfit = (stProfitSys == 1) ? "PPriceLP" : "PPrice";

                // 3. SQL Queries
                string saleQuery = $@"
                SELECT 
                    SUM(CASE WHEN Barcode != '' THEN Qty * (Price - ISNULL(Discount, 0)) ELSE 0 END) AS StRevenue,
                    SUM(CASE WHEN Barcode = '' THEN Qty * (Price - ISNULL(Discount, 0)) ELSE 0 END) AS SrvAmt,
                    SUM(CASE WHEN Barcode != '' THEN Qty * ((Price - Discount) - {lblProfit}) ELSE 0 END) AS ProfitAmt,
                    SUM(CASE WHEN Barcode != '' THEN Qty * {lblProfit} ELSE 0 END) AS COGS
                FROM TblSale 
                WHERE IDate BETWEEN @StartDate AND @EndDate {storeStOpening}";

                string balanceQuery = $@"
                SELECT 
                    SUM(CASE WHEN VcFc = '2' AND CAID = '0' THEN ISNULL(OutAmt, 0) - ISNULL(DisAmt, 0) ELSE 0 END) AS OtherCost,
                    SUM(CASE WHEN InOutType = '7' AND CAID = '0' THEN ISNULL(InAmt, 0) - ISNULL(DisAmt, 0) ELSE 0 END) AS OtherIncome
                FROM TblBalance 
                WHERE IDate BETWEEN @StartDate AND @EndDate {storeStOpening}";

                string usgDmgQuery = $@"
                SELECT 
                    SUM(CASE WHEN U_Std = 1 THEN ISNULL(Qty, 0) * ISNULL(PPrice, 0) ELSE 0 END) AS UD1,
                    SUM(CASE WHEN U_Std = 2 THEN ISNULL(Qty, 0) * ISNULL(PPrice, 0) ELSE 0 END) AS UD2
                FROM TblUsgDmg 
                WHERE IDate BETWEEN @StartDate AND @EndDate {storeStOpening}";

                decimal stRevenue = 0, srvAmt = 0, profitAmt = 0, cogs = 0;
                decimal otherCost = 0, otherIncome = 0;
                decimal ud1 = 0, ud2 = 0;

                // conStr ကို တိုက်ရိုက်သုံးရန် ပြင်ဆင်ထားသည်
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.Parameters.AddWithValue("@RegKey", (object)_regKey ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@StartDate", dyOpening);
                        cmd.Parameters.AddWithValue("@EndDate", dyCurrent);

                        // Execute TblSale
                        cmd.CommandText = saleQuery;
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                stRevenue = reader["StRevenue"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["StRevenue"]);
                                srvAmt = reader["SrvAmt"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["SrvAmt"]);
                                profitAmt = reader["ProfitAmt"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["ProfitAmt"]);
                                cogs = reader["COGS"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["COGS"]);
                            }
                        }

                        // Execute TblBalance
                        cmd.CommandText = balanceQuery;
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                otherCost = reader["OtherCost"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["OtherCost"]);
                                otherIncome = reader["OtherIncome"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["OtherIncome"]);
                            }
                        }

                        // Execute TblUsgDmg
                        cmd.CommandText = usgDmgQuery;
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                ud1 = reader["UD1"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UD1"]);
                                ud2 = reader["UD2"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["UD2"]);
                            }
                        }
                    }
                }

                decimal fixedCost = 0;
                decimal gp = profitAmt;
                decimal tFixedCost = otherCost + fixedCost;
                decimal dmTotal = ud1 + ud2;
                decimal totalProfit = (gp - tFixedCost) - dmTotal;
                decimal othInTotal = otherIncome + srvAmt;
                decimal finalTotal = (othInTotal + (gp - tFixedCost)) - dmTotal;

                var result = new ReportProfitResponse
                {
                    SellAmt = stRevenue,
                    COGS = cogs,
                    GP = gp,
                    Expense = otherCost,
                    DMTotal = dmTotal,
                    Fix = fixedCost,
                    Profit = totalProfit,
                    OthIn = othInTotal,
                    Total = finalTotal,
                    ProfitLabel = $"{year} - {month}"
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class ReportProfitResponse
    {
        public decimal SellAmt { get; set; }
        public decimal COGS { get; set; }
        public decimal GP { get; set; }
        public decimal Expense { get; set; }
        public decimal DMTotal { get; set; }
        public decimal Fix { get; set; }
        public decimal Profit { get; set; }
        public decimal OthIn { get; set; }
        public decimal Total { get; set; }
        public string ProfitLabel { get; set; }
    }

}
