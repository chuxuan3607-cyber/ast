using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

public partial class About : Form
{
	public About(bool bPhoneExtractorOnly, string version)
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
			if (bPhoneExtractorOnly)
			{
				this.Text = "Cute Web Phone Extractor Advance";
				this.labelTitle.Text = "Cute Web Phone Extractor Advance";
				this.labelVersion.Text = version;
			}
		}
		catch
		{
		}
	}

	private void label7_Click(object sender, EventArgs e)
	{
		Process.Start("www.ahmadsoftware.com");
	}

	private void button1_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	private void LinkedInSales_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/97/linkedin-sale-navigator-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void PhoneExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/72/cute-web-phone-number-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void LinkedInRec_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/99/linkedin-recruiter-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void EmailExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/98/linkedin-company-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void LinkedInComp_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/94/linkedin-lead-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void SMSGadgetAndroid_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/123/united-lead-scraper.html");
		}
		catch (Exception)
		{
		}
	}

	private void MissingData_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/115/google-map-extractor.html");
		}
		catch (Exception)
		{
		}
	}

	private void SMSGadget_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/119/anysite-scraper.html");
		}
		catch (Exception)
		{
		}
	}

	private void TopLead_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/69/cute-web-email-extractor-advance.html");
		}
		catch (Exception)
		{
		}
	}
}
