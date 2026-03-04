using System;
using System.Collections.Generic;
using AXONlib.Helpers;
using AXONlib.Models;
using FirebirdSql.Data.FirebirdClient;

namespace AXONlib.Services;

public class DataInput
{
	private readonly bool isDebug;

	private readonly Log log;

	private readonly AppConfigModel appConfigModel;

	private readonly AxonApiSyncAndNotification service;

	public DataInput(AppConfigModel appConfigModel)
	{
		isDebug = bool.Parse(appConfigModel.systemDebug);
		this.appConfigModel = appConfigModel;
		log = new Log();
		service = new AxonApiSyncAndNotification(this.appConfigModel);
	}

	public void GetQueries(List<AxonIntegration> integrationModelList)
	{
		string debugText = "[DEBUG] [GetQueries]";
		AxonPayloadList<InputQuery> payload = service.GetSyncByCNPJ(appConfigModel.systemCnpj);
		if (isDebug)
		{
			log.RecordLog($"{debugText} Count: {payload.data.Count}");
		}
		if (payload.data != null && payload.data.Count > 0)
		{
			ProcessQueries(integrationModelList, payload.data);
		}
	}

	public void ProcessQueries(List<AxonIntegration> integrationModelList, List<InputQuery> inputQueries)
	{
		Connection conn = null;
		FbCommand cmd = null;
		try
		{
			List<AxonIntegration> connModelList = integrationModelList.FindAll((AxonIntegration el) => el.integracao_id == 1 || el.integracao_id == 3);
			for (int i = 0; i < connModelList.Count; i++)
			{
				AxonIntegration el2 = connModelList[i];
				List<InputQuery> queries = inputQueries.FindAll((InputQuery ell) => ell.parametros.endereco == el2.endereco);
				conn = new Connection(el2.host, "", el2.endereco, el2.usuario, el2.senha);
				if (queries == null || queries.Count <= 0)
				{
					continue;
				}
				using FbConnection connection = conn.ToConnectFirebird();
				FbTransaction transaction = connection.BeginTransaction();
				using (cmd = new FbCommand("", connection, transaction))
				{
					List<string> successIds = new List<string>();
					foreach (InputQuery query in queries)
					{
						try
						{
							cmd.CommandText = query.sql_atualizacao;
							cmd.ExecuteNonQuery();
							successIds.Add(query.id);
						}
						catch (Exception ex2)
						{
							log.RecordLog("[ERRO] Não foi possível executar a query $" + query.id + ". Detalhes: $" + ex2.Message);
						}
					}
					AxonPayload<bool> payload = SendSuccess(successIds);
					if (payload != null && payload.data)
					{
						transaction.Commit();
					}
					else
					{
						transaction.Rollback();
					}
					conn.DisconnectFirebird(cmd.Connection);
					FbConnection.ClearAllPools();
				}
			}
		}
		catch (Exception ex)
		{
			if (cmd != null)
			{
				conn.DisconnectFirebird(cmd.Connection);
				FbConnection.ClearAllPools();
			}
			log.RecordLog(ex.ToString());
		}
	}

	public AxonPayload<bool> SendSuccess(List<string> successIds)
	{
		InputQueryIds inputQueryIds = new InputQueryIds
		{
			cnpj = appConfigModel.systemCnpj,
			ids = successIds
		};
		return service.DoneSync(inputQueryIds);
	}
}
