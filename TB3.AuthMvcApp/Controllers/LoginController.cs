using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;

namespace TB3.AuthMvcApp.Controllers;

public class LoginController : Controller
{
    private static List<UserInfo> userInfo = new List<UserInfo>()
    {
        new UserInfo
        {
            FullName = "Admin",
            Email = "admin@gmail.com",
            Password = "Admin@123", 
            Role = "Admin",
            UserId = Guid.NewGuid().ToString()
        },
        new UserInfo
        {
            FullName = "User",
            Email = "user@gmail.com",
            Password = "User@123",
            Role = "User",
            UserId = Guid.NewGuid().ToString()
        },
    };

    public IActionResult Index()
    {
        return View(new LoginRequestModel());
    }

    [HttpPost]
    public async Task<IActionResult> IndexAsync(LoginRequestModel request)
    {
        var user = userInfo.FirstOrDefault(x=> x.Email == request.Email && x.Password == request.Password);
        if (user == null)
        {
            TempData["ErrorMessage"] = "Invalid Credentials";
            return View();
        }

        var claims = new List<Claim>
            {
                new Claim("UserName", user.FullName),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("LastLogin", DateTime.UtcNow.ToString())
            };

        var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = request.RememberMe, // "Remember me" option
            ExpiresUtc = request.RememberMe == true ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddDays(1),
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        return Redirect("/Home");
    }
}

public class LoginRequestModel
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool RememberMe { get; set; }
}

public class UserInfo
{
    public string FullName { get; set; }
    public string UserId { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public string Password { get; set; }
}
