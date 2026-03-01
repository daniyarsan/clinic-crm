using FastEndpoints;
using FastEndpoints.Security;
using Microsoft.AspNetCore.Identity;
using NoShow.Identity.Domain;

public class LoginRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public record LoginResponse(string Email, string Token);

internal class Login : Endpoint<LoginRequest, LoginResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public Login(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public override void Configure()
    {
        Post("/users/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        var user = await _userManager.FindByEmailAsync(req.Email);

        if (user is null || !await _userManager.CheckPasswordAsync(user, req.Password))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var roles = await _userManager.GetRolesAsync(user);

        var jwtKey = Config["Jwt:Key"]
                     ?? throw new Exception("JWT key missing");
        
        Console.WriteLine(jwtKey);
        
        var token = JwtBearer.CreateToken(o =>
        {
            o.SigningKey = jwtKey;
            o.User["Email"] = user.Email!;
            o.User.Roles.AddRange(roles);
            o.ExpireAt = DateTime.UtcNow.AddHours(1);
        });

        await Send.OkAsync(new LoginResponse(user.Email!, token), ct);
    }
}