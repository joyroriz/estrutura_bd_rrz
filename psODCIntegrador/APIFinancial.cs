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

public static class APIFinancial
{
	public static bool Token(ConfigIntegrador configIntegrador, bool force = false, StreamWriter wr = null)
	{
		try
		{
			TokenAPI tokenAPI = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial");
			if (tokenAPI != null && string.IsNullOrEmpty(tokenAPI.AccountId))
			{
				force = true;
			}
			if (tokenAPI == null || tokenAPI.ExpiredAt < Util.DataHoraAtual() || force)
			{
				if (wr != null)
				{
					wr.WriteLine("Tentativa de Tokem sem force");
					wr.Flush();
				}
				ValidaTokenMaster(configIntegrador, force: false, wr);
				AuthService authService = new AuthService(HostOdc.HostIdentity, "1", configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Master").Token);
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				ApiResponse<AuthJwtResponse> apiResponse = authService.AuthJwt(new AuthtRequest(), AudienceType.Financial);
				if (apiResponse.Status == 401)
				{
					if (wr != null)
					{
						wr.WriteLine("Tentativa de Tokem com force");
						wr.Flush();
					}
					ValidaTokenMaster(configIntegrador, force: true, wr);
					apiResponse = authService.AuthJwt(new AuthtRequest(), AudienceType.Financial);
				}
				if (wr != null)
				{
					string text = "";
					if (apiResponse.Errors != null)
					{
						text = string.Join(" - ", apiResponse.Errors);
					}
					wr.WriteLine("Resposta: " + apiResponse.Success + " - " + apiResponse.Status + " - " + text + " - " + apiResponse.ResponseRaw + " - " + apiResponse.Description);
					wr.Flush();
				}
				if (apiResponse.Success)
				{
					TokenAPI tokenAPI2 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial");
					if (tokenAPI2 == null)
					{
						configIntegrador.Tokens.Add(new TokenAPI
						{
							ApiName = "Financial",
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
					AccountService accountService = new AccountService(HostOdc.HostFinanceiro, "1", configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
					ApiResponse<AccountResponse> apiResponse2 = accountService.Create(new AccountRequest
					{
						AccountId = "",
						Document = configIntegrador.Document,
						Name = "",
						ReferenceId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").ReferenceId
					});
					if (apiResponse2.Success)
					{
						TokenAPI tokenAPI3 = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial");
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

	private static void ValidaTokenMaster(ConfigIntegrador configIntegrador, bool force = false, StreamWriter wr = null)
	{
		TokenAPI tokenAPI = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Master");
		if (!((tokenAPI != null && tokenAPI.ExpiredAt <= Util.DataHoraAtual()) || force))
		{
			return;
		}
		AuthService authService = new AuthService(HostOdc.HostIdentity);
		string token = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "AuthorizationToken").Token;
		if (wr != null)
		{
			wr.WriteLine("Token Master");
			wr.Flush();
		}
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
		if (wr != null)
		{
			wr.WriteLine("Token Fixo");
			wr.Flush();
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
		if (wr != null)
		{
			wr.WriteLine($"Resposta Token Fixo:{apiResponse2.Success} - {apiResponse2.Status} ");
			wr.Flush();
		}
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

	public static async Task<bool> SyncSend(ConfigIntegrador configIntegrador, List<ReceivableRequest> receivableRequests, bool? bClinic = null, StreamWriter wr = null)
	{
		try
		{
			bool result = true;
			int tentativa = 0;
			int ini = 0;
			int Qtd = 1000;
			ReceivableService sdk = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			while (true)
			{
				List<ReceivableRequest> rec = receivableRequests.Skip(ini).Take(Qtd).ToList();
				if (rec == null || rec.Count() == 0)
				{
					break;
				}
				ApiResponse<List<ReceivableResponse>> bills = await sdk.Sync(configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId, rec);
				if (bills.Status == 401)
				{
					Token(configIntegrador, force: true);
					sdk = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
					tentativa++;
					if (tentativa == 4)
					{
						result = false;
						break;
					}
				}
				else
				{
					if (bills.Status < 200 || bills.Status > 299)
					{
						try
						{
							wr.WriteLine(Util.DataHoraAtual().ToString() + " - Erro ao enviar dados - Receber - " + ini + ":" + Qtd + " - " + ((!bClinic.HasValue) ? "Orto" : ((bClinic == true) ? "Clinico" : "Contrato")) + " - Status: " + bills.Status + " - " + bills.Description);
							wr.Flush();
						}
						catch
						{
						}
						result = false;
						break;
					}
					wr.WriteLine(Util.DataHoraAtual().ToString() + " - Receber - " + ini + ":" + Qtd + " - OK");
					wr.Flush();
					ini += Qtd;
					(from it in rec
						join rs in bills.Result on it.Document equals rs.Document into rsG
						from rs in rsG.DefaultIfEmpty()
						where rs == null || rs.Status == BillStatus.Canceled
						select it).ToList();
					try
					{
						if (!bClinic.HasValue)
						{
							configIntegrador.DateFinancialSendOrt = rec.OrderByDescending((ReceivableRequest a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							configIntegrador.Save();
							string ac3 = SyncControlGet(configIntegrador, "Ortodontia Receber").Result;
							if (ac3 == "stop")
							{
								configIntegrador.ActionOrt = ac3;
								configIntegrador.Save();
								return false;
							}
						}
						else if (bClinic == true)
						{
							configIntegrador.DateFinancialSendClinic = rec.OrderByDescending((ReceivableRequest a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							configIntegrador.Save();
							string ac2 = SyncControlGet(configIntegrador, "Clinico Receber").Result;
							if (ac2 == "stop")
							{
								configIntegrador.ActionClinic = ac2;
								configIntegrador.Save();
								return false;
							}
						}
						else
						{
							configIntegrador.DateFinancialSendContract = rec.OrderByDescending((ReceivableRequest a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							configIntegrador.Save();
							string ac = SyncControlGet(configIntegrador, "Contrato Receber").Result;
							if (ac == "stop")
							{
								configIntegrador.ActionContract = ac;
								configIntegrador.Save();
								return false;
							}
						}
					}
					catch
					{
					}
				}
				if (rec.Count() == Qtd)
				{
					Random randNum = new Random();
					int temp = randNum.Next(15000, 30000);
					Thread.Sleep(temp);
				}
			}
			return result;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool SyncSendReceived(ConfigIntegrador configIntegrador, List<SyncInstallmentEntryRequestItem> receivableRequests, bool? bClinic = null, StreamWriter wr = null)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			int num3 = 1000;
			ReceivableService receivableService = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			bool flag = true;
			while (true)
			{
				List<SyncInstallmentEntryRequestItem> list = receivableRequests.Skip(num2).Take(num3).ToList();
				if (list == null || list.Count() == 0)
				{
					break;
				}
				SyncInstallmentEntryRequest request = new SyncInstallmentEntryRequest
				{
					AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId,
					Items = list
				};
				ApiResponse<List<SyncInsallmentEntryResponse>> apiResponse = receivableService.SyncIntallmentEntriesSynchronous(request);
				if (apiResponse.Status == 401)
				{
					Token(configIntegrador, force: true);
					receivableService = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
					num++;
					if (num == 4)
					{
						return false;
					}
				}
				else
				{
					if (apiResponse.Status < 200 || apiResponse.Status > 299)
					{
						try
						{
							wr.WriteLine(Util.DataHoraAtual().ToString() + " - Erro ao enviar dados - Recebido - " + num2 + ":" + num3 + " - " + ((!bClinic.HasValue) ? "Orto" : ((bClinic == true) ? "Clinico" : "Contrato")) + " - Status: " + apiResponse.Status);
							wr.Flush();
						}
						catch
						{
						}
						return false;
					}
					wr.WriteLine(Util.DataHoraAtual().ToString() + " - Recebido - " + num2 + ":" + num3 + " - OK");
					wr.Flush();
					num2 += num3;
					List<SyncInstallmentEntryRequestItem> list2 = (from it in list
						join rs in apiResponse.Result on it.Document equals rs.Document into rsG
						from rs in rsG.DefaultIfEmpty()
						where rs == null || rs.BillId == Guid.Empty || !rs.Success
						select it).ToList();
					try
					{
						if (!bClinic.HasValue)
						{
							configIntegrador.DateFinancialReceiveOrt = list.OrderByDescending((SyncInstallmentEntryRequestItem a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							configIntegrador.Save();
							string result = SyncControlGet(configIntegrador, "Ortodontia Receber").Result;
							if (result == "stop")
							{
								configIntegrador.ActionOrt = result;
								configIntegrador.Save();
								return false;
							}
						}
						else if (bClinic == true)
						{
							configIntegrador.DateFinancialReceiveClinic = list.OrderByDescending((SyncInstallmentEntryRequestItem a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							string result2 = SyncControlGet(configIntegrador, "Clinico Receber").Result;
							if (result2 == "stop")
							{
								configIntegrador.ActionClinic = result2;
								configIntegrador.Save();
								return false;
							}
						}
						else
						{
							configIntegrador.DateFinancialReceiveContrato = list.OrderByDescending((SyncInstallmentEntryRequestItem a) => a.ClinicDateModification).FirstOrDefault().ClinicDateModification;
							string result3 = SyncControlGet(configIntegrador, "Contrato Receber").Result;
							if (result3 == "stop")
							{
								configIntegrador.ActionContract = result3;
								configIntegrador.Save();
								return false;
							}
						}
						configIntegrador.Save();
					}
					catch
					{
					}
				}
				if (list.Count() == num3)
				{
					Random random = new Random();
					int millisecondsTimeout = random.Next(15000, 30000);
					Thread.Sleep(millisecondsTimeout);
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static async Task<List<SyncInsallmentEntryResponse>> SyncReceive(ConfigIntegrador configIntegrador, DateTime? DateReceive, StreamWriter wr = null)
	{
		try
		{
			if (!DateReceive.HasValue)
			{
				DateReceive = Convert.ToDateTime("01/01/2000");
			}
			ReceivableService sdk = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			ApiResponse<List<SyncInsallmentEntryResponse>> entriesToSync = sdk.GetSyncInstallmentEntriesListSynchronous(configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId, DateReceive.Value);
			string erro2 = "";
			if (entriesToSync.Errors != null)
			{
				erro2 = string.Join(" - ", entriesToSync.Errors);
			}
			wr.WriteLine(Util.DataHoraAtual().ToString() + " - Resposta - Recebido - " + entriesToSync.Status + " - " + erro2);
			wr.Flush();
			if (entriesToSync.Status == 401)
			{
				Token(configIntegrador, force: true, wr);
				sdk = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
				entriesToSync = sdk.GetSyncInstallmentEntriesListSynchronous(configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId, DateReceive.Value);
				erro2 = "";
				if (entriesToSync.Errors != null)
				{
					erro2 = string.Join(" - ", entriesToSync.Errors);
				}
				wr.WriteLine(Util.DataHoraAtual().ToString() + " - Resposta - Recebido - " + entriesToSync.Status + " - " + erro2);
				wr.Flush();
			}
			if (entriesToSync.Success)
			{
				return entriesToSync.Result;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static async Task<bool> SyncReceiveConfirmed(ConfigIntegrador configIntegrador, List<recebidobaixa> baixar)
	{
		try
		{
			ReceivableService sdk2 = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			ChangeEntrySyncStatusRequest request = new ChangeEntrySyncStatusRequest
			{
				AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId,
				Items = (from a in baixar
					where a.Confirmed
					select new EntrySyncStatusDTO
					{
						EntryId = a.EntryId,
						SyncStatus = EntrySyncStatus.Completed
					}).ToList()
			};
			ApiResponse<object> result = await sdk2.ChangeEntrySyncStatus(request);
			if (result.Status == 401)
			{
				Token(configIntegrador, force: true);
				sdk2 = new ReceivableService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
				result = await sdk2.ChangeEntrySyncStatus(request);
			}
			if (result.Status != 200)
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static async Task<string> SyncControl(ConfigIntegrador configIntegrador, string description, int totalRows)
	{
		try
		{
			SyncControlService sdk2 = new SyncControlService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			SyncControlRequest request = new SyncControlRequest
			{
				AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId,
				Description = description,
				TotalRows = totalRows
			};
			ApiResponse<SyncControlResponse> result = sdk2.Create(request);
			if (result.Status == 401)
			{
				Token(configIntegrador, force: true);
				sdk2 = new SyncControlService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
				result = sdk2.Create(request);
			}
			if (result.Status != 200)
			{
				return null;
			}
			return result.Result.Action;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static async Task<string> SyncControlGet(ConfigIntegrador configIntegrador, string description)
	{
		try
		{
			SyncControlService sdk = new SyncControlService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
			ApiResponse<SyncControlResponse> result = sdk.Get(configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId, description);
			if (result.Status == 401)
			{
				Token(configIntegrador, force: true);
				sdk = new SyncControlService(HostOdc.HostFinanceiro, configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").Token);
				result = sdk.Get(configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId, description);
			}
			if (result.Status != 200)
			{
				return null;
			}
			return result.Result.Action;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
