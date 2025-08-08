using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DataAccess.Models;
using DataAccess.Models.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BusinessLogic.Auth.Jwt;

public class JwtService(IOptions<AuthSettings> options)
{
	public string GenerateToken(Account account)
	{
		var claims = new List<Claim> {
			new Claim("UserName", account.UserName),
			new Claim("RoleId", account.RoleId.ToString()),
			new Claim("Id", account.Id.ToString())
		};
		var jwtToken = new JwtSecurityToken(
			expires: DateTime.UtcNow.Add(options.Value.Expires),
			claims: claims,
			signingCredentials:
			new SigningCredentials(
				new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.SecretKey)),
				SecurityAlgorithms.HmacSha256)
				);

		return new JwtSecurityTokenHandler().WriteToken(jwtToken);
	}

	public static Guid GetIdFromJwt(string jwtText)
	{
		var tokenHandler = new JwtSecurityTokenHandler();
		var jwtToken = tokenHandler.ReadJwtToken(jwtText);
		return Guid.Parse(jwtToken.Claims.FirstOrDefault(x => x.Type == "id").Value);
	}
}
