using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;
using DataAccess.Repositories;

namespace BusinessLogic.Services;

public class RoadMapService(
	RoadMapRepository roadMapRepository,
	DriverTasksRepository driverTasksRepository,
	WorkTaskService workTaskService)
{

	public async Task<List<MapPoint>> GetMapPoints()
	{
		var crossroads = await roadMapRepository.GetCrossroads();
		var facilities = await roadMapRepository.GetFacilities();
		var mapPoints = new List<MapPoint>();
		foreach (var crossroad in crossroads) {
			var mapPoint = new MapPoint();
			mapPoint.Coords = crossroad.Coords;
			var facility = facilities.FirstOrDefault(facility => facility.CrossroadId == crossroad.Id);
			if (facility != null) {
				mapPoint.Name = facility.Name;
				mapPoint.FacilityId = facility.Id;
			}
			mapPoints.Add(mapPoint);
		}
		return mapPoints;
	}

	public async Task<List<CoorRoad>> GetRoadMap()
	{
		var crossroads = await roadMapRepository.GetCrossroads();
		var roads = await roadMapRepository.GetRoads();
		List<CoorRoad> roadMap = new List<CoorRoad>();

		foreach (var road in roads) {
			var coorFirst = crossroads.FirstOrDefault(crossroad => crossroad.Id == road.CrossroadAId).Coords;
			var coorSecond = crossroads.FirstOrDefault(crossroad => crossroad.Id == road.CrossroadBId).Coords;
			var coorRoad = new CoorRoad {
				CoorFirst = coorFirst,
				CoorSecond = coorSecond,
			};
			roadMap.Add(coorRoad);
		}
		return roadMap;
	}

	public async Task<List<string>?> GetDriverDirections(int driverId)
	{
		var crossroads = roadMapRepository.GetCrossroads().Result;
		var facilities = roadMapRepository.GetFacilities().Result;
		int csCount = crossroads.Count();
		var roads = roadMapRepository.GetRoads().Result;
		var crossroadsMap = new int[csCount, csCount];
		for (int i = 0; i < csCount; i++) {
			for (int j = 0; j < csCount; j++) {
				var roadAB = roads.FirstOrDefault(road => road.CrossroadAId == crossroads[i].Id && road.CrossroadBId == crossroads[j].Id);
				crossroadsMap[i, j] = roadAB is null ? 0 : roadAB.Length;
			}
		}

		var driver = driverTasksRepository.GetDriversAsync().Result.FirstOrDefault(driver => driver.Id == driverId);
		if (driver == null)
			return null;
		var states = driverTasksRepository.GetDriverStatesAsync().Result;
		var driverTask = workTaskService.GetDriverTasks(driver.Id).Result.Where(task => task.DriverId == driverId).OrderBy(task => task.Id).FirstOrDefault();
		
		int startInx = crossroads.FindIndex(crossroad => crossroad.Id == driver.CrossroadId);
		int endInx;
		if (driver.StateId == states.FirstOrDefault(state => state.Name == "В пути").Id) {
			var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == driverTask.FacilityFromId).CrossroadId);
			endInx = crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
		}
		else if (driver.StateId == states.FirstOrDefault(state => state.Name == "В работе").Id) {
			var crdFrom = crossroads.FirstOrDefault(crossroad => crossroad.Id == facilities.FirstOrDefault(facility => facility.Id == driverTask.FacilityToId).CrossroadId);
			endInx = crossroads.FindIndex(crossroad => crossroad.Id == crdFrom.Id);
		}
		else {
			endInx = -1;
		}
		Console.WriteLine(endInx);
		var pathInx = FindShortestPath(crossroadsMap, startInx, endInx);
		List<string> driverDirections = new List<string>();
		foreach (var inx in pathInx) {
			driverDirections.Add(crossroads[inx].Coords);
		}
		return driverDirections;
	}

	public static List<int> FindShortestPath(int[,] crossroadsMap, int crossroadStart, int crossroadEnd)
	{
		int n = crossroadsMap.GetLength(0);

		// Проверка на корректность входных данных
		if (crossroadStart < 0 || crossroadStart >= n || crossroadEnd < 0 || crossroadEnd >= n)
			throw new ArgumentException("Некорректные начальная или конечная точка.");

		// Инициализация
		int[] distances = new int[n];
		int[] previous = new int[n];
		bool[] visited = new bool[n];

		for (int i = 0; i < n; i++) {
			distances[i] = int.MaxValue;
			previous[i] = -1;
		}
		distances[crossroadStart] = 0;

		// Приоритетная очередь для выбора вершины с минимальным расстоянием
		var priorityQueue = new SortedSet<(int distance, int node)>();
		priorityQueue.Add((0, crossroadStart));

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
				int weight = crossroadsMap[u, v];
				if (weight == 0 || u == v) // Нет пути или петля
					continue;

				int newDist = distances[u] + weight;
				if (newDist < distances[v]) {
					distances[v] = newDist;
					previous[v] = u;
					priorityQueue.Add((newDist, v));
				}
			}
		}

		// Восстановление пути
		if (distances[crossroadEnd] == int.MaxValue)
			return null; // Путь не найден

		var path = new List<int>();
		for (int at = crossroadEnd; at != -1; at = previous[at]) {
			path.Add(at);
		}
		path.Reverse();

		return path;
	}

	public async Task SetDriverLocation(int driverId, int crossroadId)
	{
		var drivers = await driverTasksRepository.GetDriversAsync();
		var crossroads = await roadMapRepository.GetCrossroads();

		var driver = drivers.FirstOrDefault(driver => driver.Id == driverId);
		if (driver is null) {
			throw new Exception("Driver not found");
		}
		var crossroad = crossroads.FirstOrDefault(crossroad => crossroad.Id == crossroadId);
		if (driver is null) {
			throw new Exception("Crossroad not found");
		}

		driver.CrossroadId = crossroad.Id;

		await driverTasksRepository.SetDriverAsync(driver);
	}
}
