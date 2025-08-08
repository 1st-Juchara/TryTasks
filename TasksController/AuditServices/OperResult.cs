using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditServices;

public class OperResult
{
	public bool IsSuccess { get; }
	public string Error { get; }

	protected OperResult(bool isSuccess, string error)
	{
		IsSuccess = isSuccess;
		Error = error;
	}

	public static OperResult Ok() => new OperResult(true, null);
	public static OperResult Fail(string error) => new OperResult(false, error);
}
