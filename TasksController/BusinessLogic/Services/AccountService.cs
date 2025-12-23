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
using System.IdentityModel.Tokens.Jwt;
using System.Diagnostics.CodeAnalysis;
namespace BusinessLogic.Services;

public class AccountService(
	AccountRepository accountRepository,
	JwtService jwtService,
	DriverTasksRepository driverTasksRepository,
	RoadMapRepository roadMapRepository)
{



	public async Task<OperResult> Register(int roleId, string userName, string password)
	{
		var userRoles = await accountRepository.GetRolesAsync();
		var adminRole = userRoles.FirstOrDefault(role => role.Name == "Admin");
		var accounts = await accountRepository.GetAccountsAsync();

		if (accounts.Any(account => account.UserName == userName))
			return OperResult.Fail("Имя пользователя уже используется");
		if (!userRoles.Any(role => role.Id == roleId))
			return OperResult.Fail("Нет такой роли");
		if (roleId == adminRole.Id)
			return OperResult.Fail("Нельзя зарегистрировать админа");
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

		DriverStatistic driverStatistic = new DriverStatistic() {
			DriverId = driver.Id,
			TotalWorkTasksCompleted = 0,
			TotalWorkTasksRuined = 0,
			TotalShifts = 0
		};

		await driverTasksRepository.AddDriverStatisticAsync(driverStatistic);

		return OperResult.Ok();
	}

	public async Task<string> Login(string userName, string password)
	{
		var account = await accountRepository.GetByUserNameAsync(userName);
		if (account is null) {
			throw new Exception("Unauthorized");
		}
		var result = new PasswordHasher<Account>().VerifyHashedPassword(account, account.PasswordHash, password);

		if (result == PasswordVerificationResult.Success) {
			return jwtService.GenerateToken(account);
		}
		else {
			throw new Exception("Unauthorized");
		}
	}

	public async Task CheckAccountRole(string jwtText, string role)
	{
		int accountId = JwtService.GetIdFromJwt(jwtText);
		var account = await accountRepository.GetAccountByIdAsync(accountId);
		if (account is null) {
			throw new Exception("This account is not registered");
		}
		var accountRole = await accountRepository.GetRoleByIdAsync(account.RoleId);
		if ((accountRole.Name == "Admin") || (accountRole.Name == role)) { 
			return ;
		}
		else {
			throw new Exception($"Role must be ==Operator== but found =={accountRole.Name}==");
		}
	}

	public async Task<int> GetDriverIdOnJwtText(string jwtText)
	{
		int accountId = JwtService.GetIdFromJwt(jwtText);
		var drivers = await driverTasksRepository.GetDriversAsync();
		var driver = drivers.FirstOrDefault(driver => driver.AccountId == accountId);
		if (driver is not null) {
			return driver.Id;
		}
		else {
			throw new Exception("There is no driver with such Id");
		}
	}
}
