using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

public partial class CustomMessageWindows : Form
{
	public CustomMessageWindows()
	{
		this.InitializeComponent();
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
		this.labelMsg.Text = string.Concat(new string[]
		{
			"VC++ 10 Runtime is not installed on this computer. ",
			Environment.NewLine,
			Environment.NewLine,
			"Please download and install runtime from the below link and restart the software",
			Environment.NewLine,
			Environment.NewLine,
			"If you don't install then software will not work."
		});
	}

	private void buttonClose_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	private void labelDownloadLink_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://download.microsoft.com/download/1/6/5/165255E7-1014-4D0A-B094-B6A430A6BFFC/vcredist_x86.exe");
		}
		catch (Exception)
		{
		}
	}
}
