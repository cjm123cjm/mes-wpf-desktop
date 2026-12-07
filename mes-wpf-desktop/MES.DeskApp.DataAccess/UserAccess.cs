using MES.DeskApp.Entities;
using MES.DeskApp.IDataAccess;
using MES.DeskApp.Utils;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.DeskApp.DataAccess
{
    public class UserAccess : WebAccess, IUserAccess
    {
        public UserAccess(GlobalValues globalValues) : base(globalValues)
        {
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码（明文）</param>
        /// <returns></returns>
        public async Task<string> Login(string userName, string password)
        {
            string uri = "/api/user/login";

            Dictionary<string, HttpContent> formData = new Dictionary<string, HttpContent>();
            formData.Add("username", new StringContent(userName));
            password = MD5Util.MD5Encrypt(password);
            formData.Add("password", new StringContent(password));

            var mp = GetFormData(formData);
            string result = await Post(uri, mp);

            return result;
        }
    }
}
