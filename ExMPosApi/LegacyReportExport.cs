using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ExMPosApi
{
    // Managed replacement for Windows cmd.exe/sqlcmd. No shell, no caller-chosen paths.
    public sealed class LegacyReportExport
    {
        private readonly string _exportRoot;
        private readonly object _publishLock = new object();

        public LegacyReportExport(IConfiguration config)
        {
            _exportRoot = config["FileStorage:ExportPath"] ?? "";
        }

        public void Export(string dbName, string suppliedPassword, string rkey,
            string prefix, string sql, string? store)
        {
            if (string.IsNullOrWhiteSpace(_exportRoot) || !Path.IsPathFullyQualified(_exportRoot))
                throw new InvalidOperationException("Configure an absolute FileStorage:ExportPath.");
            if (!Regex.IsMatch(rkey ?? "", @"^[A-Za-z0-9_][A-Za-z0-9_-]{0,127}$"))
                throw new ArgumentException("Invalid registration key.");
            using var conn = GlobalClass.CreateLegacySqlConnection(dbName, suppliedPassword);
            string directory = Path.Combine(_exportRoot, dbName, rkey);
            Directory.CreateDirectory(directory);
            string work = Path.Combine(directory, ".tmp-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            string fileName = prefix + rkey + ".txt";
            string zipName = prefix + rkey + ".zip";
            string textFile = Path.Combine(work, fileName);
            string zipFile = Path.Combine(work, zipName);
            try
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.Add("@rKey", SqlDbType.NVarChar, 128).Value = rkey;
                    if (store != null)
                        cmd.Parameters.Add("@Store", SqlDbType.NVarChar, -1).Value = store;
                    conn.Open();
                    using var reader = cmd.ExecuteReader(CommandBehavior.SequentialAccess);
                    using var writer = new StreamWriter(textFile, false, new UTF8Encoding(false));
                    // Preserve legacy apostrophe-separated, header + separator text structure.
                    // sqlcmd exact widths/formatting must be compared against the POS import parser.
                    writer.NewLine = "\r\n";
                    string[] names = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
                    writer.WriteLine(string.Join("'", names));
                    writer.WriteLine(string.Join("'", names.Select(n => new string('-', Math.Max(1, n.Length)))));
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            if (i != 0) writer.Write("'");
                            string value = reader.IsDBNull(i) ? "NULL" :
                                Convert.ToString(reader.GetValue(i), CultureInfo.InvariantCulture) ?? "";
                            writer.Write(value.TrimEnd());
                        }
                        writer.WriteLine();
                    }
                }
                conn.Close();
                using (var archive = ZipFile.Open(zipFile, ZipArchiveMode.Create))
                    archive.CreateEntryFromFile(textFile, fileName);
                lock (_publishLock)
                {
                    File.Move(textFile, Path.Combine(directory, fileName), overwrite: true);
                    File.Move(zipFile, Path.Combine(directory, zipName), overwrite: true);
                }
            }
            finally
            {
                Directory.Delete(work, recursive: true);
            }
        }
    }
}
