using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/v1/token", (LoginRequest request, IConfiguration configuration) =>
{
    // simulate credential validation
    var inMemoryUserName = configuration["InMemoryUserNameForIdentityApi"];

    var inMemoryPassword = configuration["InMemoryPasswordForIdentityApi"];

    if (! (string.Equals(request.UserName, inMemoryUserName) && string.Equals(request.Password, inMemoryPassword)))
    {
        return Results.Unauthorized();
    }

    var tokenSigningKey = configuration["TokenSigningKey"];

    var token = new JwtSecurityToken
    (
        claims:
        [
            new Claim(JwtRegisteredClaimNames.Sub, configuration["UserSub"]!),
            new Claim(JwtRegisteredClaimNames.UniqueName, request.UserName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iss, "MemberFirst.Identity"),
            new Claim(JwtRegisteredClaimNames.Aud, "membersfirst-transactions-experience-api")
        ],
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenSigningKey!)), SecurityAlgorithms.HmacSha256)
    );

    return Results.Ok(new
    {
        IdToken = new JwtSecurityTokenHandler().WriteToken(token),
        ValidFor = 3600
    });
})
.WithName("GetToken");

app.Run();

record LoginRequest(string UserName, string Password);
