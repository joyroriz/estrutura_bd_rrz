using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using AXONlib.Helpers;

namespace AXONclient;

public class Main : Form
{
	private Log log;

	private IContainer components;

	private Label labelTitle;

	public RichTextBox richTextBoxConsole;

	public Main()
	{
		InitializeComponent();
		log = new Log();
		new Thread(ThreadConfig).Start();
	}

	private void ThreadConfig()
	{
		Thread.Sleep(5000);
		try
		{
			Invoke((MethodInvoker)delegate
			{
				richTextBoxConsole.AppendText("\nInicializando o AXONclient User Interface...");
			});
			Thread.Sleep(5000);
			Process process = new Process();
			process.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory.ToString() + "\\AXONui.exe";
			process.Start();
		}
		catch (Exception e)
		{
			string errorMsg = "[ERRO] Não foi possível iniciar o AXONclient User Interface.";
			log.RecordLog(errorMsg + " Detalhes: " + e.Message);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONclient.Main));
		this.labelTitle = new System.Windows.Forms.Label();
		this.richTextBoxConsole = new System.Windows.Forms.RichTextBox();
		base.SuspendLayout();
		this.labelTitle.AutoSize = true;
		this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelTitle.Location = new System.Drawing.Point(4, 11);
		this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelTitle.Name = "labelTitle";
		this.labelTitle.Size = new System.Drawing.Size(180, 17);
		this.labelTitle.TabIndex = 0;
		this.labelTitle.Text = "Inicialização do AXONclient";
		this.richTextBoxConsole.BackColor = System.Drawing.SystemColors.WindowText;
		this.richTextBoxConsole.ForeColor = System.Drawing.Color.YellowGreen;
		this.richTextBoxConsole.Location = new System.Drawing.Point(4, 34);
		this.richTextBoxConsole.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.richTextBoxConsole.Name = "richTextBoxConsole";
		this.richTextBoxConsole.Size = new System.Drawing.Size(417, 96);
		this.richTextBoxConsole.TabIndex = 1;
		this.richTextBoxConsole.Text = "Configurando...";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.ClientSize = new System.Drawing.Size(425, 134);
		base.Controls.Add(this.richTextBoxConsole);
		base.Controls.Add(this.labelTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		base.Name = "Main";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Launcher";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
