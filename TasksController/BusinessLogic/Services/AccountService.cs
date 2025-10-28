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
using DataAccess.Models.Drivers;
namespace BusinessLogic.Services;

public class AccountService(
	AccountRepository accountRepository,
	JwtService jwtService,
	DriverTasksRepository driverTasksRepository,
	RoadMapRepository roadMapRepository)
{
	public async Task<OperResult> Register(int roleId, string userName, string password)
	{
		var userRoles = accountRepository.GetRolesAsync().Result;
		var accounts = accountRepository.GetAccountsAsync().Result;

		if (accounts.Any(account => account.UserName == userName))
			return OperResult.Fail("Имя пользователя уже используется");
		if (!userRoles.Any(role => role.Id == roleId))
			return OperResult.Fail("Нет такой роли");
		if (userName.Length < 4 || password.Length < 4)
			return OperResult.Fail("Длины имени и пароля должны быть более 3-х символов");
		var account = new Account {
			UserName = userName,
			RoleId = roleId
		};
		var passHash = new PasswordHasher<Account>().HashPassword(account, password);
		account.PasswordHash = passHash;
		await accountRepository.Add(account);

		if (roleId == userRoles.First(role => role.Name == "Driver").Id) {
			return await CreateDriverFromAccount(userName);
		}

		return OperResult.Ok();

	}

	public async Task<OperResult> CreateDriverFromAccount(string userName)
	{
		var accounts = accountRepository.GetAccountsAsync().Result;
		var states = driverTasksRepository.GetDriverStatesAsync().Result;
		var facilities = roadMapRepository.GetFacilitiesAsync().Result;
		var garage = facilities.FirstOrDefault(fcl => fcl.Name == "Гараж");
		if (garage is null)
			return OperResult.Fail("Гараж не обнаружен в БД");

		var account = accounts.Where(account => account.UserName == userName).First();
		var state = states.FirstOrDefault(state => state.Name == "Отсутствует");

		var driver = new Driver {
			AccountId = account.Id,
			StateId = state.Id, 
			CrossroadId = garage.CrossroadId
		};

		await driverTasksRepository.AddDriverAsync(driver);
		return OperResult.Ok();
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
