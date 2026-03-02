// =============================================
// 启动入口：Humes MES Web API
// 数据库：PostgreSQL 16（多库架构，每模块独立库）
// 版权：江川智联科技股份有限公司 MES系统 © 2025-01-01
// =============================================

using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Data;
using Humes.WebApi.Filters;

var builder = WebApplication.CreateBuilder(args);

string Conn(string name) => builder.Configuration.GetConnectionString(name)
    ?? throw new InvalidOperationException($"缺少连接字符串: {name}");

// ── 多库注册：每个模块独立 PostgreSQL 数据库 ─────────────────────
builder.Services.AddDbContext<SystemDbContext>(opt =>
    opt.UseNpgsql(Conn("System")));

// 兼容旧 MesDbContext（认证用，后续迁移完成可移除）
builder.Services.AddDbContext<MesDbContext>(opt =>
    opt.UseNpgsql(Conn("System")));

// ── MVC & 全局过滤器 ────────────────────────────────────────────
builder.Services.AddControllers(opt =>
{
    opt.Filters.Add<ApiResultFilter>();
});

// ── Swagger（开发环境 API 文档）──────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Humes MES API", Version = "v1",
        Description = "江川智联科技股份有限公司 MES系统 REST API" });
});

// ── CORS：允许前端跨域 ──────────────────────────────────────────
var corsOrigins = builder.Configuration.GetSection("Api:CorsOrigins").Get<string[]>()
                 ?? ["http://localhost:5173", "http://localhost:5175"];

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(policy =>
        policy.WithOrigins(corsOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// ── 中间件管道 ──────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();
