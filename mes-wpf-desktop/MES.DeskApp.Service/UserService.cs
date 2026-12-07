using MES.DeskApp.Entities;
using MES.DeskApp.IDataAccess;
using MES.DeskApp.IService;
using System.Threading.Tasks;

namespace MES.DeskApp.Service
{
    public class UserService : ServiceBase, IUserService
    {
        private readonly IUserAccess _userAccess;
        public UserService(IUserAccess userAccess)
        {
            _userAccess = userAccess;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码(明文)</param>
        /// <returns></returns>
        public async Task<UserEntity> Login(string username, string password)
        {
            string result = await _userAccess.Login(username, password);

            return GetResult<UserEntity>(result);
        }
    }
}
