using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Tasks;

namespace DataAccess.Models.RoadMap;

public class Facility
{
	public int Id { get; set; }
	public string Name { get; set; }
	public Crossroad Crossroad { get; set; }
	public int CrossroadId { get; set; }
	public string Description { get; set; }

	public ICollection<WorkTask> WorkTasksFrom { get; set; }
	public ICollection<WorkTask> WorkTasksTo { get; set; }
	[NotMapped]
	public IEnumerable<WorkTask> AllRoads =>
		(WorkTasksFrom ?? Enumerable.Empty<WorkTask>())
		.Concat(WorkTasksTo ?? Enumerable.Empty<WorkTask>());

}
