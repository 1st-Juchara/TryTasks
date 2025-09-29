using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataAccess.Models.Tasks;

public class TaskType
{
	public int Id { get; set; }
	public string Name { get; set; }
	[JsonIgnore]
	public ICollection<WorkTask> WorkTasks { get; set; }
}
