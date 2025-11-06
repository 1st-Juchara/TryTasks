using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DataAccess.Models.Auth;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;

namespace DataAccess.Models.Drivers;

public class Driver
{
	public int Id { get; set; }
	public int AccountId { get; set; }
	public int StateId { get; set; }
	public int CrossroadId { get; set; }

	[JsonIgnore]
	public Account Account { get; set; }
	[JsonIgnore]
	public DriverState State { get; set; }
	[JsonIgnore]
	public Crossroad Crossroad { get; set; }
	[JsonIgnore]
	public ICollection<WorkTask> WorkTasks { get; set; }
	[JsonIgnore]
	public DriverStatistic Statistic { get; set; }

}
