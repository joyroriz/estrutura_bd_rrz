using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Amazon.S3.Model;
using PsFinancial.SDK_45;
using PsFinancial.SDK_45.Models;
using psODCIntegrador.webserviceODC;

namespace psODCIntegrador;

public class frmIntegrador : Form
{
	private ConfigIntegrador configIntegrador = new ConfigIntegrador();

	private bool bConexaoChar = true;

	private List<dentista> dents = null;

	private CultureInfo culture = new CultureInfo("pt-BR");

	private bool bPrimeiroCiclo = true;

	private bool bInicio = true;

	private DateTime horabkp = DateTime.Now;

	private DateTime horarioRemoto = DateTime.Now;

	private string idFilial = "";

	private string nova_versao_unisoft = "";

	private string nova_versao_integrador = "";

	private string nova_versao_update = "";

	private string nova_versao_servico = "";

	private string pasta_sistema = Path.GetDirectoryName(Application.ExecutablePath);

	private string aplicativo_unisoft = "Unisoft.exe";

	private string versao_atual_integrador = Assembly.GetExecutingAssembly().GetName().Version.ToString();

	private string aplicativo_update = "psODCUpdate.exe";

	private string aplicativo_servico = "psODCService.exe";

	private string titulo = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + Assembly.GetExecutingAssembly().GetName().Name.ToString() + ".exe");

	private StreamWriter wr;

	private StreamWriter wrVersaoStatus;

	private StreamWriter wrBKP;

	private StreamWriter wrBKPStatus;

	private bool bErro = false;

	private bool bRecebidoUnisoft = false;

	private bool bRecebidoIntegrador = false;

	private bool bRecebidoUpdate = false;

	private bool bRecebidoServico = false;

	private bool bIniciouAtualizacao = false;

	private string nome_servico_sincronizador = "psOdontocompanyService";

	private IContainer components = null;

	private BackgroundWorker backgroundWorker1;

	private System.Windows.Forms.Timer timer2;

	private BackgroundWorker backgroundWorker2;

	private System.Windows.Forms.Timer timer1;

	private Label label1;

	private BackgroundWorker backgroundWorker3;

	private System.Windows.Forms.Timer timer3;

	private System.Windows.Forms.Timer timer4;

	private System.Windows.Forms.Timer timer5;

	private System.Windows.Forms.Timer timer6;

	public frmIntegrador()
	{
		InitializeComponent();
	}

	private void LimparArquivosAntigos()
	{
		try
		{
			if (File.Exists(pasta_sistema + "\\psODCIntegrador.log"))
			{
				File.Delete(pasta_sistema + "\\psODCIntegrador.log");
			}
			Thread.Sleep(1000);
		}
		catch
		{
		}
		try
		{
			string value = "";
			string value2 = "";
			string value3 = "";
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_unisoft)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_unisoft));
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_unisoft));
				value = versionInfo.FileVersion;
			}
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_update)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_update));
				FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_update));
				value2 = versionInfo2.FileVersion;
			}
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_servico)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_servico));
				FileVersionInfo versionInfo3 = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_servico));
				value3 = versionInfo3.FileVersion;
			}
			IEnumerable<string> enumerable = from s in Directory.GetFiles(pasta_sistema, "*.*", SearchOption.TopDirectoryOnly)
				where s.ToLower().EndsWith(".zip")
				select s;
			if (enumerable.Count() <= 0)
			{
				return;
			}
			foreach (string item in enumerable)
			{
				try
				{
					if (item.Contains("Integrador_") && !item.Contains(versao_atual_integrador))
					{
						File.Delete(item);
					}
					else if (item.Contains("Unisoft_") && !item.Contains(value))
					{
						File.Delete(item);
					}
					else if (item.Contains("Update_") && !item.Contains(value2))
					{
						File.Delete(item);
					}
					else if (item.Contains("Servico_") && !item.Contains(value3))
					{
						File.Delete(item);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

	private void Form1_Load(object sender, EventArgs e)
	{
		DateTimeOffset dateTimeOffset = Convert.ToDateTime(DateTime.Now.ToShortDateString() + " 09:00:00");
		DateTime dateTime = Util.DataHoraAtual();
		Thread.CurrentThread.CurrentCulture = culture;
		Thread.CurrentThread.CurrentUICulture = culture;
		LimparArquivosAntigos();
		Process[] processesByName = Process.GetProcessesByName("psODCMonitor");
		if (processesByName == null || processesByName.Length == 0)
		{
			processesByName = Process.GetProcessesByName("psODCMonitor.exe");
		}
		if (processesByName.Length < 1)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = Path.GetDirectoryName(Application.ExecutablePath) + "\\psODCMonitor.exe";
				Process.Start(processStartInfo);
			}
			catch
			{
			}
		}
		try
		{
			wr = new StreamWriter(pasta_sistema + "\\psODCIntegrador.log", append: true);
			wr.WriteLine("Iniciando. VT");
			wr.Flush();
			wr.WriteLine(horarioRemoto.ToString() + "Iniciando verificação base");
			wr.Flush();
			string[] array = null;
			if (File.Exists(Path.Combine(pasta_sistema + "\\MicrosftSinc.pss")))
			{
				array = File.ReadAllLines(Path.Combine(pasta_sistema + "\\MicrosftSinc.pss"));
			}
			if (array != null && array.Count() >= 1)
			{
				idFilial = Util.SomenteNumeros(array[0].Split('>')[1].Trim());
			}
			if (string.IsNullOrEmpty(idFilial))
			{
				wr = new StreamWriter(pasta_sistema + "\\psODCIntegrador.log", append: true);
				wr.WriteLine("CNPJ não encontrado no arquivo de configuração.");
				wr.Flush();
				return;
			}
			configIntegrador = new ConfigIntegrador(pasta_sistema, idFilial, GerarToken: true, wr);
			if (string.IsNullOrEmpty(configIntegrador.Document))
			{
				configIntegrador.Document = idFilial;
			}
		}
		catch (Exception ex)
		{
			wr.WriteLine(horarioRemoto.ToString() + "Erro : " + ex.ToString());
			wr.Flush();
			return;
		}
		timer5.Enabled = true;
		try
		{
			try
			{
				string text = "sc config \"" + nome_servico_sincronizador + "\" start= delayed-auto";
				ProcessStartInfo processStartInfo2 = new ProcessStartInfo("cmd.exe", "/c " + text);
				processStartInfo2.WindowStyle = ProcessWindowStyle.Hidden;
				processStartInfo2.RedirectStandardOutput = true;
				processStartInfo2.RedirectStandardError = true;
				processStartInfo2.UseShellExecute = false;
				processStartInfo2.CreateNoWindow = true;
				Process process = new Process();
				process.StartInfo = processStartInfo2;
				process.Start();
				process.PriorityClass = ProcessPriorityClass.High;
				string text2 = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
			}
			catch
			{
			}
			try
			{
				horarioRemoto = Util.DataHoraAtual();
			}
			catch
			{
				horarioRemoto = DateTime.Now;
			}
			timer4.Enabled = true;
			wr.WriteLine(horarioRemoto.ToString() + " -> Em execução.");
			wr.Flush();
			if (!backgroundWorker3.IsBusy)
			{
				backgroundWorker3.RunWorkerAsync();
			}
			Thread.Sleep(10000);
			if (!backgroundWorker1.IsBusy)
			{
				backgroundWorker1.RunWorkerAsync();
			}
			string[] array2 = null;
			if (File.Exists(Path.Combine(pasta_sistema + "\\psODCBackup.log ")))
			{
				try
				{
					array2 = File.ReadAllLines(Path.Combine(pasta_sistema + "\\psODCBackup.log"));
					if (array2.Count() > 0)
					{
						horabkp = Convert.ToDateTime(array2[0]).AddHours(3.0);
					}
				}
				catch
				{
					horabkp = horarioRemoto.AddHours(3.0);
				}
			}
			timer1.Interval = 10000;
			timer1.Enabled = true;
			timer3.Interval = 2000;
			timer3.Enabled = true;
		}
		catch (Exception)
		{
			try
			{
			}
			catch
			{
			}
			horarioRemoto = DateTime.Now;
			timer4.Enabled = true;
			timer1.Interval = 10000;
			timer1.Enabled = true;
			timer3.Interval = 2000;
			timer3.Enabled = true;
		}
	}

	private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
	{
		bIniciouAtualizacao = false;
		wrVersaoStatus = new StreamWriter(pasta_sistema + "\\psODCVersaoStatus.log", append: false);
		wrVersaoStatus.WriteLine(horarioRemoto);
		wrVersaoStatus.Flush();
		wrVersaoStatus.Close();
		try
		{
			if (configIntegrador == null || string.IsNullOrEmpty(configIntegrador.Document))
			{
				wr.WriteLine("Erro : Token não gerado");
				wr.Flush();
				return;
			}
			idFilial = configIntegrador.Document;
			if (string.IsNullOrEmpty(idFilial))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			wr.WriteLine("Erro : Config - " + ex.ToString());
			wr.Flush();
			return;
		}
		bIniciouAtualizacao = true;
		try
		{
			wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Versão.");
			wr.Flush();
			string text = "";
			string text2 = "";
			string text3 = "";
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_unisoft)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_unisoft));
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_unisoft));
				text = versionInfo.FileVersion;
			}
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_update)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_update));
				FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_update));
				text2 = versionInfo2.FileVersion;
			}
			if (File.Exists(Path.Combine(pasta_sistema, aplicativo_servico)))
			{
				FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema, aplicativo_servico));
				FileVersionInfo versionInfo3 = FileVersionInfo.GetVersionInfo(Path.Combine(pasta_sistema + "\\" + aplicativo_servico));
				text3 = versionInfo3.FileVersion;
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Versão Atual Unisoft: " + text);
			wr.WriteLine(horarioRemoto.ToString() + " -> Versão Atual Integrador: " + versao_atual_integrador);
			wr.WriteLine(horarioRemoto.ToString() + " -> Versão Atual Update: " + text2);
			wr.WriteLine(horarioRemoto.ToString() + " -> Versão Atual Serviço: " + text3);
			wr.Flush();
			if (text == null)
			{
				text = "";
			}
			string text4 = idFilial + "§" + text + "§" + versao_atual_integrador + "§" + text2 + "§" + text3 + "§";
			try
			{
				text4 = text4 + Util.DadosLog(pasta_sistema + "\\Dados") + "§" + Util.GetVersionTeamViewer();
			}
			catch
			{
			}
			atualizacao atualizacao = new atualizacao();
			atualizacao = Util.webServiceGenerico(idFilial);
			RetAtualizacao retAtualizacao = atualizacao.VerificaVersaoODC(Util.Encrypt(text4));
			if (!Directory.Exists(pasta_sistema + "\\update\\"))
			{
				Directory.CreateDirectory(pasta_sistema + "\\update\\");
			}
			if (retAtualizacao.novaVersaoUnisoft || retAtualizacao.novaVersaoIntegrador || retAtualizacao.novaVersaoUpdate || retAtualizacao.novaVersaoServico)
			{
				LimparPastaAtualizacao();
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Versão Unisoft.");
			if (retAtualizacao.novaVersaoUnisoft && retAtualizacao.arquivoUnisoft.Length != 0)
			{
				nova_versao_unisoft = retAtualizacao.respostaUnisoft.Replace(".zip", "");
				wr.WriteLine(horarioRemoto.ToString() + " -> Nova Versão Unisoft Encontrada: " + retAtualizacao.respostaUnisoft);
				wr.Flush();
				byte[] arquivoUnisoft = retAtualizacao.arquivoUnisoft;
				if (File.Exists(pasta_sistema + "\\update\\Unisoft_" + retAtualizacao.respostaUnisoft))
				{
					File.Delete(pasta_sistema + "\\update\\Unisoft_" + retAtualizacao.respostaUnisoft);
				}
				using (FileStream fileStream = File.Create(pasta_sistema + "\\update\\Unisoft_" + retAtualizacao.respostaUnisoft))
				{
					for (int i = 0; i < retAtualizacao.arquivoUnisoft.Length; i++)
					{
						fileStream.WriteByte(retAtualizacao.arquivoUnisoft[i]);
					}
					fileStream.Seek(0L, SeekOrigin.Begin);
					for (int j = 0; j < fileStream.Length; j++)
					{
						if (retAtualizacao.arquivoUnisoft[j] != fileStream.ReadByte())
						{
							bErro = true;
							break;
						}
					}
					if (bErro)
					{
						bRecebidoUnisoft = false;
						return;
					}
					bRecebidoUnisoft = true;
				}
				bRecebidoUnisoft = false;
				if (Path.GetExtension(retAtualizacao.respostaUnisoft.ToString().ToLower()) == ".zip")
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Extraindo Arquivo ");
					wr.Flush();
					ZipFile.ExtractToDirectory(pasta_sistema + "\\update\\Unisoft_" + retAtualizacao.respostaUnisoft.ToString(), pasta_sistema + "\\update\\");
					bRecebidoUnisoft = true;
					Thread.Sleep(1000);
					try
					{
						if (File.Exists(pasta_sistema + "\\Unisoft_" + retAtualizacao.respostaUnisoft.ToString()))
						{
							File.Delete(pasta_sistema + "\\Unisoft_" + retAtualizacao.respostaUnisoft.ToString());
						}
						Thread.Sleep(1000);
						File.Move(pasta_sistema + "\\update\\Unisoft_" + retAtualizacao.respostaUnisoft.ToString(), pasta_sistema + "\\Unisoft_" + retAtualizacao.respostaUnisoft.ToString());
						return;
					}
					catch
					{
						return;
					}
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Versão Integrador.");
			if (retAtualizacao.novaVersaoIntegrador && retAtualizacao.arquivoIntegrador.Length != 0)
			{
				nova_versao_integrador = retAtualizacao.respostaIntegrador.Replace(".zip", "");
				wr.WriteLine(horarioRemoto.ToString() + " -> Nova Versão Integrador Encontrada: " + retAtualizacao.respostaIntegrador);
				wr.Flush();
				byte[] arquivoIntegrador = retAtualizacao.arquivoIntegrador;
				if (File.Exists(pasta_sistema + "\\update\\Integrador_" + retAtualizacao.respostaUnisoft))
				{
					File.Delete(pasta_sistema + "\\update\\Integrador_" + retAtualizacao.respostaUnisoft);
				}
				using (FileStream fileStream2 = File.Create(pasta_sistema + "\\update\\Integrador_" + retAtualizacao.respostaIntegrador))
				{
					for (int k = 0; k < retAtualizacao.arquivoIntegrador.Length; k++)
					{
						fileStream2.WriteByte(retAtualizacao.arquivoIntegrador[k]);
					}
					fileStream2.Seek(0L, SeekOrigin.Begin);
					for (int l = 0; l < fileStream2.Length; l++)
					{
						if (retAtualizacao.arquivoIntegrador[l] != fileStream2.ReadByte())
						{
							bErro = true;
							break;
						}
					}
					if (bErro)
					{
						bRecebidoIntegrador = false;
						return;
					}
					bRecebidoIntegrador = true;
				}
				bRecebidoIntegrador = false;
				if (Path.GetExtension(retAtualizacao.respostaIntegrador.ToString().ToLower()) == ".zip")
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Extraindo Arquivo ");
					wr.Flush();
					ZipFile.ExtractToDirectory(pasta_sistema + "\\update\\Integrador_" + retAtualizacao.respostaIntegrador.ToString(), pasta_sistema + "\\update\\");
					bRecebidoIntegrador = true;
					Thread.Sleep(1000);
					try
					{
						if (File.Exists(pasta_sistema + "\\Integrador_" + retAtualizacao.respostaIntegrador.ToString()))
						{
							File.Delete(pasta_sistema + "\\Integrador_" + retAtualizacao.respostaIntegrador.ToString());
						}
						Thread.Sleep(1000);
						File.Move(pasta_sistema + "\\update\\Integrador_" + retAtualizacao.respostaIntegrador.ToString(), pasta_sistema + "\\Integrador_" + retAtualizacao.respostaIntegrador.ToString());
						return;
					}
					catch
					{
						return;
					}
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Versão Update.");
			if (retAtualizacao.novaVersaoUpdate && retAtualizacao.arquivoUpdate.Length != 0)
			{
				nova_versao_update = retAtualizacao.respostaUpdate.Replace(".zip", "");
				wr.WriteLine(horarioRemoto.ToString() + " -> Nova Versão Update Encontrada: " + retAtualizacao.respostaUpdate);
				wr.Flush();
				byte[] arquivoUpdate = retAtualizacao.arquivoUpdate;
				using (FileStream fileStream3 = File.Create(pasta_sistema + "\\update\\Update_" + retAtualizacao.respostaUpdate))
				{
					for (int m = 0; m < retAtualizacao.arquivoUpdate.Length; m++)
					{
						fileStream3.WriteByte(retAtualizacao.arquivoUpdate[m]);
					}
					fileStream3.Seek(0L, SeekOrigin.Begin);
					for (int n = 0; n < fileStream3.Length; n++)
					{
						if (retAtualizacao.arquivoUpdate[n] != fileStream3.ReadByte())
						{
							bErro = true;
							break;
						}
					}
					if (bErro)
					{
						bRecebidoUpdate = false;
						return;
					}
					bRecebidoUpdate = true;
				}
				bRecebidoUpdate = false;
				if (Path.GetExtension(retAtualizacao.respostaUpdate.ToString().ToLower()) == ".zip")
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Extraindo Arquivo ");
					wr.Flush();
					ZipFile.ExtractToDirectory(pasta_sistema + "\\update\\Update_" + retAtualizacao.respostaUpdate.ToString(), pasta_sistema + "\\update\\");
					bRecebidoUpdate = true;
					Thread.Sleep(1000);
					try
					{
						if (File.Exists(pasta_sistema + "\\Update_" + retAtualizacao.respostaUpdate.ToString()))
						{
							File.Delete(pasta_sistema + "\\Update_" + retAtualizacao.respostaUpdate.ToString());
						}
						Thread.Sleep(1000);
						File.Move(pasta_sistema + "\\update\\Update_" + retAtualizacao.respostaUpdate.ToString(), pasta_sistema + "\\Update_" + retAtualizacao.respostaUpdate.ToString());
						return;
					}
					catch
					{
						return;
					}
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Versão Serviço.");
			if (!retAtualizacao.novaVersaoServico || retAtualizacao.arquivoServico.Length == 0)
			{
				return;
			}
			nova_versao_servico = retAtualizacao.respostaServico.Replace(".zip", "");
			wr.WriteLine(horarioRemoto.ToString() + " -> Nova Versão Servico Encontrada: " + retAtualizacao.respostaServico);
			wr.Flush();
			byte[] arquivoServico = retAtualizacao.arquivoServico;
			using (FileStream fileStream4 = File.Create(pasta_sistema + "\\Servico\\Servico_" + retAtualizacao.respostaServico))
			{
				for (int num = 0; num < retAtualizacao.arquivoServico.Length; num++)
				{
					fileStream4.WriteByte(retAtualizacao.arquivoServico[num]);
				}
				fileStream4.Seek(0L, SeekOrigin.Begin);
				for (int num2 = 0; num2 < fileStream4.Length; num2++)
				{
					if (retAtualizacao.arquivoServico[num2] != fileStream4.ReadByte())
					{
						bErro = true;
						break;
					}
				}
				if (bErro)
				{
					bRecebidoServico = false;
					return;
				}
				bRecebidoServico = true;
			}
			bRecebidoServico = false;
			if (!(Path.GetExtension(retAtualizacao.respostaServico.ToString().ToLower()) == ".zip"))
			{
				return;
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Extraindo Arquivo ");
			wr.Flush();
			ZipFile.ExtractToDirectory(pasta_sistema + "\\update\\Servico_" + retAtualizacao.respostaServico.ToString(), pasta_sistema + "\\update\\");
			bRecebidoServico = true;
			Thread.Sleep(1000);
			try
			{
				if (File.Exists(pasta_sistema + "\\Servico_" + retAtualizacao.respostaServico.ToString()))
				{
					File.Delete(pasta_sistema + "\\Servico_" + retAtualizacao.respostaServico.ToString());
				}
				Thread.Sleep(1000);
				File.Move(pasta_sistema + "\\update\\Servico_" + retAtualizacao.respostaServico.ToString(), pasta_sistema + "\\Servico_" + retAtualizacao.respostaServico.ToString());
			}
			catch
			{
			}
		}
		catch (Exception ex2)
		{
			try
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Erro verificando versao: " + ex2.Message);
				wr.Flush();
			}
			catch
			{
			}
		}
	}

	private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (bRecebidoUnisoft || bRecebidoIntegrador || bRecebidoUpdate || bRecebidoServico)
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Verificando UPDATE ");
				wr.Flush();
				if (File.Exists(pasta_sistema + "\\psODCUpdate.exe"))
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Nova Versão do UPDATE ");
					wr.Flush();
					if (File.Exists(pasta_sistema + "\\update\\psODCUpdate.exe"))
					{
						wr.WriteLine(horarioRemoto.ToString() + " -> Atualizando UPDATE v" + nova_versao_update);
						wr.Flush();
						File.Delete(pasta_sistema + "\\psODCUpdate.exe");
						Thread.Sleep(1000);
						File.Move(pasta_sistema + "\\update\\psODCUpdate.exe", pasta_sistema + "\\psODCUpdate.exe");
						Thread.Sleep(2000);
					}
					wr.WriteLine(horarioRemoto.ToString() + " -> Verificando Aplicativo " + aplicativo_unisoft);
					wr.Flush();
					Process currentProcess = Process.GetCurrentProcess();
					List<Process> list = (from proc in Process.GetProcesses()
						where proc.ProcessName == aplicativo_unisoft.Replace(".exe", "")
						select proc).ToList();
					bool flag = false;
					if (list != null && list.Count() > 0)
					{
						flag = true;
						foreach (Process item in list)
						{
							try
							{
								wr.WriteLine(horarioRemoto.ToString() + " -> Fechando");
								wr.Flush();
								item.Kill();
								wr.WriteLine(horarioRemoto.ToString() + " -> Fechado");
								wr.Flush();
							}
							catch (Exception ex)
							{
								wr.WriteLine(horarioRemoto.ToString() + " -> Erro ao Fechar - " + ex.Message);
								wr.Flush();
							}
						}
					}
					Thread.Sleep(1000);
					atualizacao atualizacao = new atualizacao();
					atualizacao = Util.webServiceGenerico(idFilial);
					wr.WriteLine(horarioRemoto.ToString() + " -> Confirma Versão.");
					wr.Flush();
					if (atualizacao.ConfirmaVersaoODC(idFilial, nova_versao_unisoft, nova_versao_integrador, nova_versao_update, nova_versao_servico))
					{
						wr.WriteLine(horarioRemoto.ToString() + " -> Confirmação OK.");
						wr.Flush();
					}
					wr.WriteLine(horarioRemoto.ToString() + " -> Chamando UPDATE " + titulo + " -> " + pasta_sistema + " -> " + (flag ? aplicativo_unisoft : ""));
					wr.Flush();
					ProcessStartInfo startInfo = new ProcessStartInfo(pasta_sistema + "\\psODCUpdate.exe", titulo.Replace(" ", "_") + "|" + pasta_sistema + "|" + (flag ? aplicativo_unisoft : ""));
					Process.Start(startInfo);
					try
					{
						currentProcess = Process.GetCurrentProcess();
						list = (from proc in Process.GetProcesses()
							where proc.ProcessName == "psODCMonitor" || proc.ProcessName == "psODCMonitor.exe"
							select proc).ToList();
						flag = false;
						if (list != null && list.Count() > 0)
						{
							flag = true;
							foreach (Process item2 in list)
							{
								try
								{
									wr.WriteLine(horarioRemoto.ToString() + " -> Fechando Monitor");
									wr.Flush();
									item2.Kill();
									wr.WriteLine(horarioRemoto.ToString() + " -> Fechado Monitor");
									wr.Flush();
								}
								catch (Exception ex2)
								{
									wr.WriteLine(horarioRemoto.ToString() + " -> Erro ao Fechar Monitor - " + ex2.Message);
									wr.Flush();
								}
							}
						}
						Thread.Sleep(1000);
					}
					catch
					{
					}
					wr.WriteLine(horarioRemoto.ToString() + " -> Atualização concluida.");
					wr.Flush();
					wr.Close();
					Application.Exit();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			try
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Erro: " + ex3.Message);
				wr.Flush();
			}
			catch
			{
			}
		}
		if (bIniciouAtualizacao)
		{
			Random random = new Random();
			timer2.Interval = random.Next(300000, 600000);
			timer2.Enabled = true;
		}
		else
		{
			timer2.Interval = 30000;
			timer2.Enabled = true;
		}
	}

	private void timer2_Tick(object sender, EventArgs e)
	{
		if (!backgroundWorker1.IsBusy && !backgroundWorker2.IsBusy)
		{
			backgroundWorker1.RunWorkerAsync();
		}
	}

	private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
	{
		wrBKPStatus = new StreamWriter(pasta_sistema + "\\psODCBackupStatus.log", append: false);
		wrBKPStatus.WriteLine(Util.DataHoraAtual());
		wrBKPStatus.Flush();
		wrBKPStatus.Close();
		try
		{
			if (configIntegrador == null || string.IsNullOrEmpty(configIntegrador.Document))
			{
				wr.WriteLine("Erro : Token não gerado");
				wr.Flush();
				return;
			}
			idFilial = configIntegrador.Document;
			if (string.IsNullOrEmpty(idFilial))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			wr.WriteLine("Erro : Config - " + ex.ToString());
			wr.Flush();
			return;
		}
		try
		{
			wr.WriteLine(horarioRemoto.ToString() + " -> Limpando Temp.");
			wr.Flush();
			LimparPastaTemp();
			wr.WriteLine(horarioRemoto.ToString() + " -> Limpando Send.");
			wr.Flush();
			LimparPastaSend();
			wr.WriteLine(horarioRemoto.ToString() + " -> Limpando Sending.");
			wr.Flush();
			LimparPastaSending();
			if (!Directory.Exists(pasta_sistema + " \\sending"))
			{
				Directory.CreateDirectory(pasta_sistema + "\\sending");
			}
			if (!Directory.Exists(pasta_sistema + " \\send"))
			{
				Directory.CreateDirectory(pasta_sistema + "\\send");
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Buscando arquivos.");
			wr.Flush();
			IEnumerable<string> enumerable = from s in Directory.GetFiles(pasta_sistema + "\\Dados", "*.*", SearchOption.TopDirectoryOnly)
				where s.ToLower().EndsWith(".fdb") || s.ToLower().EndsWith(".gdb")
				select s;
			LimparPastaSend();
			wr.WriteLine(horarioRemoto.ToString() + " -> Arquivos encontrados Dados: " + enumerable.Count());
			wr.Flush();
			if (enumerable.Count() == 0)
			{
				return;
			}
			foreach (string item in enumerable)
			{
				File.Copy(item, pasta_sistema + "\\send\\" + Util.NomeArquivo(item));
			}
			Thread.Sleep(1000);
			enumerable = from s in Directory.GetFiles(pasta_sistema + "\\send", "*.*", SearchOption.AllDirectories)
				where s.ToLower().EndsWith(".fdb") || s.ToLower().EndsWith(".gdb")
				select s;
			wr.WriteLine(horarioRemoto.ToString() + " -> Arquivos para compactar:" + enumerable.Count());
			wr.Flush();
			string text = pasta_sistema + "\\sending\\" + idFilial + ".zip";
			wr.WriteLine(horarioRemoto.ToString() + " -> Apagando ZIP");
			wr.Flush();
			if (File.Exists(text))
			{
				File.Delete(text);
				Thread.Sleep(2000);
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Compactando arquivo.");
			wr.Flush();
			ZipFile.CreateFromDirectory(pasta_sistema + "\\send", text);
			wr.WriteLine(horarioRemoto.ToString() + " -> Arquivo Compactado.");
			wr.Flush();
			wr.WriteLine(horarioRemoto.ToString() + " -> Enviando Arquivo S3.");
			wr.Flush();
			bool flag = true;
			try
			{
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					AWS aWS = new AWS();
					string text2 = $"{horarioRemoto:yyyy-MM-dd}";
					PutObjectResponse putObjectResponse = aWS.AddObject("odc-bases", text2 + "/" + Util.NomeArquivo(text), fileStream);
					if (putObjectResponse.HttpStatusCode == HttpStatusCode.OK || putObjectResponse.HttpStatusCode == HttpStatusCode.Accepted || putObjectResponse.HttpStatusCode == HttpStatusCode.Created || putObjectResponse.HttpStatusCode == HttpStatusCode.NoContent || putObjectResponse.HttpStatusCode == HttpStatusCode.NonAuthoritativeInformation || putObjectResponse.HttpStatusCode == HttpStatusCode.PartialContent || putObjectResponse.HttpStatusCode == HttpStatusCode.ResetContent)
					{
						flag = false;
					}
				}
				wr.WriteLine(horarioRemoto.ToString() + " -> Arquivo Enviado para o S3.");
				wr.Flush();
				Thread.Sleep(2000);
				enumerable = from s in Directory.GetFiles(pasta_sistema + "\\send", "*.*", SearchOption.TopDirectoryOnly)
					where s.EndsWith(".fdb") || s.EndsWith(".gdb")
					select s;
				foreach (string item2 in enumerable)
				{
					File.Delete(item2);
				}
				File.Delete(text);
				wrBKP = new StreamWriter(pasta_sistema + "\\psODCBackup.log", append: false);
				wrBKP.WriteLine(horarioRemoto);
				wrBKP.Flush();
				wrBKP.Close();
				if (bPrimeiroCiclo)
				{
					bPrimeiroCiclo = false;
					horabkp = Util.DataHoraAtual().AddMinutes(30.0);
				}
				else
				{
					horabkp = Util.DataHoraAtual().AddHours(3.0);
				}
			}
			catch (Exception ex2)
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Erro: " + ex2.ToString());
				flag = true;
			}
			if (flag)
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Não foi possível enviar o arquivo por inteiro.");
				wr.WriteLine(horarioRemoto.ToString() + " -> Nova tentativa de enviar arquivo particionado.");
				wr.Flush();
				SplitFile(text);
			}
		}
		catch (Exception ex3)
		{
			wr.WriteLine(horarioRemoto.ToString() + " -> Erro: " + ex3.ToString());
			wr.Flush();
		}
	}

	private void backgroundWorker2_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		LimparPastaTemp();
		LimparPastaSend();
		LimparPastaSending();
		timer1.Enabled = true;
	}

	public bool SplitFile(string SourceFile, int nNoofFiles = 0)
	{
		try
		{
			if (!Directory.Exists(Path.GetTempPath() + "ODC\\Sending\\"))
			{
				Directory.CreateDirectory(Path.GetTempPath() + "ODC\\Sending\\");
			}
			LimparPastaTemp();
			FileStream fileStream = new FileStream(SourceFile, FileMode.Open, FileAccess.Read);
			if (nNoofFiles == 0)
			{
				nNoofFiles = (int)Math.Ceiling((double)fileStream.Length / 5000000.0);
			}
			if (nNoofFiles == 0)
			{
				nNoofFiles = 1;
			}
			int num = (int)Math.Ceiling((double)fileStream.Length / (double)nNoofFiles);
			for (int i = 0; i < nNoofFiles; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(SourceFile);
				string extension = Path.GetExtension(SourceFile);
				FileStream fileStream2 = new FileStream(Path.GetTempPath() + "ODC\\Sending\\" + fileNameWithoutExtension + "." + i.ToString().PadLeft(5, Convert.ToChar("0")) + extension + ".tmp", FileMode.Create, FileAccess.Write);
				int num2 = 0;
				byte[] buffer = new byte[num];
				if ((num2 = fileStream.Read(buffer, 0, num)) > 0)
				{
					fileStream2.Write(buffer, 0, num2);
					string text = fileNameWithoutExtension + "." + i.ToString().PadLeft(3, Convert.ToChar("0")) + extension.ToString();
				}
				fileStream2.Close();
			}
			fileStream.Close();
			atualizacao atualizacao = new atualizacao();
			horarioRemoto = Util.DataHoraAtual();
			string text2 = horarioRemoto.ToShortDateString().Replace("/", "_").Replace("-", "_") + "-" + horarioRemoto.ToLongTimeString().Replace(":", "_");
			string[] files = Directory.GetFiles(Path.GetTempPath() + "ODC\\Sending", "*.tmp");
			int num3 = files.Count();
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(SourceFile);
			int num4 = 0;
			DateTime dateTime = horarioRemoto;
			string[] array = files;
			foreach (string path in array)
			{
				num4++;
				string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(path);
				string text3 = fileNameWithoutExtension3.Substring(0, fileNameWithoutExtension3.IndexOf(Convert.ToChar(".")));
				string extension2 = Path.GetExtension(fileNameWithoutExtension3);
				int k;
				for (k = 0; k < 5; k++)
				{
					if (k > 0)
					{
						wr.WriteLine(horarioRemoto.ToString() + " -> Nova Tentativa(" + k + ") de Envio Parte " + num4 + " de " + (num3 + 1));
						wr.Flush();
					}
					byte[] conteudoBinarioDoArquivo = File.ReadAllBytes(path);
					dateTime = Util.DataHoraAtual();
					atualizacao = Util.webServiceGenerico(idFilial);
					string text4 = atualizacao.EnviarArquivos(text2 + "_" + fileNameWithoutExtension2, fileNameWithoutExtension3 + ".tmp", conteudoBinarioDoArquivo, idFilial, num3);
					if (text4.ToLower() == "ok")
					{
						long ticks = horarioRemoto.AddSeconds(num3 - num4).Subtract(dateTime).Ticks * (num3 - num4);
						TimeSpan timeSpan = new TimeSpan(ticks);
						wr.WriteLine(horarioRemoto.ToString() + " -> Parte " + num4 + " de " + (num3 + 1) + " enviado com sucesso!");
						wr.WriteLine(horarioRemoto.ToString() + " -> Tempo Extimando: " + timeSpan.Hours + ":" + timeSpan.Minutes + ":" + timeSpan.Seconds);
						wr.Flush();
						break;
					}
					wr.WriteLine(horarioRemoto.ToString() + " -> Erro ao enviar Parte " + num4 + " de " + (num3 + 1) + "!");
					wr.Flush();
				}
				if (k >= 5)
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Não foi possível enviar o arquivo de BKP!");
					wr.Flush();
					return false;
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Enviando Arquivo S3.");
			wr.Flush();
			atualizacao = Util.webServiceGenerico(idFilial);
			string text5 = atualizacao.FinalizaEnvioArquivo(text2 + "_" + fileNameWithoutExtension2);
			if (text5.ToLower() == "ok")
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Arquivo Enviado para o S3.");
				wr.Flush();
				Thread.Sleep(2000);
				LimparPastaTemp();
				LimparPastaSend();
				File.Delete(SourceFile);
				wrBKP = new StreamWriter(pasta_sistema + "\\psODCBackup.log", append: false);
				wrBKP.WriteLine(horarioRemoto);
				wrBKP.Flush();
				wrBKP.Close();
				if (bPrimeiroCiclo)
				{
					bPrimeiroCiclo = false;
					horabkp = Util.DataHoraAtual().AddMinutes(30.0);
				}
				else
				{
					horabkp = Util.DataHoraAtual().AddHours(3.0);
				}
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool LimparPastaSend()
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(pasta_sistema + "\\send\\");
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				File.Delete(fileInfo.FullName);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool LimparPastaSending()
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(pasta_sistema + "\\sending\\");
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				File.Delete(fileInfo.FullName);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool LimparPastaTemp()
	{
		try
		{
			if (!Directory.Exists(Path.GetTempPath() + "ODC\\Sending\\"))
			{
				Directory.CreateDirectory(Path.GetTempPath() + "ODC\\Sending\\");
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetTempPath() + "ODC\\Sending\\");
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				File.Delete(fileInfo.FullName);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool LimparPastaAtualizacao()
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(pasta_sistema + "\\update\\");
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				File.Delete(fileInfo.FullName);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			if (Util.DataHoraAtual() >= horabkp || bInicio)
			{
				bInicio = false;
				wr.WriteLine(horarioRemoto.ToString() + " -> Verifica Tarefa BKP");
				if (!backgroundWorker2.IsBusy)
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Chamou tarefa BKP");
					timer1.Enabled = false;
					backgroundWorker2.RunWorkerAsync();
				}
			}
		}
		catch (Exception ex)
		{
			try
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Erro: " + ex.Message);
				wr.Flush();
			}
			catch
			{
			}
		}
	}

	private string Conexao(string arquivo)
	{
		try
		{
			wr.WriteLine(horarioRemoto.ToString() + " -> Conectando com Charset");
			wr.Flush();
			string text = "\"character set=NONE; data source=localhost; port number=3050; Database=" + arquivo + ";user id=SYSDBA; dialect=3; isolationlevel=Snapshot; pooling=False; password=masterkey;\"";
			using (Contexto contexto = new Contexto(text))
			{
				empresa empresa2 = contexto.Empresas.FirstOrDefault();
				if (empresa2 != null)
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Conectado com Charset");
					wr.Flush();
					return text;
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Conectando sem Charset");
			wr.Flush();
			text = "\"data source=localhost; port number=3050; Database=" + arquivo + ";user id=SYSDBA; dialect=3; isolationlevel=Snapshot; pooling=False; password=masterkey;\"";
			using (Contexto contexto2 = new Contexto(text))
			{
				empresa empresa3 = contexto2.Empresas.FirstOrDefault();
				if (empresa3 != null)
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Conectado sem Charset");
					wr.Flush();
					return text;
				}
			}
			wr.WriteLine(horarioRemoto.ToString() + " -> Retornando Vazio");
			wr.Flush();
			return "";
		}
		catch (Exception ex)
		{
			wr.WriteLine(horarioRemoto.ToString() + " ->  Primeiro Erro: " + ex.ToString());
			wr.Flush();
			try
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Conectando sem Charset Try");
				wr.Flush();
				string text2 = "\"data source=localhost; port number=3050; Database=" + arquivo + ";user id=sysdba; dialect=3; isolationlevel=Snapshot; pooling=False; password=masterkey;\"";
				using (Contexto contexto3 = new Contexto(text2))
				{
					empresa empresa4 = contexto3.Empresas.FirstOrDefault();
					if (empresa4 != null)
					{
						wr.WriteLine(horarioRemoto.ToString() + " -> Conectado sem Charset Try");
						wr.Flush();
						return text2;
					}
				}
				wr.WriteLine(horarioRemoto.ToString() + " -> Retornando Vazio Try");
				wr.Flush();
				return "";
			}
			catch (Exception ex2)
			{
				wr.WriteLine(horarioRemoto.ToString() + " ->  Retornando Vazio Catch: " + ex2.ToString());
				wr.Flush();
				return "";
			}
		}
	}

	private List<banco> BancoContrato(List<string> arquivos)
	{
		List<banco> list = new List<banco>();
		if (arquivos.Count() == 0)
		{
			return list;
		}
		foreach (string arquivo in arquivos)
		{
			using (Contexto contexto = new Contexto(Conexao(arquivo)))
			{
				empresa empresa2 = contexto.Empresas.FirstOrDefault();
				if (empresa2 == null)
				{
					continue;
				}
				if (empresa2.TIPO_BD.ToUpper() == "CONTRATO")
				{
					List<banco> list2 = contexto.Bancos.ToList();
					if (list2 != null && list2.Count() > 0)
					{
						list.AddRange(list2);
					}
				}
				goto IL_00b9;
			}
			IL_00b9:
			Thread.Sleep(1000);
		}
		return list;
	}

	private async void backgroundWorker3_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			configIntegrador = new ConfigIntegrador(pasta_sistema, idFilial, GerarToken: true, wr);
			if (string.IsNullOrEmpty(configIntegrador.Document))
			{
				configIntegrador.Document = idFilial;
			}
			if (configIntegrador == null || string.IsNullOrEmpty(configIntegrador.Document) || configIntegrador.Tokens == null || configIntegrador.Tokens.Count() == 0)
			{
				wr.WriteLine("Erro : Token não gerado");
				wr.Flush();
				return;
			}
			Random randNum = new Random();
			int temp = randNum.Next(30000, 90000);
			Thread.Sleep(temp);
			wr.WriteLine(horarioRemoto.ToString() + "Verificando -> " + idFilial + " - " + configIntegrador.Document);
			wr.Flush();
			APIFinancial.Token(configIntegrador);
			APISchedule.Token(configIntegrador);
			configIntegrador.ActionClinic = "stop";
			configIntegrador.ActionContract = "stop";
			configIntegrador.ActionOrt = "stop";
			configIntegrador.ActionSchedule = "stop";
			List<string> arqs = null;
			if (string.IsNullOrEmpty(configIntegrador.DataBases))
			{
				arqs = (from s in Directory.GetFiles(pasta_sistema + "\\Dados", "*.*", SearchOption.TopDirectoryOnly)
					where s.ToLower().EndsWith(".fdb") || s.ToLower().EndsWith(".gdb")
					select s).ToList();
			}
			wr.WriteLine(horarioRemoto.ToString() + $" - Data Enviado Contrato: {configIntegrador?.DateFinancialSendContract}");
			wr.WriteLine(horarioRemoto.ToString() + $" - Data Enviado Clinica: {configIntegrador?.DateFinancialSendClinic}");
			wr.WriteLine(horarioRemoto.ToString() + $" - Data Enviado Orto: {configIntegrador?.DateFinancialSendOrt}");
			wr.WriteLine(horarioRemoto.ToString() + $" - Data Enviado Agenda: {configIntegrador?.DateScheduleSend}");
			wr.Flush();
			if (configIntegrador.Tokens.Count() == 0)
			{
				return;
			}
			string[] files = configIntegrador.DataBases.Split(';');
			List<string> arquivos = new List<string>();
			string[] array = files;
			foreach (string item in array)
			{
				if (File.Exists(pasta_sistema + "\\Dados\\" + item))
				{
					arquivos.Add(pasta_sistema + "\\Dados\\" + item);
				}
			}
			if (arquivos.Count() == 0 && arqs == null)
			{
				return;
			}
			if (arquivos.Count() == 0 && arqs != null)
			{
				arquivos.AddRange(arqs);
			}
			List<banco> bancoBol = BancoContrato(arquivos);
			empresa emp;
			DateTime dataIni;
			DateTime dataFim;
			DateTime dateEmissao;
			foreach (string file in arquivos)
			{
				try
				{
					Thread.Sleep(1000);
					bool bClinica = false;
					DateTime dtAtual = Util.DataHoraAtual().Date;
					using (Contexto bd = new Contexto(Conexao(file)))
					{
						emp = bd.Empresas.FirstOrDefault();
						if (emp == null)
						{
							goto end_IL_060a;
						}
						datamovimento mov = bd.DataMovimentos.OrderByDescending((datamovimento a) => a.DATA).FirstOrDefault();
						if (mov == null || mov.DATA.AddDays(15.0) < dtAtual)
						{
							return;
						}
						DateTime dateScheduleSend = Convert.ToDateTime("01/01/2000");
						dataIni = default(DateTime);
						dataFim = default(DateTime);
						try
						{
							try
							{
								if (!bd.ExisteIndice("BXI111H"))
								{
									bd.ExecutaSql("CREATE INDEX BXI111H ON BXD111 (DOCUMENTO)");
								}
							}
							catch
							{
							}
							try
							{
								if (!bd.ExisteIndice("MAN111H"))
								{
									bd.ExecutaSql("CREATE INDEX MAN111H ON MAN111 (VENCTO)");
								}
							}
							catch
							{
							}
							if (emp.TIPO_BD.ToUpper() == "CLINICA")
							{
								bClinica = true;
							}
							try
							{
								bd.ExecutaSql("UPDATE AGENDA SET MODIFICADO = '2022-04-20' WHERE MODIFICADO IS NULL");
							}
							catch
							{
							}
							if (bClinica)
							{
								try
								{
									int rowsOrto = 0;
									try
									{
										try
										{
											rowsOrto = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(ma.LANCTO||ma.CNPJ_CPF)) FROM MAN111 ma INNER JOIN emd101 em on (trim(ma.cnpj_cpf) = trim(em.cgc_cpf)) WHERE ma.VALOR_PARCELA is not null AND ma.VALOR_PARCELA > 0 AND ma.VENCTO is not null AND ma.VALOR is not null AND ma.VALOR > 0 AND ma.DATA_PAGTO is not null"));
										}
										catch
										{
										}
										_ = APIFinancial.SyncControl(configIntegrador, "Ortodontia Recebido", rowsOrto).Result;
									}
									catch
									{
									}
									rowsOrto = 0;
									try
									{
										try
										{
											rowsOrto = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(ma.LANCTO||ma.CNPJ_CPF)) FROM MAN111 ma INNER JOIN emd101 em on (trim(ma.cnpj_cpf) = trim(em.cgc_cpf)) WHERE ma.VALOR_PARCELA is not null AND ma.VALOR_PARCELA > 0 AND ma.VENCTO is not null"));
										}
										catch
										{
										}
										string sendLogOrto = APIFinancial.SyncControl(configIntegrador, "Ortodontia Receber", rowsOrto).Result;
										if (sendLogOrto != null && sendLogOrto.ToLower() == "reset")
										{
											configIntegrador.ActionOrt = "";
											configIntegrador.DateFinancialReceiveOrt = null;
											configIntegrador.DateFinancialSendOrt = null;
											configIntegrador.Save();
										}
										else if (!string.IsNullOrEmpty(sendLogOrto))
										{
											configIntegrador.ActionOrt = sendLogOrto;
											configIntegrador.Save();
										}
									}
									catch
									{
									}
								}
								catch
								{
								}
								try
								{
									int rowsClinic = 0;
									try
									{
										try
										{
											rowsClinic = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(bx.LANCTO||bx.CGC_CPF)) FROM BXD111 bx INNER JOIN emd101 em on (trim(bx.CGC_CPF) = trim(em.cgc_cpf)) INNER JOIN crd111 cr on (bx.cgc_cpf = cr.cgc_cpf AND bx.documento = cr.documento) WHERE bx.VALOR > 0 AND bx.BAIXA is not null"));
										}
										catch
										{
										}
										_ = APIFinancial.SyncControl(configIntegrador, "Clinico Recebido", rowsClinic).Result;
									}
									catch
									{
									}
									rowsClinic = 0;
									try
									{
										try
										{
											rowsClinic = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(cr.documento||cr.CGC_CPF)) FROM CRD111 cr INNER JOIN emd101 em on (trim(cr.CGC_CPF) = trim(em.cgc_cpf)) WHERE cr.VALOR > 0 AND cr.VENCTO is not null"));
										}
										catch
										{
										}
										string sendLogClinico = APIFinancial.SyncControl(configIntegrador, "Clinico Receber", rowsClinic).Result;
										if (sendLogClinico != null && sendLogClinico.ToLower() == "reset")
										{
											configIntegrador.ActionClinic = "";
											configIntegrador.DateFinancialReceiveClinic = null;
											configIntegrador.DateFinancialSendClinic = null;
											configIntegrador.Save();
										}
										else if (!string.IsNullOrEmpty(sendLogClinico))
										{
											configIntegrador.ActionClinic = sendLogClinico;
											configIntegrador.Save();
										}
									}
									catch
									{
									}
								}
								catch
								{
								}
								try
								{
									int rowsSchedule = 0;
									try
									{
										rowsSchedule = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(CNPJ_CPF||LANCTO||LINHA||COLUNA)) as chave FROM AGENDA WHERE CNPJ_CPF <> '' AND CNPJ_CPF is not null"));
									}
									catch
									{
									}
									string sendLogSchedule = APIFinancial.SyncControl(configIntegrador, "Schedule", rowsSchedule).Result;
									if (sendLogSchedule != null && sendLogSchedule.ToLower() == "reset")
									{
										configIntegrador.ActionSchedule = "";
										configIntegrador.DateScheduleSend = null;
										configIntegrador.ScheduleSend = null;
										configIntegrador.Save();
									}
									else if (!string.IsNullOrEmpty(sendLogSchedule))
									{
										configIntegrador.ActionSchedule = sendLogSchedule;
										configIntegrador.Save();
									}
								}
								catch
								{
								}
							}
							else
							{
								try
								{
									int rowsContratos = 0;
									try
									{
										try
										{
											rowsContratos = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(bx.LANCTO||bx.CGC_CPF)) FROM BXD111 bx INNER JOIN emd101 em on (trim(bx.CGC_CPF) = trim(em.cgc_cpf)) INNER JOIN crd111 cr on (bx.cgc_cpf = cr.cgc_cpf AND bx.documento = cr.documento) WHERE bx.VALOR > 0 AND bx.BAIXA is not null"));
										}
										catch
										{
										}
										_ = APIFinancial.SyncControl(configIntegrador, "Contrato Recebido", rowsContratos).Result;
									}
									catch
									{
									}
									rowsContratos = 0;
									try
									{
										rowsContratos = Convert.ToInt32(bd.SQLPiece("SELECT COUNT(DISTINCT(cr.documento||cr.CGC_CPF)) FROM CRD111 cr INNER JOIN emd101 em on (trim(cr.CGC_CPF) = trim(em.cgc_cpf)) WHERE cr.VALOR > 0 AND cr.VENCTO is not null"));
									}
									catch
									{
									}
									string sendLogContrato = APIFinancial.SyncControl(configIntegrador, "Contrato Receber", rowsContratos).Result;
									if (sendLogContrato != null && sendLogContrato.ToLower() == "reset")
									{
										configIntegrador.ActionContract = "";
										configIntegrador.DateFinancialReceiveContrato = null;
										configIntegrador.DateFinancialSendContract = null;
										configIntegrador.Save();
									}
									else if (!string.IsNullOrEmpty(sendLogContrato))
									{
										configIntegrador.ActionContract = sendLogContrato;
										configIntegrador.Save();
									}
								}
								catch
								{
								}
							}
							wr.WriteLine(horarioRemoto.ToString() + " - Verificando Financeiro");
							wr.Flush();
							new List<receberortodontia>();
							new List<receberclinica>();
							new List<recebidoclinica>();
							List<cliente> clientes = new List<cliente>();
							DateTime dataOrto = Convert.ToDateTime("01/01/2000");
							DateTime dataClinicContract = Convert.ToDateTime("01/01/2000");
							DateTime dataClinicContractRecebido = Convert.ToDateTime("01/01/2000");
							if (configIntegrador.DateFinancialSendOrt.HasValue)
							{
								dataOrto = configIntegrador.DateFinancialSendOrt.Value;
							}
							if (configIntegrador.DateFinancialReceiveOrt.HasValue && configIntegrador.DateFinancialSendOrt.HasValue && configIntegrador.DateFinancialReceiveOrt < configIntegrador.DateFinancialSendOrt)
							{
								dataOrto = configIntegrador.DateFinancialReceiveOrt.Value;
							}
							if (!configIntegrador.DateFinancialReceiveOrt.HasValue || !configIntegrador.DateFinancialSendOrt.HasValue)
							{
								dataOrto = Convert.ToDateTime("01/01/2000");
							}
							if (configIntegrador.DateFinancialSendClinic.HasValue && bClinica)
							{
								dataClinicContract = configIntegrador.DateFinancialSendClinic.Value;
							}
							if (configIntegrador.DateFinancialSendContract.HasValue && !bClinica)
							{
								dataClinicContract = configIntegrador.DateFinancialSendContract.Value;
							}
							if (configIntegrador.DateFinancialReceiveClinic.HasValue && bClinica)
							{
								dataClinicContractRecebido = configIntegrador.DateFinancialReceiveClinic.Value;
							}
							if (configIntegrador.DateFinancialReceiveContrato.HasValue && !bClinica)
							{
								dataClinicContractRecebido = configIntegrador.DateFinancialReceiveContrato.Value;
							}
							if (configIntegrador.DateScheduleSend.HasValue && bClinica)
							{
								dateScheduleSend = configIntegrador.DateScheduleSend.Value;
							}
							int YearActual2 = Util.DataHoraAtual().Year;
							new List<cliente>();
							new List<receberortodontia>();
							new List<receberclinica>();
							new List<recebidoclinica>();
							new List<string>();
							dateEmissao = Util.DataHoraAtual();
							if (bClinica && configIntegrador.ActionOrt != "stop")
							{
								dataIni = dataOrto;
								dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
								while (true)
								{
									List<receberortodontia> receberOrto = (from a in bd.ReceberOrtodontias.Where((receberortodontia a) => a.DATA_MODIFICADO > dataIni && a.DATA_MODIFICADO <= dataFim && a.VALOR_PARCELA != null && a.VALOR_PARCELA > (decimal?)0m && a.VENCTO != null).ToList()
										group a by new { a.LANCTO, a.CNPJ_CPF } into a
										select a.FirstOrDefault()).ToList();
									if ((receberOrto == null || receberOrto.Count() == 0) && dataIni.Year >= YearActual2)
									{
										break;
									}
									dataIni = Convert.ToDateTime("01/01/" + dataIni.AddYears(1).Year + " 00:00:00");
									dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
									if (receberOrto == null || receberOrto.Count() <= 0)
									{
										continue;
									}
									List<string> docs = (from a in receberOrto
										group a by a.CNPJ_CPF into a
										select a.Key).ToList();
									if (docs.Count() > 0)
									{
										int ini = 0;
										while (true)
										{
											List<string> docss = docs.Skip(ini).Take(500).ToList();
											if (docss == null || docss.Count() == 0)
											{
												break;
											}
											List<cliente> cli = bd.Clientes.Where((cliente a) => docss.Contains(a.CGC_CPF)).ToList();
											clientes.AddRange(cli);
											ini += 500;
										}
									}
									if (clientes != null && clientes.Count() > 0)
									{
										clientes = (from a in clientes
											group a by a.CGC_CPF into a
											select a.FirstOrDefault()).ToList();
									}
									DateTime dataSendOrto = Convert.ToDateTime("01/01/2000");
									if (configIntegrador.DateFinancialSendOrt.HasValue)
									{
										dataSendOrto = configIntegrador.DateFinancialSendOrt.Value;
									}
									List<receberortodontia> receberOrtoSend = receberOrto.Where((receberortodontia a) => a.DATA_MODIFICADO > dataSendOrto).ToList();
									List<ReceivableRequest> dados = (from rc in receberOrtoSend
										join cl in clientes on rc.CNPJ_CPF.Trim() equals cl.CGC_CPF.Trim()
										join bo in bancoBol on rc.CONTA equals bo.NUM_CONTA into boG
										from bo in boG.DefaultIfEmpty()
										where rc.VALOR_PARCELA.HasValue && rc.VENCTO.HasValue
										select new ReceivableRequest
										{
											AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId,
											CategoryId = 2,
											DateIssue = ((!rc.EMISSAO.HasValue) ? dateEmissao : rc.EMISSAO.Value),
											Document = rc.LANCTO,
											PersonId = Util.SomenteNumeros(rc.CNPJ_CPF).ToSha1(),
											ReferenceId = rc.LANCTO,
											ClinicDateModification = rc.DATA_MODIFICADO,
											Customer = new CustomerRequest
											{
												Name = cl.NOME,
												Document = rc.CNPJ_CPF,
												BirthDay = cl.DT_NASCIMENTO,
												Email = cl.EMAIL,
												Phones = new List<string> { cl.FONE1, cl.FONE2, cl.CELULAR }
											},
											ChartAccountId = 1,
											Description = "Ortodontia",
											Installments = new List<InstallmentRequest>
											{
												new InstallmentRequest
												{
													Amount = rc.VALOR_PARCELA.Value,
													Parcel = 1,
													DueDate = rc.VENCTO.Value,
													Status = InstallmentStatus.Active,
													Boleto = ((bo != null && !string.IsNullOrEmpty(rc.NOSSO_NUMERO)) ? new BoletoRequest
													{
														BarCode = CodigoBarras(null, rc, bo, emp),
														DigitableLine = LinhaDigitavel(null, rc, bo, emp),
														Accept = "N",
														Agency = bo.NUM_AGENCIA,
														Bank = bo.NUM_BANCO,
														BankAccount = bo.NUM_CONTA,
														BeneficiaryCode = bo.NUM_CEDENTE,
														ClientAddressCity = cl.CIDADE,
														ClientAddressComplement = "",
														ClientAddressDistrict = cl.BAIRRO,
														ClientAddressNumber = Convert.ToInt32(0 + Util.SomenteNumeros(cl.NUM_ENDERECO)),
														ClientAddressState = cl.ESTADO,
														ClientAddressStreet = cl.ENDERECO,
														ClientAddressZipCode = cl.CEP,
														ClientDocument = cl.CGC_CPF,
														ClientName = cl.NOME,
														CompanyDocument = emp.CNPJ,
														CompanyName = emp.NOME,
														DateDue = rc.VENCTO,
														DateIssue = ((!rc.EMISSAO.HasValue) ? dateEmissao : rc.EMISSAO.Value),
														DateProcessing = ((!rc.EMISSAO.HasValue) ? dateEmissao : rc.EMISSAO.Value),
														Discount = (rc.DESCONTO_BOLETO.HasValue ? rc.DESCONTO_BOLETO.Value : 0m),
														DocumentNumber = rc.DOCUMENTO,
														Fees = bo.JUROS_MES / 30m * Convert.ToDecimal(rc.VALOR) * 2m / 100m,
														Fine = Convert.ToDecimal(rc.VALOR) * 2m / 100m,
														OurNumber = rc.NOSSO_NUMERO,
														Quantity = null,
														QuantityValue = null,
														Species = "DS",
														TotalAmount = Convert.ToDecimal(rc.VALOR),
														Wallet = bo.CARTEIRA,
														Instruction = bo.INSTRUCAO_1 + ((string.IsNullOrEmpty(bo.INSTRUCAO_1) || (!bo.INSTRUCAO_1.Contains("Mora") && !bo.INSTRUCAO_1.Contains("Juro"))) ? "" : ((bo.JUROS_MES / 30m * Convert.ToDecimal(rc.VALOR) * 2m / 100m > 0m) ? (" R$ " + (bo.JUROS_MES / 30m * Convert.ToDecimal(rc.VALOR) * 2m / 100m).ToString("N2")) : "")) + ((!string.IsNullOrEmpty(bo.INSTRUCAO_2)) ? (Environment.NewLine + bo.INSTRUCAO_2) : "") + ((!string.IsNullOrEmpty(bo.INSTRUCAO_3)) ? (Environment.NewLine + bo.INSTRUCAO_3) : "") + ((!string.IsNullOrEmpty(bo.INSTRUCAO_4)) ? (Environment.NewLine + bo.INSTRUCAO_4) : "")
													} : null)
												}
											},
											Status = BillStatus.Active
										} into a
										orderby a.ClinicDateModification
										select a).ToList();
									dados.ForEach(delegate(ReceivableRequest a)
									{
										a.Customer.Phones = a.Customer.Phones.Where((string b) => !string.IsNullOrEmpty(b)).ToList();
									});
									_ = APIFinancial.SyncSend(configIntegrador, dados, null, wr).Result;
									if (!(configIntegrador.ActionOrt != "stop"))
									{
										continue;
									}
									DateTime dataRecOrto = Convert.ToDateTime("01/01/2000");
									if (configIntegrador.DateFinancialReceiveOrt.HasValue)
									{
										dataRecOrto = configIntegrador.DateFinancialReceiveOrt.Value;
									}
									List<receberortodontia> recebidoOrtoSend = receberOrto.Where((receberortodontia a) => a.DATA_MODIFICADO > dataRecOrto).ToList();
									APIFinancial.SyncSendReceived(receivableRequests: (from a in (from rc in recebidoOrtoSend
											join cl in clientes on rc.CNPJ_CPF.Trim() equals cl.CGC_CPF.Trim()
											select new { rc, cl }).Where(_003C_003Eh__TransparentIdentifier0 =>
										{
											int result2;
											if (_003C_003Eh__TransparentIdentifier0.rc.VALOR.HasValue)
											{
												decimal? vALOR = _003C_003Eh__TransparentIdentifier0.rc.VALOR;
												if ((vALOR.GetValueOrDefault() > default(decimal)) & vALOR.HasValue)
												{
													result2 = (_003C_003Eh__TransparentIdentifier0.rc.DATA_PAGTO.HasValue ? 1 : 0);
													goto IL_0056;
												}
											}
											result2 = 0;
											goto IL_0056;
											IL_0056:
											return (byte)result2 != 0;
										}).Select(_003C_003Eh__TransparentIdentifier0 =>
										{
											SyncInstallmentEntryRequestItem obj21 = new SyncInstallmentEntryRequestItem
											{
												Document = _003C_003Eh__TransparentIdentifier0.rc.LANCTO,
												Parcel = 1,
												PersonId = Util.SomenteNumeros(_003C_003Eh__TransparentIdentifier0.rc.CNPJ_CPF).ToSha1(),
												DateIssue = _003C_003Eh__TransparentIdentifier0.rc.DATA_PAGTO.Value
											};
											decimal value = _003C_003Eh__TransparentIdentifier0.rc.VALOR.Value;
											decimal? vALOR_PARCELA = _003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA;
											obj21.Rebate = (((value > vALOR_PARCELA.GetValueOrDefault()) & vALOR_PARCELA.HasValue) ? _003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA.Value : _003C_003Eh__TransparentIdentifier0.rc.VALOR.Value);
											decimal value2 = _003C_003Eh__TransparentIdentifier0.rc.VALOR.Value;
											vALOR_PARCELA = _003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA;
											obj21.Discount = (((value2 < vALOR_PARCELA.GetValueOrDefault()) & vALOR_PARCELA.HasValue) ? (_003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA.Value - _003C_003Eh__TransparentIdentifier0.rc.VALOR.Value) : 0m);
											obj21.Fine = default(decimal);
											decimal value3 = _003C_003Eh__TransparentIdentifier0.rc.VALOR.Value;
											vALOR_PARCELA = _003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA;
											obj21.Interest = (((value3 > vALOR_PARCELA.GetValueOrDefault()) & vALOR_PARCELA.HasValue) ? (_003C_003Eh__TransparentIdentifier0.rc.VALOR.Value - _003C_003Eh__TransparentIdentifier0.rc.VALOR_PARCELA.Value) : 0m);
											obj21.CategoryId = 2;
											obj21.Status = InstallmentStatus.PaidOff;
											obj21.ClinicDateModification = _003C_003Eh__TransparentIdentifier0.rc.DATA_MODIFICADO;
											return obj21;
										})
										orderby a.ClinicDateModification
										select a).ToList(), configIntegrador: configIntegrador);
								}
							}
							new List<receberortodontia>();
							new List<cliente>();
							new List<cliente>();
							new List<string>();
							if ((bClinica && configIntegrador.ActionClinic != "stop") || (!bClinica && configIntegrador.ActionContract != "stop"))
							{
								dataIni = dataClinicContract;
								dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
								while (true)
								{
									List<receberclinica> receberClinicContract = bd.ReceberClinicas.Where((receberclinica a) => a.MODIFICADO > dataIni && a.MODIFICADO <= dataFim).ToList();
									if ((receberClinicContract == null || receberClinicContract.Count() == 0) && dataIni.Year >= YearActual2)
									{
										break;
									}
									dataIni = Convert.ToDateTime("01/01/" + dataIni.AddYears(1).Year + " 00:00:00");
									dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
									new List<string>();
									if (receberClinicContract == null || receberClinicContract.Count() <= 0)
									{
										continue;
									}
									clientes = bd.Clientes.ToList();
									List<ReceivableRequest> dados2 = (from _003C_003Eh__TransparentIdentifier2 in (from rc in receberClinicContract
											join cl in clientes on rc.CGC_CPF.Trim() equals cl.CGC_CPF.Trim()
											join bo in bancoBol on rc.CONTA equals bo.NUM_CONTA into boG
											from bo in boG.DefaultIfEmpty()
											select new { _003C_003Eh__TransparentIdentifier1, bo }).Where(_003C_003Eh__TransparentIdentifier2 =>
										{
											int result;
											if (_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR > 0m)
											{
												_ = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VENCTO;
												result = 1;
											}
											else
											{
												result = 0;
											}
											return (byte)result != 0;
										})
										select new ReceivableRequest
										{
											AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Financial").AccountId,
											CategoryId = (bClinica ? 1 : 3),
											DateIssue = dateEmissao,
											Document = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.DOCUMENTO,
											PersonId = Util.SomenteNumeros(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.CGC_CPF).ToSha1(),
											ReferenceId = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.DOCUMENTO,
											Status = BillStatus.Active,
											ChartAccountId = 1,
											ClinicDateModification = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.MODIFICADO,
											Customer = new CustomerRequest
											{
												Name = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.NOME,
												Document = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.CGC_CPF,
												BirthDay = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.DT_NASCIMENTO,
												Email = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.EMAIL,
												Phones = new List<string>
												{
													_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.FONE1,
													_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.FONE2,
													_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.CELULAR
												}
											},
											Description = (bClinica ? "Particular" : "Contrato"),
											Installments = new List<InstallmentRequest>
											{
												new InstallmentRequest
												{
													Amount = Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR),
													Parcel = 1,
													DueDate = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VENCTO,
													Status = InstallmentStatus.Active,
													Boleto = ((_003C_003Eh__TransparentIdentifier2.bo != null && !string.IsNullOrEmpty(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.NOSSONUMERO)) ? new BoletoRequest
													{
														BarCode = CodigoBarras(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc, null, _003C_003Eh__TransparentIdentifier2.bo, emp),
														DigitableLine = LinhaDigitavel(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc, null, _003C_003Eh__TransparentIdentifier2.bo, emp),
														Accept = "N",
														Agency = _003C_003Eh__TransparentIdentifier2.bo.NUM_AGENCIA,
														Bank = _003C_003Eh__TransparentIdentifier2.bo.NUM_BANCO,
														BankAccount = _003C_003Eh__TransparentIdentifier2.bo.NUM_CONTA,
														BeneficiaryCode = _003C_003Eh__TransparentIdentifier2.bo.NUM_CEDENTE,
														ClientAddressCity = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.CIDADE,
														ClientAddressComplement = "",
														ClientAddressDistrict = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.BAIRRO,
														ClientAddressNumber = Convert.ToInt32(0 + Util.SomenteNumeros(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.NUM_ENDERECO)),
														ClientAddressState = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.ESTADO,
														ClientAddressStreet = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.ENDERECO,
														ClientAddressZipCode = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.CEP,
														ClientDocument = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.CGC_CPF,
														ClientName = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.cl.NOME,
														CompanyDocument = emp.CNPJ,
														CompanyName = emp.NOME,
														DateDue = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VENCTO,
														DateIssue = ((!_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.EMISSAO.HasValue) ? dateEmissao : _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.EMISSAO.Value),
														DateProcessing = ((!_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.EMISSAO.HasValue) ? dateEmissao : _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.EMISSAO.Value),
														Discount = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.DESCONTOS.Value,
														DocumentNumber = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.DOCUMENTO,
														Fees = _003C_003Eh__TransparentIdentifier2.bo.JUROS_MES / 30m * Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR) * 2m / 100m,
														Fine = Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR) * 2m / 100m,
														OurNumber = _003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.NOSSONUMERO,
														Quantity = null,
														QuantityValue = null,
														Species = "DS",
														TotalAmount = Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR),
														Wallet = _003C_003Eh__TransparentIdentifier2.bo.CARTEIRA,
														Instruction = _003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_1 + ((string.IsNullOrEmpty(_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_1) || (!_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_1.Contains("Mora") && !_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_1.Contains("Juro"))) ? "" : ((_003C_003Eh__TransparentIdentifier2.bo.JUROS_MES / 30m * Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR) * 2m / 100m > 0m) ? (" R$ " + (_003C_003Eh__TransparentIdentifier2.bo.JUROS_MES / 30m * Convert.ToDecimal(_003C_003Eh__TransparentIdentifier2._003C_003Eh__TransparentIdentifier1._003C_003Eh__TransparentIdentifier0.rc.VALOR) * 2m / 100m).ToString("N2")) : "")) + ((!string.IsNullOrEmpty(_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_2)) ? (Environment.NewLine + _003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_2) : "") + ((!string.IsNullOrEmpty(_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_3)) ? (Environment.NewLine + _003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_3) : "") + ((!string.IsNullOrEmpty(_003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_4)) ? (Environment.NewLine + _003C_003Eh__TransparentIdentifier2.bo.INSTRUCAO_4) : "")
													} : null)
												}
											}
										} into a
										orderby a.ClinicDateModification
										select a).ToList();
									dados2.ForEach(delegate(ReceivableRequest a)
									{
										a.Customer.Phones = a.Customer.Phones.Where((string b) => !string.IsNullOrEmpty(b)).ToList();
									});
									_ = APIFinancial.SyncSend(configIntegrador, dados2, bClinica, wr).Result;
								}
							}
							new List<cliente>();
							new List<cliente>();
							new List<string>();
							if ((bClinica && configIntegrador.ActionClinic != "stop") || (!bClinica && configIntegrador.ActionContract != "stop"))
							{
								dataIni = Convert.ToDateTime("01/01/2000");
								dataFim = Convert.ToDateTime("31/12/2022");
								bd.RecebidosClinicas.Where((recebidoclinica a) => a.MODIFICADO >= dataIni && a.MODIFICADO <= dataFim).ToList();
								dataIni = dataClinicContractRecebido;
								dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
								while (true)
								{
									List<recebidoclinica> recebidoClinicContract = bd.RecebidosClinicas.Where((recebidoclinica a) => a.MODIFICADO > dataIni && a.MODIFICADO <= dataFim).ToList();
									if ((recebidoClinicContract == null || recebidoClinicContract.Count() == 0) && dataIni.Year >= YearActual2)
									{
										break;
									}
									dataIni = Convert.ToDateTime("01/01/" + dataIni.AddYears(1).Year + " 00:00:00");
									dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
									if (recebidoClinicContract != null && recebidoClinicContract.Count() > 0)
									{
										clientes = bd.Clientes.ToList();
										APIFinancial.SyncSendReceived(receivableRequests: (from rc in recebidoClinicContract
											join cl in clientes on rc.CGC_CPF.Trim() equals cl.CGC_CPF.Trim()
											select new SyncInstallmentEntryRequestItem
											{
												Document = rc.DOCUMENTO,
												Parcel = 1,
												PersonId = Util.SomenteNumeros(rc.CGC_CPF).ToSha1(),
												DateIssue = rc.BAIXA.Value,
												Rebate = Convert.ToDecimal((rc.VALOR > rc.VR_PARCELA) ? rc.VR_PARCELA : rc.VALOR),
												Discount = Convert.ToDecimal((!(rc.VALOR < rc.VR_PARCELA)) ? new decimal?(default(decimal)) : (rc.VR_PARCELA - rc.VALOR)),
												Fine = default(decimal),
												Interest = Convert.ToDecimal((!(rc.VALOR > rc.VR_PARCELA)) ? new decimal?(default(decimal)) : (rc.VALOR - rc.VR_PARCELA)),
												CategoryId = (bClinica ? 1 : 3),
												Status = InstallmentStatus.PaidOff,
												ClinicDateModification = rc.MODIFICADO
											} into a
											orderby a.ClinicDateModification
											select a).ToList(), configIntegrador: configIntegrador, bClinic: bClinica);
									}
								}
							}
							DateTime? DateFinancialReceived = Util.DataHoraAtual().AddMonths(-1);
							wr.WriteLine(horarioRemoto.ToString() + " - Buscando Recebimento Online");
							wr.Flush();
							List<SyncInsallmentEntryResponse> recebido = APIFinancial.SyncReceive(configIntegrador, DateFinancialReceived, wr).Result;
							wr.WriteLine(horarioRemoto.ToString() + " - Recebimentos: " + (recebido?.Count() ?? 0));
							wr.Flush();
							try
							{
								if (recebido != null && recebido.Count() > 0)
								{
									List<recebidobaixa> recebidobaixas2 = recebido.Select((SyncInsallmentEntryResponse te) => new recebidobaixa
									{
										Confirmed = false,
										EntryId = te.EntryId,
										CustomerDocument = Util.FormataCPFCNPJ(te.CustomerDocument),
										Document = te.Document,
										ReceivedDate = te.CreatedAt.Value.Date,
										DatabaseType = te.CategoryName,
										ReceivedValue = te.Amount,
										ParcelValue = te.Amount,
										DueDate = te.DueDate.Value.Date
									}).ToList();
									recebidobaixas2 = ((!bClinica) ? recebidobaixas2.Where((recebidobaixa a) => a.DatabaseType.ToLower() == "contrato").ToList() : recebidobaixas2.Where((recebidobaixa a) => a.DatabaseType.ToLower() == "clínico" || a.DatabaseType.ToLower() == "ortodontia").ToList());
									BaixaContasReceber(bd, recebidobaixas2, configIntegrador, bClinica);
								}
							}
							catch (Exception ex)
							{
								wr.WriteLine(horarioRemoto.ToString() + " -> Erro Baixa Online: " + ex.ToString());
								wr.Flush();
							}
						}
						catch (Exception erro4)
						{
							wr.WriteLine(horarioRemoto.ToString() + " -> Erro Financeiro: " + file + " -> " + erro4.ToString());
							wr.Flush();
						}
						try
						{
							int YearActual = Util.DataHoraAtual().Year;
							if (!bClinica || !(configIntegrador.ActionSchedule != "stop"))
							{
								continue;
							}
							wr.WriteLine(horarioRemoto.ToString() + " - Verificando Agendamento");
							wr.Flush();
							dataIni = dateScheduleSend;
							dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
							while (true)
							{
								List<agenda> agenda3 = bd.Agendas.Where((agenda a) => !string.IsNullOrEmpty(a.CNPJ_CPF) && a.MODIFICADO > dataIni && a.MODIFICADO <= dataFim).ToList();
								if ((agenda3 == null || agenda3.Count() == 0) && dataIni.Year >= YearActual)
								{
									break;
								}
								dataIni = Convert.ToDateTime("01/01/" + dataIni.AddYears(1).Year + " 00:00:00");
								dataFim = Convert.ToDateTime("31/12/" + dataIni.Year + " 23:59:59");
								if (agenda3 == null || agenda3.Count() <= 0)
								{
									continue;
								}
								agenda3 = agenda3.Where((agenda a) => a != null).ToList();
								if (agenda3 == null || agenda3.Count() <= 0)
								{
									continue;
								}
								await APISchedule.SyncSend(schedules: (from ag in agenda3
									where ag != null
									select new ScheduleRequestLocal
									{
										AccountId = configIntegrador.Tokens.FirstOrDefault((TokenAPI a) => a.ApiName == "Schedule").AccountId,
										PersonId = Util.SomenteNumeros(ag.CNPJ_CPF).ToSha1(),
										ReferenceId = ag.LANCTO + "_" + ag.LINHA + "_" + ag.COLUNA,
										Responsible = ag.RESPONSAVEL,
										ScheduledDate = Convert.ToDateTime(ag.DATA.Value.ToShortDateString() + " " + ag.HORA),
										ClinicDateModification = ag.MODIFICADO
									} into a
									orderby a.ClinicDateModification
									select a).ToList(), configIntegrador: configIntegrador);
							}
						}
						catch (Exception erro3)
						{
							wr.WriteLine(horarioRemoto.ToString() + " -> Erro Agendamento: " + file + " -> " + erro3.ToString());
							wr.Flush();
						}
						goto end_IL_059b;
						end_IL_060a:;
					}
					end_IL_059b:;
				}
				catch (Exception erro2)
				{
					wr.WriteLine(horarioRemoto.ToString() + " -> Erro Abrir BD: " + file + " -> " + erro2.ToString());
					wr.Flush();
				}
			}
		}
		catch (Exception ex2)
		{
			Exception erro = ex2;
			try
			{
				wr.WriteLine(horarioRemoto.ToString() + " -> Erro Execução Tarefa 3: " + erro.Message + " Erro Geral: " + erro.ToString());
				wr.Flush();
			}
			catch
			{
			}
		}
	}

	private string LinhaDigitavel(receberclinica receber, receberortodontia receberOrto, banco banc, empresa emp)
	{
		string text = CodigoBarras(receber, receberOrto, banc, emp);
		string text2 = "";
		if (text != "")
		{
			text2 = Util.LinhaDigitavel(text);
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "";
		}
		return text2;
	}

	private string CodigoBarras(receberclinica receber, receberortodontia receberOrto, banco banc, empresa emp)
	{
		try
		{
			string text = banc.NUM_BANCO.FormataBanco(3, "N");
			string text2 = text + "9" + Util.FatorVencimento(receber?.VENCTO ?? receberOrto.VENCTO.Value).ToString().FormataBanco(4, "N") + Util.SomenteNumeros((receber?.VALOR ?? receberOrto.VALOR.Value).ToString("N2")).FormataBanco(10, "N");
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = ((receber != null) ? receber.NOSSONUMERO : receberOrto.NOSSO_NUMERO);
			if (text == "001" || text == "237" || text == "341")
			{
				text2 += text5;
				text4 = Util.DigitoModulo11(text2).ToString();
			}
			else
			{
				switch (text)
				{
				case "033":
					text2 = text2 + "9" + banc.NUM_CEDENTE + text6 + "0" + banc.CARTEIRA;
					text4 = Util.DigitoModulo11(text2).ToString();
					if (text4 == "0")
					{
						text4 = "1";
					}
					break;
				case "104":
					text5 = banc.NUM_CEDENTE + Util.DigitoModulo11(banc.NUM_CEDENTE) + text6.Substring(2, 3) + text6.Substring(0, 1) + text6.Substring(5, 3) + text6.Substring(1, 1) + text6.Substring(8, 8);
					text3 = Util.DigitoModulo11(text5).ToString();
					text2 += text5;
					text4 = Util.DigitoModulo11(text2 + text3).ToString();
					if (text4 == "0")
					{
						text4 = "1";
					}
					break;
				case "748":
					text5 = "11" + text6.Substring(0, 2) + text6.Substring(3, 6) + text6.Substring(10, 1) + banc.NUM_AGENCIA.FormataBanco(4, "N") + banc.DIG_AGENCIA + banc.NUM_CEDENTE + "10";
					text3 = Util.DigitoModulo11(text5).ToString();
					text2 += text5;
					text4 = Util.DigitoModulo11(text2 + text3).ToString();
					if (text4 == "0")
					{
						text4 = "1";
					}
					break;
				case "756":
					text5 = banc.MODALIDADE + banc.NUM_CEDENTE + text6 + "001";
					text3 = Util.DigitoModulo11(text5).ToString();
					text2 = text2 + banc.CARTEIRA + banc.NUM_AGENCIA.FormataBanco(4, "N") + text5;
					text4 = Util.DigitoModulo11(text2 + text3).ToString();
					if (text4 == "0")
					{
						text4 = "1";
					}
					break;
				}
			}
			string text7 = text2.Substring(0, 4) + text4 + text2.Substring(4, text2.Length - 4) + text3;
			if (text7.Length != 44)
			{
				text7 = "";
			}
			return text7;
		}
		catch
		{
			return "";
		}
	}

	private async void BaixaContasReceber(Contexto bd, List<recebidobaixa> ret, ConfigIntegrador configIntegrador, bool bClinica)
	{
		try
		{
			if (ret == null || ret.Count() == 0)
			{
				return;
			}
			datamovimento mov = bd.DataMovimentos.FirstOrDefault((datamovimento a) => a.ABRIU == "S" && a.FECHOU == "N");
			if (mov == null)
			{
				return;
			}
			wr.WriteLine(" Movimento: " + mov.FECHOU);
			wr.Flush();
			caixa caixa2 = bd.Caixas.FirstOrDefault((caixa a) => a.DATA == mov.DATA);
			if (caixa2 == null)
			{
				return;
			}
			wr.WriteLine(" Caixa: " + caixa2.LANCTO);
			wr.Flush();
			DateTime dataMovimento = mov.DATA;
			List<string> docs = (from a in ret
				group a by a.CustomerDocument into a
				select a.Key).ToList();
			List<cliente> clis = bd.Clientes.Where((cliente a) => docs.Contains(a.CGC_CPF)).ToList();
			DateTime dataAtual = Util.DataHoraAtual();
			formapagamento formaManut = bd.FormasPagamentos.FirstOrDefault((formapagamento a) => a.MANUTENCAO_BANCO == "S");
			formapagamento formaPart = bd.FormasPagamentos.FirstOrDefault((formapagamento a) => a.BAIXA_BANCO == "S");
			foreach (recebidobaixa item in ret)
			{
				string tipoDocumento = "";
				try
				{
					cliente cli = null;
					config conf = bd.Configs.FirstOrDefault();
					recebidoclinica rec = new recebidoclinica();
					bool bBaixa = false;
					string DOCUMENTO_CX = "";
					if (bClinica && item.DatabaseType.ToLower() == "ortodontia")
					{
						receberortodontia recO = bd.ReceberOrtodontias.FirstOrDefault((receberortodontia a) => a.CNPJ_CPF == item.CustomerDocument && a.LANCTO == item.Document && a.VALOR_PARCELA == (decimal?)item.ParcelValue && a.VENCTO == item.DueDate);
						cli = clis.FirstOrDefault((cliente a) => a.CGC_CPF == item.CustomerDocument);
						if (recO == null || cli == null)
						{
							continue;
						}
						if (recO.DATA_PAGTO.HasValue)
						{
							item.Confirmed = true;
							continue;
						}
						if (formaManut != null)
						{
							tipoDocumento = formaManut.CODIGO.ToString();
						}
						DOCUMENTO_CX = recO.LANCTO;
						recO.DATA_PAGTO = item.ReceivedDate;
						recO.VALOR_CALCULADO = item.ReceivedValue;
						recO.VALOR = item.ReceivedValue;
						recO.CAMPOX = "1";
						recO.TERMINAL = caixa2.TERMINAL;
						recO.MOTIVO_RECEBER = "";
						recO.TIPO_PAGTO = tipoDocumento;
						recO.AUTORIZA_RECEBER = "SISTEMA";
						bd.ReceberOrtodontias.Attach(recO);
						bd.Entry(recO).State = EntityState.Modified;
						bBaixa = true;
						goto IL_10c3;
					}
					if ((!bClinica || !(item.DatabaseType.ToLower() == "clínico")) && (bClinica || !(item.DatabaseType.ToLower() == "contrato")))
					{
						goto IL_10c3;
					}
					wr.WriteLine(" Base Clinico");
					wr.Flush();
					wr.WriteLine(" CPF:" + item.CustomerDocument + " DOCUMENTO: " + item.Document + " VALOR: " + item.ParcelValue + " VENCIMENTO: " + item.DueDate.ToString());
					wr.Flush();
					receberclinica arec = bd.ReceberClinicas.Where((receberclinica a) => a.CGC_CPF == item.CustomerDocument && a.DOCUMENTO == item.Document && a.VALOR == item.ParcelValue && a.VENCTO == item.DueDate).FirstOrDefault();
					if (arec == null)
					{
						wr.WriteLine(" Não encontrou financeiro");
						wr.Flush();
						continue;
					}
					wr.WriteLine(" Encontrou financeiro");
					wr.Flush();
					cli = clis.FirstOrDefault((cliente a) => a.CGC_CPF == item.CustomerDocument);
					if (cli == null)
					{
						wr.WriteLine(" Não encontrou cliente");
						wr.Flush();
						continue;
					}
					wr.WriteLine(" Encontrou Contas Receber ");
					wr.Flush();
					recebidoclinica jaRec = bd.RecebidosClinicas.FirstOrDefault((recebidoclinica a) => a.CGC_CPF == item.CustomerDocument && a.DOCUMENTO == item.Document && a.VENCTO == item.DueDate);
					if (jaRec != null)
					{
						item.Confirmed = true;
						continue;
					}
					wr.WriteLine(" Não está baixado ");
					wr.Flush();
					conf.ULT_BAIXA++;
					if (formaPart != null)
					{
						tipoDocumento = formaPart.CODIGO.ToString();
					}
					rec.LANCTO = conf.ULT_BAIXA.ToString();
					DOCUMENTO_CX = rec.LANCTO;
					rec.CGC_CPF = item.CustomerDocument;
					rec.DOCUMENTO = item.Document;
					rec.VR_PARCELA = item.ParcelValue;
					rec.VALOR = item.ReceivedValue;
					rec.VENCTO = arec.VENCTO;
					rec.BAIXA = dataMovimento;
					rec.TRANSMISSAO = dataMovimento;
					rec.TIPO_DOC = arec.TIPO_DOC;
					rec.DUPLICATA = arec.DUPLICATA;
					rec.PARCELA = arec.PARCELA;
					rec.RESPONSAVEL = arec.RESPONSAVEL;
					rec.MODIFICADO = dataMovimento;
					rec.USUARIO = caixa2.USUARIO;
					rec.TERMINAL = caixa2.TERMINAL;
					rec.GRUPO = arec.GRUPO;
					rec.NOME_GRUPO = arec.NOME_GRUPO;
					rec.COD_CAIXA = tipoDocumento;
					rec.CAMPOX = "1";
					rec.LOJA = cli.LOJA;
					rec.VR_CALCULADO = item.ReceivedValue;
					rec.MOTIVO = "";
					wr.WriteLine(" Baixando");
					wr.Flush();
					bd.RecebidosClinicas.Add(rec);
					bd.Entry(rec).State = EntityState.Added;
					wr.WriteLine(" Adicionado para Baixar");
					wr.Flush();
					bBaixa = true;
					goto IL_10c3;
					IL_10c3:
					if (bBaixa)
					{
						wr.WriteLine(" Lançando no caixa");
						wr.Flush();
						caixa cx = new caixa
						{
							HISTORICO = "REC APP - " + item.Document + " - " + cli.NOME
						};
						if (cx.HISTORICO.Length > 50)
						{
							cx.HISTORICO = cx.HISTORICO.Substring(0, 50);
						}
						cx.TIPO = tipoDocumento;
						cx.CALCULO = "+";
						cx.VALOR = item.ReceivedValue;
						cx.PERIODO = "1";
						cx.DOCUMENTO = DOCUMENTO_CX;
						cx.LOTE = "9";
						cx.RESPONSAVEL = "00";
						cx.HORA = dataAtual.ToShortTimeString();
						cx.TERMINAL = caixa2.TERMINAL;
						wr.WriteLine("Valor Parcela: " + item.ParcelValue);
						wr.Flush();
						cx.VLR_BRUTO = Convert.ToDecimal(item.ParcelValue);
						cx.FECHAR_DIRETO = "N";
						conf.ULT_LANC_CAIXA++;
						cx.LANCTO = conf.ULT_LANC_CAIXA.ToString();
						cx.DATA = dataMovimento;
						cx.TRANSMISSAO = dataMovimento;
						cx.MODIFICADO = dataMovimento;
						cx.USUARIO = caixa2.USUARIO;
						cx.LOJA = cli.LOJA;
						wr.WriteLine(" Salvando Config");
						wr.Flush();
						bd.Configs.Attach(conf);
						bd.Entry(conf).State = EntityState.Modified;
						wr.WriteLine(" Adicionado para salvar config");
						wr.Flush();
						wr.WriteLine(" Salvando Caixa");
						wr.Flush();
						bd.Caixas.Add(cx);
						bd.Entry(cx).State = EntityState.Added;
						wr.WriteLine(" Adicionado para salvar Caixa");
						wr.Flush();
						bd.SaveChanges();
						wr.WriteLine(" Salvou no BD");
						wr.Flush();
						item.Confirmed = true;
					}
				}
				catch (DbEntityValidationException e)
				{
					foreach (DbEntityValidationResult eve in e.EntityValidationErrors)
					{
						wr.WriteLine("Entity of type \"{0}\" in the state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
						wr.Flush();
						foreach (DbValidationError ve2 in eve.ValidationErrors)
						{
							wr.WriteLine("- Property: \"{0}\", Error: \"{1}\"", ve2.PropertyName, ve2.ErrorMessage);
							wr.Flush();
						}
						foreach (DbValidationError ve in eve.ValidationErrors)
						{
							wr.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"", ve.PropertyName, eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName), ve.ErrorMessage);
							wr.Flush();
						}
					}
				}
				catch (Exception erro2)
				{
					wr.WriteLine("Erro Baixando: " + item.EntryId + " -> " + erro2.Message);
					wr.Flush();
					wr.WriteLine("Erro Baixando: " + erro2.ToString());
					wr.Flush();
					if (erro2.InnerException != null)
					{
						wr.WriteLine("Erro Baixando: " + erro2.InnerException.Message);
						wr.Flush();
					}
				}
			}
			await APIFinancial.SyncReceiveConfirmed(configIntegrador, ret);
		}
		catch (Exception ex)
		{
			Exception erro = ex;
			wr.WriteLine("Erro Geral Confirmando Baixa: " + erro.Message);
			wr.Flush();
		}
	}

	private void backgroundWorker3_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
	}

	private void backgroundWorker3_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (dents == null || dents.Count() > 0)
		{
		}
		try
		{
			Random random = new Random();
			timer3.Interval = random.Next(900000, 1200000);
			timer3.Enabled = true;
		}
		catch
		{
			timer3.Interval = 30000;
			timer3.Enabled = true;
		}
	}

	private void timer3_Tick(object sender, EventArgs e)
	{
		Hide();
		if (!backgroundWorker3.IsBusy)
		{
			timer3.Enabled = false;
			wr.WriteLine("Chamando Tarefa Financeiro");
			wr.Flush();
			backgroundWorker3.RunWorkerAsync();
		}
	}

	private void timer4_Tick(object sender, EventArgs e)
	{
		horarioRemoto = horarioRemoto.AddSeconds(1.0);
	}

	private void timer5_Tick(object sender, EventArgs e)
	{
		try
		{
			wr.WriteLine(horarioRemoto.ToString() + " -> Atualizando Horário.");
			wr.Flush();
			horarioRemoto = Util.DataHoraAtual();
			wr.WriteLine(horarioRemoto.ToString() + " -> Horário Atualizado.");
			wr.Flush();
		}
		catch
		{
		}
	}

	private void timer6_Tick(object sender, EventArgs e)
	{
		timer6.Enabled = false;
		Application.Exit();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(psODCIntegrador.frmIntegrador));
		this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.timer2 = new System.Windows.Forms.Timer(this.components);
		this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.label1 = new System.Windows.Forms.Label();
		this.backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
		this.timer3 = new System.Windows.Forms.Timer(this.components);
		this.timer4 = new System.Windows.Forms.Timer(this.components);
		this.timer5 = new System.Windows.Forms.Timer(this.components);
		this.timer6 = new System.Windows.Forms.Timer(this.components);
		base.SuspendLayout();
		this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker1_DoWork);
		this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(backgroundWorker1_RunWorkerCompleted);
		this.timer2.Interval = 1000;
		this.timer2.Tick += new System.EventHandler(timer2_Tick);
		this.backgroundWorker2.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker2_DoWork);
		this.backgroundWorker2.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(backgroundWorker2_RunWorkerCompleted);
		this.timer1.Interval = 60000;
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Tahoma", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Green;
		this.label1.Location = new System.Drawing.Point(64, 31);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(178, 25);
		this.label1.TabIndex = 0;
		this.label1.Text = "Integrador ODC";
		this.backgroundWorker3.DoWork += new System.ComponentModel.DoWorkEventHandler(backgroundWorker3_DoWork);
		this.backgroundWorker3.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(backgroundWorker3_RunWorkerCompleted);
		this.timer3.Interval = 1000;
		this.timer3.Tick += new System.EventHandler(timer3_Tick);
		this.timer4.Interval = 1000;
		this.timer4.Tick += new System.EventHandler(timer4_Tick);
		this.timer5.Interval = 300000;
		this.timer5.Tick += new System.EventHandler(timer5_Tick);
		this.timer6.Interval = 1000;
		this.timer6.Tick += new System.EventHandler(timer6_Tick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.GreenYellow;
		base.ClientSize = new System.Drawing.Size(317, 90);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmIntegrador";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Integrador ODC";
		base.Load += new System.EventHandler(Form1_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
