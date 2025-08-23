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

	[HttpPost("create_worktask")]
	public async Task<IActionResult> CreateWorkTask([FromBody] WorkTaskRequest request)
	{
		var res = await workTaskService.AddNewWorkTask(request.DriverId, request.TypeId, request.FacilityFromId, request.FacilityToId);

		if (res != null && res.IsSuccess) {

			var newWorkTask = new WorkTask {
				DriverId = request.DriverId,
				TypeId = request.TypeId,
				FacilityFromId = request.FacilityFromId,
				FacilityToId = request.FacilityToId
			};
			await _hubContext.Clients.Group($"driver-{request.DriverId}")
			.SendAsync("ReceiveNewTask", newWorkTask);
			return Ok(res);
		}
		else {
			return BadRequest(res.Error);
		}
	}

	[HttpPost("test_socket_connection")]
	public async Task<IActionResult> TestSocketConnection(int id)
	{
		
		await _hubContext.Clients.Group($"driver-{id}")
		.SendAsync("ReceiveNewTask", "");
		return Ok();
	}

	[HttpGet("get_driver_worktasks")]
	public async Task<IActionResult> GetWorkTasks(int driverId)
	{
		var res = await workTaskService.GetDriverTasks(driverId);
		if (res != null)
			return Ok(res);
		else
			return BadRequest();
	}
}
