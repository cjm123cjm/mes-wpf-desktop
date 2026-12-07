using System.Threading.Tasks;

namespace MES.DeskApp.IDataAccess
{
    public interface IUserAccess
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码（明文）</param>
        /// <returns></returns>
        Task<string> Login(string userName, string password);
    }
}
