using MES.Server.Entities;

namespace MES.Server.IService
{
    /// <summary>
    /// 用户服务
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        Task<UserInfo?> CheckLogin(string username, string password);
    }
}
