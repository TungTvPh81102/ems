using System.Security.Claims;
using Ems.Application.Common.Interfaces;
using Ems.Infrastructure.Identity;
using Ems.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Ems.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAuthenticationProvider _authProvider;
    private readonly EmsDbContext _db;
    private readonly IStringLocalizer _localizer;

    public AccountController(IAuthenticationProvider authProvider, EmsDbContext db, IStringLocalizer localizer)
    {
        _authProvider = authProvider;
        _db = db;
        _localizer = localizer;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var result = await _authProvider.ValidateCredentialsAsync(username, password);
        if (!result.Succeeded || result.EmployeeId is null)
        {
            ModelState.AddModelError(string.Empty, _localizer["Auth.InvalidCredentials"]);
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        var employee = await _db.Employees
            .Include(e => e.Company)
            .FirstAsync(e => e.Id == result.EmployeeId.Value);

        var permissions = await (
            from er in _db.EmployeeRoles.Where(x => x.EmployeeId == employee.Id)
            join rp in _db.RolePermissions on er.RoleId equals rp.RoleId
            join p in _db.Permissions on rp.PermissionId equals p.Id
            select p.Code).Distinct().ToListAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, employee.Username),
            new(ClaimTypes.GivenName, employee.DisplayName),
            new(CurrentUserService.EmployeeIdClaim, employee.Id.ToString()),
            new(CurrentUserService.CompanyIdClaim, employee.CompanyId.ToString())
        };
        claims.AddRange(permissions.Select(p => new Claim(CurrentUserService.PermissionClaim, p)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
