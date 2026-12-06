using MES.Server.IService;
using MES.Server.Middleware;
using MES.Server.Service;
using SqlSugar;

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

//文件服务
builder.Services.AddScoped<IFileService, FileService>();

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