using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using Newtonsoft.Json;
using PsFinancial.SDK_45;
using PsFinancial.SDK_45.Models;

namespace psODCIntegrador;

public class ConfigIntegrador
{
	private bool _security = true;

	public string Document { get; set; }

	public List<TokenAPI> Tokens { get; set; } = new List<TokenAPI>();


	public DateTime? DateFinancialSendOrt { get; set; }

	public DateTime? DateFinancialSendClinic { get; set; }

	public DateTime? DateFinancialSendContract { get; set; }

	public DateTime? DateFinancialReceiveOrt { get; set; }

	public DateTime? DateFinancialReceiveClinic { get; set; }

	public DateTime? DateFinancialReceiveContrato { get; set; }

	public DateTime? DateFinancialSendDelete { get; set; }

	public DateTime? DateScheduleSend { get; set; }

	public int? ScheduleSend { get; set; }

	public string DataBases { get; set; }

	public string DeviceId { get; set; }

	public DateTime? DateProductValidity { get; set; }

	public string ActionOrt { get; set; }

	public string ActionClinic { get; set; }

	public string ActionContract { get; set; }

	public string ActionSchedule { get; set; }

	public string Reset { get; set; }

	private string pasta_sys { get; set; }

	public ConfigIntegrador()
	{
	}

	public ConfigIntegrador(string pasta_sistema, string CNPJ = null, bool GerarToken = true, StreamWriter wr = null, Login user = null)
	{
		if (wr != null)
		{
			wr.WriteLine("Configurador");
			wr.Flush();
		}
		try
		{
			pasta_sys = pasta_sistema;
			if (!GerarToken && !File.Exists(Path.Combine(pasta_sistema + "\\psIntegrador.dizz")))
			{
				return;
			}
			if (wr != null)
			{
			}
			if (!File.Exists(Path.Combine(pasta_sistema + "\\psIntegrador.dizz")) && File.Exists(Path.Combine(pasta_sistema + "\\psIntegrador.pss")))
			{
				try
				{
					string param = File.ReadAllText(Path.Combine(pasta_sistema + "\\psIntegrador.pss"));
					SqliteHelper sqliteHelper = new SqliteHelper(pasta_sistema + "\\psIntegrador.dizz");
					sqliteHelper.CriarBancoSQLite();
					sqliteHelper.CriarTabelaParam();
					sqliteHelper.Add(1, param);
					sqliteHelper = null;
				}
				catch (Exception ex)
				{
					if (wr != null)
					{
						wr.WriteLine("SQLite -> " + ex.ToString());
						wr.Flush();
					}
				}
			}
			if (!File.Exists(Path.Combine(pasta_sistema + "\\psIntegrador.dizz")))
			{
				if (CNPJ == null)
				{
					return;
				}
				if (wr != null)
				{
				}
				AuthService authService = new AuthService(HostOdc.HostIdentity);
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				if (user == null)
				{
					user = new Login();
					user.User = "8a76df04-71c9-11ec-8d5b-00ff654bd37a";
					user.Password = "fa89ae964292eaee9fd8a94f98f974836678116b";
					user.Document = CNPJ;
					user.Token = "6001f3ec-71c8-11ec-8d5b-00ff654bd37a";
				}
				ApiResponse<AuthResponse> apiResponse = authService.Auth(new AuthtRequest
				{
					Document = user.Document,
					GrantType = AuthGrantType.Password,
					Scope = "Synchronizer",
					Login = user.User,
					Password = user.Password,
					Token = user.Token
				});
				if (!apiResponse.Success)
				{
					return;
				}
				ApiResponse<AuthResponse> apiResponse2 = authService.Auth(new AuthtRequest
				{
					GrantType = AuthGrantType.AuthorizationToken,
					Scope = "Synchronizer",
					Token = apiResponse.Result.AuthorizationToken
				});
				if (!apiResponse2.Success)
				{
					return;
				}
				Document = CNPJ;
				Tokens.Add(new TokenAPI
				{
					ApiName = "AuthorizationToken",
					Token = apiResponse.Result.AuthorizationToken,
					ExpiredAt = null
				});
				Tokens.Add(new TokenAPI
				{
					ApiName = "Master",
					Token = apiResponse2.Result.AccessToken,
					ExpiredAt = apiResponse.Result.AccessTokenExpires
				});
				DeviceId = apiResponse2.Result.DeviceId;
				DateFinancialSendClinic = null;
				DateFinancialSendContract = null;
				DateFinancialSendOrt = null;
				DateFinancialReceiveClinic = null;
				DateFinancialReceiveContrato = null;
				DateFinancialReceiveOrt = null;
				DateFinancialSendDelete = null;
				DateScheduleSend = null;
				ScheduleSend = null;
				DateProductValidity = null;
				ActionOrt = "";
				ActionClinic = "";
				ActionContract = "";
				ActionSchedule = "";
				JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
				JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(apiResponse2.Result.AccessToken);
				Claim claim = jwtSecurityToken.Claims.FirstOrDefault((Claim a) => a.Type == "dataBases");
				if (claim != null)
				{
					DataBases = claim.Value;
				}
				string text = JsonConvert.SerializeObject(this);
				CryptoHelper cryptoHelper = new CryptoHelper(new byte[32]
				{
					122, 67, 32, 117, 195, 93, 243, 177, 122, 179,
					143, 48, 4, 85, 96, 239, 182, 187, 142, 253,
					247, 204, 57, 149, 48, 139, 51, 111, 134, 178,
					103, 28
				}, new byte[16]
				{
					1, 250, 187, 75, 100, 21, 152, 226, 173, 34,
					107, 203, 212, 235, 193, 106
				});
				if (_security)
				{
					text = cryptoHelper.EncryptRijndael(text);
				}
				SqliteHelper sqliteHelper2 = new SqliteHelper(pasta_sistema + "\\psIntegrador.dizz");
				sqliteHelper2.CriarBancoSQLite();
				sqliteHelper2.CriarTabelaParam();
				sqliteHelper2.Add(1, text);
				sqliteHelper2 = null;
				using StreamWriter streamWriter = new StreamWriter(pasta_sistema + "\\psIntegrador.pss", append: false, Encoding.UTF8);
				streamWriter.Write(text);
				streamWriter.Flush();
				streamWriter.Close();
				return;
			}
			SqliteHelper sqliteHelper3 = new SqliteHelper(pasta_sistema + "\\psIntegrador.dizz");
			string text2 = sqliteHelper3.GetParam(1);
			sqliteHelper3 = null;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = File.ReadAllText(Path.Combine(pasta_sistema + "\\psIntegrador.pss"));
			}
			if (_security)
			{
				try
				{
					CryptoHelper cryptoHelper2 = new CryptoHelper(new byte[32]
					{
						122, 67, 32, 117, 195, 93, 243, 177, 122, 179,
						143, 48, 4, 85, 96, 239, 182, 187, 142, 253,
						247, 204, 57, 149, 48, 139, 51, 111, 134, 178,
						103, 28
					}, new byte[16]
					{
						1, 250, 187, 75, 100, 21, 152, 226, 173, 34,
						107, 203, 212, 235, 193, 106
					});
					text2 = cryptoHelper2.DecryptRijndael(text2);
				}
				catch
				{
				}
			}
			ConfigIntegrador configIntegrador = JsonConvert.DeserializeObject<ConfigIntegrador>(text2);
			Document = configIntegrador.Document;
			Tokens = configIntegrador.Tokens;
			DeviceId = configIntegrador.DeviceId;
			DateFinancialSendClinic = configIntegrador.DateFinancialSendClinic;
			DateFinancialSendContract = configIntegrador.DateFinancialSendContract;
			DateFinancialSendOrt = configIntegrador.DateFinancialSendOrt;
			DateFinancialReceiveClinic = configIntegrador.DateFinancialReceiveClinic;
			DateFinancialReceiveContrato = configIntegrador.DateFinancialReceiveContrato;
			DateFinancialReceiveOrt = configIntegrador.DateFinancialReceiveOrt;
			DateFinancialSendDelete = configIntegrador.DateFinancialSendDelete;
			DateScheduleSend = configIntegrador.DateScheduleSend;
			ScheduleSend = configIntegrador.ScheduleSend;
			DateProductValidity = configIntegrador.DateProductValidity;
			DataBases = configIntegrador.DataBases;
			ActionOrt = ((configIntegrador.ActionOrt == null) ? "" : configIntegrador.ActionOrt.ToLower());
			ActionClinic = ((configIntegrador.ActionClinic == null) ? "" : configIntegrador.ActionClinic.ToLower());
			ActionContract = ((configIntegrador.ActionContract == null) ? "" : configIntegrador.ActionContract.ToLower());
			ActionSchedule = ((configIntegrador.ActionSchedule == null) ? "" : configIntegrador.ActionSchedule.ToLower());
			Reset = configIntegrador.Reset;
			if (ActionOrt == "reset")
			{
				ActionOrt = "";
				DateFinancialSendOrt = null;
				DateFinancialReceiveOrt = null;
				Save();
			}
			if (ActionClinic == "reset")
			{
				ActionClinic = "";
				DateFinancialSendClinic = null;
				DateFinancialReceiveClinic = null;
				Save();
			}
			if (ActionContract == "reset")
			{
				ActionContract = "";
				DateFinancialSendContract = null;
				DateFinancialReceiveContrato = null;
				Save();
			}
			if (ActionSchedule == "reset")
			{
				ActionSchedule = "";
				DateScheduleSend = null;
				ScheduleSend = null;
				Save();
			}
		}
		catch (Exception ex2)
		{
			if (wr != null)
			{
				wr.WriteLine("Erro: " + ex2.Message.ToString() + " Geral " + ex2.ToString());
				wr.Flush();
			}
			throw new Exception(ex2.Message.ToString() + " Geral " + ex2.ToString());
		}
	}

	public bool Save()
	{
		try
		{
			if (!Directory.Exists(pasta_sys))
			{
				return false;
			}
			string text = JsonConvert.SerializeObject(this);
			if (_security)
			{
				CryptoHelper cryptoHelper = new CryptoHelper(new byte[32]
				{
					122, 67, 32, 117, 195, 93, 243, 177, 122, 179,
					143, 48, 4, 85, 96, 239, 182, 187, 142, 253,
					247, 204, 57, 149, 48, 139, 51, 111, 134, 178,
					103, 28
				}, new byte[16]
				{
					1, 250, 187, 75, 100, 21, 152, 226, 173, 34,
					107, 203, 212, 235, 193, 106
				});
				text = cryptoHelper.EncryptRijndael(text);
				string value = cryptoHelper.DecryptRijndael(text);
				ConfigIntegrador configIntegrador = JsonConvert.DeserializeObject<ConfigIntegrador>(value);
			}
			try
			{
				SqliteHelper sqliteHelper = new SqliteHelper(pasta_sys + "\\psIntegrador.dizz");
				sqliteHelper.Update(1, text);
				sqliteHelper = null;
			}
			catch
			{
			}
			try
			{
				using StreamWriter streamWriter = new StreamWriter(pasta_sys + "\\psIntegrador.pss", append: false);
				streamWriter.Write(text);
				streamWriter.Flush();
				streamWriter.Close();
			}
			catch
			{
			}
			return true;
		}
		catch (Exception ex)
		{
			using (StreamWriter streamWriter2 = new StreamWriter(pasta_sys + "\\psODCError.log", append: true))
			{
				streamWriter2.Write($"{Util.DataHoraAtual()} - {ex.ToString()}");
				streamWriter2.Flush();
				streamWriter2.Close();
			}
			return false;
		}
	}
}
