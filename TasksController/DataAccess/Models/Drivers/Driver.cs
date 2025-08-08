using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Auth;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;

namespace DataAccess.Models.Drivers;

public class Driver
{
	public int Id { get; set; }
	public Account Account { get; set; }
	public int AccountId { get; set; }
	public DriverState State { get; set; }
	public int StateId { get; set; }
	public Crossroad Crossroad { get; set; }
	public int CrossroadId { get; set; }

	public ICollection<WorkTask> WorkTasks { get; set; }

}
