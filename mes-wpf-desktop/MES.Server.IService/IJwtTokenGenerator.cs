using MES.Server.Entities;

namespace MES.Server.IService
{
    /// <summary>
    /// 生成token
    /// </summary>
    public interface IJwtTokenGenerator
    {
        /// <summary>
        /// 生成token
        /// </summary>
        /// <param name="user">账户信息</param>
        /// <returns></returns>
        string GenerateToken(UserInfo user);
    }
}
