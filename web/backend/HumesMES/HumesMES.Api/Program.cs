using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using HumesMES.Api.Filters;
using HumesMES.Application.Services;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Application.Validators;
using HumesMES.Infrastructure.Extensions;
using HumesMES.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ── 控制器 + 全局过滤器 ────────────────────────────────────────
builder.Services.AddControllers(opts =>
{
    opts.Filters.Add<GlobalExceptionFilter>();
});

// ── Swagger ───────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "HumesMES API", Version = "v2.0.0" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Name        = "Authorization",
        Type        = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme      = "bearer",
        BearerFormat = "JWT",
        In          = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "请输入 JWT Token（不含 Bearer 前缀）"
    });
    c.AddSecurityRequirement(new()
    {
        {
            new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// ── JWT 认证 ──────────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret 未配置");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer          = true,
            ValidIssuer             = builder.Configuration["Jwt:Issuer"] ?? "HumesMES",
            ValidateAudience        = true,
            ValidAudience           = builder.Configuration["Jwt:Audience"] ?? "HumesMES",
            ValidateLifetime        = true,
            ClockSkew               = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();

// ── FluentValidation ─────────────────────────────────────────
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

// ── Infrastructure（DbContext + Repositories + Security） ────
builder.Services.AddInfrastructure(builder.Configuration);

// ── Application Services ─────────────────────────────────────
builder.Services.AddScoped<IAuthService,  AuthService>();
builder.Services.AddScoped<IUserService,  UserService>();
builder.Services.AddScoped<IOrgService,   OrgService>();
builder.Services.AddScoped<IRoleService,  RoleService>();
builder.Services.AddScoped<IDeptService,  DeptService>();
builder.Services.AddScoped<IShiftService, ShiftService>();
builder.Services.AddScoped<IEquipOrgService,    EquipOrgService>();
builder.Services.AddScoped<IEquipDeviceService, EquipDeviceService>();

// ── CORS ─────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// ── 静态文件 + 头像上传 ────────────────────────────────────────
builder.Services.AddDirectoryBrowser();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "HumesMES API v2"));

app.UseCors();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
