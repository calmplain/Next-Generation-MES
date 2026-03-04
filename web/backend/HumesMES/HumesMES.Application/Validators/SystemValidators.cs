using FluentValidation;
using HumesMES.Application.DTOs.Auth;
using HumesMES.Application.DTOs.User;
using HumesMES.Application.DTOs.Org;
using HumesMES.Application.DTOs.Role;
using HumesMES.Application.DTOs.Dept;
using HumesMES.Application.DTOs.Shift;

namespace HumesMES.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("用户名不能为空").MaximumLength(64);
        RuleFor(x => x.Password).NotEmpty().WithMessage("密码不能为空");
    }
}

public class UserCreateValidator : AbstractValidator<UserCreateRequest>
{
    public UserCreateValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("用户名不能为空").MaximumLength(64);
        RuleFor(x => x.Password).NotEmpty().WithMessage("密码不能为空").MinimumLength(6).WithMessage("密码至少6位");
        RuleFor(x => x.Phone)
            .Matches(@"^\d{11}$").WithMessage("手机号格式不正确")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

public class OrgCreateValidator : AbstractValidator<OrgCreateRequest>
{
    public OrgCreateValidator()
    {
        RuleFor(x => x.OrgId).NotEmpty().WithMessage("组织ID不能为空").MaximumLength(32);
        RuleFor(x => x.OrgFullName).NotEmpty().WithMessage("组织全称不能为空").MaximumLength(128);
    }
}

public class RoleCreateValidator : AbstractValidator<RoleCreateRequest>
{
    public RoleCreateValidator()
    {
        RuleFor(x => x.RoleCode).NotEmpty().WithMessage("角色ID不能为空").MaximumLength(32);
        RuleFor(x => x.RoleName).NotEmpty().WithMessage("角色名称不能为空").MaximumLength(64);
    }
}

public class DeptCreateValidator : AbstractValidator<DeptCreateRequest>
{
    public DeptCreateValidator()
    {
        RuleFor(x => x.DeptCode).NotEmpty().WithMessage("部门编号不能为空").MaximumLength(32);
        RuleFor(x => x.DeptName).NotEmpty().WithMessage("部门名称不能为空").MaximumLength(64);
    }
}

public class ShiftCreateValidator : AbstractValidator<ShiftCreateRequest>
{
    public ShiftCreateValidator()
    {
        RuleFor(x => x.ShiftCode).NotEmpty().WithMessage("班次编号不能为空").MaximumLength(32);
        RuleFor(x => x.ShiftName).NotEmpty().WithMessage("班次名称不能为空").MaximumLength(64);
        RuleFor(x => x.StartTime).NotEmpty().WithMessage("开始时间不能为空")
            .Must(t => TimeOnly.TryParse(t, out _)).WithMessage("开始时间格式不正确");
        RuleFor(x => x.EndTime).NotEmpty().WithMessage("结束时间不能为空")
            .Must(t => TimeOnly.TryParse(t, out _)).WithMessage("结束时间格式不正确");
    }
}
