using MES.Server.Entities;
using MES.Server.IService;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Server.Service
{
    /// <summary>
    /// 用户服务
    /// </summary>
    public class UserService : IUserService
    {
        private readonly ISqlSugarClient _sqlSugarClient;

        public UserService(ISqlSugarClient sqlSugarClient)
        {
            _sqlSugarClient = sqlSugarClient;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        public async Task<UserInfo?> CheckLogin(string username, string password)
        {
            var user = await _sqlSugarClient.Queryable<UserInfo>()
                                            .Where(t => t.UserName == username && t.Password.ToLower() == password.ToLower())
                                            .FirstAsync();
            return user;
        }
    }
}
