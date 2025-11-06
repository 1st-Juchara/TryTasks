using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DataAccess.Models.RoadMap;
using DataAccess.Models.Tasks;

namespace DataAccess.Models.Drivers;

public class DriverStatistic
{
	public int Id { get; set; }
	public int DriverId { get; set; }
	public int TotalWorkTasksCompleted { get; set; }
	public int TotalWorkTasksRuined { get; set; }
	public int TotalShifts {  get; set; }

	[JsonIgnore]
	public Driver Driver { get; set; }
}
