using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{    
    public class SessionsRepo
    {
        private readonly DbConnection _db;

        public SessionsRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. إضافة جلسة جديدة
        // نفترض أن اسم الإجراء المخزن: sp_InsertSession
        // ==========================================
        public bool Insert(Session session)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProcessId", session.ProcessId),
                new SqlParameter("@WindowTitle", (object)session.WindowTitle ?? DBNull.Value),
                new SqlParameter("@StartTimeUTC", session.StartTimeUTC),
                new SqlParameter("@EndTimeUTC", session.EndTimeUTC)
            };

            return _db.ExecuteNonQuery("spSessionsAddNew", parameters) > 0;
        }        

        // ==========================================
        // 3. جلب الجلسات (مثال لاستخدام دالة Mapping)
        // ==========================================
        public List<Session> GetUnsyncedSessions()
        {
            return _db.ExecuteQuery("spSessionsGetUnsynced", MapReaderToSession);
        }

        // ==========================================
        // دالة الربط السريعة لترجمة البيانات من SQL إلى كلاس Session
        // ==========================================
        private Session MapReaderToSession(SqlDataReader reader)
        {
            return new Session
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                ProcessId = reader.GetGuid(reader.GetOrdinal("ProcessId")),

                // فحص القيمة الفارغة (Null) بأمان
                WindowTitle = reader.IsDBNull(reader.GetOrdinal("WindowTitle"))
                              ? null
                              : reader.GetString(reader.GetOrdinal("WindowTitle")),

                StartTimeUTC = reader.GetDateTime(reader.GetOrdinal("StartTimeUTC")),
                EndTimeUTC = reader.GetDateTime(reader.GetOrdinal("EndTimeUTC")),
                DurationInSeconds = reader.GetInt32(reader.GetOrdinal("DurationInSeconds")),
                IsSynced = reader.GetBoolean(reader.GetOrdinal("IsSynced"))
            };
        }


        public List<DailyUsageView> GetDailyUsage(DateTime startOfDayUTC, DateTime endOfDayUTC)
        {
            var parameters = new[]
            {
                new SqlParameter("@StartOfDayUTC", startOfDayUTC),
                new SqlParameter("@EndOfDayUTC", endOfDayUTC)
            };

            return _db.ExecuteQuery("spSessionsGetDailyUsage", MapToDailyUsageView, parameters);
        }

        // ==========================================
        // 2. استدعاء spSessionsGetAllFromTo
        // ==========================================
        public List<SessionDetailedView> GetAllFromTo(DateTime fromDate, DateTime toDate)
        {
            var parameters = new[]
            {
                new SqlParameter("@FromUTC", fromDate),
                new SqlParameter("@ToUTC", toDate)
            };

            return _db.ExecuteQuery("spSessionsGetAllFromTo", MapToSessionDetailedView, parameters);
        }

        // ==========================================
        // 3. استدعاء spSessionsSearch
        // ==========================================
        public List<SessionDetailedView> Search(string searchTerm, DateTime fromUTC, DateTime toUTC)
        {
            var parameters = new[]
            {
                new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? (object)DBNull.Value : searchTerm),
                new SqlParameter("@FromUTC", fromUTC),
                new SqlParameter("@ToUTC", toUTC)
            };
            return _db.ExecuteQuery("spSessionsSearch", MapToSessionDetailedView, parameters);
        }

        public bool MarkAsSynced(string idsCsv)
        {
            return _db.ExecuteNonQuery("spSessionsMarkAsSynced", new[] { new SqlParameter("@IdsCsv", idsCsv) }) > 0;
        }

        // ==========================================
        // دوال الربط (Mappers) - أداء عالي وحماية من DBNull
        // ==========================================

        private DailyUsageView MapToDailyUsageView(SqlDataReader reader)
        {
            return new DailyUsageView
            {
                AppId = (Guid)reader["AppId"],
                AppName = reader["AppName"].ToString(),
                // التحقق من القيم التي قد تكون Null في قاعدة البيانات
                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : null,
                HexColor = reader["HexColor"] != DBNull.Value ? reader["HexColor"].ToString() : null,
                IconBase64 = reader.GetSchemaTable().Rows.Cast<System.Data.DataRow>().Any(row => row["ColumnName"].ToString() == "IconBase64") && reader["IconBase64"] != DBNull.Value ? reader["IconBase64"].ToString() : null,
                TotalMinutes = Convert.ToDouble(reader["TotalMinutes"]),
                TotalSessionsCount = Convert.ToInt32(reader["TotalSessionsCount"])
            };
        }

        private SessionDetailedView MapToSessionDetailedView(SqlDataReader reader)
        {
            return new SessionDetailedView
            {
                SessionId = (Guid)reader["SessionId"],
                ProcessId = (Guid)reader["ProcessId"],
                ProcessName = reader["ProcessName"].ToString(),
                AppId = (Guid)reader["AppId"],
                AppName = reader["AppName"].ToString(),

                CategoryId = reader["CategoryId"] != DBNull.Value ? (Guid?)reader["CategoryId"] : null,
                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : null,
                HexColor = reader["HexColor"] != DBNull.Value ? reader["HexColor"].ToString() : null,
                IconBase64 = reader.GetSchemaTable().Rows.Cast<System.Data.DataRow>().Any(row => row["ColumnName"].ToString() == "IconBase64") && reader["IconBase64"] != DBNull.Value ? reader["IconBase64"].ToString() : null,
                WindowTitle = reader["WindowTitle"] != DBNull.Value ? reader["WindowTitle"].ToString() : null,

                StartTimeUTC = (DateTime)reader["StartTimeUTC"],
                EndTimeUTC = (DateTime)reader["EndTimeUTC"],
                DurationInSeconds = Convert.ToInt32(reader["DurationInSeconds"]),
                SessionIsSynced = (bool)reader["SessionIsSynced"]
            };
        }
    }
}