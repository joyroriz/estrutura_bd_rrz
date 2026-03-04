using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace psODCIntegrador;

public class frmLogin : Form
{
	public bool bLogado = false;

	private IContainer components = null;

	private Label label1;

	private TextBox txtLogin;

	private MaskedTextBox mskCNPJ;

	private Button btnAutenticar;

	private TextBox txtSenha;

	private Label label2;

	private Label label3;

	private Button btnSair;

	private Timer timer1;

	public frmLogin()
	{
		InitializeComponent();
	}

	private void btnSair_Click(object sender, EventArgs e)
	{
		bLogado = false;
		Close();
	}

	private void btnAutenticar_Click(object sender, EventArgs e)
	{
		string text = Util.SomenteNumeros(mskCNPJ.Text);
		Login login = new Login();
		login.User = txtLogin.Text;
		login.Password = txtSenha.Text;
		login.Document = text;
		ConfigIntegrador configIntegrador = new ConfigIntegrador(Path.GetDirectoryName(Application.ExecutablePath), text, GerarToken: true, null, login);
		if (configIntegrador != null && configIntegrador.Tokens != null && configIntegrador.Tokens.Count() > 1)
		{
			bLogado = true;
			MessageBox.Show("Configuração Realizada Com Sucesso!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Close();
		}
		else
		{
			bLogado = false;
			MessageBox.Show("Não foi possível fazer a configuração!\n\nVerifique usuário e senha informado.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void frmLogin_Load(object sender, EventArgs e)
	{
		timer1.Interval = 60000;
		timer1.Enabled = true;
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		timer1.Enabled = false;
		Application.Exit();
	}

	private void frmLogin_KeyDown(object sender, KeyEventArgs e)
	{
		timer1.Enabled = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(psODCIntegrador.frmLogin));
		this.label1 = new System.Windows.Forms.Label();
		this.txtLogin = new System.Windows.Forms.TextBox();
		this.mskCNPJ = new System.Windows.Forms.MaskedTextBox();
		this.btnAutenticar = new System.Windows.Forms.Button();
		this.txtSenha = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.btnSair = new System.Windows.Forms.Button();
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(10, 12);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(33, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Login";
		this.txtLogin.Location = new System.Drawing.Point(13, 29);
		this.txtLogin.Name = "txtLogin";
		this.txtLogin.Size = new System.Drawing.Size(332, 20);
		this.txtLogin.TabIndex = 0;
		this.mskCNPJ.Location = new System.Drawing.Point(148, 71);
		this.mskCNPJ.Mask = "00,000,000/0000-00";
		this.mskCNPJ.Name = "mskCNPJ";
		this.mskCNPJ.Size = new System.Drawing.Size(197, 20);
		this.mskCNPJ.TabIndex = 2;
		this.btnAutenticar.Location = new System.Drawing.Point(13, 107);
		this.btnAutenticar.Name = "btnAutenticar";
		this.btnAutenticar.Size = new System.Drawing.Size(75, 23);
		this.btnAutenticar.TabIndex = 3;
		this.btnAutenticar.Text = "Autenticar";
		this.btnAutenticar.UseVisualStyleBackColor = true;
		this.btnAutenticar.Click += new System.EventHandler(btnAutenticar_Click);
		this.txtSenha.Location = new System.Drawing.Point(13, 71);
		this.txtSenha.Name = "txtSenha";
		this.txtSenha.PasswordChar = '#';
		this.txtSenha.Size = new System.Drawing.Size(120, 20);
		this.txtSenha.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(10, 55);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(38, 13);
		this.label2.TabIndex = 4;
		this.label2.Text = "Senha";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(145, 55);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(83, 13);
		this.label3.TabIndex = 6;
		this.label3.Text = "CNPJ da Clinica";
		this.btnSair.Location = new System.Drawing.Point(270, 107);
		this.btnSair.Name = "btnSair";
		this.btnSair.Size = new System.Drawing.Size(75, 23);
		this.btnSair.TabIndex = 4;
		this.btnSair.Text = "&Sair";
		this.btnSair.UseVisualStyleBackColor = true;
		this.btnSair.Click += new System.EventHandler(btnSair_Click);
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.GreenYellow;
		base.ClientSize = new System.Drawing.Size(358, 140);
		base.Controls.Add(this.btnSair);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.txtSenha);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.btnAutenticar);
		base.Controls.Add(this.mskCNPJ);
		base.Controls.Add(this.txtLogin);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmLogin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Autenticação";
		base.Load += new System.EventHandler(frmLogin_Load);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(frmLogin_KeyDown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
