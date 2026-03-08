using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditServices;
using DataAccess.Models.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Repositories;
using Microsoft.AspNetCore.SignalR;
using TasksController;
using Microsoft.OpenApi.Validations;
using DataAccess.Models.RoadMap;
using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BusinessLogic.Services;

public class WorkTaskService(
	DriverTasksRepository driverTasksRepository,
	RoadMapRepository roadMapRepository,
	IHubContext<DriverHub> _hubContext)
{

	private async Task WakeUpDriver(Driver driver, WorkTask workTask)
	{
		var enRouteState = await driverTasksRepository.GetDriverStateByNameAsync("В пути");
		var workingState = await driverTasksRepository.GetDriverStateByNameAsync("В работе");
		var waitingState = await driverTasksRepository.GetDriverStateByNameAsync("Ожидает");
		var emptyState = await driverTasksRepository.GetDriverStateByNameAsync("Отсутствует");

		if (driver.StateId == emptyState.Id)
			throw new Exception("Driver is currently not working");

		if (driver.StateId == waitingState.Id)
			driver.StateId = enRouteState.Id;

		var crossroad = await roadMapRepository.GetCrossroadByIdAsync(driver.CrossroadId);
		var facility = await roadMapRepository.GetCrossroadByIdAsync(crossroad.Id);

		if (facility is not null && (facility.Id == workTask.FacilityFromId))
			driver.StateId = workingState.Id;
		
		await driverTasksRepository.SetDriverAsync(driver);
		await CheckDriverStartCrossroad(driver, crossroad);
	}

	private async Task CheckDriverStartCrossroad(Driver driver, Crossroad crossroad)
	{
		var states = await driverTasksRepository.GetDriverStatesAsync();
		if (driver.CrossroadId == crossroad.Id) {
			driver.StateId = states.FirstOrDefault(state => state.Name == "В работе").Id;
		}
		await driverTasksRepository.SetDriverAsync(driver);
	}

	private async Task CheckWorkTaskParams(WorkTask workTask, bool hasDriver)
	{
		if (hasDriver) {
			var driver = await driverTasksRepository.GetDriverByIdAsync(workTask.DriverId);
			if (driver is null)
				throw new Exception("Нет такого водителя");
		}

		var workTaskTypes = await driverTasksRepository.GetTaskTypesAsync();
		if (workTaskTypes.All(taskType => taskType.Id != workTask.TypeId))
			throw new Exception("Нет такого типа задачи");
		var facilities = await roadMapRepository.GetFacilitiesAsync();
		var facilityFrom = facilities.FirstOrDefault(facility => facility.Id == workTask.FacilityFromId);
		var facilityTo = facilities.FirstOrDefault(facility => facility.Id == workTask.FacilityToId);
		if (facilityFrom is null)
			throw new Exception("Нет такого пункта А");
		if (facilityTo is null)
			throw new Exception("Нет такого пункта B");
		if (facilityFrom.Id == facilityTo.Id)
			throw new Exception("Пункты A и B совпадают");
		if (workTask.DeadlineDate < DateTime.UtcNow)
			throw new Exception("Срок созданной задачи уже истёк");
	}

	public async Task<WorkTask> AddWorkTask(int typeId, int facilityFromId, int facilityToId, DateTime deadlineDate)
	{
		var drivers = (await driverTasksRepository.GetDriversAsync()).ToList();
		var finishedState = await driverTasksRepository.GetDriverStateByNameAsync("Отсутствует");
		var waitingState = await driverTasksRepository.GetDriverStateByNameAsync("Ожидает");
		var enRouteState = await driverTasksRepository.GetDriverStateByNameAsync("В пути");
		var workingState = await driverTasksRepository.GetDriverStateByNameAsync("В работе");

		// Сначала пустые
		var waitingDrivers = drivers.Where(driver => driver.StateId == waitingState.Id);
		if (waitingDrivers.Any()) {
			var chosenOne = waitingDrivers.First();
			return await AddDriverWorkTask(chosenOne.Id, typeId, facilityFromId, facilityToId, deadlineDate);
		}
		
		// Потом те, у кого меньше
		var activeDrivers = drivers.Where(driver => (driver.StateId == enRouteState.Id) || (driver.StateId == workingState.Id));
		if (activeDrivers.Any()) {
			int minWorkTasks = 999;
			int chosenOneId = -1; 
			foreach (var driver in activeDrivers) {
				var allWorkTasks = (await driverTasksRepository.GetTasksAsync()).ToList();
				var driverTasks = allWorkTasks.Where(workTask => workTask.DriverId == driver.Id);
				if (driverTasks.Count() < minWorkTasks) {
					minWorkTasks = driverTasks.Count();
					chosenOneId = driver.Id;
				}
			}
			return await AddDriverWorkTask(chosenOneId, typeId, facilityFromId, facilityToId, deadlineDate);
		}

		// Если никого нет - ошибка
		throw new Exception("There is no drivers...");
	}

	public async Task<WorkTask> AddDriverWorkTask(int driverId, int typeId, int facilityFromId, int facilityToId, DateTime deadlineDate)
	{
		var newWorkTask = new WorkTask {
			DriverId = driverId,
			TypeId = typeId,
			FacilityFromId = facilityFromId,
			FacilityToId = facilityToId,
			DeadlineDate = deadlineDate
		};

		await CheckWorkTaskParams(newWorkTask, true);

		var crossroads = await roadMapRepository.GetCrossroadsAsync();
		var crossroad = crossroads.FirstOrDefault(crossroad => crossroad.Id == newWorkTask.FacilityFromId);
		var driver = await driverTasksRepository.GetDriverByIdAsync(newWorkTask.DriverId);

		await WakeUpDriver(driver, newWorkTask);
		await driverTasksRepository.AddWorkTaskAsync(newWorkTask);
		await _hubContext.Clients.Group($"driver-{driverId}")
			.SendAsync("ReceiveNewTask", newWorkTask);
		return newWorkTask;
	}

	public async Task<List<WorkTask>> GetDriverTasks(int driverId)
	{
		return driverTasksRepository.GetTasksAsync().Result.Where(worktask => worktask.DriverId == driverId).ToList();
	}

	public async Task<List<int>> GetDriversId()
	{
		var driversId = new List<int>();
		var drivers = await driverTasksRepository.GetDriversAsync();
		foreach (var driver in drivers) {
			driversId.Add(driver.Id);
		}
		return driversId;
	}

	public async Task<string> EndDriverShift(int driverId)
	{
		var drivers = await driverTasksRepository.GetDriversAsync();
		var driver = drivers.FirstOrDefault(driver => driver.Id == driverId);
		if (driver is null) {
			throw new Exception("Driver not found");
		}
		var driverStates = await driverTasksRepository.GetDriverStatesAsync();
		if ((driver.StateId == driverStates.FirstOrDefault(state => state.Name == "В пути").Id) ||
			(driver.StateId == driverStates.FirstOrDefault(state => state.Name == "В работе").Id)) {
			throw new Exception("Driver state must be 'Ожидает'");
		}
		if (driver.StateId == driverStates.FirstOrDefault(state => state.Name == "Отсутствует").Id) {
			throw new Exception("Driver already finished his shift"); 
		}

		driver.StateId = driverStates.FirstOrDefault(state => state.Name == "Отсутствует").Id;
		
		var driverStatistic = await driverTasksRepository.GetDriverStatisticByDriverIdAsync(driverId);
		driverStatistic.TotalShifts += 1;
		await driverTasksRepository.UpdateDriverStatisticAsync(driverStatistic);
		
		await driverTasksRepository.SetDriverAsync(driver);
		await _hubContext.Clients.Group($"driver-{driverId}")
			.SendAsync("EndWorkShift");

		return $"Driver '{driverId}' is now 'Отсутствует'";
	}

	public async Task<string> StartDriverShift(int driverId)
	{
		var drivers = await driverTasksRepository.GetDriversAsync();
		var driver = drivers.FirstOrDefault(driver => driver.Id == driverId);
		if (driver is null) {
			throw new Exception("Driver not found");
		}

		var enRoadState = await driverTasksRepository.GetDriverStateByNameAsync("В пути");
		var workState = await driverTasksRepository.GetDriverStateByNameAsync("В работе");
		var waitingState = await driverTasksRepository.GetDriverStateByNameAsync("Ожидает");
		var emptyState = await driverTasksRepository.GetDriverStateByNameAsync("Отсутствует");

		if (driver.StateId != emptyState.Id) {
			throw new Exception("Driver already in work");
		}

		driver.StateId = waitingState.Id;
		var workTask = await GetDriverTasks(driverId);
		if (workTask is not null) {
			await WakeUpDriver(driver, workTask.FirstOrDefault());
		}
		return $"Driver {driver.Id} is now working";
	}

	public async Task<DriverStatistic> GetBestWorker()
	{
		var driverStatistics = await driverTasksRepository.GetDriversStatisticAsync();
		int bestWorkerId = -1;
		float bestWorkerStat = 0;
		foreach (var driverStat in driverStatistics) {
			// 30 дней - месяц
			if (driverStat.TotalShifts > 30) {
				float thisStat = (float)driverStat.TotalWorkTasksCompleted / ((float)driverStat.TotalWorkTasksRuined + (float)driverStat.TotalWorkTasksCompleted);
				if (thisStat > bestWorkerStat) {
					bestWorkerId = driverStat.DriverId;
					bestWorkerStat = thisStat;
				}
			}
		}
		if (bestWorkerId == -1)
			throw new Exception("There is no best worker :<");
		return driverStatistics.FirstOrDefault(driverStat => driverStat.DriverId == bestWorkerId);

	}

	public async Task<List<DriverInfo>> GetDriversInfo()
	{
		var drivers = await driverTasksRepository.GetDriversAsync();
		var driversInfo = new List<DriverInfo>();
		foreach (var driver in drivers) {
			var driverStatistic = await driverTasksRepository.GetDriverStatisticByDriverIdAsync(driver.Id);
			DriverInfo driverInfo = new DriverInfo() {
				Id = driver.Id,
				StateId = driver.StateId,
				CrossroadId = driver.CrossroadId,
				TotalWorkTasksCompleted = driverStatistic.TotalWorkTasksCompleted,
				TotalWorkTasksRuined = driverStatistic.TotalWorkTasksRuined,
				TotalShifts = driverStatistic.TotalShifts
			};
			driversInfo.Add(driverInfo);
		}
		return driversInfo;
	}

	public async Task<WorkTask> CompleteWorkTask(WorkTask workTask)
	{
		var driverStatistic = await driverTasksRepository.GetDriverStatisticByDriverIdAsync(workTask.DriverId);
		driverStatistic.TotalWorkTasksCompleted += 1;
		workTask.IsCompletedSuccessfully = true;
		await driverTasksRepository.UpdateWorkTaskAsync(workTask);
		await driverTasksRepository.UpdateDriverStatisticAsync(driverStatistic);
		return workTask;
	}

	public async Task<WorkTask> RuinWorkTask(WorkTask ruinTask)
	{
		var driverStatistic = await driverTasksRepository.GetDriverStatisticByDriverIdAsync(ruinTask.DriverId);
		if (ruinTask.IsCompletedSuccessfully == true) {
			driverStatistic.TotalWorkTasksCompleted -= 1;
		}
		driverStatistic.TotalWorkTasksRuined += 1;
		ruinTask.IsCompletedSuccessfully = false;
		await driverTasksRepository.UpdateWorkTaskAsync(ruinTask);
		await driverTasksRepository.UpdateDriverStatisticAsync(driverStatistic);
		return ruinTask;
	}

	public async Task<WorkTask> CheckWorkTaskDate(WorkTask driverTask)
	{
		if (driverTask.DeadlineDate < DateTime.UtcNow) {
			return await RuinWorkTask(driverTask);
		}
		else return null;
	}
}
