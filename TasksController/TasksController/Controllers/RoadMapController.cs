using BusinessLogic.Auth;
using BusinessLogic.Services;
using DataAccess.Models.Drivers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TasksController.Models.Tasks;

namespace TasksController.Controllers;

[ApiController]
[Route("RoadMap")]
public class RoadMapController(RoadMapService roadMapService, IHubContext<DriverHub> hubContext) : ControllerBase
{
	[HttpGet("get_map_points")]
	public async Task<IActionResult> GetMapPoints()
	{
		var res = await roadMapService.GetMapPoints();
		if (res != null)
			return Ok(res);
		else
			return BadRequest(res);
	}

	[HttpGet("get_roadmap")]
	public async Task<IActionResult> GetRoadMap()
	{
		var res = await roadMapService.GetRoadMap();
		if (res != null)
			return Ok(res);
		else
			return BadRequest(res);
	}

	[HttpGet("get_driver_directions")]
	public async Task<IActionResult> GetDriverDirection(int driverId)
	{
		var res = await roadMapService.GetDriverDirections(driverId);
		if (res != null)
			return Ok(res);
		else
			return BadRequest(res);
	}

	[HttpPost("post_driver_location")]
	public async Task<IActionResult> PostDriverLocation(int driverId, double lat, double lng)
	{
		var crossroad = roadMapService.FindNearestCrossroad(lat, lng);
		if (crossroad is null) {
			return Ok();
		}
		else {
			await hubContext.Clients.Group("operator").SendAsync("ReceiveDriverLocation", driverId);
			await hubContext.Clients.Group($"driver-{driverId}").SendAsync("ReceiveDriverLocation");
			return Ok();
		}
		//await hubContext.Clients.Group($"driver-{request.DriverId}")
		//	.SendAsync("ReceiveNewTask", newWorkTask);
	}
}
