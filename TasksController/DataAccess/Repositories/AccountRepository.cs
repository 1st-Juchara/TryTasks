using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class AccountRepository(AppContext context)
{

	public async Task Add(Account account, CancellationToken cancellationToken = default)
	{
		await context.Accounts.AddAsync(account);
		// Применяем изменения на БД
		await context.SaveChangesAsync(cancellationToken);
	}

	public async Task<Account?> GetByUserNameAsync(string userName)
	{
		return await context.Accounts.FirstOrDefaultAsync(x => x.UserName == userName);
	}
}
