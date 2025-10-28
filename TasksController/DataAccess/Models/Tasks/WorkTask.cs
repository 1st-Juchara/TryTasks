using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Models.RoadMap;

namespace DataAccess.Models.Tasks;

public class WorkTask
{
	public long Id { get; set; }
	public int DriverId { get; set; }
	public int TypeId { get; set; }
	public int FacilityFromId { get; set; }
	public int FacilityToId { get; set; }
	//public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // NEW
	//public DateTime DeadlineDate { get; set; } // NEW
	//public bool IsCompletedSuccessfully { get; set; } // NEW

	[JsonIgnore]
	public Driver Driver { get; set; }
	[JsonIgnore]
	public TaskType Type { get; set; }
	[JsonIgnore]
	public Facility FacilityFrom { get; set; }
	[JsonIgnore]
	public Facility FacilityTo { get; set; }
}
