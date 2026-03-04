using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;

namespace AXONupdate;

public class Main : Form
{
	private string serviceName = "AXONservice";

	private string baseDir;

	private string updateDir;

	private IContainer components;

	public RichTextBox richTextBoxConsole;

	private Label labelTitle;

	public Main()
	{
		InitializeComponent();
		baseDir = ((!string.IsNullOrEmpty(baseDir)) ? baseDir : AppDomain.CurrentDomain.BaseDirectory);
		updateDir = baseDir + "update\\";
		new Thread(ThreadConfig).Start();
	}

	private void ThreadConfig()
	{
		Thread.Sleep(5000);
		try
		{
			if (Directory.Exists(updateDir))
			{
				Invoke((MethodInvoker)delegate
				{
					richTextBoxConsole.AppendText("\nAtualizando o sistema! Por vafor, aguarde...");
				});
				UpdateClient(baseDir, updateDir);
				Thread.Sleep(5000);
			}
		}
		catch (Exception e)
		{
			string errorMsg = "[ERRO] Não foi possível efetuar a atualização do sistema.";
			RecordLog(errorMsg + " Detalhes: " + e.Message);
			Invoke((MethodInvoker)delegate
			{
				richTextBoxConsole.AppendText("\n" + errorMsg);
			});
			Thread.Sleep(5000);
		}
		finally
		{
			Environment.Exit(0);
		}
	}

	private void KillAllProcessAndService()
	{
		ServiceController serviceCtrl = new ServiceController(serviceName);
		if (serviceCtrl.Status == ServiceControllerStatus.Running)
		{
			serviceCtrl.Stop();
			Invoke((MethodInvoker)delegate
			{
				richTextBoxConsole.AppendText("\nO serviço " + serviceName + " foi interrompido com sucesso!");
			});
		}
		Process[] processesByName = Process.GetProcessesByName("AXON");
		foreach (Process obj in processesByName)
		{
			obj.Kill();
			obj.WaitForExit();
		}
	}

	private void CreateUpdatedDateFile()
	{
		try
		{
			StreamWriter streamWriter = new StreamWriter(baseDir + "AXONupdate.txt", append: false);
			streamWriter.WriteLine(default(DateTime).ToString("yyyy-MM-ddTHH:mm:ss"));
			streamWriter.Close();
		}
		catch (Exception e)
		{
			RecordLog("[ERRO] Não foi possível criar arquivo com a data de atualização. Detalhes: " + e.Message);
		}
	}

	private void StartService()
	{
		ServiceController serviceCtrl = new ServiceController(serviceName);
		if (serviceCtrl.Status == ServiceControllerStatus.Stopped)
		{
			serviceCtrl.Start();
			Invoke((MethodInvoker)delegate
			{
				richTextBoxConsole.AppendText("\nO serviço " + serviceName + " foi inicializado com sucesso!");
			});
		}
	}

	private void UpdateClient(string baseDir, string updateDir)
	{
		KillAllProcessAndService();
		Directory.EnumerateFiles(baseDir).Select(Path.GetFileName);
		foreach (string updateFile in Directory.EnumerateFiles(updateDir).Select(Path.GetFileName))
		{
			string baseFilePath = baseDir + updateFile;
			string updateFilePath = updateDir + updateFile;
			if (!File.Exists(baseFilePath))
			{
				continue;
			}
			string baseFileVersionStr = FileVersionInfo.GetVersionInfo(baseFilePath).FileVersion;
			string updateFileVersionStr = FileVersionInfo.GetVersionInfo(updateFilePath).FileVersion;
			if (!string.IsNullOrEmpty(baseFileVersionStr) && !string.IsNullOrEmpty(updateFileVersionStr))
			{
				Version baseFileVersion = Version.Parse(baseFileVersionStr);
				if (Version.Parse(updateFileVersionStr).CompareTo(baseFileVersion) > 0 && !updateFile.ToUpper().Contains(".FDB") && !updateFile.ToUpper().Contains(".CONFIG") && !updateFile.ToUpper().Contains("AXONUPDATE.EXE"))
				{
					File.Copy(updateFilePath, baseFilePath, overwrite: true);
					RecordLog("[UPDATE] Arquivo " + updateFile.ToUpper() + " atualizado com sucesso!");
				}
			}
		}
		Directory.Delete(updateDir, recursive: true);
		CreateUpdatedDateFile();
		StartService();
	}

	private void RecordLog(string message)
	{
		StreamWriter writer = null;
		try
		{
			string file = baseDir + "AXONclient.log";
			if (!File.Exists(file))
			{
				using (writer = File.CreateText(file))
				{
					writer.WriteLine("Novo arquivo de log.");
				}
			}
			bool append = true;
			if (new FileInfo(file).Length > 52428800)
			{
				append = false;
			}
			string logMessage = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " --> " + message;
			using (writer = new StreamWriter(file, append))
			{
				writer.WriteLine(logMessage);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ERRO] Não foi possível gravar o log. Detalhes: " + ex.Message);
		}
		finally
		{
			writer?.Close();
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONupdate.Main));
		this.richTextBoxConsole = new System.Windows.Forms.RichTextBox();
		this.labelTitle = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.richTextBoxConsole.BackColor = System.Drawing.SystemColors.WindowText;
		this.richTextBoxConsole.ForeColor = System.Drawing.Color.YellowGreen;
		this.richTextBoxConsole.Location = new System.Drawing.Point(4, 34);
		this.richTextBoxConsole.Margin = new System.Windows.Forms.Padding(4);
		this.richTextBoxConsole.Name = "richTextBoxConsole";
		this.richTextBoxConsole.Size = new System.Drawing.Size(417, 96);
		this.richTextBoxConsole.TabIndex = 3;
		this.richTextBoxConsole.Text = "Configurando...";
		this.labelTitle.AutoSize = true;
		this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelTitle.Location = new System.Drawing.Point(7, 11);
		this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelTitle.Name = "labelTitle";
		this.labelTitle.Size = new System.Drawing.Size(177, 17);
		this.labelTitle.TabIndex = 2;
		this.labelTitle.Text = "Atualização do AXONclient";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(425, 134);
		base.Controls.Add(this.richTextBoxConsole);
		base.Controls.Add(this.labelTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "Main";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Update";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
