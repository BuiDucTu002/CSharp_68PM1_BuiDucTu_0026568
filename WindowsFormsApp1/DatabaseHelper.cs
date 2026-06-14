using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;

namespace WindowsFormsApp1
{
    public static class DatabaseHelper
    {
        // Optional override connection string set after successful login
        public static string ConnectionStringOverride { get; set; }
        private static string GetConnectionString()
        {
            // If an override connection string was set (for example after login), use it
            if (!string.IsNullOrEmpty(ConnectionStringOverride))
                return ConnectionStringOverride;

            // Read connection string from App.config without depending on System.Configuration assembly
            var configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (!File.Exists(configPath))
                throw new InvalidOperationException($"Config file not found: {configPath}");

            var doc = new XmlDocument();
            doc.Load(configPath);
            var node = doc.SelectSingleNode("//connectionStrings/add[@name='DefaultConnection']");
            if (node == null)
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in App.config.");

            var attr = node.Attributes["connectionString"];
            if (attr == null)
                throw new InvalidOperationException("connectionString attribute not found for 'DefaultConnection'.");

            return attr.Value;
        }

        // Read the configured connection string from App.config without using the override
        public static string GetConfiguredConnectionString()
        {
            var configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (!File.Exists(configPath))
                throw new InvalidOperationException($"Config file not found: {configPath}");

            var doc = new XmlDocument();
            doc.Load(configPath);
            var node = doc.SelectSingleNode("//connectionStrings/add[@name='DefaultConnection']");
            if (node == null)
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in App.config.");

            var attr = node.Attributes["connectionString"];
            if (attr == null)
                throw new InvalidOperationException("connectionString attribute not found for 'DefaultConnection'.");

            return attr.Value;
        }

        public static DataTable GetDataTable(string sql)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetDataTable(string sql, System.Collections.Generic.Dictionary<string, object> parameters)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (parameters != null)
                {
                    foreach (var kv in parameters)
                    {
                        cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
                    }
                }

                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteNonQuery(string sql)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int ExecuteScalarInt(string sql)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                var o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value) return 0;
                return Convert.ToInt32(o);
            }
        }

        public static int ExecuteNonQuery(string sql, System.Collections.Generic.Dictionary<string, object> parameters)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (var kv in parameters)
                    {
                        cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
                    }
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
