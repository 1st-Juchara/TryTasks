using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditServices;
using DataAccess.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace DataAccess.Repositories;

public class AccountRepository(AppContext context)
{

	public async Task<OperResult> Add(Account account, CancellationToken cancellationToken = default)
	{
		if (!await context.Roles.AnyAsync(role => role.Id == account.RoleId, cancellationToken))
			return OperResult.Fail("Не найдена роль в БД");
		await context.Accounts.AddAsync(account);
		// Применяем изменения на БД
		await context.SaveChangesAsync(cancellationToken);
		return OperResult.Ok();
	}

	public async Task<Account?> GetByUserNameAsync(string userName)
	{
		return await context.Accounts.FirstOrDefaultAsync(x => x.UserName == userName);
	}
}
