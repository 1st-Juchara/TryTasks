using Microsoft.AspNetCore.Mvc;
using TasksController.Models.Auth;
using BusinessLogic.Services;
using DataAccess.Models.Auth;
using Microsoft.AspNetCore.Authorization;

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
		try {
			var res = await accountService.Register(request.roleiId, request.UserName, request.Password);
			return Ok(res);
		}
		catch (Exception ex) {
			return BadRequest(ex.Message);
		}
	}
	
	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		try {
			var token = await accountService.Login(request.UserName, request.Password);
			return Ok(token);
		}
		catch (Exception ex) { 
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("get_account_role")]
	[Authorize]
	public async Task<IActionResult> GetAccountRole(string required_role)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, required_role);
			return Ok();
		}
		catch (Exception ex) {
			return BadRequest(ex.Message);
		}
	}
}