using BusinessLogic.Auth.Jwt;
using BusinessLogic.Services;
using DataAccess.Models.Tasks;
using DataAccess.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace TasksController;

public class DriverHub : Hub
{
	private readonly WorkTaskService taskService;
	private readonly RoadMapService roadMapService;
	private readonly DriverTasksRepository driverTasksRepository;
	private readonly AccountService accountService;
	private readonly JwtService jwtService;

	//DirectionsUpdate, ReceiveNewTask, EndWorkShift

	public DriverHub(WorkTaskService taskService, RoadMapService roadMapService, AccountService accountService, JwtService jwtService)
	{
		this.taskService = taskService;
		this.roadMapService = roadMapService;
		this.accountService = accountService;
		this.jwtService = jwtService;
	}

	public override async Task OnConnectedAsync()
	{
		Console.WriteLine($"Client connected: {Context.ConnectionId}");
		await base.OnConnectedAsync();
	}

	public override async Task OnDisconnectedAsync(Exception? exception)
	{
		Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
		await base.OnDisconnectedAsync(exception);
	}

	//public async Task<List<WorkTask>> GetDriverTasks(int driverId)
	//{
	//	try {
	//		Console.WriteLine($"GetDriverTasks called for driver {driverId}");
	//		return await taskService.GetDriverTasks(driverId);
	//	}
	//	catch (Exception ex) {
	//		Console.WriteLine($"Error in GetDriverTasks: {ex.Message}");
	//		await Clients.Caller.SendAsync("Error", ex.Message);
	//		return new List<WorkTask>();
	//	}
	//}

	public async Task SubscribeToTasks(string jwtToken)
	{
		try {
			int driverId = await accountService.GetDriverIdOnJwtText(jwtToken);
			Console.WriteLine($"Driver {driverId} subscribed to tasks");
			await Groups.AddToGroupAsync(Context.ConnectionId, $"driver-{driverId}");
			await Clients.Caller.SendAsync("Subscribed", $"Subscribed to driver {driverId} tasks");
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in SubscribeToTasks: {ex.Message}");
			await Clients.Caller.SendAsync("Error", ex.Message);
		}
	}

	public async Task SubscribeToOperatorUpdates(string jwtToken)
	{
		try {
			await accountService.CheckAccountRole(jwtToken, "Operator");
			await Groups.AddToGroupAsync(Context.ConnectionId, "operator");
			await Clients.Caller.SendAsync("Subscribed", "Subscribed as operator");
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in SubscribeToOperatorUpdates: {ex.Message}");
			await Clients.Caller.SendAsync("Error", ex.Message);
		}
	}

	//public async Task<List<string>?> GetDriverDirection(int driverId)
	//{
	//	try {
	//		return await roadMapService.GetDriverDirectionsOld(driverId);
	//	}
	//	catch (Exception ex) {
	//		Console.WriteLine($"Error in GetDriverDirection: {ex.Message}");
	//		return new List<string>();
	//	}
	//}

	//public async Task SetDriverLocation(int driverId, double lat, double lng)
	//{
	//	try {
	//		var newCrossroad = await roadMapService.FindNearestCrossroad(lat, lng);
	//		if (newCrossroad is not null) {
	//			await roadMapService.SetDriverLocation(driverId, newCrossroad.Id);
	//			//var driverDirection = await roadMapService.GetDriverDirections(driverId);
	//			await this.Clients.Group("operator").SendAsync("ReceiveDriverLocation", driverId);
	//			await this.Clients.Group($"driver-{driverId}").SendAsync("ReceiveDriverLocation");
	//		}
	//	}
	//	catch (Exception ex) {
	//		Console.WriteLine($"Exception in SetDriverLocation: {ex.Message}");
	//	}
	//}

	public async Task GetDriversId()
	{
		try {
			var driversId = await taskService.GetDriversId();
			await this.Clients.Group("operator").SendAsync("ReceiveDriversId", driversId);
		}
		catch (Exception ex) {
			Console.WriteLine($"Exception in GetDriversId: {ex.Message}");
		}
	}

	public async Task SendCompleteWorkTask(int workTaskId)
	{
		try {
			await this.Clients.Group("operator").SendAsync("CompleteWorkTask", workTaskId);
		}
		catch (Exception ex) {
			Console.WriteLine($"Exception in SendDeleteWorkTask: {ex.Message}");
		}
	}

	public async Task SendRuinWorkTask(int ruinTaskId)
	{
		try {
			await Clients.Group("operator").SendAsync("RuinWorkTask", ruinTaskId);
		}
		catch (Exception ex) {
			Console.WriteLine($"Exception in SendRuinWorkTask: {ex.Message}");
		}
	}
}