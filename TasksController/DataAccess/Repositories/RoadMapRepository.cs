using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Auth;
using DataAccess.Models.RoadMap;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class RoadMapRepository(AppContext context)
{
	public async Task<List<Crossroad>?> GetCrossroads()
	{
		return await context.Crossroads.ToListAsync();
	}

	public async Task<List<Road>?> GetRoads()
	{
		return await context.Roads.ToListAsync();
	}

	public async Task<List<Facility>?> GetFacilities()
	{
		return await context.Facilities.ToListAsync();
	}
}
