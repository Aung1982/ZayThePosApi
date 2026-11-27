using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace ExMPosApi.Controllers
{
    public sealed class SessionLoginRequest
    {
        public string RegKey { get; set; } = "";
        public string Uname { get; set; } = "";
        public string Pwd { get; set; } = "";
        public bool IsDeliRmk { get; set; }
    }
    public sealed class SessionStartupRequest
    {
        public string RegKey { get; set; } = "";
    }
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApiSessionManager _sessions;
        private readonly PosSessionPolicy _policy;
        private readonly ControlRegistry _registry;
        private readonly ILogger<AuthController> _logger;

        public AuthController(ApiSessionManager sessions, PosSessionPolicy policy, ControlRegistry registry,
            ILogger<AuthController> logger)
        {
            _sessions = sessions;
            _policy = policy;
            _registry = registry;
            _logger = logger;
        }

        [HttpPost("Login/{db}")]
        [EnableRateLimiting("pos-login")]
        [RequestSizeLimit(16384)]
        public IActionResult Login(string db, [FromBody] SessionLoginRequest data)
        {
            if (!_policy.LoginEnabled) return NotFound();
            Response.Headers["Cache-Control"] = "no-store";

            if (!PosApiAccess.IsSafeRegKey(data.RegKey) ||
                string.IsNullOrWhiteSpace(data.Uname) || data.Uname.Length > 256 ||
                string.IsNullOrWhiteSpace(data.Pwd) || data.Pwd.Length > 1024 ||
                !GlobalClass.IsDatabaseAllowed(db))
                return BadRequest(new { std = 1, message = "Invalid login data." });

            string regKey = data.RegKey;
            string dbName = db;
            try
            {
                if (_policy.PublicSessions)
                {
                    if (!_policy.IsPilotAllowed(regKey))
                        return Unauthorized(new { std = 1, message = "Invalid login." });
                    // The Control app already supplies the assigned API route.
                    // When registry verification is disabled, authenticate against
                    // TblAccount in the requested customer database instead.
                    if (_registry.Enabled)
                    {
                        var tenant = _registry.Find(regKey, dbName);
                        if (tenant == null)
                            return Unauthorized(new { std = 1, message = "Invalid login." });
                        regKey = tenant.RegKey;
                        dbName = tenant.DbName;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Control registry lookup failed: {ErrorType}, trace {TraceId}", ex.GetType().Name, HttpContext.TraceIdentifier);
                return StatusCode(503, new { std = -1, message = "Registration service unavailable." });
            }

            try
            {
                using SqlConnection con = GlobalClass.CreateSqlConnection(dbName);
                // Keep the original login metadata, never return the stored password.
                // This does NOT run the old login side effects or trust client SQL fragments.
                string deliveryRemark = data.IsDeliRmk
                    ? "ISNULL((SELECT TOP (1) x_VrIn3inRemark FROM dbo.TblRePrint AS D WHERE D.rKey = S.rKey ORDER BY D.AID DESC), '') AS DeliRmk,"
                    : "'' AS DeliRmk,";
                string sql = @"SELECT TOP (2) " + deliveryRemark + @"
                    ISNULL((SELECT SUM(InAmt - OutAmt) FROM dbo.TblTopup AS D WHERE D.rKey = S.rKey), 0) AS Blc,
                    AID, UserName, ExpDate, LoginType, Mac, LogInStd_79, rKey, ISNULL(PrttStore,'') AS PrttStore,
                    CASE WHEN TRY_CONVERT(date, S.ExpDate) >= CONVERT(date, GETDATE()) THEN 1 ELSE 0 END AS AccountDateOk
                    FROM dbo.TblAccount AS S
                    WHERE UserName = @UserName AND Pwd = @Password AND rKey = @RegKey;";

                DataTable dt = GlobalClass.ReadLegacyLogin(sql, con, regKey, data.Uname, data.Pwd);
                if (dt.Rows.Count != 1) return Unauthorized(new { std = 1, message = "Invalid login." });
                DataRow row = dt.Rows[0];
                string userId = Convert.ToString(row["AID"]) ?? "";
                string accountRegKey = Convert.ToString(row["rKey"]) ?? "";
                if (!string.Equals(accountRegKey, regKey, StringComparison.Ordinal) || string.IsNullOrWhiteSpace(userId))
                    return Unauthorized(new { std = 1, message = "Invalid login." });

                // Conservative public-login rule: non-null, valid, inclusive expiry date;
                // confirm the actual POS subscription/device/counter policy before full rollout.

                if (_policy.PublicSessions &&    !_policy.IsPilotAllowed(accountRegKey, userId))
                {
                    return Unauthorized(new
                    {
                        std = 1,
                        message = "Invalid login."
                    });
                }

                var account = new Dictionary<string, object?>(StringComparer.Ordinal);
                foreach (DataColumn column in dt.Columns)
                {
                    if (column.ColumnName == "AccountDateOk") continue;
                    account[column.ColumnName] = row.IsNull(column) ? null : row[column];
                }

                var session = new ApiSession(accountRegKey, dbName, userId);
                if (!_sessions.TryCreateSession(session, out string accessKey))
                    return StatusCode(503, new { std = 1, message = "Session creation failed." });

                return Ok(new { std = 0, message = "Login Complete", accessKey, rKey = accountRegKey,
                    userId, dbName, account });
            }
            catch (Exception ex)
            {
                _logger.LogError("Login failed: {ErrorType}, trace {TraceId}", ex.GetType().Name, HttpContext.TraceIdentifier);
                return StatusCode(500, new { std = -1, message = "Login service error." });
            }
        }

        [HttpPost("Startup/{db}")]
        [EnableRateLimiting("pos-login")]
        [RequestSizeLimit(16384)]
        public IActionResult Startup(    string db, [FromBody] SessionStartupRequest data)
        {
            if (!_policy.LoginEnabled)
                return NotFound();

            Response.Headers["Cache-Control"] = "no-store";

            if (data == null ||
                !PosApiAccess.IsSafeRegKey(data.RegKey) ||
                !GlobalClass.IsDatabaseAllowed(db))
            {
                return BadRequest(new
                {
                    std = 1,
                    message = "Invalid startup data."
                });
            }

            string regKey = data.RegKey;

            try
            {
                if (_policy.PublicSessions &&
                    !_policy.IsPilotAllowed(regKey))
                {
                    return Unauthorized(new
                    {
                        std = 1,
                        message = "Invalid registration."
                    });
                }

                using SqlConnection con =
                    GlobalClass.CreateSqlConnection(db);

                string sql = @"
            SELECT TOP (1) rKey
            FROM dbo.TblAccount
            WHERE rKey = @RegKey;";

                using SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.Add(
                    "@RegKey", SqlDbType.NVarChar, 50
                ).Value = regKey;

                con.Open();

                string accountRegKey =
                    Convert.ToString(cmd.ExecuteScalar()) ?? "";

                if (!string.Equals(
                    accountRegKey, regKey,
                    StringComparison.Ordinal))
                {
                    return Unauthorized(new
                    {
                        std = 1,
                        message = "Invalid registration."
                    });
                }

                var session = new ApiSession(
                    accountRegKey,
                    db,
                    "STARTUP"
                );

                if (!_sessions.TryCreateSession(
                    session, out string accessKey))
                {
                    return StatusCode(503, new
                    {
                        std = 1,
                        message = "Session creation failed."
                    });
                }

                return Ok(new
                {
                    std = 0,
                    message = "Startup Complete",
                    accessKey,
                    rKey = accountRegKey,
                    dbName = db
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Startup failed: {ErrorType}, trace {TraceId}",
                    ex.GetType().Name,
                    HttpContext.TraceIdentifier
                );

                return StatusCode(500, new
                {
                    std = -1,
                    message = "Startup service error."
                });
            }
        }

        [HttpGet("Session")]
        [RequirePosSession]
        public IActionResult GetSession()
        {
            if (!_policy.LoginEnabled) return NotFound();
            if (HttpContext.Items[typeof(ApiSession)] is not ApiSession session) return Unauthorized();
            return Ok(new { std = 0, message = "Valid session.", rKey = session.RegKey, dbName = session.DbName, userId = session.UserId });
        }

        [HttpPost("Logout")]
        [RequirePosSession]
        public IActionResult Logout()
        {
            if (!_policy.LoginEnabled) return NotFound();
            _sessions.RemoveSession(Request.Headers[ApiSessionManager.HeaderName].ToString());
            return Ok(new { std = 0, message = "Logout Complete." });
        }

        [HttpGet("Stores/{db}/{rkey}")]
        [RequirePosSession]
        public IActionResult GetStores(string db, string rkey)
        {
            if (!_policy.LoginEnabled) return NotFound();
            if (HttpContext.Items[typeof(ApiSession)] is not ApiSession session) return Unauthorized();
            if (!GlobalClass.IsSessionTenant(session, db, rkey))
                return StatusCode(403, new { std = 1, message = "Customer access denied." });
            try
            {
                using SqlConnection con = GlobalClass.CreateSqlConnection(session.DbName);
                using SqlCommand cmd = new SqlCommand(@"SELECT AID, Store, StoreStd, StoreDate, StartVrNo, StartNum
                    FROM dbo.TblStore WHERE rKey = @rKey;", con);
                cmd.Parameters.Add("@rKey", SqlDbType.NVarChar, -1).Value = session.RegKey;
                using SqlDataAdapter da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return Ok(GlobalClass.DataTableToJSONWithJSONNet(dt));
            }
            catch (Exception ex)
            {
                _logger.LogError("Store list failed: {ErrorType}, trace {TraceId}", ex.GetType().Name, HttpContext.TraceIdentifier);
                return StatusCode(500, new { std = -1, message = "Unable to load stores." });
            }
        }
    }
}
