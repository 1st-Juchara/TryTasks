using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Auth.Jwt;
using DataAccess.Models.Auth;
using DataAccess.Models;
using DataAccess.Models.Auth;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query.Internal;
using AuditServices;
namespace BusinessLogic.Auth;

public class AccountService(AccountRepository accountRepository, JwtService jwtService)
{
	public async Task<OperResult> Register(int roleId, string userName, string password)
	{

		var account = new Account {
			UserName = userName,
			RoleId = roleId
		};
		var passHash = new PasswordHasher<Account>().HashPassword(account, password);
		account.PasswordHash = passHash;
		return await accountRepository.Add(account);

	}

	public async Task<string> Login(string userName, string password)
	{
		var account = await accountRepository.GetByUserNameAsync(userName);
		var result = new PasswordHasher<Account>().VerifyHashedPassword(account, account.PasswordHash, password);

		if (result == PasswordVerificationResult.Success) {
			return jwtService.GenerateToken(account);
		}
		else {
			throw new Exception("Unauthorized");
		}
	}
}
