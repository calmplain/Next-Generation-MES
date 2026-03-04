using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace HumesMES.Infrastructure.Security;

/// <summary>从 JWT Claims 中获取当前登录用户的真实姓名</summary>
public class CurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    public string CurrentUserName
    {
        get
        {
            var principal = _http.HttpContext?.User;
            if (principal == null) return "system";
            var realName = principal.FindFirstValue("realName");
            if (!string.IsNullOrWhiteSpace(realName)) return realName;
            var userName = principal.FindFirstValue(ClaimTypes.Name)
                        ?? principal.FindFirstValue("unique_name");
            return string.IsNullOrWhiteSpace(userName) ? "system" : userName;
        }
    }
}
