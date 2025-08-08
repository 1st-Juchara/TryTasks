using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Models.Tasks;

namespace DataAccess.Contracts.Tasks;

public interface ITaskRepository
{
	Task CreateTaskAsync(WorkTask workTask, CancellationToken cancellationToken = default);
	Task<List<WorkTask>> GetDriverTasksAsync(Driver driver, CancellationToken cancellationToken = default);

}
