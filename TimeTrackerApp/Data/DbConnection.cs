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
        //connectionString="Server=(LocalDB)\MSSQLLocalDB; AttachDbFilename=|DataDirectory|\TimeTrackerDB.mdf; Integrated Security=True; MultipleActiveResultSets=True;"			 providerName="System.Data.SqlClient" />

        public DbConnection()
        {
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
        // تعتمد على Func لربط البيانات القادمة من الداتا بيز بالكلاسات مباشرة وبكفاءة عالية
        // ==========================================
        public List<T> ExecuteQuery<T>(string spName, Func<SqlDataReader, T> mapToModel, SqlParameter[] parameters = null)
        {
            var resultList = new List<T>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(spName, connection))
            {
                // إجبار الكوماند على استخدام الإجراءات المخزنة فقط (حماية من SQL Injection)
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
                        // استخدام الدالة الممررة لترجمة الصف الحالي إلى الكلاس المطلوب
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
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(spName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();

                // ترجع عدد الصفوف التي تأثرت بالعملية
                return command.ExecuteNonQuery();
            }
        }

        // ==========================================
        // 3. دالة لجلب قيمة مفردة (مثال: COUNT أو إرجاع GUID لصف جديد)
        // ==========================================
        public object ExecuteScalar(string spName, SqlParameter[] parameters = null)
        {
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