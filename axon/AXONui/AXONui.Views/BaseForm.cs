using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using AXONlib.Models;
using AXONlib.Services;

namespace AXONui.Views;

public class BaseForm : Form
{
	private Thread thdLoading;

	private Loading loadingView;

	private IContainer components;

	public BaseForm()
	{
		InitializeComponent();
	}

	protected void CloseBaseApp(FormClosingEventArgs e)
	{
		if (Program.closeBaseApp.Equals(obj: true))
		{
			if (DialogResult.Yes != MessageBox.Show("Deseja mesmo fechar a aplicação?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
			{
				e.Cancel = true;
			}
		}
		else
		{
			base.ShowInTaskbar = false;
			base.WindowState = FormWindowState.Minimized;
			e.Cancel = true;
		}
		Program.closeBaseApp = false;
	}

	protected bool UnlockUpdateFields(object sender, KeyEventArgs e)
	{
		if (e.Shift && e.Control && e.Alt && e.KeyCode.ToString() == "E")
		{
			return true;
		}
		return false;
	}

	protected void ShowLoading()
	{
		thdLoading = new Thread(OpenLoadingPopUp);
		thdLoading.Start();
	}

	protected void HideLoading()
	{
		Thread.Sleep(2000);
		thdLoading.Abort();
		thdLoading = null;
	}

	protected void OpenLoadingPopUp()
	{
		loadingView = new Loading();
		loadingView.ShowDialog();
	}

	protected AppConfigModel GetAppConfig()
	{
		AppConfigModel appConfigModel = new AppConfigModel();
		new AppConfigService(Program.appConfig, appConfigModel).FillApiData();
		return appConfigModel;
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
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 450);
		this.Text = "BaseForm";
	}
}
