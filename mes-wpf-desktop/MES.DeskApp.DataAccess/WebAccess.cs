using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.DeskApp.DataAccess
{
    /// <summary>
    /// 调用webapi
    /// </summary>
    public class WebAccess
    {
        public async Task<string> Get(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                string server = "http://localhost:5136";

                client.BaseAddress = new Uri(server);

                var response = await client.GetAsync(url);

                var result = await response.Content.ReadAsStringAsync();

                return result;
            }
        }
    }
}
