using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ASLeadExtactor.Properties;

public partial class SearchHelp : Form
{
	public SearchHelp()
	{
		this.InitializeComponent();
		this.richTextBox.Rtf = File.ReadAllText("search.rtf");
	}

	private void buttonClose_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	private void label12_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://support.google.com/websearch/answer/2466433?hl=en");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error:" + ex.Message);
		}
	}

	private void label13_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.googleguide.com/advanced_operators_reference.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error:" + ex.Message);
		}
	}
}
