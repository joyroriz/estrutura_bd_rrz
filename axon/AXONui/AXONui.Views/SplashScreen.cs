using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AXONui.Properties;

namespace AXONui.Views;

public class SplashScreen : Form
{
	private IContainer components;

	private PictureBox pictureBoxLogo;

	private Label labelInit;

	private Label labelAppName;

	private Label labelNET;

	private Label labelNoVersion;

	private Label labelVersion;

	private Label labelNetNoVersion;

	private PictureBox pBoxLogoLight;

	public SplashScreen()
	{
		InitializeComponent();
		labelNoVersion.Text = Program.versionName;
		labelNetNoVersion.Text = Program.versionNet;
		loadLogoLight();
	}

	public void loadLogoLight()
	{
		try
		{
			pBoxLogoLight.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory.ToString() + "StickerLight.png");
		}
		catch (Exception)
		{
			pBoxLogoLight.Visible = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONui.Views.SplashScreen));
		this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
		this.labelInit = new System.Windows.Forms.Label();
		this.labelAppName = new System.Windows.Forms.Label();
		this.labelNET = new System.Windows.Forms.Label();
		this.labelNoVersion = new System.Windows.Forms.Label();
		this.labelVersion = new System.Windows.Forms.Label();
		this.labelNetNoVersion = new System.Windows.Forms.Label();
		this.pBoxLogoLight = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.pictureBoxLogo).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pBoxLogoLight).BeginInit();
		base.SuspendLayout();
		this.pictureBoxLogo.BackColor = System.Drawing.Color.Transparent;
		this.pictureBoxLogo.Image = AXONui.Properties.Resources.LogoMini;
		this.pictureBoxLogo.Location = new System.Drawing.Point(12, 12);
		this.pictureBoxLogo.Name = "pictureBoxLogo";
		this.pictureBoxLogo.Size = new System.Drawing.Size(50, 50);
		this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBoxLogo.TabIndex = 0;
		this.pictureBoxLogo.TabStop = false;
		this.labelInit.BackColor = System.Drawing.Color.Transparent;
		this.labelInit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelInit.Location = new System.Drawing.Point(12, 176);
		this.labelInit.Name = "labelInit";
		this.labelInit.Size = new System.Drawing.Size(120, 13);
		this.labelInit.TabIndex = 7;
		this.labelInit.Text = "Iniciando o sistema...";
		this.labelAppName.AutoSize = true;
		this.labelAppName.BackColor = System.Drawing.Color.Transparent;
		this.labelAppName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.labelAppName.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelAppName.Location = new System.Drawing.Point(68, 12);
		this.labelAppName.Name = "labelAppName";
		this.labelAppName.Size = new System.Drawing.Size(168, 15);
		this.labelAppName.TabIndex = 13;
		this.labelAppName.Text = "AXONclient User Interface";
		this.labelNET.AutoSize = true;
		this.labelNET.BackColor = System.Drawing.Color.Transparent;
		this.labelNET.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelNET.Location = new System.Drawing.Point(68, 49);
		this.labelNET.Name = "labelNET";
		this.labelNET.Size = new System.Drawing.Size(87, 13);
		this.labelNET.TabIndex = 12;
		this.labelNET.Text = ".NET Framework";
		this.labelNoVersion.AutoSize = true;
		this.labelNoVersion.BackColor = System.Drawing.Color.Transparent;
		this.labelNoVersion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelNoVersion.Location = new System.Drawing.Point(108, 36);
		this.labelNoVersion.Name = "labelNoVersion";
		this.labelNoVersion.Size = new System.Drawing.Size(19, 13);
		this.labelNoVersion.TabIndex = 11;
		this.labelNoVersion.Text = "Nº";
		this.labelVersion.AutoSize = true;
		this.labelVersion.BackColor = System.Drawing.Color.Transparent;
		this.labelVersion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelVersion.Location = new System.Drawing.Point(68, 36);
		this.labelVersion.Name = "labelVersion";
		this.labelVersion.Size = new System.Drawing.Size(43, 13);
		this.labelVersion.TabIndex = 10;
		this.labelVersion.Text = "Versão:";
		this.labelNetNoVersion.AutoSize = true;
		this.labelNetNoVersion.BackColor = System.Drawing.Color.Transparent;
		this.labelNetNoVersion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		this.labelNetNoVersion.Location = new System.Drawing.Point(153, 49);
		this.labelNetNoVersion.Name = "labelNetNoVersion";
		this.labelNetNoVersion.Size = new System.Drawing.Size(19, 13);
		this.labelNetNoVersion.TabIndex = 14;
		this.labelNetNoVersion.Text = "Nº";
		this.pBoxLogoLight.BackColor = System.Drawing.Color.Transparent;
		this.pBoxLogoLight.Location = new System.Drawing.Point(226, 161);
		this.pBoxLogoLight.Name = "pBoxLogoLight";
		this.pBoxLogoLight.Size = new System.Drawing.Size(100, 25);
		this.pBoxLogoLight.TabIndex = 15;
		this.pBoxLogoLight.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = AXONui.Properties.Resources.Splash;
		base.ClientSize = new System.Drawing.Size(338, 198);
		base.Controls.Add(this.pBoxLogoLight);
		base.Controls.Add(this.labelNetNoVersion);
		base.Controls.Add(this.labelAppName);
		base.Controls.Add(this.labelNET);
		base.Controls.Add(this.labelNoVersion);
		base.Controls.Add(this.labelVersion);
		base.Controls.Add(this.labelInit);
		base.Controls.Add(this.pictureBoxLogo);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "SplashScreen";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SplashScreen";
		((System.ComponentModel.ISupportInitialize)this.pictureBoxLogo).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pBoxLogoLight).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
