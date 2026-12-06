using MES.Server.IService;
using MES.Server.Middleware;
using MES.Server.Model;
using MES.Server.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SqlSugar;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//配置ISqlSugarClient
builder.Services.AddScoped<ISqlSugarClient>(client =>
{
    string connStr = builder.Configuration.GetConnectionString("mes");
    ConnectionConfig config = new ConnectionConfig
    {
        ConnectionString = connStr,
        DbType = DbType.MySql,
        IsAutoCloseConnection = true,
    };

    SqlSugarClient sqlSugarClient=new SqlSugarClient(config);

    return sqlSugarClient;
});

//配置jwt
var jwtOption = builder.Configuration.GetSection("JwtOptions");
builder.Services.Configure<JwtOptions>(jwtOption);
// 添加认证服务
JwtOptions jwtTokenOption = jwtOption.Get<JwtOptions>();
var key = Encoding.ASCII.GetBytes(jwtTokenOption.Secret);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtTokenOption.Issuer,
            ValidAudience = jwtTokenOption.Audience,
            ValidateAudience = true
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                Console.WriteLine($"Received Token: {!string.IsNullOrEmpty(token)}");
                if (!string.IsNullOrEmpty(token))
                {
                    Console.WriteLine($"Token length: {token.Length}");
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

//文件服务
builder.Services.AddScoped<IFileService, FileService>();
//生成jwt服务
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseErrorHandling();
app.MapControllers();
app.Run();