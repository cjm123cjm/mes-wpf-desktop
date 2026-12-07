using MES.Server.Entities;
using MES.Server.IService;
using MES.Server.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MES.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public UserController(
            IUserService userService,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        [HttpPost("login")]
        public async Task<ResponseDto<UserInfo>> CheckLogin([FromForm] string username, [FromForm] string password)
        {
            ResponseDto<UserInfo> responseDto = new ResponseDto<UserInfo>();

            var user = await _userService.CheckLogin(username, password);
            if (user == null)
            {
                responseDto.Code = 400;
                responseDto.Message = "用户名或密码错误";
                return responseDto;
            }

            if (user.Status == 0)
            {
                responseDto.Code = 400;
                responseDto.Message = "该用户已锁定";
                return responseDto;
            }

            //生成token
            var token = _jwtTokenGenerator.GenerateToken(user);
            user.Token = token;
            responseDto.Result = user;

            return responseDto;
        }
    }
}
