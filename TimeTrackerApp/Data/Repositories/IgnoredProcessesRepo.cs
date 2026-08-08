using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{
    public class IgnoredProcessesRepo
    {
        private readonly DbConnection _db;

        public IgnoredProcessesRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. إضافة عملية جديدة لقائمة التجاهل
        // ==========================================
        public bool Insert(IgnoredProcess ignoredProcess)
        {
            var parameters = new[] { new SqlParameter("@ProcessName", ignoredProcess.ProcessName) };

            _db.ExecuteNonQuery("spIgnoredProcessesAddNew", parameters);
            return true;
        }

        // ==========================================
        // 2. الحذف الوهمي (Soft Delete) 
        // ==========================================
        public bool Delete(string processName)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProcessName", processName)
            };

            // هذا الإجراء المخزن يجب أن يقوم بتغيير IsDeleted = 1 وتغيير IsSynced = 0
            _db.ExecuteNonQuery("spIgnoredProcessesDelete", parameters);
            return true;
        }

        // ==========================================
        // 3. جلب العمليات المتجاهلة النشطة فقط (لواجهة الإعدادات وللمحرك)
        // ==========================================
        public List<IgnoredProcess> GetAll()
        {
            return _db.ExecuteQuery("spIgnoredProcessesGetAll", MapToIgnoredProcess);
        }

        // ==========================================
        // 4. جلب السجلات التي لم تتم مزامنتها (سواء كانت مضافة حديثاً أو محذوفة حديثاً)
        // ==========================================
        public List<IgnoredProcess> GetUnsynced()
        {
            return _db.ExecuteQuery("spIgnoredProcessesGetUnsynced", MapToIgnoredProcess);
        }

        // ==========================================
        // 5. تعليم السجلات كمزامنة
        // ==========================================
        public bool MarkAsSynced(string namesCsv)
        {
            var parameters = new[] { new SqlParameter("@NamesCsv", namesCsv) };
            _db.ExecuteNonQuery("spIgnoredProcessesMarkAsSynced", parameters);
            return true;
        }

        // ==========================================
        // دوال الربط (Mappers)
        // ==========================================

        private IgnoredProcess MapToIgnoredProcess(SqlDataReader reader)
        {
            return new IgnoredProcess
            {
                ProcessName = reader["ProcessName"].ToString(),
                IsSynced = (bool)reader["IsSynced"],
                IsDeleted = (bool)reader["IsDeleted"]
            };
        }
    }
}