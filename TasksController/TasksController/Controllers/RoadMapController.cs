using BusinessLogic.Auth;
using BusinessLogic.Auth.Jwt;
using BusinessLogic.Services;
using DataAccess.Models.Drivers;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TasksController.Models.Tasks;

namespace TasksController.Controllers;

[ApiController]
[Route("RoadMap")]
[Authorize]
public class RoadMapController(RoadMapService roadMapService, IHubContext<DriverHub> hubContext, AccountService accountService) : ControllerBase
{
	//[HttpGet("get_map_points_old")]
	//public async Task<IActionResult> GetMapPointsOld()
	//{
	//	var res = await roadMapService.GetMapPoints();
	//	if (res != null)
	//		return Ok(res);
	//	else
	//		return BadRequest(res);
	//}

	[HttpGet("get_map_points")]
	public async Task<IActionResult> GetMapPoints()
	{
		var res = await roadMapService.GetMapPoints();
		if (res != null)
			return Ok(res);
		else
			return BadRequest(res);
	}

	//[HttpGet("get_roadmap_old")]
	//public async Task<IActionResult> GetRoadMapOld()
	//{
	//	var res = await roadMapService.GetRoadsOld();
	//	if (res != null)
	//		return Ok(res);
	//	else
	//		return BadRequest(res);
	//}

	[HttpGet("get_roadmap")]
	public async Task<IActionResult> GetRoadMap()
	{
		try {
			var res = await roadMapService.GetRoads();
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpGet("get_driver_location")]
	public async Task<IActionResult> GetDriverLocation(int driverId = -1)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			if (driverId == -1) {
				driverId = await accountService.GetDriverIdOnJwtText(jwtText);
			}
			var res = await roadMapService.GetDriverLocation(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	[HttpGet("get_driver_directions")]
	public async Task<IActionResult> GetDriverDirection(int driverId = -1)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			if (driverId == -1) {
				driverId = await accountService.GetDriverIdOnJwtText(jwtText);
			}
			var res = await roadMapService.GetDriverDirectionsAsync(driverId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	//[HttpGet("get_driver_directions_old")]
	//public async Task<IActionResult> GetDriverDirectionOld(int driverId = -1)
	//{
	//	try {
	//		var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
	//		if (driverId == -1) {
	//			driverId = JwtService.GetIdFromJwt(jwtText);
	//		}
	//		var res = await roadMapService.GetDriverDirectionsOld(driverId);
	//		return Ok(res);
	//	}
	//	catch (Exception e) {
	//		return BadRequest(e.Message);
	//	}
	//}

	[HttpPost("post_driver_location")]
	public async Task<IActionResult> PostDriverLocation(int crossroadId, int driverId = -1)
	{
		try {
			var jwtText = HttpContext.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();
			if (driverId == -1) {
				driverId = await accountService.GetDriverIdOnJwtText(jwtText);
			}
			var res = await roadMapService.SetDriverLocation(driverId, crossroadId);
			return Ok(res);
		}
		catch (Exception e) {
			return BadRequest(e.Message);
		}
	}

	//[HttpPost("post_driver_location_old")]
	//public async Task<IActionResult> PostDriverLocationOld(int driverId, double lat, double lng)
	//{
	//	Console.WriteLine($"Driver-{driverId} is calling for new crossroad");
	//	var newCrossroad = await roadMapService.FindNearestCrossroad(lat, lng);
	//	if (newCrossroad is not null) {
	//		Console.WriteLine($"Driver-{driverId} is now on crossroad-{newCrossroad.Id}");
	//		await roadMapService.SetDriverLocation(driverId, newCrossroad.Id);
	//		//var driverDirection = await roadMapService.GetDriverDirections(driverId);
	//		Console.WriteLine($"New direction for driver-{driverId}");
	//		await hubContext.Clients.Group("operator").SendAsync("ReceiveDriverLocation", driverId);
	//		await hubContext.Clients.Group($"driver-{driverId}").SendAsync("ReceiveDriverLocation");
	//		return Ok(newCrossroad.Id);
	//	}
	//	else {
	//		return Ok();
	//	}
	//	//await hubContext.Clients.Group($"driver-{request.DriverId}")
	//	//	.SendAsync("ReceiveNewTask", newWorkTask);
	//}
}
