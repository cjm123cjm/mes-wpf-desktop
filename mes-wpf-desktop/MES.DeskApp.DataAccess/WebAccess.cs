using MES.DeskApp.Entities;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.DeskApp.DataAccess
{
    /// <summary>
    /// 调用webapi
    /// </summary>
    public class WebAccess
    {
        GlobalValues _globalValues;

        public WebAccess(GlobalValues globalValues)
        {
            _globalValues = globalValues;
        }

        /// <summary>
        /// get
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<string> Get(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                string server = _globalValues.ServerHost;

                client.BaseAddress = new Uri(server);

                //带上token
                if (!string.IsNullOrWhiteSpace(_globalValues.Token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _globalValues.Token);
                }

                var response = await client.GetAsync(url);

                var result = await response.Content.ReadAsStringAsync();

                return result;
            }
        }

        /// <summary>
        /// post
        /// </summary>
        /// <param name="url"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public async Task<string> Post(string url, HttpContent content)
        {
            using (HttpClient client = new HttpClient())
            {
                string server = _globalValues.ServerHost;

                client.BaseAddress = new Uri(server);

                //带上token
                if (!string.IsNullOrWhiteSpace(_globalValues.Token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _globalValues.Token);
                }

                var response = await client.PostAsync(url, content);

                var result = await response.Content.ReadAsStringAsync();

                return result;
            }
        }
        public MultipartFormDataContent GetFormData(Dictionary<string, HttpContent> contents)
        {
            var postContent = new MultipartFormDataContent();
            string boundary = string.Format("-------{0}", DateTime.Now.Ticks.ToString("x"));

            postContent.Headers.Add("ContentType", $"multipart/form-data,boundary={boundary}");

            foreach (var item in contents)
            {
                postContent.Add(item.Value, item.Key);
            }

            return postContent;
        }
    }
}
