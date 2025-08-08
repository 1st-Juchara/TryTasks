using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Drivers;

namespace DataAccess.Models.Auth;

public class Account
{
	public int Id { get; set; }
	public Role Role { get; set; }
	public int RoleId { get; set; }
	public string UserName { get; set; }
	public string PasswordHash { get; set; }
	public ICollection<Driver> Drivers { get; set; }
}
