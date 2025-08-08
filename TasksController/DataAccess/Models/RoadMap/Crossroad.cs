using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Models.Tasks;

namespace DataAccess.Models.RoadMap;

public class Crossroad
{
	public int Id { get; set; }
	public string Coords { get; set; }

	public ICollection<Driver> Drivers { get; set; }
	public ICollection<Facility> Facilities { get; set; }
	public ICollection<WorkTask> WorkTasks { get; set; }
	public ICollection<Road> RoadsAsA { get; set; }
	public ICollection<Road> RoadsAsB { get; set; }
	[NotMapped]
	public IEnumerable<Road> AllRoads =>
		(RoadsAsA ?? Enumerable.Empty<Road>())
		.Concat(RoadsAsB ?? Enumerable.Empty<Road>());
}
