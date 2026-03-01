using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using NoShow.Identity.Domain;

namespace NoShow.Identity.Endpoints;

public record CreateUserRequest(string Email, string Password);

public class CreateUser : Endpoint<CreateUserRequest>
{
    private readonly UserManager<ApplicationUser> _userManager;
    
    public CreateUser(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public override void Configure()
    {
        Post("/users");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        // var user = await _userManager.FindByEmailAsync(req.Email);
        var newUser = new ApplicationUser
        {
            Email = req.Email,
            UserName = req.Email,
        };
        
        var result = await _userManager.CreateAsync(newUser, req.Password);
        await Send.OkAsync();
    }
}