using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TextTemplating;
using Mono.TextTemplating;
using TasksController;

namespace BusinessLogic.Services;

public class RoadMapService(
	RoadMapRepository roadMapRepository,
	DriverTasksRepository driverTasksRepository,
	WorkTaskService workTaskService,
	IHubContext<DriverHub> _hubContext)
{
	// площадь одного перекрёстка
	//const double CROSSROAD_AREA = 2.0;
	  

	public async Task<List<MapPoint>> GetMapPoints()
	{
		var crossroads = await roadMapRepository.GetCrossroadsAsync();
		var facilities = await roadMapRepository.GetFacilitiesAsync();

		var mapPoints = new List<MapPoint>();
		foreach (var crossroad in crossroads) {
			var mapPoint = new MapPoint();
			mapPoint.Coords = crossroad.Coords;
			mapPoint.CrossroadId = crossroad.Id;
			var facility = facilities.FirstOrDefault(facility => facility.CrossroadId == crossroad.Id);
			if (facility != null) {
				mapPoint.Name = facility.Name;
				mapPoint.FacilityId = facility.Id;
			}
			mapPoints.Add(mapPoint);
		}
		return mapPoints;
	}

	public async Task<List<Road>?> GetRoads()
	{
		return await roadMapRepository.GetRoadsAsync();
	}

	//public async Task<List<CoorRoad>> GetRoadsOld()
	//{
	//	var crossroads = await roadMapRepository.GetCrossroadsAsync();
	//	var roads = await roadMapRepository.GetRoadsAsync();
	//	List<CoorRoad> roadMap = new List<CoorRoad>();
	//
	//	foreach (var road in roads) {
	//		var coorFirst = crossroads.FirstOrDefault(crossroad => crossroad.Id == road.CrossroadAId).Coords;
	//		var coorSecond = crossroads.FirstOrDefault(crossroad => crossroad.Id == road.CrossroadBId).Coords;
	//		var coorRoad = new CoorRoad {
	//			CoorFirst = coorFirst,
	//			CoorSecond = coorSecond,
	//		};
	//		roadMap.Add(coorRoad);
	//	}
	//	return roadMap;
	//}

	public async Task<int> GetDriverLocation(int driverId)
	{
		var driver = await driverTasksRepository.GetDriverByIdAsync(driverId);
		if (driver == null) {
			throw new Exception("Driver not found");
		}
		var crossroad = await roadMapRepository.GetCrossroadByIdAsync(driver.CrossroadId);
		if (crossroad == null) {
			throw new Exception("Crossroad not found");
		}
		return crossroad.Id;
	}

	private double[,] CreatePathMatrix(List<Crossroad> crossroads, List<Road> roads)
	{
		//var crossroads = await roadMapRepository.GetCrossroadsAsync();
		int csCount = crossroads.Count();
		//var roads = await roadMapRepository.GetRoadsAsync();
		// Делаю графскую матрицу путей
		var crossroadsMap = new double[csCount, csCount];
		for (int i = 0; i < csCount; i++) {
			for (int j = 0; j < csCount; j++) {
				if (crossroadsMap[i, j] == 0.0) {
					var roadAB = roads.FirstOrDefault(road => road.CrossroadAId == crossroads[i].Id && road.CrossroadBId == crossroads[j].Id);
					if (!(roadAB is null)) {
						crossroadsMap[i, j] = roadAB.Length;
						crossroadsMap[j, i] = roadAB.Length;
					}
				}
			}
		}
		return crossroadsMap;
	}

	private int GetWorkTaskCrossroad(List<Crossroad> crossroads, List<Facility> facilities, WorkTask workTask, DriverState driverState)
	{
		if (driverState.Name == "В пути") {
			var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == workTask.FacilityFromId).CrossroadId);
			return crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
		}
		else if (driverState.Name == "В работе") {
			var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == workTask.FacilityToId).CrossroadId);
			return crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
		}
		else {
			throw new Exception("Can't find crossroad of ");
		}
	}

	private async Task<WorkTask?> GetDriverTask(Driver driver)
	{
		//Пока задачи выполняются по порядку
		var workTasks = await driverTasksRepository.GetTasksAsync();
		var driverTask = workTasks.FirstOrDefault(workTask => workTask.DriverId == driver.Id && 
												  workTask.IsCompletedSuccessfully is null);
		return driverTask;
	}

	public async Task<List<int>> GetDriverDirectionsAsync(int driverId)
	{
		var crossroads = await roadMapRepository.GetCrossroadsAsync();
		var facilities = await roadMapRepository.GetFacilitiesAsync();
		//int csCount = crossroads.Count();
		var roads = await roadMapRepository.GetRoadsAsync();
		
		// Делаю графскую матрицу путей
		var crossroadsMap = CreatePathMatrix(crossroads, roads);

		// Получение задачи и состояния водителя
		var driver = await driverTasksRepository.GetDriverByIdAsync(driverId);
		if (driver == null)
			throw new Exception("Driver not found");

		var driverState = await driverTasksRepository.GetDriverStateByIdAsync(driver.StateId);
		if (driverState.Name == "Отсутствует")
			throw new Exception("Driver is off");

		var driverTask = await GetDriverTask(driver);
		if (driverTask == null)
			throw new Exception("There is no work :D");

		int startInx = crossroads.FindIndex(crossroad => crossroad.Id == driver.CrossroadId);
		int endInx = GetWorkTaskCrossroad(crossroads, facilities, driverTask, driverState);

		// Ответ
		var pathInx = FindShortestPath(crossroadsMap, startInx, endInx);
		List<int> driverDirections = new List<int>();
		foreach (var inx in pathInx) {
			driverDirections.Add(crossroads[inx].Id);
		}
		return driverDirections;
	}

	//public async Task<List<string>?> GetDriverDirectionsOld(int driverId)
	//{
	//	var crossroads = roadMapRepository.GetCrossroadsAsync().Result;
	//	var facilities = roadMapRepository.GetFacilitiesAsync().Result;
	//	int csCount = crossroads.Count();
	//	var roads = roadMapRepository.GetRoadsAsync().Result;
	//	
	//	var crossroadsMap = new double[csCount, csCount];
	//	for (int i = 0; i < csCount; i++) {
	//		for (int j = 0; j < csCount; j++) {
	//			if (crossroadsMap[i, j] == 0.0) {
	//				var roadAB = roads.FirstOrDefault(road => road.CrossroadAId == crossroads[i].Id && road.CrossroadBId == crossroads[j].Id);
	//				if (!(roadAB is null)) {
	//					crossroadsMap[i, j] = roadAB.Length;
	//					crossroadsMap[j, i] = roadAB.Length;
	//				}
	//			}
	//		}
	//	}
	//
	//	var driver = driverTasksRepository.GetDriversAsync().Result.FirstOrDefault(driver => driver.Id == driverId);
	//	if (driver == null)
	//		throw new Exception("Driver not found");
	//	var states = driverTasksRepository.GetDriverStatesAsync().Result;
	//	var driverTask = workTaskService.GetDriverTasks(driver.Id).Result.Where(task => task.DriverId == driverId).OrderBy(task => task.Id).FirstOrDefault();
	//	if (driverTask == null)
	//		throw new Exception("Task not found");
	//
	//
	//	int startInx = crossroads.FindIndex(crossroad => crossroad.Id == driver.CrossroadId);
	//	int endInx;
	//	if (driver.StateId == states.FirstOrDefault(state => state.Name == "В пути").Id) {
	//		var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == driverTask.FacilityFromId).CrossroadId);
	//		endInx = crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
	//	}
	//	else if (driver.StateId == states.FirstOrDefault(state => state.Name == "В работе").Id) {
	//		var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == driverTask.FacilityToId).CrossroadId);
	//		endInx = crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
	//	}
	//	else {
	//		endInx = -1;
	//	}
	//	var pathInx = FindShortestPath(crossroadsMap, startInx, endInx);
	//	List<string> driverDirections = new List<string>();
	//	foreach (var inx in pathInx) {
	//		driverDirections.Add(crossroads[inx].Coords);
	//	}
	//	return driverDirections;
	//}

	public static List<int> FindShortestPath(double[,] crossroadsMap, int crossroadStart, int crossroadEnd)
	{
		int n = crossroadsMap.GetLength(0);

		// Проверка на корректность входных данных
		if (crossroadStart < 0 || crossroadStart >= n || crossroadEnd < 0 || crossroadEnd >= n)
			throw new ArgumentException("Некорректные начальная или конечная точка.");

		// Инициализация
		double[] distances = new double[n];
		int[] previous = new int[n];
		bool[] visited = new bool[n];

		for (int i = 0; i < n; i++) {
			distances[i] = double.MaxValue;
			previous[i] = -1;
		}
		distances[crossroadStart] = 0;

		// Приоритетная очередь для выбора вершины с минимальным расстоянием
		var priorityQueue = new SortedSet<(double distance, int node)>();
		priorityQueue.Add((0.0, crossroadStart));

		while (priorityQueue.Count > 0) {
			var (currentDist, u) = priorityQueue.Min;
			priorityQueue.Remove((currentDist, u));

			if (u == crossroadEnd)
				break; // Нашли кратчайший путь

			if (visited[u])
				continue;
			visited[u] = true;

			// Перебор всех соседей
			for (int v = 0; v < n; v++) {
				double weight = crossroadsMap[u, v];
				if (weight == 0 || u == v) // Нет пути или петля
					continue;

				double newDist = distances[u] + weight;
				if (newDist < distances[v]) {
					distances[v] = newDist;
					previous[v] = u;
					priorityQueue.Add((newDist, v));
				}
			}
		}

		// Восстановление пути
		if (distances[crossroadEnd] == double.MaxValue)
			return null; // Путь не найден

		var path = new List<int>();
		for (int at = crossroadEnd; at != -1; at = previous[at]) {
			path.Add(at);
		}
		path.Reverse();

		return path;
	}

	private async Task CheckDriverPosition(Driver driver, Facility facility)
	{
		//var workTasks = await driverTasksRepository.GetTasksAsync();

		//var driverTask = await GetDriverTask(driver);
		//var driverState = await driverTasksRepository.GetDriverStateByIdAsync(driver.StateId);
		//if (driverTask is null) {
		//	throw new Exception("Driver task not found");
		//}

		var enRouteState = await driverTasksRepository.GetDriverStateByNameAsync("В пути");
		var workingState = await driverTasksRepository.GetDriverStateByNameAsync("В работе");
		var waitingState = await driverTasksRepository.GetDriverStateByNameAsync("Ожидает");

		bool t = true;
		while (t) {
			var driverTask = await GetDriverTask(driver);
			var driverState = await driverTasksRepository.GetDriverStateByIdAsync(driver.StateId);
			switch (driverState.Name) {
				case "В пути":
					if ((driverTask.FacilityFromId == facility.Id)) {
						driver.StateId = workingState.Id;
						await _hubContext.Clients.Group($"driver-{driver.Id}")
						.SendAsync("DirectionsUpdate");
					}
					else {
						t = false;
					}
					break;
				case "В работе":
					if (driverTask.FacilityToId == facility.Id) {
						//
						if (await workTaskService.CheckWorkTaskDate(driverTask) is not null) {
							await workTaskService.CompleteWorkTask(driverTask);
						}
						//
						driver.StateId = waitingState.Id;
						await _hubContext.Clients.Group($"driver-{driver.Id}")
							.SendAsync("DirectionsUpdate");
					}
					else {
						t = false;
					}
					break;
				case "Ожидает":
					if (driverTask is not null) {
						if (await workTaskService.CheckWorkTaskDate(driverTask) is not null) {
							driver.StateId = enRouteState.Id;
						}
					}
					else {
						t = false;
					}
					break;
				default:
					throw new Exception($"Not expected driver state: {driverState.Name}");
					break;
			}
		}
		await driverTasksRepository.SetDriverAsync(driver);
	}

	public async Task<int> SetDriverLocation(int driverId, int crossroadId)
	{
		var drivers = await driverTasksRepository.GetDriversAsync();
		var crossroads = await roadMapRepository.GetCrossroadsAsync();
		var facilities = await roadMapRepository.GetFacilitiesAsync();

		var driver = drivers.FirstOrDefault(driver => driver.Id == driverId);
		if (driver is null) {
			throw new Exception("Driver not found");
		}
		var crossroad = crossroads.FirstOrDefault(crossroad => crossroad.Id == crossroadId);
		if (crossroad is null) {
			throw new Exception("Crossroad not found");
		}
		if (driver.CrossroadId == crossroadId) {
			throw new Exception("Same crossroad");
		}
		var facility = facilities.FirstOrDefault(facility => facility.CrossroadId == crossroadId);
		
		if (facility is not null) {
			//проверка переключения стадии задачи
			await CheckDriverPosition(driver, facility);
		}

		driver.CrossroadId = crossroad.Id;
		await driverTasksRepository.SetDriverAsync(driver);
		await _hubContext.Clients.Group("operator").SendAsync("ReceiveDriverLocations", driver.Id, driver.CrossroadId);
		return crossroadId;
	}

	//public async Task<Crossroad?> FindNearestCrossroad(double lat, double lng)
	//{
	//	var crossroads = await roadMapRepository.GetCrossroadsAsync();
	//	return crossroads.FirstOrDefault(crossroad => {
	//		var coords = new Coordinates();
	//		var parts = crossroad.Coords.Split(',');
	//		coords.Latitude = double.Parse(parts[0].Trim());
	//		coords.Longitude = double.Parse(parts[1].Trim());
	//		double delta = Math.Sqrt((coords.Latitude - lat) * (coords.Latitude - lat) + (coords.Longitude - lng) * (coords.Longitude - lng));
	//		return delta < CROSSROAD_AREA;
	//	});
	//}


	public class Coordinates
	{
		public double Latitude { get; set; }
		public double Longitude { get; set; }
	}
}
