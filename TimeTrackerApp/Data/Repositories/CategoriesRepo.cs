using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{
    public class CategoriesRepo
    {
        private readonly DbConnection _db;

        public CategoriesRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. إضافة فئة جديدة
        // ==========================================
        public bool Insert(Category category)
        {
            var parameters = new[]
            {
                new SqlParameter("@CategoryName", category.CategoryName),
                new SqlParameter("@HexColor", string.IsNullOrWhiteSpace(category.HexColor) ? (object)DBNull.Value : category.HexColor),
                new SqlParameter("@IsProductive", category.IsProductive),

            };
            _db.ExecuteNonQuery("spCategoriesAddNew", parameters);
            return true;
        }

        // ==========================================
        // 2. تحديث فئة موجودة (الاسم أو اللون)
        // ==========================================
        public bool Update(Category category)
        {
            var parameters = new[]
            {
                new SqlParameter("@CategoryId", category.Id),
                new SqlParameter("@CategoryName", category.CategoryName),
                new SqlParameter("@HexColor", string.IsNullOrWhiteSpace(category.HexColor) ? (object)DBNull.Value : category.HexColor),
                new SqlParameter("@IsProductive", category.IsProductive)
            };
            _db.ExecuteNonQuery("spCategoriesUpdate", parameters);
            return true;
        }

        // ==========================================
        // 4. جلب جميع الفئات (لعرضها في واجهة الإعدادات وقوائم الاختيار)
        // ==========================================
        public List<Category> GetAll()
        {
            return _db.ExecuteQuery("spCategoriesGetAll", MapToCategory);
        }

        // ==========================================
        // 5. جلب الفئات التي لم تتم مزامنتها بعد (للمحرك السحابي)
        // ==========================================
        public List<Category> GetUnsynced()
        {
            return _db.ExecuteQuery("spCategoriesGetUnsynced", MapToCategory);
        }

        // ==========================================
        // 6. تعليم الفئات كمزامنة (باستخدام STRING_SPLIT)
        public bool MarkAsSynced(string idsCsv)
        {
            _db.ExecuteNonQuery("spCategoriesMarkAsSynced", new[] { new SqlParameter("@IdsCsv", idsCsv) });
            return true;
        }

        // ==========================================
        // دوال الربط (Mappers)
        // ==========================================

        private Category MapToCategory(SqlDataReader reader)
        {
            return new Category
            {
                Id = (Guid)reader["Id"],
                CategoryName = reader["CategoryName"].ToString(),
                HexColor = reader["HexColor"] != DBNull.Value ? reader["HexColor"].ToString() : null,
                IsProductive =  reader["IsProductive"] != DBNull.Value ? (bool)reader["IsProductive"] : false,
                IsSynced = (bool)reader["IsSynced"],
                UpdatedAtUTC = (DateTime)reader["UpdatedAtUTC"]
            };
        }
    }
}