using Microsoft.AspNetCore.Mvc;
using TasksController.Models;
using BusinessLogic.Auth;

namespace TryWeb;

[ApiController]
[Route("Note")]
public class AuthController(AccountService accountService) : ControllerBase
{
	[HttpPost("register")]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request)
	{
		if (request.UserName.Length > 3 && request.Password.Length > 3)
			await accountService.Register(request.roleiId, request.UserName, request.Password);
		else
			return BadRequest("Поля должны быть длиннее 3 символов");
		return NoContent();
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		var token = await accountService.Login(request.UserName, request.Password);
		return Ok(token);
	}

}