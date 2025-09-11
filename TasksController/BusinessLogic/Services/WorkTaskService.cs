using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditServices;
using DataAccess.Models.Tasks;
using DataAccess.Repositories;

namespace BusinessLogic.Services;

public class WorkTaskService(
	DriverTasksRepository driverTasksRepository,
	RoadMapRepository roadMapRepository)
{
	public async Task<OperResult> AddNewWorkTask(int driverId, int typeId, int facilityFromId, int facilityToId)
	{
		if (driverTasksRepository.GetDriversAsync().Result.All(driver => driver.Id != driverId))
			return OperResult.Fail("Нет такого водителя");
		if (driverTasksRepository.GetTaskTypesAsync().Result.All(taskType => taskType.Id != driverId))
			return OperResult.Fail("Нет такого типа задач");
		if (roadMapRepository.GetFacilities().Result.All(facility => facility.Id != facilityFromId))
			return OperResult.Fail("Первый пункт назначения остутствует");
		if (roadMapRepository.GetFacilities().Result.All(facility => facility.Id != facilityToId))
			return OperResult.Fail("Второй пункт назначения остутствует");

		var newWorkTask = new WorkTask {
			DriverId = driverId,
			TypeId = typeId,
			FacilityFromId = facilityFromId,
			FacilityToId = facilityToId
		};
		await driverTasksRepository.AddWorkTaskAsync(newWorkTask);
		return OperResult.Ok();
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
	//public async Task ChangeTaskState(int driverId)
	//{
	//	if ()
	//}
}
