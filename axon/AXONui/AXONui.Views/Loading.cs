using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AXONui.Views;

public class Loading : Form
{
	private IContainer components;

	private ProgressBar progressBar1;

	private GroupBox groupBoxWait;

	public Loading()
	{
		InitializeComponent();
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
		this.progressBar1 = new System.Windows.Forms.ProgressBar();
		this.groupBoxWait = new System.Windows.Forms.GroupBox();
		this.groupBoxWait.SuspendLayout();
		base.SuspendLayout();
		this.progressBar1.Location = new System.Drawing.Point(16, 28);
		this.progressBar1.MarqueeAnimationSpeed = 25;
		this.progressBar1.Name = "progressBar1";
		this.progressBar1.Size = new System.Drawing.Size(375, 23);
		this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		this.progressBar1.TabIndex = 1;
		this.groupBoxWait.Controls.Add(this.progressBar1);
		this.groupBoxWait.Location = new System.Drawing.Point(12, 12);
		this.groupBoxWait.Name = "groupBoxWait";
		this.groupBoxWait.Size = new System.Drawing.Size(409, 68);
		this.groupBoxWait.TabIndex = 2;
		this.groupBoxWait.TabStop = false;
		this.groupBoxWait.Text = "Processando requisição, por favor aguarde...";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(434, 93);
		base.Controls.Add(this.groupBoxWait);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Loading";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Aguarde!";
		this.groupBoxWait.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
