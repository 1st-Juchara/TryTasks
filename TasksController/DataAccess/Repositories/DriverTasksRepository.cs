using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditServices;
using DataAccess.Models.Auth;
using DataAccess.Models.Drivers;
using DataAccess.Models.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;

namespace DataAccess.Repositories;

public class DriverTasksRepository(AppContext context)
{
	public async Task AddDriverAsync(Driver driver, CancellationToken cancellationToken = default)
	{
		await context.Drivers.AddAsync(driver);
		// Применяем изменения на БД
		await context.SaveChangesAsync(cancellationToken);
	}

	public async Task SetDriverAsync(Driver driver, CancellationToken cancellationToken = default)
	{
		context.Drivers.Update(driver);
		await context.SaveChangesAsync();
	}

	public async Task<List<DriverState>> GetDriverStatesAsync(CancellationToken cancellationToken = default)
	{
		return await context.DriverStates.AsNoTracking().ToListAsync(cancellationToken);
	}

	public async Task<DriverState> GetDriverStateByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.DriverStates.AsNoTracking().FirstOrDefaultAsync(state => state.Id == id, cancellationToken);
	}

	public async Task<DriverState> GetDriverStateByNameAsync(string name, CancellationToken cancellationToken = default)
	{
		return await context.DriverStates.AsNoTracking().FirstOrDefaultAsync(state => state.Name == name, cancellationToken);
	}

	public async Task<List<Driver>> GetDriversAsync(CancellationToken cancellationToken = default)
	{
		return await context.Drivers.ToListAsync(cancellationToken);
	}

	public async Task<Driver> GetDriverByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Drivers.FirstOrDefaultAsync(driver => driver.Id == id, cancellationToken);
	}

	public async Task AddWorkTaskAsync(WorkTask task, CancellationToken cancellationToken = default)
	{
		await context.Tasks.AddAsync(task);
		await context.SaveChangesAsync(cancellationToken);
	}

	public async Task<List<WorkTask>> GetTasksAsync(CancellationToken cancellationToken = default)
	{
		return await context.Tasks.ToListAsync();
	}

	public async Task<WorkTask> GetTaskByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Tasks.FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
	}

	public async Task DeleteTaskAsync(WorkTask task, CancellationToken cancellationToken = default)
	{
		context.Tasks.Remove(task);
		await context.SaveChangesAsync(cancellationToken);
	}

	public async Task<List<TaskType>> GetTaskTypesAsync(CancellationToken cancellationToken = default)
	{
		return await context.TaskTypes.AsNoTracking().ToListAsync();
	}

	public async Task<TaskType> GetTaskTypeById(int id, CancellationToken cancellationToken = default)
	{
		return await context.TaskTypes.AsNoTracking().FirstOrDefaultAsync(taskType => taskType.Id == id);
	}
}
