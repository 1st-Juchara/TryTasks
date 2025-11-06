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

	public async Task Add(Account account, CancellationToken cancellationToken = default)
	{
		//if (!await context.Roles.AnyAsync(role => role.Id == account.RoleId, cancellationToken))
		//	return OperResult.Fail("Не найдена роль в БД");
		await context.Accounts.AddAsync(account, cancellationToken);
		
		//if (account.RoleId == context.Roles.AnyAsync(role => role.Name == "Driver")) 

		// Применяем изменения на БД
		await context.SaveChangesAsync(cancellationToken);
	}

	public async Task<Account?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
	{
		return await context.Accounts.FirstOrDefaultAsync(x => x.UserName == userName, cancellationToken);
	}

	public async Task<List<Role>> GetRolesAsync(CancellationToken cancellationToken = default)
	{
		return await context.Roles.ToListAsync(cancellationToken);
	}

	public async Task<Role?> GetRoleByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Roles.AsNoTracking().FirstOrDefaultAsync(role => role.Id == id, cancellationToken);
	}

	public async Task<List<Account>> GetAccountsAsync(CancellationToken cancellationToken = default)
	{
		return await context.Accounts.ToListAsync(cancellationToken);
	}

	public async Task<Account?> GetAccountByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Accounts.AsNoTracking().FirstOrDefaultAsync(account => account.Id == id, cancellationToken);
	}
}
