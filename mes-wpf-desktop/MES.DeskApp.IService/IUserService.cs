using MES.DeskApp.Entities;
using System.Threading.Tasks;

namespace MES.DeskApp.IService
{
    public interface IUserService
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码(明文)</param>
        /// <returns></returns>
        Task<UserEntity> Login(string username, string password);    
    }
}
