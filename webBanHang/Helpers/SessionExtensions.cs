using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace webBanHang.Helpers
{
    public static class SessionExtensions
    {
        // ✅ Lưu object vào Session
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // ✅ Lấy object từ Session
        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }
    }
}