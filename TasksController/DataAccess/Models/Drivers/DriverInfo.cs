using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Drivers;

public class DriverInfo
{
	public int Id { get; set; }
	public int StateId { get; set; }
	public int CrossroadId { get; set; }
	public int TotalWorkTasksCompleted { get; set; }
	public int TotalWorkTasksRuined { get; set; }
	public int TotalShifts { get; set; }
}
