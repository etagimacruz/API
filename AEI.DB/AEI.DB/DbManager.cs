using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;


namespace AEI.DB
{
    public static class DbManager
    {
        private static Dictionary<string, string> ConnectionStrings;
        private static readonly string ConfigPath = @"\\Deluge\References\DbConnections.json";

        static DbManager()
        {
            LoadConnections();
        }

        public static void LoadConnections()
        {
            if (!File.Exists(ConfigPath))
                throw new FileNotFoundException("Connection config file not found.", ConfigPath);

            string json = File.ReadAllText(ConfigPath);
            ConnectionStrings = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        }

        public static string GetConnectionString(string name)
        {
            if (!ConnectionStrings.ContainsKey(name))
                throw new KeyNotFoundException($"Connection string '{name}' not found.");
            return ConnectionStrings[name];
        }

        // --- Async Helpers with CancellationToken ---

        public static async Task<DataTable> GetDataTableAsync(string dbName, string command, CommandType type, CancellationToken token, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnectionString(dbName)))
            using (var cmd = new SqlCommand(command, conn))
            {
                cmd.CommandType = type;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                await conn.OpenAsync(token);

                var dt = new DataTable();
                using (var reader = await cmd.ExecuteReaderAsync(token))
                {
                    dt.Load(reader);
                }
                return dt;
            }
        }

        public static async Task<object> ExecuteScalarAsync(string dbName, string command, CommandType type, CancellationToken token, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnectionString(dbName)))
            using (var cmd = new SqlCommand(command, conn))
            {
                cmd.CommandType = type;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                await conn.OpenAsync(token);
                return await cmd.ExecuteScalarAsync(token);
            }
        }

        public static async Task<int> ExecuteNonQueryAsync(string dbName, string command, CommandType type, CancellationToken token, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(GetConnectionString(dbName)))
            using (var cmd = new SqlCommand(command, conn))
            {
                cmd.CommandType = type;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                await conn.OpenAsync(token);
                return await cmd.ExecuteNonQueryAsync(token);
            }
        }

        public static async Task<List<T>> GetListAsync<T>(string dbName, string command, CommandType type, Func<IDataReader, T> map, CancellationToken token, params SqlParameter[] parameters)
        {
            var results = new List<T>();
            using (var conn = new SqlConnection(GetConnectionString(dbName)))
            using (var cmd = new SqlCommand(command, conn))
            {
                cmd.CommandType = type;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                await conn.OpenAsync(token);
                using (var reader = await cmd.ExecuteReaderAsync(token))
                {
                    while (await reader.ReadAsync(token))
                    {
                        results.Add(map(reader));
                    }
                }
            }
            return results;
        }

    } // class 
} //namespace
