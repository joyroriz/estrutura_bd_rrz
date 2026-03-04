using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using AXONlib.Helpers;
using AXONlib.Models;
using AXONlib.Services;

namespace AXONui.Views;

public class Settings : BaseForm
{
	private Log log;

	private AppConfigModel appConfigModel;

	private IContainer components;

	private Label labelCnpj;

	private Label labelDdd;

	private MaskedTextBox maskedTextBoxCnpj;

	private MaskedTextBox maskedTextBoxDdd;

	private Button buttonSave;

	private CheckBox checkBoxServiceMessage;

	private CheckBox checkBoxServiceSync;

	private GroupBox groupBoxService;

	private CheckBox checkBoxInputData;

	public Settings()
	{
		InitializeComponent();
		log = new Log();
		appConfigModel = GetAppConfig();
		try
		{
			maskedTextBoxCnpj.Text = appConfigModel.systemCnpj.ToString();
			maskedTextBoxDdd.Text = appConfigModel.systemDDD.ToString();
			checkBoxServiceMessage.Checked = bool.Parse(appConfigModel.serviceMessageActive);
			checkBoxServiceSync.Checked = bool.Parse(appConfigModel.serviceSyncActive);
			checkBoxInputData.Checked = bool.Parse(appConfigModel.serviceInputActive);
		}
		catch
		{
			checkBoxServiceMessage.Checked = false;
			checkBoxServiceSync.Checked = false;
		}
	}

	private void buttonSave_Click(object sender, EventArgs e)
	{
		try
		{
			string cnpj = Program.regexOnlyNumbers.Replace(maskedTextBoxCnpj.Text, string.Empty);
			string ddd = Program.regexOnlyNumbers.Replace(maskedTextBoxDdd.Text, string.Empty);
			string serviceMessageActived = checkBoxServiceMessage.Checked.ToString();
			string serviceSyncActived = checkBoxServiceSync.Checked.ToString();
			string serviceInputActived = checkBoxInputData.Checked.ToString();
			Configuration appConfig = Program.appConfig;
			appConfig.AppSettings.Settings["systemCnpj"].Value = cnpj;
			appConfig.AppSettings.Settings["systemDDD"].Value = ddd;
			appConfig.AppSettings.Settings["serviceMessageActive"].Value = serviceMessageActived;
			appConfig.AppSettings.Settings["serviceSyncActive"].Value = serviceSyncActived;
			appConfig.AppSettings.Settings["serviceInputActive"].Value = serviceInputActived;
			appConfig.Save();
			testLocalConn();
		}
		catch (Exception ex)
		{
			string errorMsg = "[ERRO] Não foi possível salvar os dados de configurações.";
			log.RecordLog(errorMsg + " Detalhes: " + ex.Message);
			MessageBox.Show(errorMsg);
		}
	}

	private void testLocalConn()
	{
		ShowLoading();
		AxonIntegrationPayload axonPayloadModel = new AxonApiIntegration(appConfigModel).GetInteractions(appConfigModel.systemCnpj);
		HideLoading();
		Activate();
		if (axonPayloadModel != null && axonPayloadModel.status == "success")
		{
			List<AxonIntegration> axonConnModelList = axonPayloadModel.data.FindAll((AxonIntegration el) => el.id == 1 || el.id == 3);
			string dataSource = axonConnModelList[0].host;
			string dataBase = axonConnModelList[0].endereco + ";" + axonConnModelList[1].endereco;
			string dbUser = axonConnModelList[0].usuario;
			string dbPass = axonConnModelList[0].senha;
			MessageBox.Show(new TestConn().TestConnDb(dataSource, "", dataBase, dbUser, dbPass));
		}
		else
		{
			MessageBox.Show("[ERRO] Não foi possível obter os dados de interações, verifique a conexão com a internet e tente novamente.");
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AXONui.Views.Settings));
		this.labelCnpj = new System.Windows.Forms.Label();
		this.labelDdd = new System.Windows.Forms.Label();
		this.maskedTextBoxCnpj = new System.Windows.Forms.MaskedTextBox();
		this.maskedTextBoxDdd = new System.Windows.Forms.MaskedTextBox();
		this.buttonSave = new System.Windows.Forms.Button();
		this.checkBoxServiceMessage = new System.Windows.Forms.CheckBox();
		this.checkBoxServiceSync = new System.Windows.Forms.CheckBox();
		this.groupBoxService = new System.Windows.Forms.GroupBox();
		this.checkBoxInputData = new System.Windows.Forms.CheckBox();
		this.groupBoxService.SuspendLayout();
		base.SuspendLayout();
		this.labelCnpj.AutoSize = true;
		this.labelCnpj.Location = new System.Drawing.Point(26, 30);
		this.labelCnpj.Name = "labelCnpj";
		this.labelCnpj.Size = new System.Drawing.Size(42, 16);
		this.labelCnpj.TabIndex = 0;
		this.labelCnpj.Text = "CNPJ";
		this.labelDdd.AutoSize = true;
		this.labelDdd.Location = new System.Drawing.Point(31, 58);
		this.labelDdd.Name = "labelDdd";
		this.labelDdd.Size = new System.Drawing.Size(37, 16);
		this.labelDdd.TabIndex = 2;
		this.labelDdd.Text = "DDD";
		this.maskedTextBoxCnpj.Location = new System.Drawing.Point(74, 27);
		this.maskedTextBoxCnpj.Mask = "99.999.999/9999-99";
		this.maskedTextBoxCnpj.Name = "maskedTextBoxCnpj";
		this.maskedTextBoxCnpj.Size = new System.Drawing.Size(159, 22);
		this.maskedTextBoxCnpj.TabIndex = 1;
		this.maskedTextBoxDdd.Location = new System.Drawing.Point(74, 55);
		this.maskedTextBoxDdd.Mask = "99";
		this.maskedTextBoxDdd.Name = "maskedTextBoxDdd";
		this.maskedTextBoxDdd.Size = new System.Drawing.Size(45, 22);
		this.maskedTextBoxDdd.TabIndex = 3;
		this.buttonSave.Location = new System.Drawing.Point(29, 237);
		this.buttonSave.Name = "buttonSave";
		this.buttonSave.Size = new System.Drawing.Size(204, 31);
		this.buttonSave.TabIndex = 7;
		this.buttonSave.Text = "Salvar e Testar";
		this.buttonSave.UseVisualStyleBackColor = true;
		this.buttonSave.Click += new System.EventHandler(buttonSave_Click);
		this.checkBoxServiceMessage.AutoSize = true;
		this.checkBoxServiceMessage.Location = new System.Drawing.Point(19, 33);
		this.checkBoxServiceMessage.Name = "checkBoxServiceMessage";
		this.checkBoxServiceMessage.Size = new System.Drawing.Size(100, 20);
		this.checkBoxServiceMessage.TabIndex = 5;
		this.checkBoxServiceMessage.Text = "Mensagens";
		this.checkBoxServiceMessage.UseVisualStyleBackColor = true;
		this.checkBoxServiceSync.AutoSize = true;
		this.checkBoxServiceSync.Location = new System.Drawing.Point(19, 60);
		this.checkBoxServiceSync.Name = "checkBoxServiceSync";
		this.checkBoxServiceSync.Size = new System.Drawing.Size(137, 20);
		this.checkBoxServiceSync.TabIndex = 6;
		this.checkBoxServiceSync.Text = "Sincronização (BI)";
		this.checkBoxServiceSync.UseVisualStyleBackColor = true;
		this.groupBoxService.Controls.Add(this.checkBoxInputData);
		this.groupBoxService.Controls.Add(this.checkBoxServiceMessage);
		this.groupBoxService.Controls.Add(this.checkBoxServiceSync);
		this.groupBoxService.Location = new System.Drawing.Point(29, 93);
		this.groupBoxService.Name = "groupBoxService";
		this.groupBoxService.Size = new System.Drawing.Size(204, 130);
		this.groupBoxService.TabIndex = 4;
		this.groupBoxService.TabStop = false;
		this.groupBoxService.Text = "Serviços";
		this.checkBoxInputData.AutoSize = true;
		this.checkBoxInputData.Location = new System.Drawing.Point(19, 86);
		this.checkBoxInputData.Name = "checkBoxInputData";
		this.checkBoxInputData.Size = new System.Drawing.Size(137, 20);
		this.checkBoxInputData.TabIndex = 7;
		this.checkBoxInputData.Text = "Entrada de dados";
		this.checkBoxInputData.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(270, 291);
		base.Controls.Add(this.groupBoxService);
		base.Controls.Add(this.buttonSave);
		base.Controls.Add(this.maskedTextBoxDdd);
		base.Controls.Add(this.maskedTextBoxCnpj);
		base.Controls.Add(this.labelDdd);
		base.Controls.Add(this.labelCnpj);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Settings";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Settings";
		this.groupBoxService.ResumeLayout(false);
		this.groupBoxService.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
