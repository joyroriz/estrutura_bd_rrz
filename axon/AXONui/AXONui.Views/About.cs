using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AXONlib.Models;
using AXONlib.Services;
using AXONui.Properties;

namespace AXONui.Views;

public class About : BaseForm
{
	private AppConfigModel appConfigModel;

	private IContainer components;

	private PictureBox pictureBox1;

	private Label labelVersion;

	private Label labelNoVersion;

	private Label labelNET;

	private Label labelTxt;

	private Label labelBy;

	private PictureBox pictureBoxLogoES;

	private Label labelAppName;

	private Label labelNetNoVersion;

	public About()
	{
		InitializeComponent();
		appConfigModel = new AppConfigModel();
		new AppConfigService(Program.appConfig, appConfigModel).FillApiData();
		base.KeyPreview = true;
	}

	private void About_Load(object sender, EventArgs e)
	{
		labelNoVersion.Text = Program.versionName;
		labelNetNoVersion.Text = Program.versionNet;
	}

	private void About_Activated(object sender, EventArgs e)
	{
	}

	private void About_KeyDown(object sender, KeyEventArgs e)
	{
		if (UnlockUpdateFields(sender, e))
		{
			base.KeyPreview = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONui.Views.About));
		this.labelVersion = new System.Windows.Forms.Label();
		this.labelNoVersion = new System.Windows.Forms.Label();
		this.labelNET = new System.Windows.Forms.Label();
		this.labelTxt = new System.Windows.Forms.Label();
		this.labelBy = new System.Windows.Forms.Label();
		this.labelAppName = new System.Windows.Forms.Label();
		this.labelNetNoVersion = new System.Windows.Forms.Label();
		this.pictureBoxLogoES = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.pictureBoxLogoES).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.labelVersion.AutoSize = true;
		this.labelVersion.Location = new System.Drawing.Point(91, 44);
		this.labelVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelVersion.Name = "labelVersion";
		this.labelVersion.Size = new System.Drawing.Size(57, 17);
		this.labelVersion.TabIndex = 1;
		this.labelVersion.Text = "Versão:";
		this.labelNoVersion.AutoSize = true;
		this.labelNoVersion.Location = new System.Drawing.Point(144, 44);
		this.labelNoVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelNoVersion.Name = "labelNoVersion";
		this.labelNoVersion.Size = new System.Drawing.Size(23, 17);
		this.labelNoVersion.TabIndex = 2;
		this.labelNoVersion.Text = "Nº";
		this.labelNET.AutoSize = true;
		this.labelNET.Location = new System.Drawing.Point(91, 60);
		this.labelNET.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelNET.Name = "labelNET";
		this.labelNET.Size = new System.Drawing.Size(113, 17);
		this.labelNET.TabIndex = 3;
		this.labelNET.Text = ".NET Framework";
		this.labelTxt.AutoSize = true;
		this.labelTxt.Location = new System.Drawing.Point(16, 94);
		this.labelTxt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelTxt.Name = "labelTxt";
		this.labelTxt.Size = new System.Drawing.Size(238, 17);
		this.labelTxt.TabIndex = 4;
		this.labelTxt.Text = "Módulo cliente do sistema Axon Soul";
		this.labelBy.AutoSize = true;
		this.labelBy.Location = new System.Drawing.Point(16, 110);
		this.labelBy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelBy.Name = "labelBy";
		this.labelBy.Size = new System.Drawing.Size(122, 17);
		this.labelBy.TabIndex = 5;
		this.labelBy.Text = "Desenvolvido por:";
		this.labelAppName.AutoSize = true;
		this.labelAppName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.labelAppName.Location = new System.Drawing.Point(91, 15);
		this.labelAppName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelAppName.Name = "labelAppName";
		this.labelAppName.Size = new System.Drawing.Size(205, 18);
		this.labelAppName.TabIndex = 9;
		this.labelAppName.Text = "AXONclient User Interface";
		this.labelNetNoVersion.AutoSize = true;
		this.labelNetNoVersion.Location = new System.Drawing.Point(203, 60);
		this.labelNetNoVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.labelNetNoVersion.Name = "labelNetNoVersion";
		this.labelNetNoVersion.Size = new System.Drawing.Size(23, 17);
		this.labelNetNoVersion.TabIndex = 10;
		this.labelNetNoVersion.Text = "Nº";
		this.pictureBoxLogoES.BackColor = System.Drawing.SystemColors.Control;
		this.pictureBoxLogoES.Image = AXONui.Properties.Resources.LogoAxonSoul;
		this.pictureBoxLogoES.Location = new System.Drawing.Point(13, 142);
		this.pictureBoxLogoES.Margin = new System.Windows.Forms.Padding(4);
		this.pictureBoxLogoES.Name = "pictureBoxLogoES";
		this.pictureBoxLogoES.Size = new System.Drawing.Size(320, 78);
		this.pictureBoxLogoES.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBoxLogoES.TabIndex = 6;
		this.pictureBoxLogoES.TabStop = false;
		this.pictureBox1.Image = AXONui.Properties.Resources.LogoMini;
		this.pictureBox1.Location = new System.Drawing.Point(16, 15);
		this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(67, 62);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(346, 236);
		base.Controls.Add(this.labelNetNoVersion);
		base.Controls.Add(this.labelAppName);
		base.Controls.Add(this.pictureBoxLogoES);
		base.Controls.Add(this.labelBy);
		base.Controls.Add(this.labelTxt);
		base.Controls.Add(this.labelNET);
		base.Controls.Add(this.labelNoVersion);
		base.Controls.Add(this.labelVersion);
		base.Controls.Add(this.pictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "About";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Sobre";
		base.Activated += new System.EventHandler(About_Activated);
		base.Load += new System.EventHandler(About_Load);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(About_KeyDown);
		((System.ComponentModel.ISupportInitialize)this.pictureBoxLogoES).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
