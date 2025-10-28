using BusinessLogic.Services;
using DataAccess.Models.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace TasksController;

public class DriverHub : Hub
{
	private readonly WorkTaskService taskService;
	private readonly RoadMapService roadMapService;

	public DriverHub(WorkTaskService taskService, RoadMapService roadMapService)
	{
		this.taskService = taskService;
		this.roadMapService = roadMapService;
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

	public async Task<List<WorkTask>> GetDriverTasks(int driverId)
	{
		try {
			Console.WriteLine($"GetDriverTasks called for driver {driverId}");
			return await taskService.GetDriverTasks(driverId);
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in GetDriverTasks: {ex.Message}");
			await Clients.Caller.SendAsync("Error", ex.Message);
			return new List<WorkTask>();
		}
	}

	public async Task SubscribeToTasks(int driverId)
	{
		try {
			Console.WriteLine($"Driver {driverId} subscribed to tasks");
			await Groups.AddToGroupAsync(Context.ConnectionId, $"driver-{driverId}");
			await Clients.Caller.SendAsync("Subscribed", $"Subscribed to driver {driverId} tasks");
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in SubscribeToTasks: {ex.Message}");
			await Clients.Caller.SendAsync("Error", ex.Message);
		}
	}

	public async Task SubscribeToOperatorUpdates()
	{
		try {
			Console.WriteLine($"Operator subscribed");
			await Groups.AddToGroupAsync(Context.ConnectionId, "operator");
			await Clients.Caller.SendAsync("Subscribed", "Subscribed as operator");
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in SubscribeToOperatorUpdates: {ex.Message}");
			await Clients.Caller.SendAsync("Error", ex.Message);
		}
	}

	public async Task<List<string>?> GetDriverDirection(int driverId)
	{
		try {
			Console.WriteLine($"Driver {driverId} call for map directions");
			return await roadMapService.GetDriverDirectionsOld(driverId);
		}
		catch (Exception ex) {
			Console.WriteLine($"Error in GetDriverDirection: {ex.Message}");
			return new List<string>();
		}
	}

	public async Task SetDriverLocation(int driverId, double lat, double lng)
	{
		try {
			Console.WriteLine($"Driver-{driverId} is calling for new crossroad");
			var newCrossroad = await roadMapService.FindNearestCrossroad(lat, lng);
			if (newCrossroad is not null) {
				Console.WriteLine($"Driver-{driverId} is now on crossroad-{newCrossroad.Id}");
				await roadMapService.SetDriverLocation(driverId, newCrossroad.Id);
				//var driverDirection = await roadMapService.GetDriverDirections(driverId);
				Console.WriteLine($"New direction for driver-{driverId}");
				await this.Clients.Group("operator").SendAsync("ReceiveDriverLocation", driverId);
				await this.Clients.Group($"driver-{driverId}").SendAsync("ReceiveDriverLocation");
			}
		}
		catch (Exception ex) {
			Console.WriteLine($"================= Exception in SetDriverLocation: {ex.Message}");
		}
	}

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
}