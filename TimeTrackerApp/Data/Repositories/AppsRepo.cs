using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{
    public class AppsRepo
    {
        private readonly DbConnection _db;

        public AppsRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. إضافة تطبيق جديد (غالباً يتم استدعاؤه تلقائياً إذا تم اكتشاف تطبيق جديد)
        // ==========================================
        public bool Insert(App app)
        {
            var parameters = new[]
            {
                new SqlParameter("@DisplayName", app.DisplayName)
            };
            _db.ExecuteNonQuery("spAppsGetOrAddNew", parameters);
            return true;
        }

        // ==========================================
        // 2. تحديث فئة التطبيق (عندما يقوم المستخدم بتصنيف التطبيق من الإعدادات)
        // ==========================================
        public bool UpdateCategory(Guid appId, Guid? categoryId)
        {
            var parameters = new[]
            {
                new SqlParameter("@AppId", appId),
                new SqlParameter("@CategoryId", categoryId.HasValue ? (object)categoryId.Value : DBNull.Value)
                //new SqlParameter("@UpdatedAtUTC", DateTime.UtcNow) // نحدث الوقت فوراً ليفهمه نظام المزامنة
            };
            _db.ExecuteNonQuery("spAppsUpdateCategory", parameters);
            return true;
        }

        // ==========================================
        // 3. جلب كل التطبيقات مع تفاصيل الفئات (مهم لواجهة إدارة التطبيقات)
        // ==========================================
        public List<AppWithCategoryView> GetAllWithCategories()
        {
            return _db.ExecuteQuery("spAppsGetAll", MapToAppWithCategoryView);
        }

        // ==========================================
        // 4. جلب التطبيقات التي لم تتم مزامنتها بعد (للمحرك السحابي)
        // ==========================================
        public List<App> GetUnsynced()
        {
            return _db.ExecuteQuery("spAppsGetUnsynced", MapToApp);
        }

        // ==========================================
        // 5. تعليم التطبيقات كمزامنة (باستخدام STRING_SPLIT في قاعدة البيانات)
        // ==========================================
        public bool MarkAsSynced(string appIdsCommaSeparated)
        {
            var parameters = new[]
            {
                new SqlParameter("@IdsCsv", appIdsCommaSeparated)
            };

            return _db.ExecuteNonQuery("spAppsMarkAsSynced", parameters) > 0;
        }
        public List<DailyUsageView> Search(string searchTerm)
        {
            var parameters = new[]
            {
                // إذا كان نص البحث فارغاً، نمرر DBNull بأمان لقاعدة البيانات
                new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? (object)DBNull.Value : searchTerm)
            };

            return _db.ExecuteQuery("spAppsSearch", MapToAppDetailedView, parameters);
        }

        // ==========================================
        // دوال الربط (Mappers)
        // ==========================================

        private App MapToApp(SqlDataReader reader)
        {
            return new App
            {
                Id = (Guid)reader["Id"],
                DisplayName = reader["DisplayName"].ToString(),
                CategoryId = reader["CategoryId"] != DBNull.Value ? (Guid?)reader["CategoryId"] : null,
                IconBase64 = reader.GetSchemaTable().Rows.Cast<System.Data.DataRow>().Any(row => row["ColumnName"].ToString() == "IconBase64") && reader["IconBase64"] != DBNull.Value ? reader["IconBase64"].ToString() : null,
                IsSynced = (bool)reader["IsSynced"],
                UpdatedAtUTC = (DateTime)reader["UpdatedAtUTC"]
            };
        }

        private AppWithCategoryView MapToAppWithCategoryView(SqlDataReader reader)
        {
            return new AppWithCategoryView
            {
                AppId = (Guid)reader["AppId"],
                AppName = reader["AppName"].ToString(),
                CategoryId = reader["CategoryId"] != DBNull.Value ? (Guid?)reader["CategoryId"] : null,
                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : null,
                HexColor = reader["HexColor"] != DBNull.Value ? reader["HexColor"].ToString() : null,
                IconBase64 = reader.GetSchemaTable().Rows.Cast<System.Data.DataRow>().Any(row => row["ColumnName"].ToString() == "IconBase64") && reader["IconBase64"] != DBNull.Value ? reader["IconBase64"].ToString() : null,
                AppIsSynced = (bool)reader["AppIsSynced"],
                AppUpdatedAtUTC = (DateTime)reader["AppUpdatedAtUTC"]
            };
        }

        private DailyUsageView MapToAppDetailedView(SqlDataReader reader)
        {
            return new DailyUsageView
            {
                AppId = (Guid) reader["AppId"],
                AppName = reader["AppName"].ToString(),
                CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : null,
                HexColor = reader["HexColor"] != DBNull.Value ? reader["HexColor"].ToString() : null,
                IconBase64 = reader.GetSchemaTable().Rows.Cast<System.Data.DataRow>().Any(row => row["ColumnName"].ToString() == "IconBase64") && reader["IconBase64"] != DBNull.Value ? reader["IconBase64"].ToString() : null,
                TotalMinutes = (double)reader["TotalMinutes"],
                TotalSessionsCount = (int)reader["TotalSessionsCount"]
            };
        }
    }
}