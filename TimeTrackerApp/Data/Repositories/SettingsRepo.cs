using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TimeTracker.Core.Models;

namespace TimeTrackerApp.Data.Repositories
{
    public class SettingsRepo
    {
        private readonly DbConnection _db;

        public SettingsRepo()
        {
            _db = new DbConnection();
        }

        // ==========================================
        // 1. حفظ أو تحديث إعداد (Upsert)
        // ==========================================
        public bool SetValue(string key, string value)
        {
            var parameters = new[]
            {
                new SqlParameter("@SettingKey", key),
                // نمرر DBNull إذا كانت القيمة فارغة
                new SqlParameter("@SettingValue", string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value)
            };
            _db.ExecuteNonQuery("spSettingsSetSetting", parameters);
            return true;
        }

        // ==========================================
        // 2. جلب قيمة إعداد معين
        // ==========================================
        public string GetValue(string key)
        {
            var parameters = new[]
            {
                new SqlParameter("@SettingKey", key)
            };

            // نستخدم ExecuteScalar لأننا نريد قيمة واحدة فقط وليس جدولاً
            var result = _db.ExecuteScalar("spSettingsGetByKey", parameters);

            return result != null && result != DBNull.Value ? result.ToString() : null;
        }

        // ==========================================
        // 3. جلب جميع الإعدادات (لتحميلها مرة واحدة عند إقلاع البرنامج)
        // ==========================================
        public List<Setting> GetAll()
        {
            return _db.ExecuteQuery("spSettingsGetAll", MapToSetting);
        }

        // ==========================================
        // دوال الربط (Mappers)
        // ==========================================

        private Setting MapToSetting(SqlDataReader reader)
        {
            return new Setting
            {
                SettingKey = reader["SettingKey"].ToString(),
                SettingValue = reader["SettingValue"] != DBNull.Value ? reader["SettingValue"].ToString() : null
            };
        }
    }
}