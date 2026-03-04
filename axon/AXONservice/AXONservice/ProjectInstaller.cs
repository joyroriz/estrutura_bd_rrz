using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace AXONservice;

[RunInstaller(true)]
public class ProjectInstaller : Installer
{
	private IContainer components;

	private ServiceProcessInstaller serviceProcessInstaller;

	private ServiceInstaller serviceInstaller;

	public ProjectInstaller()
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
		serviceProcessInstaller = new ServiceProcessInstaller();
		serviceInstaller = new ServiceInstaller();
		serviceProcessInstaller.Account = ServiceAccount.LocalSystem;
		serviceProcessInstaller.Password = null;
		serviceProcessInstaller.Username = null;
		serviceInstaller.Description = "AXONservice";
		serviceInstaller.DisplayName = "AXONservice";
		serviceInstaller.ServiceName = "Service";
		base.Installers.AddRange(new Installer[2] { serviceProcessInstaller, serviceInstaller });
	}
}
