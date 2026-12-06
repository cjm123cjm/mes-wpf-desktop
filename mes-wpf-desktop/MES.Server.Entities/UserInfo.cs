using SqlSugar;

namespace MES.Server.Entities
{
    [SugarTable("user_info")]
    public class UserInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int UserId { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 密码(MD5加密)
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 状态:1-启用,0-禁用
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string EICon { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// qq
        /// </summary>
        public string QQ { get; set; }
        /// <summary>
        /// 微信
        /// </summary>
        public string WeChat { get; set; }
        /// <summary>
        /// 最后登陆时间
        /// </summary>
        public DateTime? LastLoginTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public int CreateId { get; set; }
        /// <summary>
        /// 最后更改时间
        /// </summary>
        public DateTime? LastModifyTime { get; set; }
        /// <summary>
        /// 更改人id
        /// </summary>
        public int LastModifyId { get; set; }
        /// <summary>
        /// 部门id
        /// </summary>
        public int DepartId { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        public string DepartName { get; set; }
        /// <summary>
        /// 职位id
        /// </summary>
        public int PostId { get; set; }
        /// <summary>
        /// 职位名称
        /// </summary>
        public string PostName { get; set; }
        /// <summary>
        /// 登录次数
        /// </summary>
        public int LoginCount { get; set; }

        /// <summary>
        /// token
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Token { get; set; }
    }
}
