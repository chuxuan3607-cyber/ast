using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

public partial class Encryption : Form
{
	public Encryption(string srk, string procVersion, bool isPhoneExt)
	{
		this.InitializeComponent();
		this.isPhoneExt = isPhoneExt;
		try
		{
			string text = WebLeadExtactor.smethod_22("FontsForm", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
			if (text != "")
			{
				string text2 = WebLeadExtactor.smethod_22("FontsForm", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
				WebLeadExtactor.smethod_24(base.Controls, text, float.Parse(text2, CultureInfo.InvariantCulture.NumberFormat));
			}
		}
		catch
		{
		}
		this.lblRemainingDays.Text = "";
		this.labelMessage.Text = "You are using express edition of the Extractor with limited features. To use the full features please buy the software subscription. To buy subscription online click on \"Buy Subscription\" button. In case of any issue contact us at: aslogger@ahmadsoftware.com";
		this.textBoxSerialKey.Text = srk;
		this.string_1 = WebLeadExtactor.smethod_26();
	}

	private void buttonCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		base.Close();
	}

	public void method_0(string txt)
	{
		this.labelMessage.Text = "You have registered version of the software. For any kind of support contact us at aslogger@ahmadsoftware.com";
		this.lblRemainingDays.Text = txt;
	}

	private void btnRegister_Click(object sender, EventArgs e)
	{
		if (!(this.textBoxOrderID.Text.Trim() == ""))
		{
			this.string_0 = this.textBoxOrderID.Text.Trim();
			base.DialogResult = DialogResult.OK;
			base.Close();
		}
		else
		{
			MessageBox.Show("Please enter order Id.");
		}
	}

	public void method_1()
	{
		this.labelMessage.Text = "You are using express edition of the Extractor with limited features. To use the full features please buy the software subscription. To buy subscription online click on \"Buy Subscription\" button. In case of any issue contact us at: aslogger@ahmadsoftware.com";
		this.lblRemainingDays.Text = "";
	}

	private void buttonBuySubscription_Click(object sender, EventArgs e)
	{
		Process.Start(((!WebLeadExtactor.smethod_25()) ? "https://www.ahmadsoftware.com/paypal.html?pid=80&ver=" : "https://www.ahmadsoftware.com/paypal.html?pid=27&ver=") + WebLeadExtactor.smethod_26());
	}

	public string string_0 = "";

	private string string_1 = "";

	private bool isPhoneExt = false;
}
