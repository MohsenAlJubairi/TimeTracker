using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackerApp.Data
{
    public class DbConnection
    {
        private readonly string _connectionString;
        
        // خاصية للتحقق إذا كان الكود يعمل بداخل مصمم Visual Studio
        public static bool IsInDesignMode
        {
            get
            {
                return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime ||
                       System.Diagnostics.Process.GetCurrentProcess().ProcessName.IndexOf("devenv", StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }

        public DbConnection()
        {
            if (IsInDesignMode)
            {
                _connectionString = "Design-Time-Connection";
                return;
            }

            // جلب نص الاتصال من ملف App.config بأمان
            var connStrSetting = ConfigurationManager.ConnectionStrings["TimeTrackerDB"];
            if (connStrSetting == null)
            {
                throw new Exception("لم يتم العثور على نص الاتصال 'TimeTrackerDB' في ملف App.config");
            }
            _connectionString = connStrSetting.ConnectionString;
        }

        // ==========================================
        // 1. دالة لجلب البيانات (SELECT)
        // ==========================================
        public List<T> ExecuteQuery<T>(string spName, Func<SqlDataReader, T> mapToModel, SqlParameter[] parameters = null)
        {
            if (IsInDesignMode) return new List<T>();

            var resultList = new List<T>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(spName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultList.Add(mapToModel(reader));
                    }
                }
            }

            return resultList;
        }

        // ==========================================
        // 2. دالة لتنفيذ العمليات (INSERT, UPDATE, DELETE)
        // ==========================================
        public int ExecuteNonQuery(string spName, SqlParameter[] parameters = null)
        {
            if (IsInDesignMode) return 0;

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(spName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();

                return command.ExecuteNonQuery();
            }
        }

        // ==========================================
        // 3. دالة لجلب قيمة مفردة
        // ==========================================
        public object ExecuteScalar(string spName, SqlParameter[] parameters = null)
        {
            if (IsInDesignMode) return null;

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(spName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                return command.ExecuteScalar();
            }
        }
    }
}