using EmployeeManagmentAPi.DTO;
using EmployeeManagmentAPi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly EmployeeManagementDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(EmployeeManagementDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var user = _context.AppUsers.FirstOrDefault(u =>
            u.Username == dto.Username && u.Password == dto.Password);

        if (user == null)
        {
            return Unauthorized("Invalid username or password");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("UpadproSector62NoidaSuperKey1234"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "https://localhost:7202",
            audience: "https://localhost:7202",
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
            );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            token = jwt,
            role = user.Role
        });

    }
}