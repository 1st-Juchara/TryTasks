using System.Threading.Tasks;
using BusinessLogic.Auth;
using BusinessLogic.Services;
using DataAccess.Models.Drivers;
using DataAccess.Models.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TasksController.Models.Tasks;

namespace TasksController.Controllers;



[ApiController]
[Route("Operator")]
public class OperatorController : ControllerBase
{
	private readonly IHubContext<DriverHub> _hubContext;
	private readonly WorkTaskService workTaskService;

	public OperatorController(IHubContext<DriverHub> hubContext, WorkTaskService workTaskService)
	{
		this._hubContext = hubContext;
		this.workTaskService = workTaskService;
	}

	// Добавить задачу определённому водителю
	[HttpPost("create_worktask")]
	public async Task<IActionResult> CreateWorkTask([FromBody] WorkTaskRequest request)
	{
		try {
			var newWorkTask = await workTaskService.AddWorkTask(request.TypeId, request.FacilityFromId, request.FacilityToId);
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
			var newWorkTask = await workTaskService.AddDriverWorkTask(request.DriverId, request.TypeId, request.FacilityFromId, request.FacilityToId);
			return Ok(newWorkTask);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	// Проверка работы вэб сокетов подключенного водителя
	[HttpPost("test_socket_connection")]
	public async Task<IActionResult> TestSocketConnection(int id)
	{
		await _hubContext.Clients.Group($"driver-{id}")
		.SendAsync("ReceiveNewTask", "");
		return Ok();
	}

	// Получить задачи водителя
	[HttpGet("get_driver_worktasks")]
	public async Task<IActionResult> GetWorkTasks(int driverId)
	{
		try {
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
			var res = await workTaskService.EndDriverShift(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}
}
