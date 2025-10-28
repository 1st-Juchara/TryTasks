using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Auth;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class RoadMapRepository(AppContext context)
{
	public async Task<List<Crossroad>?> GetCrossroadsAsync()
	{
		return await context.Crossroads.AsNoTracking().ToListAsync();
	}

	public async Task<Crossroad?> GetCrossroadByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Crossroads.AsNoTracking().FirstOrDefaultAsync(crossroads => crossroads.Id == id);
	}

	public async Task<List<Road>?> GetRoadsAsync()
	{
		return await context.Roads.AsNoTracking().ToListAsync();
	}

	public async Task<Road?> GetRoadById(int id, CancellationToken cancellationToken = default)
	{
		return await context.Roads.AsNoTracking().FirstOrDefaultAsync(road => road.Id == id);
	}

	public async Task<List<Facility>?> GetFacilitiesAsync()
	{
		return await context.Facilities.AsNoTracking().ToListAsync();
	}

	public async Task<Facility?> GetFacilityById(int id, CancellationToken cancellationToken = default)
	{
		return await context.Facilities.AsNoTracking().FirstOrDefaultAsync(facility => facility.Id == id);
	}
}
