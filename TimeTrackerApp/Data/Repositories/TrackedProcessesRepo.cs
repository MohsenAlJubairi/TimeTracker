using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{
    public class TrackedProcessesRepo
    {
        private readonly DbConnection _db;

        public TrackedProcessesRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. إضافة عملية جديدة أو جلب معرفها إذا كانت موجودة
        // ==========================================
        public Guid GetOrAddProcess(string processName, string iconBase64 = null)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProcessName", processName),
                new SqlParameter("@IconBase64", string.IsNullOrEmpty(iconBase64) ? (object)DBNull.Value : iconBase64)
            };

            var result = _db.ExecuteScalar("spProcessesGetOrAddNew", parameters);
            if (result != null && Guid.TryParse(result.ToString(), out Guid processId))
            {
                return processId;
            }
            return Guid.Empty;
        }

        // ==========================================
        // 3. جلب جميع العمليات المرتبطة
        // ==========================================
        public List<TrackedProcess> GetAllByAppId(Guid appId)
        {
            var parameters = new[] { new SqlParameter("@AppId", appId) };
            return _db.ExecuteQuery("spProcessesGetAllByAppId", MapToTrackedProcess, parameters);
        }

        // ==========================================
        // 4. جلب العمليات التي لم تتم مزامنتها
        // ==========================================
        public List<TrackedProcess> GetUnsynced()
        {
            return _db.ExecuteQuery("spProcessesGetUnsynced", MapToTrackedProcess);
        }

        // ==========================================
        // 5. تعليم السجلات كمزامنة
        // ==========================================
        public bool MarkAsSynced(string idsCsv)
        {
            return _db.ExecuteNonQuery("spProcessesMarkAsSynced", new[] { new SqlParameter("@IdsCsv", idsCsv) }) > 0;
        }

        // ==========================================
        // دوال الربط (Mappers)
        // ==========================================

        private TrackedProcess MapToTrackedProcess(SqlDataReader reader)
        {
            return new TrackedProcess
            {
                Id = (Guid)reader["Id"],
                ProcessName = reader["ProcessName"].ToString(),
                AppId = (Guid)reader["AppId"],
                IsSynced = (bool)reader["IsSynced"],
                UpdatedAtUTC = (DateTime)reader["UpdatedAtUTC"]
            };
        }
    }
}