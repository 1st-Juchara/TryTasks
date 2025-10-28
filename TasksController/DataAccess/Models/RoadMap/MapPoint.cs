using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.RoadMap;

public class MapPoint
{
	public int CrossroadId { get; set; }
	public int FacilityId {  get; set; }
	public string Name { get; set; }
	public string Coords { get; set; }
}
