using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SafeVault.Models;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System;
using System.Linq;
using System.Collections.Generic;





namespace SafeVault.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserCredentialsController : ControllerBase
    {
        private static readonly List<UserCredentialDto> _credentials = new();

        [HttpPost]
        public IActionResult StoreCredentials([FromBody] UserCredentialDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _credentials.Add(dto);
            return Ok(new { message = "Akreditivi uspešno sačuvani." });
        }

        [HttpGet]
        public IActionResult GetAllCredentials()
        {
            return Ok(_credentials);
        }

        [HttpPost("/submit")]
        public IActionResult SubmitForm([FromForm] string username, [FromForm] string password)
        {
            var dto = new UserCredentialDto
            {
                Username = username,
                Password = password
            };

            if (!TryValidateModel(dto))
                return BadRequest(ModelState);

            _credentials.Add(dto);
            return Ok(new { message = "Podaci primljeni", username });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _credentials.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || user.Password != dto.Password)
                return Unauthorized(new { message = "Neispravni akreditivi." });

            // Ovde bi išlo generisanje JWT tokena
            var token = "fake-jwt-token"; // zameni sa GenerateJwtToken(dto.Username, "User");
            return Ok(new { token });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminTool()
        {
            return Ok("Samo admin može da vidi ovo.");
        }

private bool VerifyPassword(string password, string passwordHash)
{
    var hasher = new PasswordHasher<string>();
    var result = hasher.VerifyHashedPassword("SafeVault", passwordHash, password);
    return result == PasswordVerificationResult.Success;
}

private string GenerateJwtToken(string username, string role)
{
    var keyString = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT ključ nije definisan.");
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Role, role)
    };

    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
}

private readonly IConfiguration _configuration;

public UserCredentialsController(IConfiguration configuration)
{
    _configuration = configuration;
}




    }
}