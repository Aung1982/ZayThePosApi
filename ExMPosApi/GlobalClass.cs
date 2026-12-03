using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ExMPosApi
{
    public class GlobalClass
    {
        // Initialized once at startup. Never mutate a shared connection per request.
        private static string _sqlBaseConnectionString = "";
        public static string SqlConnectionString => _sqlBaseConnectionString;

        internal static void ConfigureSql(string baseConnectionString)
        {
            _sqlBaseConnectionString = baseConnectionString;
        }
       
        public static bool IsSessionTenant(ApiSession? session,string dbName,string regKey)
        {
            if (session == null)
                return false;

            if (!IsDatabaseAllowed(dbName))
                return false;
            if (string.IsNullOrWhiteSpace(regKey))
                return false;
            return string.Equals(session.DbName,dbName,StringComparison.OrdinalIgnoreCase)
                && string.Equals(session.RegKey,regKey,StringComparison.Ordinal);        }
        // Name
        private static IHttpContextAccessor? _httpContextAccessor;

        internal static void ConfigureRequestContext(
            IHttpContextAccessor accessor)
        {
            _httpContextAccessor = accessor;
        }

        private static ApiSession? GetCurrentSession()
        {
            var accessor = _httpContextAccessor
                ?? throw new InvalidOperationException(
                    "Request context is not initialized.");

            return accessor.HttpContext?
                .Items[typeof(ApiSession)] as ApiSession;
        }
        // validation only. SQL Server enforces database access for the
        // configured login. No per-customer configuration or lookup is needed.
        public static string GetSqlConnectionString(string dbName)
        {
            if (!IsDatabaseAllowed(dbName))
            {
                throw new ArgumentException(
                    "Customer database name is not allowed.",
                    nameof(dbName));
            }

            // Check current authenticated session
            ApiSession? session = GetCurrentSession();

            if (session != null)
            {
                if (!string.Equals(
                        session.DbName,
                        dbName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException(
                        "Customer database access denied.");
                }

                // Always use the verified session database
                dbName = session.DbName;
            }

            if (string.IsNullOrEmpty(_sqlBaseConnectionString))
            {
                throw new InvalidOperationException(
                    "SQL configuration is not initialized.");
            }

            var builder = new SqlConnectionStringBuilder(
                _sqlBaseConnectionString)
            {
                InitialCatalog = dbName
            };

            return builder.ConnectionString;
        }

        // Retain the method used by TestApi. TestApi already filters its list
        // in SQL with HAS_DBACCESS(name) = 1; this method checks names only.
        internal static bool IsDatabaseAllowed(string dbName) =>
            !string.IsNullOrWhiteSpace(dbName) && dbName.Length <= 128 &&
            Regex.IsMatch(dbName, @"\A[A-Za-z0-9_][A-Za-z0-9_.-]{0,127}\z") &&
            !new[] { "master", "model", "msdb", "tempdb", "DBRegExPOS" }
                .Contains(dbName, StringComparer.OrdinalIgnoreCase);

        public static SqlConnection CreateSqlConnection(string dbName) =>
            new SqlConnection(GetSqlConnectionString(dbName));

        // Compatibility wrappers for private testing. The old SrvPwd route segment
        // is retained but ignored. SQL credentials come only from server configuration.
        // Production routes remain protected by the private-testing gate in Program.cs.
        public static SqlConnection CreateLegacyServerConnection(
        string suppliedPassword)
        {
            if (GetCurrentSession() != null)
            {
                throw new UnauthorizedAccessException(
                    "Server database access denied.");
            }

            var builder = new SqlConnectionStringBuilder(
                _sqlBaseConnectionString)
            {
                InitialCatalog = "master"
            };

            return new SqlConnection(
                builder.ConnectionString);
        }

        public static string GetLegacySqlConnectionString(string dbName, string suppliedPassword) =>
            GetSqlConnectionString(dbName);

        public static SqlConnection CreateLegacySqlConnection(string dbName, string suppliedPassword) =>
            new SqlConnection(GetLegacySqlConnectionString(dbName, suppliedPassword));

        internal static DataTable ReadLegacyLogin(string sql, SqlConnection conn,
            string regKey, string username, string password)
        {
            using var command = new SqlCommand(sql, conn);
            command.Parameters.Add("@RegKey", SqlDbType.NVarChar, -1).Value = regKey;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, -1).Value = username;
            command.Parameters.Add("@Password", SqlDbType.NVarChar, -1).Value = password;
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable("E");
            adapter.Fill(table);
            return table;
        }

        public static string UnHideKey(string j)
        {
            string t = "";
            int i = 0;
            for (i = 0; i <= Strings.Len(System.Convert.ToString(j)) - 1; i++)
            {
                //   System.Convert.ToString(j).Substring(i, 1);
                string chr = System.Convert.ToString(j).Substring(i, 1); //string.Substring(System.Convert.ToString(j), 2, 1);// Mid(System.Convert.ToString(j), i, 1);
                switch (chr)
                {
                    case "n":
                        {
                            t = t + "A";
                            break;
                        }

                    case "o":
                        {
                            t = t + "B";
                            break;
                        }

                    case "p":
                        {
                            t = t + "C";
                            break;
                        }

                    case "q":
                        {
                            t = t + "D";
                            break;
                        }

                    case "r":
                        {
                            t = t + "E";
                            break;
                        }

                    case "s":
                        {
                            t = t + "F";
                            break;
                        }

                    case "t":
                        {
                            t = t + "G";
                            break;
                        }

                    case "u":
                        {
                            t = t + "H";
                            break;
                        }

                    case "v":
                        {
                            t = t + "I";
                            break;
                        }

                    case "w":
                        {
                            t = t + "J";
                            break;
                        }

                    case "x":
                        {
                            t = t + "K";
                            break;
                        }

                    case "y":
                        {
                            t = t + "L";
                            break;
                        }

                    case "z":
                        {
                            t = t + "M";
                            break;
                        }

                    case "a":
                        {
                            t = t + "N";
                            break;
                        }

                    case "b":
                        {
                            t = t + "O";
                            break;
                        }

                    case "c":
                        {
                            t = t + "P";
                            break;
                        }

                    case "d":
                        {
                            t = t + "Q";
                            break;
                        }

                    case "e":
                        {
                            t = t + "R";
                            break;
                        }

                    case "f":
                        {
                            t = t + "S";
                            break;
                        }

                    case "g":
                        {
                            t = t + "T";
                            break;
                        }

                    case "h":
                        {
                            t = t + "U";
                            break;
                        }

                    case "i":
                        {
                            t = t + "V";
                            break;
                        }

                    case "j":
                        {
                            t = t + "W";
                            break;
                        }

                    case "k":
                        {
                            t = t + "X";
                            break;
                        }

                    case "l":
                        {
                            t = t + "Y";
                            break;
                        }

                    case "m":
                        {
                            t = t + "Z";
                            break;
                        }

                    case "F":
                        {
                            t = t + "a";
                            break;
                        }

                    case "E":
                        {
                            t = t + "b";
                            break;
                        }

                    case "D":
                        {
                            t = t + "c";
                            break;
                        }

                    case "C":
                        {
                            t = t + "d";
                            break;
                        }

                    case "B":
                        {
                            t = t + "e";
                            break;
                        }

                    case "A":
                        {
                            t = t + "f";
                            break;
                        }

                    case "L":
                        {
                            t = t + "g";
                            break;
                        }

                    case "K":
                        {
                            t = t + "h";
                            break;
                        }

                    case "J":
                        {
                            t = t + "i";
                            break;
                        }

                    case "I":
                        {
                            t = t + "j";
                            break;
                        }

                    case "H":
                        {
                            t = t + "k";
                            break;
                        }

                    case "G":
                        {
                            t = t + "l";
                            break;
                        }

                    case "R":
                        {
                            t = t + "m";
                            break;
                        }

                    case "Q":
                        {
                            t = t + "n";
                            break;
                        }

                    case "P":
                        {
                            t = t + "o";
                            break;
                        }

                    case "O":
                        {
                            t = t + "p";
                            break;
                        }

                    case "N":
                        {
                            t = t + "q";
                            break;
                        }

                    case "M":
                        {
                            t = t + "r";
                            break;
                        }

                    case "Z":
                        {
                            t = t + "s";
                            break;
                        }

                    case "Y":
                        {
                            t = t + "t";
                            break;
                        }

                    case "X":
                        {
                            t = t + "u";
                            break;
                        }

                    case "W":
                        {
                            t = t + "v";
                            break;
                        }

                    case "V":
                        {
                            t = t + "w";
                            break;
                        }

                    case "U":
                        {
                            t = t + "x";
                            break;
                        }

                    case "T":
                        {
                            t = t + "y";
                            break;
                        }

                    case "S":
                        {
                            t = t + "z";
                            break;
                        }

                    case "7":
                        {
                            t = t + "0";
                            break;
                        }

                    case "3":
                        {
                            t = t + "1";
                            break;
                        }

                    case "2":
                        {
                            t = t + "2";
                            break;
                        }

                    case "1":
                        {
                            t = t + "3";
                            break;
                        }

                    case "6":
                        {
                            t = t + "4";
                            break;
                        }

                    case "5":
                        {
                            t = t + "5";
                            break;
                        }

                    case "4":
                        {
                            t = t + "6";
                            break;
                        }

                    case "0":
                        {
                            t = t + "7";
                            break;
                        }

                    case "9":
                        {
                            t = t + "8";
                            break;
                        }

                    case "8":
                        {
                            t = t + "9";
                            break;
                        }

                    case " ":
                        {
                            t = t + "*";
                            break;
                        }

                    default:
                        {
                            t = t + chr;
                            break;
                        }
                }
            }
            return t;
        }

     
        public static async Task<string?> Sp_SpleshData_JsonAsync(string regKey,SqlConnection connection,CancellationToken cancellationToken = default   )
        {
            if (string.IsNullOrWhiteSpace(regKey))
            {
                throw new ArgumentException("RegKey မရှိပါ။",nameof(regKey));
            }
            bool openedHere =connection.State != ConnectionState.Open;
            try
            {
                if (openedHere)
                {
                    await connection.OpenAsync(cancellationToken);
                }
                await using var command = new SqlCommand("dbo.sp_SpleshData_Json",connection);
                command.CommandType =CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                command.Parameters.Add("@rKey",SqlDbType.NVarChar,50).Value = regKey.Trim();
                /*
                 * Stored Procedure က JSON အပြည့်ကို
                 * NVARCHAR(MAX) result cell တစ်ခုတည်းဖြင့်ပြန်ပေးသည်။
                 */
                object? result =await command.ExecuteScalarAsync(cancellationToken);
                if (result is null || result == DBNull.Value)
                {
                    return null;
                }
                string? json = Convert.ToString(result);
                return string.IsNullOrWhiteSpace(json)? null: json;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sp_SpleshData_JsonAsync Error: " +ex);
                throw;
            }
            finally
            {
                /*
                 * ဒီ method က ဖွင့်ခဲ့သော connection ကိုသာ
                 * ပြန်ပိတ်သည်။
                 */
                if (openedHere &&connection.State == ConnectionState.Open)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public static DataTable? Sp_SpleshData_dt(string RegKey, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_SpleshData", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@rKey", RegKey);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sp_SpleshData_dt Error: " + ex.Message);
                return null;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        public static double GeRemAmt(SqlConnection conn, string regKey, string Sstore)
        {
            try
            {
                using SqlCommand cmd = new SqlCommand("sp_GetRemainingAmount", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@rKey", regKey);
                cmd.Parameters.AddWithValue("@Store", Sstore);
                SqlParameter p = new SqlParameter("@RemAmt", SqlDbType.Float);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                cmd.ExecuteNonQuery();
                double RemAmtValue = Convert.ToDouble(p.Value);
                return RemAmtValue;
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

        }
        //New
        public static string? DataTableToJSONWithJSONNet(DataTable? table)
        {
            if (table == null)
                return null;
            return JsonConvert.SerializeObject(table);
        }
        public static DataTable? ExecuteQueryDataTable(string sqlQuery, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryDataTable Error: " + ex.Message);
                return null;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        public static bool ExecuteNonQuery(string sqlCommandText, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlCommandText, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteNonQuery Error: " + ex.Message);
                return false;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
     
        public static string GetStringTo1Val(string query, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds, "E");
                    if (ds.Tables["E"].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables["E"].Rows[0];
                        return row[0]?.ToString() ?? "";
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetStringTo2Val Error: " + ex.Message);
                return "";
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
     
        public static string[] GetStringTo2Val(string query, SqlConnection conn)
        {
            string[] rtn = new string[2];
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds, "E");
                    if (ds.Tables["E"].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables["E"].Rows[0];
                        rtn[0] = row[0]?.ToString() ?? "";
                        rtn[1] = row[1]?.ToString() ?? "0";

                        //rtn[0] = row[0] == DBNull.Value ? "0" : row[0]?.ToString();
                        //rtn[1] = row[1] == DBNull.Value ? 0.0 : Convert.ToDouble(row[1]);
                    }
                    else
                    {
                        rtn[0] = "0";
                        rtn[1] = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetDoubleTo2Val Error: " + ex.Message);
                rtn[0] = "0";
                rtn[1] = "0";
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return rtn;
        }
   
        public static double[] GetDoubleTo2Val(string query, SqlConnection conn)
        {
            double[] rtn = new double[2];
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds, "E");
                    if (ds.Tables["E"].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables["E"].Rows[0];
                        rtn[0] = row[0] == DBNull.Value ? 0.0 : Convert.ToDouble(row[0]);
                        rtn[1] = row[1] == DBNull.Value ? 0.0 : Convert.ToDouble(row[1]);
                    }
                    else
                    {
                        rtn[0] = 0.0;
                        rtn[1] = 0.0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetDoubleTo2Val Error: " + ex.Message);
                rtn[0] = 0.0;
                rtn[1] = 0.0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return rtn;
        }
     
        public static string[] GetStringTo3Val(string query, SqlConnection conn)
        {
            string[] rtn = new string[3];

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds, "E");
                    if (ds.Tables["E"].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables["E"].Rows[0];
                        rtn[0] = row[0] == DBNull.Value ? "0" : row[0].ToString();
                        rtn[1] = row[1] == DBNull.Value ? "0" : row[1].ToString();
                        rtn[2] = row[2] == DBNull.Value ? "0" : row[2].ToString();
                    }
                    else
                    {
                        rtn[0] = rtn[1] = rtn[2] = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetStringTo3Val Error: " + ex.Message);
                rtn[0] = rtn[1] = rtn[2] = "0";
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return rtn;
        }
  
        public static string[] GetStringTo4Val(string query, SqlConnection conn)
        {
            string[] rtn = new string[4];

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds, "E");

                    if (ds.Tables["E"].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables["E"].Rows[0];
                        rtn[0] = row[0] == DBNull.Value ? "" : row[0].ToString();
                        rtn[1] = row[1] == DBNull.Value ? "0" : row[1].ToString();
                        rtn[2] = row[2] == DBNull.Value ? "0" : row[2].ToString();
                        rtn[3] = row[3] == DBNull.Value ? "0" : row[3].ToString();
                    }
                    else
                    {
                        rtn[0] = rtn[1] = rtn[2] = rtn[3] = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetStringTo3Val Error: " + ex.Message);
                rtn[0] = rtn[1] = rtn[2] = rtn[3] = "0";
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return rtn;
        }
  
        public static DataTable? ExecuteQueryDataTable(SqlCommand cmd)
        {
            try
            {
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryDataTable(Error - Command): " + ex.Message);
                return null;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }
        }
   
        public static DataTable ExecuteQueryDataTable(SqlCommand cmd, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryDataTable(cmd) Error: " + ex.Message);
                return new DataTable();
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
   
        public static string ExecuteQueryReturnString(string sqlCommandText, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand(sqlCommandText, conn))
                {
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return result.ToString();
                    else
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryReturnString Error: " + ex.Message);
                return string.Empty; // return safe empty string instead of null
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
 
        public static int ExecuteQueryReturnInt(string sqlCommandText, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlCommandText, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return 0; // No result found
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryReturnInt Error: " + ex.Message);
                return -1; // Indicates error
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        public async static Task<int> ExecuteQueryReturnIntAsync(string sqlCommandText, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(sqlCommandText, conn))
                {
                    object result = await cmd.ExecuteScalarAsync();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return 0; // No result found
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryReturnInt Error: " + ex.Message);
                return -1; // Indicates error
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }


        public static double ExecuteQueryReturnDouble(string sqlCommandText, SqlConnection conn)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlCommandText, conn))
                {
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return Convert.ToDouble(result);
                    else
                        return 0.0; // No result found
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQueryReturnDouble Error: " + ex.Message);
                return -1.0; // Indicates an error
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        public static bool DoPurchaseProcedure(string qy, string vrNo, string RegKey, SqlConnection conn)
        {
            try
            {
                using (SqlCommand com = new SqlCommand("ExcutePurchase", conn))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@ExcuteQry", qy);
                    com.Parameters.AddWithValue("@VNo", vrNo);
                    com.Parameters.AddWithValue("@rKey", RegKey);
                    // Create a parameter to capture the return value
                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    com.Parameters.Add(returnValue);
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    com.ExecuteNonQuery();
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                    if (Convert.ToInt32(returnValue.Value) == 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                return false;
            }
        }
        public static bool DoSaleProcedure(string qy, string vrNo, string RegKey, SqlConnection conn)
        {
            try
            {
                using (SqlCommand com = new SqlCommand("ExcuteSaleV5", conn))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@ExcuteQry", qy);
                    com.Parameters.AddWithValue("@VNo", vrNo);
                    com.Parameters.AddWithValue("@rKey", RegKey);
                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    com.Parameters.Add(returnValue);
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    com.ExecuteNonQuery();
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                    // Check return value from stored procedure
                    if (Convert.ToInt32(returnValue.Value) == 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                return false;
            }
        }

        public static bool DoUpdCurrentStock(string Store_, string bCode, string RegKey, string St_StockAdj, SqlConnection conn)
        {
            try
            {
                using (SqlCommand com = new SqlCommand("UpdCurrentStock_Stj", conn))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Store", Store_);
                    com.Parameters.AddWithValue("@Barcode", bCode);
                    com.Parameters.AddWithValue("@RegKey", RegKey);
                    com.Parameters.AddWithValue("@StAdj", St_StockAdj);
                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    com.Parameters.Add(returnValue);
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();
                    com.ExecuteNonQuery();
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                    // Check return value from stored procedure
                    if (Convert.ToInt32(returnValue.Value) == 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                return false;
            }
        }

        //End
        public static double ChangeNumber(string k)
        {
            try
            {
                string t = "";

                foreach (char c in k.ToString())
                {
                    switch (c)
                    {
                        case '၀': t += "0"; break;
                        case '၁': t += "1"; break;
                        case '၂': t += "2"; break;
                        case '၃': t += "3"; break;
                        case '၄': t += "4"; break;
                        case '၅': t += "5"; break;
                        case '၆': t += "6"; break;
                        case '၇': t += "7"; break;
                        case '၈': t += "8"; break;
                        case '၉': t += "9"; break;

                        case '0': t += "0"; break;
                        case '1': t += "1"; break;
                        case '2': t += "2"; break;
                        case '3': t += "3"; break;
                        case '4': t += "4"; break;
                        case '5': t += "5"; break;
                        case '6': t += "6"; break;
                        case '7': t += "7"; break;
                        case '8': t += "8"; break;
                        case '9': t += "9"; break;

                        case '.': t += "."; break;
                        case '-': t += "-"; break;
                    }
                }

                if (!string.IsNullOrEmpty(t))
                {
                    if (t == ".") return 0;
                    return double.Parse(t);
                }
                else
                {
                    return 0;
                }
            }
            catch
            {
                return 0;
            }
        }
     
        public static string ConvertandSplit(string str)
        {
            string n_Str = str.Replace("^", "/");
            return n_Str;
        }
   
        public static string MMWords(string str)
        {
            string A1 = @"[\u1000-\u1021]\u103A";
            string A2 = @"[\u1000-\u1021]\u103A\u1037";
            string A3 = @"[\u1000-\u1021]\u1037\u103A";
            string A4 = @"[\u1000-\u1021]\u1039";
            string A5 = @"[^က-အ၀-၉a-zA-Z0-9]";

            string n_Str = Regex.Replace(str, A1, "");
            n_Str = Regex.Replace(n_Str, A2, "");
            n_Str = Regex.Replace(n_Str, A3, "");
            n_Str = Regex.Replace(n_Str, A4, "");
            n_Str = Regex.Replace(n_Str, A5, "");

            return n_Str;
        }

   
        public static string GetSqliteGroup(string db, string regKey)
        {
            return "SQLite:" + db + ":" + regKey;
        }

        public static async Task SendSqliteCommandAsync(IHubContext<StockHub> hub,string db,string regKey,string senderRegAcNo,            string title,
            string message)
        {
            if (string.IsNullOrWhiteSpace(message) ||
                string.IsNullOrWhiteSpace(senderRegAcNo))
                return;

            try
            {
                string group = GetSqliteGroup(db, regKey);
            await hub.Clients.Group(group).SendAsync("SQLiteCommand",senderRegAcNo,title,message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "SignalR SQLiteCommand Error: " + ex.Message);
            }
        }
        //===============
        public static string getSendJsonDate(string rKey, string tableName, string operation, object? where = null, object? data = null)
        {
            if (string.IsNullOrWhiteSpace(rKey))
                throw new ArgumentException("rKey is required.", nameof(rKey));
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("tableName is required.", nameof(tableName));

            string op = operation?.Trim().ToUpperInvariant() ?? "";
            if (op is not ("INSERT" or "UPDATE" or "DELETE"))
                throw new ArgumentException("Use INSERT, UPDATE or DELETE.", nameof(operation));

            var conditions = GetRowCommandFields(where, nameof(where));
            var values = GetRowCommandFields(data, nameof(data));

            if (op == "INSERT" && conditions.Count != 0)
                throw new ArgumentException("INSERT requires an empty where object.", nameof(where));
            if (op != "INSERT" && (conditions.Count < 1 || conditions.Count > 3))
                throw new ArgumentException("UPDATE and DELETE require 1 to 3 equality conditions.", nameof(where));
            if (op == "DELETE" && values.Count != 0)
                throw new ArgumentException("DELETE requires an empty data object.", nameof(data));
            if (op != "DELETE" && values.Count == 0)
                throw new ArgumentException("INSERT and UPDATE require at least one data column.", nameof(data));

            return System.Text.Json.JsonSerializer.Serialize(new { rKey, tableName, operation = op, where = conditions, data = values });
        }

        private static Dictionary<string, JsonElement> GetRowCommandFields(object? fields, string parameter)
        {
            var result = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            if (fields is null) return result;

            var obj = System.Text.Json.JsonSerializer.SerializeToElement(fields);
            if (obj.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("Pass one object containing named columns.", parameter);

            foreach (var field in obj.EnumerateObject())
            {
                if (string.IsNullOrWhiteSpace(field.Name))
                    throw new ArgumentException("A column name is empty.", parameter);
                if (field.Value.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
                    throw new ArgumentException($"Column '{field.Name}' must contain one scalar value.", parameter);
                if (!result.TryAdd(field.Name, field.Value))
                    throw new ArgumentException($"Duplicate column '{field.Name}'.", parameter);
            }
            return result;
        }

        //==============
    }
}
