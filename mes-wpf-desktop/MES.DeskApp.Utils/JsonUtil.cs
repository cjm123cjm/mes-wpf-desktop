using System.Text.Json;

namespace MES.DeskApp.Utils
{
    public class JsonUtil
    {
        public static string Serializer<T>(T obj)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Serialize<T>(obj, options);
        }

        public static T Deserializer<T>(string json)
        {
            if (string.IsNullOrEmpty(json))
                return default(T);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<T>(json, options)!;
        }
    }
}
