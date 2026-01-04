using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

public partial class DBURLListSaveDlg : Form
{
	public DBURLListSaveDlg()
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
	}

	private void buttonSave_Click(object sender, EventArgs e)
	{
		if (!this.chkAllURL.Checked && (!this.chkHasbeenCrawled.Checked || !this.chkTobeCrawled.Checked))
		{
			if (!this.chkTobeCrawled.Checked)
			{
				if (this.chkHasbeenCrawled.Checked)
				{
					base.DialogResult = DialogResult.OK;
					this.int_0 = 3;
				}
			}
			else
			{
				base.DialogResult = DialogResult.OK;
				this.int_0 = 2;
			}
		}
		else
		{
			base.DialogResult = DialogResult.OK;
			this.int_0 = 1;
		}
	}

	private void buttonCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	public int int_0 = 1;
}
