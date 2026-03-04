using System;
using System.Collections;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Text;

namespace psODCIntegrador;

public class Contexto : DbContext
{
	public DbSet<config> Configs { get; set; }

	public DbSet<empresa> Empresas { get; set; }

	public DbSet<cliente> Clientes { get; set; }

	public DbSet<receberclinica> ReceberClinicas { get; set; }

	public DbSet<recebidoclinica> RecebidosClinicas { get; set; }

	public DbSet<receberortodontia> ReceberOrtodontias { get; set; }

	public DbSet<dentista> Dentistas { get; set; }

	public DbSet<dentistaespecialidade> Dentistasespecialidades { get; set; }

	public DbSet<especialidade> Especialidades { get; set; }

	public DbSet<caixa> Caixas { get; set; }

	public DbSet<produto> Produtos { get; set; }

	public DbSet<agenda> Agendas { get; set; }

	public DbSet<atendimento> Atendimentos { get; set; }

	public DbSet<datamovimento> DataMovimentos { get; set; }

	public DbSet<formapagamento> FormasPagamentos { get; set; }

	public DbSet<contratodependente> ContratosDependentes { get; set; }

	public DbSet<banco> Bancos { get; set; }

	public Contexto(string strConexao)
		: base(strConexao)
	{
	}

	public Contexto(DbConnection DbConexao, bool Desconectar = true)
		: base(DbConexao, Desconectar)
	{
	}

	public DateTime DataServidor()
	{
		if (base.Database.Connection.ConnectionString.Contains("dados.db"))
		{
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), "select datetime('now','localtime') ");
			{
				IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						return Convert.ToDateTime(current.ToString());
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			return DateTime.Now;
		}
		DbRawSqlQuery dbRawSqlQuery2 = base.Database.SqlQuery(typeof(string), "select now()");
		IEnumerator enumerator2 = dbRawSqlQuery2.GetEnumerator();
		try
		{
			if (enumerator2.MoveNext())
			{
				object current2 = enumerator2.Current;
				return Convert.ToDateTime(current2.ToString());
			}
		}
		finally
		{
			IDisposable disposable2 = enumerator2 as IDisposable;
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
		}
		return DateTime.Now;
	}

	public int ExecutaSql(string sql)
	{
		try
		{
			return base.Database.ExecuteSqlCommand(sql);
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message + " SQL: " + sql.ToString());
		}
	}

	public int ExecutaSql(StringBuilder sql)
	{
		try
		{
			return ExecutaSql(sql.ToString());
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message + " SQL: " + sql.ToString());
		}
	}

	public bool ExisteIndice(string nome_indice)
	{
		try
		{
			string sql = "SELECT RDB$INDEX_NAME FROM RDB$INDICES WHERE RDB$INDICES.RDB$INDEX_NAME='" + nome_indice + "'";
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), sql);
			IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					object current = enumerator.Current;
					current.ToString();
					return true;
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool ExisteTabela(string nome_tabela)
	{
		try
		{
			string sql = "SELECT count(1) FROM " + nome_tabela + " LIMIT 0,1 ";
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), sql);
			IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					object current = enumerator.Current;
					current.ToString();
					return true;
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool ExisteCampo(string nome_tabela, string nome_campo, string connex = null)
	{
		if (connex != null)
		{
			try
			{
				string sql = "SELECT FIRST 1 SKIP 1 " + nome_campo + " FROM " + nome_tabela;
				Contexto contexto = new Contexto(connex);
				DbRawSqlQuery dbRawSqlQuery = contexto.Database.SqlQuery(typeof(string), sql);
				IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						return true;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		try
		{
			string sql2 = "SELECT " + nome_campo + " FROM " + nome_tabela + " LIMIT 0,1 ";
			DbRawSqlQuery dbRawSqlQuery2 = base.Database.SqlQuery(typeof(string), sql2);
			IEnumerator enumerator2 = dbRawSqlQuery2.GetEnumerator();
			try
			{
				if (enumerator2.MoveNext())
				{
					object current2 = enumerator2.Current;
					return true;
				}
			}
			finally
			{
				IDisposable disposable2 = enumerator2 as IDisposable;
				if (disposable2 != null)
				{
					disposable2.Dispose();
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public string SQLPiece(string sql)
	{
		try
		{
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), sql);
			IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					object current = enumerator.Current;
					return current.ToString();
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	public string TipoCampo(string nome_tabela, string nome_campo)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			stringBuilder.Append("SELECT data_type                     ");
			stringBuilder.Append("  FROM information_schema.COLUMNS cl");
			stringBuilder.Append(" WHERE cl.table_schema = '" + base.Database.Connection.Database + "' ");
			stringBuilder.Append("   AND cl.table_name   = '" + nome_tabela + "'      ");
			stringBuilder.Append("   AND cl.column_name  = '" + nome_campo + "'       ");
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), stringBuilder.ToString());
			IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					object current = enumerator.Current;
					return current.ToString();
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	public string TipoCampo2(string nome_tabela, string nome_campo)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			stringBuilder.Append("SELECT concat(column_type,' ',extra, ' ', if(is_nullable='no','NOT NULL',''))       ");
			stringBuilder.Append("  FROM information_schema.COLUMNS cl");
			stringBuilder.Append(" WHERE cl.table_schema = '" + base.Database.Connection.Database + "' ");
			stringBuilder.Append("   AND cl.table_name   = '" + nome_tabela + "'      ");
			stringBuilder.Append("   AND cl.column_name  = '" + nome_campo + "'       ");
			DbRawSqlQuery dbRawSqlQuery = base.Database.SqlQuery(typeof(string), stringBuilder.ToString());
			IEnumerator enumerator = dbRawSqlQuery.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					object current = enumerator.Current;
					return current.ToString();
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return "";
		}
		catch (Exception)
		{
			return "";
		}
	}
}
