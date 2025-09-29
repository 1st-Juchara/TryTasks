using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Internal;

namespace DataAccess.Models.Drivers;

public class DriverState
{
	public int Id { get; set; }
	public string Name { get; set; }

	[JsonIgnore]
	public ICollection<Driver> Drivers { get; set; }
}
