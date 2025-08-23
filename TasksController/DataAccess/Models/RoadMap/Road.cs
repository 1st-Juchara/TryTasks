using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.RoadMap;

public class Road
{
	public int Id { get; set; }
	public Crossroad CrossroadA { get; set; }
	public int CrossroadAId { get; set; }
	public Crossroad CrossroadB { get; set; }
	public int CrossroadBId { get; set; }
	public int Length {  get; set; }
}
