using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.ServiceProcess;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using AXONlib.Controllers;
using AXONlib.Helpers;
using AXONlib.Models;

namespace AXONui.Views;

public class Main : BaseForm
{
	private long richTextLength;

	private System.Timers.Timer timer;

	private MainCtrl mainCtrl;

	private AppConfigModel appConfigModel;

	private ToolTip toolTip = new ToolTip();

	private IContainer components;

	private MenuStrip menuStripMain;

	private ToolStripMenuItem arquivoToolStripMenuItem;

	private ToolStripMenuItem sairToolStripMenuItem;

	private ToolStripMenuItem sobreToolStripMenuItem;

	private ToolStripMenuItem ajudaToolStripMenuItem;

	private ToolStripMenuItem logToolStripMenuItem;

	private ToolStripMenuItem ferramentasToolStripMenuItem;

	private Label label1;

	private NotifyIcon notifyIconMain;

	public RichTextBox richTextBoxMessageSystem;

	public ToolStripMenuItem enviarDadosAgoraToolStripMenuItem;

	private ToolStripMenuItem limparMsgDoSistemaToolStripMenuItem;

	private PictureBox pBoxLogo;

	private Label labelStatusService;

	private Label labelServiceStatusValue;

	private ToolStripMenuItem configuraçõesToolStripMenuItem;

	public Main()
	{
		Thread thread = new Thread(Splash);
		thread.Start();
		InitializeComponent();
		timer = new System.Timers.Timer();
		timer.Interval = 1000.0;
		timer.Elapsed += DisplayLogsInTherichTextBox;
		timer.Enabled = true;
		timer.Start();
		toolTip.ToolTipIcon = ToolTipIcon.Info;
		toolTip.IsBalloon = true;
		toolTip.ShowAlways = true;
		toolTip.ToolTipTitle = "Atenção!";
		toolTip.SetToolTip(labelServiceStatusValue, "Se o serviço estiver com status de parado o sistema não fará os envios automaticamente.");
		appConfigModel = GetAppConfig();
		mainCtrl = new MainCtrl(appConfigModel);
		LoadLogo();
		Thread.Sleep(5000);
		thread.Abort();
		Thread.Sleep(1000);
	}

	private void Main_Load(object sender, EventArgs e)
	{
		Activate();
	}

	private void Main_FormClosing(object sender, FormClosingEventArgs e)
	{
		CloseBaseApp(e);
	}

	private void Splash()
	{
		Application.Run(new SplashScreen());
	}

	private void notifyIconMain_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		base.Visible = true;
		base.ShowInTaskbar = true;
		base.WindowState = FormWindowState.Normal;
	}

	private void SendDataNowThread()
	{
		mainCtrl.GetData(isAuto: false);
	}

	private void LoadLogo()
	{
		try
		{
			pBoxLogo.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory.ToString() + "Sticker.png");
		}
		catch (Exception)
		{
			pBoxLogo.Visible = false;
		}
	}

	private void DisplayLogsInTherichTextBox(object sender, ElapsedEventArgs e)
	{
		try
		{
			if (new WinService().ServiceStatus() == ServiceControllerStatus.Running)
			{
				labelServiceStatusValue.Text = "Em Execução";
				labelServiceStatusValue.ForeColor = Color.Green;
			}
			else
			{
				labelServiceStatusValue.Text = "Parado";
				labelServiceStatusValue.ForeColor = Color.Red;
			}
			string pasta = AppDomain.CurrentDomain.BaseDirectory.ToString();
			string file = pasta + "AXONclient.log";
			FileInfo fileInfo = new FileInfo(file);
			Invoke((MethodInvoker)delegate
			{
				if (fileInfo.Length != richTextLength)
				{
					richTextLength = fileInfo.Length;
					richTextBoxMessageSystem.Text = File.ReadAllText(file);
					richTextBoxMessageSystem.SelectionStart = Convert.ToInt32(richTextLength);
					richTextBoxMessageSystem.ScrollToCaret();
				}
			});
		}
		catch (Exception)
		{
			Console.WriteLine("O Arquivo de log ainda não foi criado.");
		}
	}

	private void sairToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Program.closeBaseApp = true;
		Close();
	}

	private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
	{
		new About().ShowDialog();
	}

	private void configuraçõesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		new Settings().ShowDialog();
	}

	private void enviarDadosAgoraToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("O envio manual poder gerar dados duplicados se o sistema já enviou antes. Para ter certeza, verifique o arquivo de log. Deseja mesmo enviar os dados agora?", "Confirmaçao", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				new Thread(SendDataNowThread).Start();
			}
		}
		catch (Exception)
		{
			MessageBox.Show("Falha no envio manual.");
		}
	}

	private void logToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start(AppDomain.CurrentDomain.BaseDirectory.ToString() + "AXONclient.log");
		}
		catch (Exception)
		{
			MessageBox.Show("O Arquivo de log ainda não foi criado.");
		}
	}

	private void limparMsgDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
	{
		richTextBoxMessageSystem.Clear();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONui.Views.Main));
		this.menuStripMain = new System.Windows.Forms.MenuStrip();
		this.arquivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.enviarDadosAgoraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ferramentasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.configuraçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.limparMsgDoSistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.logToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ajudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.label1 = new System.Windows.Forms.Label();
		this.richTextBoxMessageSystem = new System.Windows.Forms.RichTextBox();
		this.notifyIconMain = new System.Windows.Forms.NotifyIcon(this.components);
		this.pBoxLogo = new System.Windows.Forms.PictureBox();
		this.labelStatusService = new System.Windows.Forms.Label();
		this.labelServiceStatusValue = new System.Windows.Forms.Label();
		this.menuStripMain.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pBoxLogo).BeginInit();
		base.SuspendLayout();
		this.menuStripMain.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.arquivoToolStripMenuItem, this.ferramentasToolStripMenuItem, this.ajudaToolStripMenuItem });
		this.menuStripMain.Location = new System.Drawing.Point(0, 0);
		this.menuStripMain.Name = "menuStripMain";
		this.menuStripMain.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
		this.menuStripMain.Size = new System.Drawing.Size(939, 28);
		this.menuStripMain.TabIndex = 0;
		this.menuStripMain.Text = "menuStrip1";
		this.arquivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.enviarDadosAgoraToolStripMenuItem, this.sairToolStripMenuItem });
		this.arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
		this.arquivoToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
		this.arquivoToolStripMenuItem.Text = "Arquivo";
		this.enviarDadosAgoraToolStripMenuItem.Name = "enviarDadosAgoraToolStripMenuItem";
		this.enviarDadosAgoraToolStripMenuItem.Size = new System.Drawing.Size(284, 26);
		this.enviarDadosAgoraToolStripMenuItem.Text = "Enviar/Receber Dados Agora";
		this.enviarDadosAgoraToolStripMenuItem.Click += new System.EventHandler(enviarDadosAgoraToolStripMenuItem_Click);
		this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
		this.sairToolStripMenuItem.Size = new System.Drawing.Size(284, 26);
		this.sairToolStripMenuItem.Text = "Sair";
		this.sairToolStripMenuItem.Click += new System.EventHandler(sairToolStripMenuItem_Click);
		this.ferramentasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.configuraçõesToolStripMenuItem, this.limparMsgDoSistemaToolStripMenuItem, this.logToolStripMenuItem });
		this.ferramentasToolStripMenuItem.Name = "ferramentasToolStripMenuItem";
		this.ferramentasToolStripMenuItem.Size = new System.Drawing.Size(104, 24);
		this.ferramentasToolStripMenuItem.Text = "Ferramentas";
		this.configuraçõesToolStripMenuItem.Name = "configuraçõesToolStripMenuItem";
		this.configuraçõesToolStripMenuItem.Size = new System.Drawing.Size(248, 26);
		this.configuraçõesToolStripMenuItem.Text = "Configurações";
		this.configuraçõesToolStripMenuItem.Click += new System.EventHandler(configuraçõesToolStripMenuItem_Click);
		this.limparMsgDoSistemaToolStripMenuItem.Name = "limparMsgDoSistemaToolStripMenuItem";
		this.limparMsgDoSistemaToolStripMenuItem.Size = new System.Drawing.Size(248, 26);
		this.limparMsgDoSistemaToolStripMenuItem.Text = "Limpar Msg do Sistema";
		this.limparMsgDoSistemaToolStripMenuItem.Click += new System.EventHandler(limparMsgDoSistemaToolStripMenuItem_Click);
		this.logToolStripMenuItem.Name = "logToolStripMenuItem";
		this.logToolStripMenuItem.Size = new System.Drawing.Size(248, 26);
		this.logToolStripMenuItem.Text = "Log";
		this.logToolStripMenuItem.Click += new System.EventHandler(logToolStripMenuItem_Click);
		this.ajudaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.sobreToolStripMenuItem });
		this.ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
		this.ajudaToolStripMenuItem.Size = new System.Drawing.Size(62, 24);
		this.ajudaToolStripMenuItem.Text = "Ajuda";
		this.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
		this.sobreToolStripMenuItem.Size = new System.Drawing.Size(131, 26);
		this.sobreToolStripMenuItem.Text = "Sobre";
		this.sobreToolStripMenuItem.Click += new System.EventHandler(sobreToolStripMenuItem_Click);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(16, 46);
		this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(104, 16);
		this.label1.TabIndex = 1;
		this.label1.Text = "Msg do Sistema";
		this.richTextBoxMessageSystem.BackColor = System.Drawing.SystemColors.Window;
		this.richTextBoxMessageSystem.Location = new System.Drawing.Point(16, 66);
		this.richTextBoxMessageSystem.Margin = new System.Windows.Forms.Padding(4);
		this.richTextBoxMessageSystem.Name = "richTextBoxMessageSystem";
		this.richTextBoxMessageSystem.ReadOnly = true;
		this.richTextBoxMessageSystem.Size = new System.Drawing.Size(905, 313);
		this.richTextBoxMessageSystem.TabIndex = 2;
		this.richTextBoxMessageSystem.Text = "";
		this.richTextBoxMessageSystem.WordWrap = false;
		this.notifyIconMain.Icon = (System.Drawing.Icon)resources.GetObject("notifyIconMain.Icon");
		this.notifyIconMain.Text = "AXONclient";
		this.notifyIconMain.Visible = true;
		this.notifyIconMain.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(notifyIconMain_MouseDoubleClick);
		this.pBoxLogo.BackColor = System.Drawing.Color.Transparent;
		this.pBoxLogo.Location = new System.Drawing.Point(789, 34);
		this.pBoxLogo.Margin = new System.Windows.Forms.Padding(4);
		this.pBoxLogo.Name = "pBoxLogo";
		this.pBoxLogo.Size = new System.Drawing.Size(133, 30);
		this.pBoxLogo.TabIndex = 3;
		this.pBoxLogo.TabStop = false;
		this.labelStatusService.AutoSize = true;
		this.labelStatusService.BackColor = System.Drawing.Color.White;
		this.labelStatusService.Location = new System.Drawing.Point(693, 6);
		this.labelStatusService.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelStatusService.Name = "labelStatusService";
		this.labelStatusService.Size = new System.Drawing.Size(115, 16);
		this.labelStatusService.TabIndex = 4;
		this.labelStatusService.Text = "Status do Serviço:";
		this.labelServiceStatusValue.AutoSize = true;
		this.labelServiceStatusValue.BackColor = System.Drawing.Color.White;
		this.labelServiceStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.labelServiceStatusValue.Location = new System.Drawing.Point(818, 6);
		this.labelServiceStatusValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelServiceStatusValue.Name = "labelServiceStatusValue";
		this.labelServiceStatusValue.Size = new System.Drawing.Size(106, 17);
		this.labelServiceStatusValue.TabIndex = 5;
		this.labelServiceStatusValue.Text = "Ativo | Inativo";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(939, 395);
		base.Controls.Add(this.labelServiceStatusValue);
		base.Controls.Add(this.labelStatusService);
		base.Controls.Add(this.pBoxLogo);
		base.Controls.Add(this.richTextBoxMessageSystem);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.menuStripMain);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStripMain;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.Name = "Main";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "AXONclient User Interface";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Main_FormClosing);
		base.Load += new System.EventHandler(Main_Load);
		this.menuStripMain.ResumeLayout(false);
		this.menuStripMain.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pBoxLogo).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
