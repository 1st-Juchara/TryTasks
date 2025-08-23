using BusinessLogic.Auth;
using BusinessLogic.Services;
using Microsoft.AspNetCore.Mvc;
using TasksController.Models.Tasks;

namespace TasksController.Controllers;

[ApiController]
[Route("RoadMap")]
public class RoadMapController(RoadMapService roadMapService) : ControllerBase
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
}
