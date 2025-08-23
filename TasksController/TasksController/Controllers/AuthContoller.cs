using Microsoft.AspNetCore.Mvc;
using TasksController.Models.Auth;
using BusinessLogic.Services;

namespace TasksController.Controllers;

[ApiController]
[Route("Auth")]
public class AuthController(AccountService accountService) : ControllerBase
{
	[HttpPost("register")]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request)
	{
		if (request.UserName.Length <= 3 || request.Password.Length <= 3)
			return BadRequest("Поля должны быть длиннее 3 символов");

		var res = await accountService.Register(request.roleiId, request.UserName, request.Password);
		if (res != null && res.IsSuccess)
			return Ok(res);
		else
			return BadRequest(res.Error);
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		var token = await accountService.Login(request.UserName, request.Password);
		return Ok(token);
	}

}