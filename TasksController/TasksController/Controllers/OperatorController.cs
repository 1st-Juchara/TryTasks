using System.Threading.Tasks;
using BusinessLogic.Auth;
using BusinessLogic.Auth.Jwt;
using BusinessLogic.Services;
using DataAccess.Models.Drivers;
using DataAccess.Models.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TasksController.Models.Tasks;

namespace TasksController.Controllers;



[ApiController]
[Route("Operator")]
[Authorize]
public class OperatorController : ControllerBase
{
	private readonly IHubContext<DriverHub> _hubContext;
	private readonly WorkTaskService workTaskService;
	private readonly AccountService accountService;

	public OperatorController(IHubContext<DriverHub> hubContext, WorkTaskService workTaskService, AccountService accountService)
	{
		this._hubContext = hubContext;
		this.workTaskService = workTaskService;
		this.accountService = accountService;
	}

	// Добавить задачу
	[HttpPost("create_worktask")]
	public async Task<IActionResult> CreateWorkTask([FromBody] WorkTaskRequest request)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var newWorkTask = await workTaskService.AddWorkTask(request.TypeId, request.FacilityFromId, request.FacilityToId, request.deadlineDate);
			return Ok(newWorkTask);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	// Добавить задачу определённому водителю
	[HttpPost("create_driver_worktask")]
	public async Task<IActionResult> CreateDriverWorkTask([FromBody] DriverWorkTaskRequest request)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var newWorkTask = await workTaskService.AddDriverWorkTask(request.DriverId, request.TypeId, request.FacilityFromId, request.FacilityToId, request.deadlineDate);
			return Ok(newWorkTask);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	// Проверка работы вэб сокетов подключенного водителя
	//[HttpPost("test_socket_connection")]
	//public async Task<IActionResult> TestSocketConnection(int id)
	//{
	//	await _hubContext.Clients.Group($"driver-{id}")
	//	.SendAsync("ReceiveNewTask", "");
	//	return Ok();
	//}

	// Получить задачи водителя
	[HttpGet("get_driver_worktasks")]
	public async Task<IActionResult> GetWorkTasks(int driverId = -1)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			if (driverId == -1) {
				driverId = await accountService.GetDriverIdOnJwtText(jwtText);
			}
			var res = await workTaskService.GetDriverTasks(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpPost("end_driver_shift")]
	public async Task<IActionResult> EndDriverShift(int driverId)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var res = await workTaskService.EndDriverShift(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpPost("start_driver_shift")]
	public async Task<IActionResult> StartDriverShift(int driverId)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var res = await workTaskService.StartDriverShift(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpGet("get_best_driver_statistic")]
	public async Task<IActionResult> GetBestDriverStatistic()
	{

		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var res = await workTaskService.GetBestWorker();
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpGet("get_drivers")]
	public async Task<IActionResult> GetDrivers()
	{

		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			await accountService.CheckAccountRole(jwtText, "Operator");

			var res = await workTaskService.GetDriversInfo();
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}
}
