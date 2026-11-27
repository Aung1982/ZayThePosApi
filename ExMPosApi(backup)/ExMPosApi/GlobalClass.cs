using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExMPosApi
{
    public class GlobalClass
    {
        public static string SqlConnectionString = "";//{ get; private set; }
        public static string mySrvDbPwd { get; set; } = "";
        public static string mySrvIpAdd { get; set; } = "";
        public static string mySrvHostName { get; set; } = "";
        public static string UnHideKey(string j)
        {
            string t = "";
            byte i = 0;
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
        public static double GeRemAmt(SqlConnection conn,string regKey,string Sstore) {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GetRemainingAmount", conn);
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
            catch { 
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
                rtn[0] = rtn[1] = rtn[2] = "0";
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
        public static bool DoSaleProcedure(string qy, string vrNo,  string RegKey, SqlConnection conn)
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

        public static bool DoUpdCurrentStock(string Store_, string bCode, string RegKey,string St_StockAdj, SqlConnection conn)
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

        //===============

    }
}
