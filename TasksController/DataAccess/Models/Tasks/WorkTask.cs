using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;
using DataAccess.Models.RoadMap;

namespace DataAccess.Models.Tasks;

public class WorkTask
{
	public long Id { get; set; }
	public Driver Driver { get; set; }
	public int DriverId { get; set; }
	public TaskType Type { get; set; }
	public int TypeId { get; set; }
	public Facility FacilityFrom { get; set; }
	public int FacilityFromId { get; set; }
	public Facility FacilityTo { get; set; }
	public int FacilityToId { get; set; }

}
