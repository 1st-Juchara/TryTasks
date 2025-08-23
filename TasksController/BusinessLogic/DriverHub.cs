using BusinessLogic.Services;
using DataAccess.Models.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace TasksController;

public class DriverHub : Hub
{
	private readonly WorkTaskService _taskService;

	public DriverHub(WorkTaskService taskService)
	{
		_taskService = taskService;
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
			return await _taskService.GetDriverTasks(driverId);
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

	// Добавьте метод для тестирования подключения
	public async Task<string> Ping()
	{
		return "Pong! Connection is working";
	}
}