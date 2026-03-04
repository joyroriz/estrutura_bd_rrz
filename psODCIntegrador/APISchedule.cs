using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using PsFinancial.SDK_45;
using PsFinancial.SDK_45.Models;

namespace psODCIntegrador;

public static class APISchedule
{
	public static bool Token(ConfigIntegrador configIntegrador, bool force = false)
	{
		try
		{
			TokenAPI tokenAPI = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule");
			if (tokenAPI != null && string.IsNullOrEmpty(tokenAPI.AccountId))
			{
				force = true;
			}
			if (tokenAPI == null || tokenAPI.ExpiredAt < Util.DataHoraAtual() || force)
			{
				ValidaTokenMaster(configIntegrador);
				AuthService authService = new AuthService(HostOdc.HostIdentity, "1", configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Master").Token);
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				ApiResponse<AuthJwtResponse> apiResponse = authService.AuthJwt(new AuthtRequest(), AudienceType.Schedule);
				if (apiResponse.Status == 401)
				{
					ValidaTokenMaster(configIntegrador, force: true);
					apiResponse = authService.AuthJwt(new AuthtRequest(), AudienceType.Schedule);
				}
				if (apiResponse.Success)
				{
					TokenAPI tokenAPI2 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule");
					if (tokenAPI2 == null)
					{
						configIntegrador.Tokens.Add(new TokenAPI
						{
							ApiName = "Schedule",
							ReferenceId = apiResponse.Result.ReferenceId,
							Token = apiResponse.Result.AccessToken,
							ExpiredAt = apiResponse.Result.AccessTokenExpires
						});
					}
					else
					{
						tokenAPI2.ReferenceId = apiResponse.Result.ReferenceId;
						tokenAPI2.Token = apiResponse.Result.AccessToken;
						tokenAPI2.ExpiredAt = apiResponse.Result.AccessTokenExpires;
					}
					configIntegrador.Save();
					AccountService accountService = new AccountService(HostOdc.HostSchedule, "1", configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule").Token);
					ApiResponse<AccountResponse> apiResponse2 = accountService.Create(new AccountRequest
					{
						AccountId = "",
						Document = configIntegrador.Document,
						Name = "",
						ReferenceId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule").ReferenceId
					});
					if (apiResponse2.Success)
					{
						TokenAPI tokenAPI3 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule");
						tokenAPI3.AccountId = apiResponse2.Result.Id;
						configIntegrador.Save();
					}
					return true;
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void ValidaTokenMaster(ConfigIntegrador configIntegrador, bool force = false)
	{
		TokenAPI tokenAPI = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Master");
		if (!((tokenAPI != null && tokenAPI.ExpiredAt <= Util.DataHoraAtual()) || force))
		{
			return;
		}
		AuthService authService = new AuthService(HostOdc.HostIdentity);
		ApiResponse<AuthResponse> apiResponse = authService.Auth(new AuthtRequest
		{
			GrantType = AuthGrantType.AuthorizationToken,
			Scope = "Synchronizer",
			Token = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "AuthorizationToken").Token
		});
		if (apiResponse.Success)
		{
			TokenAPI tokenAPI2 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "AuthorizationToken");
			tokenAPI2.Token = apiResponse.Result.AuthorizationToken;
			tokenAPI.Token = apiResponse.Result.AccessToken;
			tokenAPI.ExpiredAt = apiResponse.Result.AccessTokenExpires;
			configIntegrador.Save();
			return;
		}
		AuthService authService2 = new AuthService(HostOdc.HostIdentity);
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		ApiResponse<AuthResponse> apiResponse2 = authService2.Auth(new AuthtRequest
		{
			Document = configIntegrador.Document,
			GrantType = AuthGrantType.Password,
			Scope = "Synchronizer",
			Login = "8a76df04-71c9-11ec-8d5b-00ff654bd37a",
			Password = "fa89ae964292eaee9fd8a94f98f974836678116b",
			Token = "6001f3ec-71c8-11ec-8d5b-00ff654bd37a"
		});
		if (!apiResponse2.Success)
		{
			return;
		}
		ApiResponse<AuthResponse> apiResponse3 = authService2.Auth(new AuthtRequest
		{
			GrantType = AuthGrantType.AuthorizationToken,
			Scope = "Synchronizer",
			Token = apiResponse2.Result.AuthorizationToken
		});
		if (apiResponse3.Success)
		{
			TokenAPI tokenAPI3 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "AuthorizationToken");
			tokenAPI3.Token = apiResponse3.Result.AuthorizationToken;
			tokenAPI.Token = apiResponse3.Result.AccessToken;
			tokenAPI.ExpiredAt = apiResponse3.Result.AccessTokenExpires;
			configIntegrador.DeviceId = apiResponse3.Result.DeviceId;
			configIntegrador.Save();
		}
	}

	public static async Task<bool> SyncSend(ConfigIntegrador configIntegrador, List<ScheduleRequestLocal> schedules, StreamWriter wr = null)
	{
		try
		{
			bool result = true;
			Task.Run(async delegate
			{
				int tentativa = 0;
				int ini = 0;
				int Qtd = 5000;
				ScheduleService sdk = new ScheduleService(HostOdc.HostSchedule, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule").Token);
				ApiResponse<List<ScheduleResponse>> bills;
				while (true)
				{
					List<ScheduleRequestLocal> agen = schedules.Skip(ini).Take(Qtd).ToList();
					if (agen == null || agen.Count() == 0)
					{
						return;
					}
					List<ScheduleRequest> agenSend = agen.Select((ScheduleRequestLocal a) => new ScheduleRequest
					{
						AccountId = a.AccountId,
						PersonId = a.PersonId,
						ReferenceId = a.ReferenceId,
						Responsible = a.Responsible,
						ScheduledDate = a.ScheduledDate
					}).ToList();
					bills = await sdk.Sync(agenSend);
					if (bills.Status == 401)
					{
						Token(configIntegrador, force: true);
						sdk = new ScheduleService(HostOdc.HostSchedule, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule").Token);
						tentativa++;
						if (tentativa == 4)
						{
							result = false;
							return;
						}
					}
					else
					{
						if (bills.Status < 200 || bills.Status > 299)
						{
							break;
						}
						ini += Qtd;
						try
						{
							int id = 0;
							try
							{
								id = Convert.ToInt32(agen.OrderByDescending((ScheduleRequestLocal a) => a.ClinicDateModification).FirstOrDefault().ReferenceId.Split('_')[0]);
							}
							catch
							{
							}
							if (id > 0)
							{
								configIntegrador.ScheduleSend = id;
							}
							configIntegrador.DateScheduleSend = agen.OrderByDescending((ScheduleRequestLocal a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							configIntegrador.Save();
							string ac = APIFinancial.SyncControlGet(configIntegrador, "Schedule").Result;
							if (ac == "stop")
							{
								configIntegrador.ActionSchedule = ac;
								configIntegrador.Save();
								result = false;
								return;
							}
						}
						catch
						{
						}
					}
					if (agen.Count() == Qtd)
					{
						Random randNum = new Random();
						int temp = randNum.Next(15000, 30000);
						Thread.Sleep(temp);
					}
				}
				try
				{
					wr.WriteLine(Util.DataHoraAtual().ToString() + " - Erro ao enviar dados - Agenda - " + ini + ":" + Qtd + " - Status: " + bills.Status);
					wr.Flush();
				}
				catch
				{
				}
				result = false;
			}).GetAwaiter().GetResult();
			return result;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
