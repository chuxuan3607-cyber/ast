using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using ASLeadExtactor.Properties;

public partial class Settings_1 : Form
{
	public string String_0 { get; set; }

	public string String_1 { get; set; }

	public string String_2 { get; set; }

	public string String_3 { get; set; }

	public string String_4 { get; set; }

	public string String_5 { get; set; }

	public string String_6 { get; set; }

	public string String_7 { get; set; }

	public string String_8 { get; set; }

	public string String_9 { get; set; }

	public string String_10 { get; set; }

	public bool method_0()
	{
		return this.chkUseBrowserToScrapePages.Checked;
	}

	public void method_1()
	{
		if (!this.chkUseBrowserToScrapePages.Checked)
		{
			if (!this.chkUseBrowserToLoadSearchEnginePage.Checked)
			{
				this.int_11 = 0;
			}
			else
			{
				this.int_11 = 1;
			}
		}
		else
		{
			this.int_11 = this.comboBoxConcurrentProfileViews.SelectedIndex + 1;
		}
	}

	public string String_11 { get; set; }

	public string String_12 { get; set; }

	public string String_13 { get; set; }

	public string String_14 { get; set; }

	public string String_15 { get; set; }

	public Settings_1(WebLeadExtactor p)
	{
		try
		{
			this.InitializeComponent();
			this.p = p;
			this.textBoxProxyAddress.GotFocus += this.textBoxProxyPassword_GotFocus;
			this.textBoxProxyAddress.LostFocus += this.textBoxProxyPassword_LostFocus;
			this.textBoxProxyPortNumber.GotFocus += this.textBoxProxyPassword_GotFocus;
			this.textBoxProxyPortNumber.LostFocus += this.textBoxProxyPassword_LostFocus;
			this.textBoxProxyUsername.GotFocus += this.textBoxProxyPassword_GotFocus;
			this.textBoxProxyUsername.LostFocus += this.textBoxProxyPassword_LostFocus;
			this.textBoxProxyPassword.GotFocus += this.textBoxProxyPassword_GotFocus;
			this.textBoxProxyPassword.LostFocus += this.textBoxProxyPassword_LostFocus;
			this.textBoxProxyAddress.Text = this.string_34;
			this.textBoxProxyPortNumber.Text = this.string_33;
			this.textBoxProxyUsername.Text = this.string_32;
			this.textBoxProxyPassword.Text = this.string_31;
			this.textBoxProxyAddress.ForeColor = SystemColors.GrayText;
			this.textBoxProxyAddress.Font = new Font(this.Font, FontStyle.Italic);
			this.textBoxProxyPortNumber.ForeColor = SystemColors.GrayText;
			this.textBoxProxyPortNumber.Font = new Font(this.Font, FontStyle.Italic);
			this.textBoxProxyUsername.ForeColor = SystemColors.GrayText;
			this.textBoxProxyUsername.Font = new Font(this.Font, FontStyle.Italic);
			this.textBoxProxyPassword.ForeColor = SystemColors.GrayText;
			this.textBoxProxyPassword.Font = new Font(this.Font, FontStyle.Italic);
			this.comboBoxProxyType.Items.Add("http");
			this.comboBoxProxyType.SelectedIndex = 0;
			this.cmbOmitEamilsContaingingMatchSide.Items.Add("Left Side of Email");
			this.cmbOmitEamilsContaingingMatchSide.Items.Add("Right Side of Email");
			this.cmbOmitEamilsContaingingMatchSide.Items.Add("Any location of Email");
			this.cmbOmitEamilsContaingingMatchSide.SelectedIndex = this.int_26;
			this.cmbMustHaveEmailsMatchSide.Items.Add("Left Side of Email");
			this.cmbMustHaveEmailsMatchSide.Items.Add("Right Side of Email");
			this.cmbMustHaveEmailsMatchSide.Items.Add("Any Side of Email");
			this.cmbMustHaveEmailsMatchSide.SelectedIndex = this.int_27;
			if (!WebLeadExtactor.smethod_25())
			{
				this.chkEmail.Checked = true;
			}
			else
			{
				CheckBox checkBox = this.chkEmail;
				this.chkEmail.Visible = false;
				checkBox.Checked = false;
			}
			this.chkPhone.Checked = true;
			this.chkFax.Checked = true;
			this.chkSkpye.Checked = false;
			this.chkNumberWithInternationCodes.Checked = false;
			this.chkMSN.Checked = false;
			this.chkICQ.Checked = false;
			this.chkAIM.Checked = false;
			this.chkYahoo.Checked = false;
			this.chkWhatsapp.Checked = true;
			this.txtSepAIM.Text = ":";
			this.txtSepFax.Text = ",*;*:* *.*-*";
			this.txtSepGoogle.Text = ":";
			this.txtSepICQ.Text = ":";
			this.txtSepMSN.Text = ":";
			this.txtSepSkype.Text = ":";
			this.txtSepYahoo.Text = ":";
			this.listBoxProxySettings.Columns.AddRange(new ColumnHeader[]
			{
				new ColumnHeader
				{
					Text = "",
					Width = 20
				},
				new ColumnHeader
				{
					Text = "Proxy Server",
					Width = 150
				},
				new ColumnHeader
				{
					Text = "Proxy Type",
					Width = 150
				},
				new ColumnHeader
				{
					Text = "Port",
					Width = 100
				},
				new ColumnHeader
				{
					Text = "Username",
					Width = 150
				},
				new ColumnHeader
				{
					Text = "Password",
					Width = 100
				}
			});
			this.listBoxProxySettings.View = View.Details;
			this.listBoxProxySettings.GridLines = true;
			this.listBoxProxySettings.FullRowSelect = true;
			this.listBoxProxySettings.Columns[5].Width = 0;
			this.listViewCaptcha.Columns.AddRange(new ColumnHeader[]
			{
				new ColumnHeader
				{
					Text = "Domain",
					Width = 100
				},
				new ColumnHeader
				{
					Text = "Captcha html Keyword",
					Width = 500
				}
			});
			this.listViewCaptcha.View = View.Details;
			this.listViewCaptcha.GridLines = true;
			this.listViewCaptcha.FullRowSelect = true;
			this.cmbBoxFilterMatchSide.Items.Add("Left Side of Fetched Number");
			this.cmbBoxFilterMatchSide.Items.Add("Right Side of Fetched Number");
			this.cmbBoxFilterMatchSide.Items.Add("Any Side Fetched Number");
			this.cmbBoxFilterMatchSide.SelectedIndex = this.int_0;
			for (int i = 5; i < 20; i++)
			{
				this.cmbBoxMobilePhoneMinLen.Items.Add(i);
				this.cmbBoxMobilePhoneMaxLen.Items.Add(i);
				this.cmbLandLineMinLen.Items.Add(i);
				this.cmbLandLineMaxLen.Items.Add(i);
			}
			this.cmbBoxMobilePhoneMinLen.SelectedIndex = this.cmbBoxMobilePhoneMinLen.Items.IndexOf(8);
			this.cmbBoxMobilePhoneMaxLen.SelectedIndex = this.cmbBoxMobilePhoneMaxLen.Items.IndexOf(12);
			this.cmbLandLineMinLen.SelectedIndex = this.cmbLandLineMinLen.Items.IndexOf(8);
			this.cmbLandLineMaxLen.SelectedIndex = this.cmbLandLineMaxLen.Items.IndexOf(12);
			this.cmbSubstitute.Items.Add("New line");
			this.cmbSubstitute.Items.Add("Space");
			this.cmbSubstitute.Items.Add("No Substitute");
			this.cmbSubstitute.SelectedIndex = 0;
			this.chkRemoveHTML.Checked = true;
			this.chkRemoveCSS.Checked = true;
			this.chkEmailRemoveCSS.Checked = false;
			this.chkEmailRemoveJavascript.Checked = false;
			this.chkGetPhoneFromLinks.Checked = true;
			this.chkRemoveJavascript.Checked = true;
			for (int j = 0; j < 7; j++)
			{
				this.cmboxDashes.Items.Add(j);
				this.cmBoxSpaces.Items.Add(j);
				this.cmBoxDots.Items.Add(j);
				this.cmBoxComma.Items.Add(j);
			}
			this.cmboxDashes.SelectedIndex = this.cmboxDashes.Items.IndexOf(3);
			this.cmBoxSpaces.SelectedIndex = this.cmBoxSpaces.Items.IndexOf(3);
			this.cmBoxDots.SelectedIndex = this.cmBoxDots.Items.IndexOf(3);
			this.cmBoxComma.SelectedIndex = this.cmBoxComma.Items.IndexOf(1);
			this.PageOrURL.Items.Add("Match Page");
			this.PageOrURL.Items.Add("Match URL");
			this.PageOrURL.SelectedIndex = this.int_1;
			this.comboBoxCountry.Sorted = true;
			this.comboBoxCountry.Items.Add(" Please Select Any Country");
			string text = WebLeadExtactor.smethod_19("Code.ini");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = Settings_1.Class95.func_0) == null)
				{
					goto IL_0DC9;
				}
				IL_0BF9:
				IEnumerable<string> enumerable2 = enumerable.Where(func);
				Func<string, bool> func2;
				if ((func2 = Settings_1.Class95.func_1) == null)
				{
					func2 = (Settings_1.Class95.func_1 = new Func<string, bool>(Settings_1.Class95.class95_0.method_1));
				}
				IEnumerable<string> enumerable3 = enumerable2.Where(func2);
				Func<string, bool> func3;
				if ((func3 = Settings_1.Class95.func_2) == null)
				{
					func3 = (Settings_1.Class95.func_2 = new Func<string, bool>(Settings_1.Class95.class95_0.method_2));
				}
				using (IEnumerator<string> enumerator = enumerable3.Where(func3).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text2 = enumerator.Current;
						if (!("PhoneNumberLen" == text2.Replace("[", "").Replace("]", "")) && !("CurrentCountry" == text2.Replace("[", "").Replace("]", "")) && !("ApplicationSettings" == text2.Replace("[", "").Replace("]", "")) && !("EmailsMatchSide" == text2.Replace("[", "").Replace("]", "")) && !("ExtractorSettings" == text2.Replace("[", "").Replace("]", "")) && !("CheckBoxes" == text2.Replace("[", "").Replace("]", "")) && !("AdvanceSettings" == text2.Replace("[", "").Replace("]", "")))
						{
							this.comboBoxCountry.Items.Add(text2.Replace("[", "").Replace("]", ""));
						}
					}
					goto IL_09AA;
				}
				IL_0DC9:
				func = (Settings_1.Class95.func_0 = new Func<string, bool>(Settings_1.Class95.class95_0.method_0));
				goto IL_0BF9;
			}
			IL_09AA:
			string text3 = WebLeadExtactor.smethod_22("CurrentCountry", "CountryName", "", 100, WebLeadExtactor.smethod_19("Code.ini"));
			if (!(text3 != ""))
			{
				this.comboBoxCountry.SelectedIndex = 0;
			}
			else
			{
				this.comboBoxCountry.SelectedItem = text3;
				this.method_9();
			}
			ColumnHeader columnHeader = new ColumnHeader
			{
				Text = "Country (Double Click Row to Edit)",
				Width = 350
			};
			this.listBoxCoutnryDoamins.Columns.AddRange(new ColumnHeader[] { columnHeader });
			columnHeader = new ColumnHeader
			{
				Text = "Top Level Domain",
				Width = 150
			};
			this.listBoxCoutnryDoamins.Columns.AddRange(new ColumnHeader[] { columnHeader });
			this.listBoxCoutnryDoamins.View = View.Details;
			this.listBoxCoutnryDoamins.CheckBoxes = true;
			this.listBoxCoutnryDoamins.FullRowSelect = true;
			this.listBoxCoutnryDoamins.GridLines = true;
			this.listBoxCoutnryDoamins.Sorting = SortOrder.Ascending;
			this.method_2();
			this.method_14();
			this.tabSettings.DrawMode = TabDrawMode.OwnerDrawFixed;
			this.tabSettings.DrawItem += this.tabSettings_DrawItem;
			this.listViewMimeTypes.Columns.AddRange(new ColumnHeader[]
			{
				new ColumnHeader
				{
					Text = "Mime Type",
					Width = 400
				}
			});
			this.listViewMimeTypes.CheckBoxes = true;
			this.listViewMimeTypes.View = View.Details;
			this.listViewMimeTypes.GridLines = true;
			this.listViewMimeTypes.FullRowSelect = true;
			this.listViewMimeTypes.ListViewItemSorter = null;
			this.method_28();
			if (WebLeadExtactor.smethod_25())
			{
				this.tabSettings.TabPages.Remove(this.tabEmailFilters);
				this.chkEmail.Visible = false;
				this.chkEmail.Checked = false;
				this.chkWhatsapp.Location = this.chkPhone.Location;
				this.chkPhone.Location = this.chkEmail.Location;
			}
			string text4 = WebLeadExtactor.smethod_22("BrowserSettings", "Instances", "10", 10, WebLeadExtactor.smethod_19("settings.ini"));
			if (text4 != "")
			{
				int num = Convert.ToInt32(text4.Trim());
				for (int k = 1; k <= num; k++)
				{
					this.comboBoxConcurrentProfileViews.Items.Add(k);
				}
			}
			this.comboBoxConcurrentProfileViews.SelectedIndex = 4;
			this.int_11 = this.comboBoxConcurrentProfileViews.SelectedIndex + 1;
			Control control = this.labelDetailProfileViewsNumber;
			this.comboBoxConcurrentProfileViews.Enabled = false;
			control.Enabled = false;
			string text5 = WebLeadExtactor.smethod_22("BrowserSettings", "Instances", "100", 10, WebLeadExtactor.smethod_19("settings.ini"));
			if (text4 != "")
			{
				int num2 = Convert.ToInt32(text5.Trim());
				for (int l = 0; l <= num2; l++)
				{
					this.cmbNumScrollPages.Items.Add(l);
				}
			}
			this.cmbNumScrollPages.SelectedIndex = 10;
			this.int_12 = this.cmbNumScrollPages.SelectedIndex;
			Control control2 = this.lblNumScrollPages;
			this.cmbNumScrollPages.Enabled = false;
			control2.Enabled = false;
			this.method_20();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B1:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_2()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("cntry.ini");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				this.string_25 = WebLeadExtactor.smethod_22("AdvanceSettings", "TopLevelDomains", "", 10000, WebLeadExtactor.smethod_19("Code.ini"));
				string[] array2 = ((this.string_25.Trim().Length <= 0) ? null : this.string_25.Trim().Split(new char[] { '!' }));
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = Settings_1.Class95.func_3) == null)
				{
					func = (Settings_1.Class95.func_3 = new Func<string, bool>(Settings_1.Class95.class95_0.method_3));
				}
				IEnumerable<string> enumerable2 = enumerable.Where(func);
				Func<string, bool> func2;
				if ((func2 = Settings_1.Class95.func_4) == null)
				{
					func2 = (Settings_1.Class95.func_4 = new Func<string, bool>(Settings_1.Class95.class95_0.method_4));
				}
				IEnumerable<string> enumerable3 = enumerable2.Where(func2);
				Func<string, bool> func3;
				if ((func3 = Settings_1.Class95.func_5) == null)
				{
					func3 = (Settings_1.Class95.func_5 = new Func<string, bool>(Settings_1.Class95.class95_0.method_5));
				}
				foreach (string text2 in enumerable3.Where(func3))
				{
					Settings_1.Class96 @class = new Settings_1.Class96();
					string text3 = text2.Replace(']', ' ').Replace('[', ' ').Trim();
					ListViewItem listViewItem = this.listBoxCoutnryDoamins.Items.Add(text3);
					@class.string_0 = WebLeadExtactor.smethod_22(text3, "CD", "", 10000, text);
					listViewItem.SubItems.Add(@class.string_0);
					if (@class.string_0.Length > 0 && array2 != null && array2.Any(new Func<string, bool>(@class.method_0)))
					{
						listViewItem.Checked = true;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public int GetCaptchaOption()
	{
		return this.int_28;
	}

	private int method_3()
	{
		int num;
		try
		{
			if (!this.radioBtnStopAndResolveCaptcha.Checked)
			{
				if (!this.radioBtnContinueExtractionShowCaptchaPage.Checked)
				{
					this.int_28 = 2;
					num = 2;
				}
				else
				{
					this.int_28 = 1;
					num = 1;
				}
			}
			else
			{
				this.int_28 = 0;
				num = 0;
			}
		}
		catch (Exception)
		{
			num = 1;
		}
		return num;
	}

	private void method_4(int int_30)
	{
		try
		{
			if (int_30 != 0)
			{
				if (int_30 == 1)
				{
					this.radioBtnContinueExtractionShowCaptchaPage.Checked = true;
				}
			}
			else
			{
				this.radioBtnStopAndResolveCaptcha.Checked = true;
			}
			if (int_30 == 2)
			{
				this.radioBtnNeverResolveCaptcha.Checked = true;
			}
		}
		catch
		{
		}
	}

	private void btnApplySettings_Click(object sender, EventArgs e)
	{
		try
		{
			this.String_12 = this.richOnlyParseURLNotHaving.Text;
			this.String_1 = this.textBoxProxyTestingWebsite.Text;
			this.string_29 = this.method_19();
			this.String_0 = this.richSkipURLParsing.Text;
			this.String_13 = this.richTextRemoveText.Text;
			this.String_14 = this.richReplaceTxt.Text;
			this.int_1 = this.cmbBoxFilterMatchSide.SelectedIndex;
			this.String_2 = this.richOnlyParseURLHaving.Text;
			this.bool_0 = this.chkOnlyParseURLHaving.Checked;
			this.string_24 = this.richTextBoxParsePageonlyHaving.Text.Trim();
			this.bool_25 = this.chkParsePageonlyIfHasAllKeywords.Checked;
			this.string_30 = this.richTextBoxExclude.Text.Trim();
			this.bool_48 = this.chkExcludeIfPageHasAllKeywords.Checked;
			this.bool_49 = this.chkchkExcludeIfPageTileHas.Checked;
			this.String_15 = this.richCrawlURLIfPageHas.Text;
			this.bool_46 = this.chkCrawlURLIfPageHasAllKeywords.Checked;
			this.bool_45 = this.chkCrawlURLIfPageTitleHas.Checked;
			this.long_4 = Convert.ToInt64(this.txtSearchEngineMinDelay.Text);
			this.long_5 = Convert.ToInt64(this.txtSearchEngineMaxDelay.Text);
			this.bool_1 = this.chkRemoveHTML.Checked;
			this.int_6 = this.cmbSubstitute.SelectedIndex;
			this.bool_2 = this.chkRemoveCSS.Checked;
			this.bool_4 = this.chkEmailRemoveCSS.Checked;
			this.bool_5 = this.chkEmailRemoveJavascript.Checked;
			this.bool_3 = this.chkGetPhoneFromLinks.Checked;
			this.bool_6 = this.chkRemoveJavascript.Checked;
			this.int_3 = Convert.ToInt32(this.cmbBoxMobilePhoneMinLen.SelectedItem);
			this.int_5 = Convert.ToInt32(this.cmbBoxMobilePhoneMaxLen.SelectedItem);
			this.int_2 = Convert.ToInt32(this.cmbLandLineMinLen.SelectedItem);
			this.int_4 = Convert.ToInt32(this.cmbLandLineMaxLen.SelectedItem);
			this.bool_34 = this.chkLocalDialingCode.Checked;
			this.bool_35 = this.chkNeverExtractNumberWithZero.Enabled && this.chkNeverExtractNumberWithZero.Checked;
			this.bool_14 = this.chkUseBrowserToLoadSearchEnginePage.Checked;
			this.bool_15 = this.chkScrollSearchEnginePage.Checked && this.chkUseBrowserToLoadSearchEnginePage.Checked;
			this.bool_16 = this.chkAutoAdjustSearchEngineDelayTiming.Checked;
			this.bool_17 = this.chkUseBrowserToScrapePages.Checked;
			this.bool_19 = this.chkDonotLoadImages.Checked;
			this.bool_18 = this.chkScrollWebsitePage.Checked && this.chkUseBrowserToScrapePages.Checked;
			this.int_13 = Convert.ToInt32(this.txtScrollSteps.Text);
			this.int_14 = Convert.ToInt32(this.txtScrollStepDelay.Text);
			this.int_15 = Convert.ToInt32(this.textBoxAjaxDelay.Text);
			this.int_11 = this.comboBoxConcurrentProfileViews.SelectedIndex + 1;
			this.int_12 = this.cmbNumScrollPages.SelectedIndex;
			this.bool_47 = this.chkMatchEmailDomainWith.Checked;
			this.bool_10 = this.chkValidateEmailExtractionTime.Checked;
			this.int_24 = Convert.ToInt32(this.txtEmailMaxLength.Text);
			this.int_25 = Convert.ToInt32(this.txtDomainPartLen.Text);
			this.int_7 = Convert.ToInt32(this.cmboxDashes.SelectedItem);
			this.int_8 = Convert.ToInt32(this.cmBoxSpaces.SelectedItem);
			this.int_9 = Convert.ToInt32(this.cmBoxDots.SelectedItem);
			this.int_10 = Convert.ToInt32(this.cmBoxComma.SelectedItem);
			this.String_4 = this.richOmitPhoneContainging.Text;
			this.String_5 = this.richCountryCode.Text;
			this.String_6 = this.richMobileCode.Text;
			this.String_7 = this.richLandLineCode.Text;
			this.bool_32 = this.checkBoxExtractMobile.Checked;
			this.bool_33 = this.checkBoxExtractLandLine.Checked;
			this.bool_34 = this.chkLocalDialingCode.Checked;
			this.bool_35 = this.chkNeverExtractNumberWithZero.Enabled && this.chkNeverExtractNumberWithZero.Checked;
			this.String_8 = this.richOmitEamilsContainging.Text;
			this.String_9 = this.richEmailMustHave.Text;
			this.String_10 = this.richEmailMustContain.Text;
			this.String_11 = this.TxtBoxRegex.Text;
			this.string_25 = "";
			foreach (object obj in this.listBoxCoutnryDoamins.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				this.string_25 += ((!(this.string_25 != "")) ? listViewItem.SubItems[1].Text.Trim().ToLower() : ("!" + listViewItem.SubItems[1].Text.Trim().ToLower()));
			}
			this.bool_7 = this.chkEmail.Checked;
			this.bool_8 = this.chkPhone.Checked;
			this.bool_9 = this.chkFax.Checked;
			this.bool_11 = this.chkNumberWithInternationCodes.Checked;
			this.bool_12 = this.chkWhatsapp.Checked;
			this.string_16 = ((!this.checkBoxUserRandom.Checked) ? this.comboBoxUserAgent.SelectedItem.ToString() : this.comboBoxUserAgent.Items[this.random_0.Next(0, this.comboBoxUserAgent.Items.Count - 1)].ToString());
			this.bool_24 = this.checkBoxClearLogs.Checked;
			this.bool_13 = this.checkExtractExcelWord.Checked;
			this.method_8();
			this.string_22 = this.richTextDotSymbol.Text;
			this.string_23 = this.richTextAtRateOfSymbol.Text;
			this.bool_31 = this.checkBoxAutoSave.Checked;
			if (this.bool_31)
			{
				this.bool_26 = this.checkBoxLoadLastSearchAndData.Checked;
				this.bool_27 = this.checkBoxSaveUnprocesssedLinks.Checked;
				this.bool_28 = this.checkBoxSaveFetchedLinks.Checked;
				this.bool_29 = this.checkBoxKeepLastSearhPathMySelf.Checked;
				this.bool_30 = this.checkBoxAutoSaveGrid.Checked;
				if (this.bool_30)
				{
					this.int_18 = Convert.ToInt32(this.textBoxAutoSaveNumRecords.Text);
				}
			}
			this.bool_20 = this.checkBoxMaxEmailsPerDomain.Checked;
			this.int_16 = Convert.ToInt32(this.textBoxMaxEmailsPerDomain.Text);
			this.bool_21 = this.chkStopCrawlingDomainWithNoResults.Checked;
			this.int_17 = Convert.ToInt32(this.txtCrawlingCountPerdomainWithNoResults.Text);
			this.long_0 = Convert.ToInt64(this.textBoxMaxPagesPerSearch.Text);
			this.long_1 = Convert.ToInt64(this.textBoxMaxSearchEnginePages.Text);
			this.long_2 = Convert.ToInt64(this.textBoxMaxPerDomain.Text);
			this.long_3 = Convert.ToInt64(this.textBoxDelay.Text);
			this.bool_38 = this.checkBoxRespectRobots.Checked;
			this.bool_39 = this.checkBoxRecrawling.Checked;
			this.bool_23 = this.chkUseProxies.Checked;
			if (this.bool_23)
			{
				if (this.listBoxProxySettings.Items.Count >= 1)
				{
					if (this.listBoxProxySettings.CheckedItems.Count < 1)
					{
						MessageBox.Show("You have not checked any proxy server in list box.");
						return;
					}
					this.string_17 = "";
					this.string_18 = "";
					this.string_19 = "";
					this.string_20 = "";
					this.string_21 = "";
					using (IEnumerator enumerator2 = this.listBoxProxySettings.CheckedItems.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							ListViewItem listViewItem2 = (ListViewItem)obj2;
							if (!string.IsNullOrEmpty(this.string_17))
							{
								this.string_21 += "\r";
								this.string_21 += listViewItem2.SubItems[2].Text.Trim();
								this.string_17 += "\r";
								this.string_17 += listViewItem2.SubItems[1].Text.Trim();
								this.string_18 += "\r";
								this.string_18 += listViewItem2.SubItems[3].Text.Trim();
								this.string_19 += "\r";
								this.string_19 += listViewItem2.SubItems[4].Text.Trim();
								this.string_20 += "\r";
								this.string_20 += listViewItem2.SubItems[5].Text.Trim();
							}
							else
							{
								this.string_21 = listViewItem2.SubItems[2].Text.Trim();
								this.string_17 = listViewItem2.SubItems[1].Text.Trim();
								this.string_18 = listViewItem2.SubItems[3].Text.Trim();
								this.string_19 = listViewItem2.SubItems[4].Text.Trim();
								this.string_20 = listViewItem2.SubItems[5].Text.Trim();
							}
						}
						goto IL_072F;
					}
				}
				MessageBox.Show("Please add proxy server in proxy list or set proxy server to defult.");
				return;
			}
			IL_072F:
			this.bool_36 = this.chkCookiesEnable.Checked;
			this.bool_50 = this.chkEnableAutoDecompression.Checked;
			this.bool_37 = this.chkSSLCertificateValidation.Checked;
			this.bool_38 = this.checkBoxRespectRobots.Checked;
			this.bool_39 = this.checkBoxRecrawling.Checked;
			this.bool_40 = this.chkRespectMetaRobotsNoFollow.Checked;
			this.bool_41 = this.chkRespectHttpXRobotsTagHeaderNoFollowEnabled.Checked;
			this.bool_42 = this.chkRespectAnchorRelNoFollowEnabled.Checked;
			this.bool_43 = this.chkIsIgnoreRobotsDotTextIfRootDisallowed.Checked;
			this.int_27 = Convert.ToInt32(this.cmbMustHaveEmailsMatchSide.SelectedIndex);
			this.int_26 = Convert.ToInt32(this.cmbOmitEamilsContaingingMatchSide.SelectedIndex);
			if (this.txtMaxConnectionPerDomain.Text.Length > 0)
			{
				this.int_20 = Convert.ToInt32(this.txtMaxConnectionPerDomain.Text);
			}
			if (this.txtMaxLinkstoCrawlPerPage.Text.Length > 0)
			{
				this.int_21 = Convert.ToInt32(this.txtMaxLinkstoCrawlPerPage.Text);
			}
			if (this.txtMaxMemoryLimit.Text.Length > 0)
			{
				this.int_22 = Convert.ToInt32(this.txtMaxMemoryLimit.Text);
			}
			if (this.txtPageRequestTimeout.Text.Length <= 0 || Convert.ToInt32(this.txtPageRequestTimeout.Text) >= 300)
			{
				this.txtPageRequestTimeout.Text = "0";
				this.int_23 = 0;
			}
			else
			{
				this.int_23 = Convert.ToInt32(this.txtPageRequestTimeout.Text);
			}
			this.bool_44 = this.chkRequestAuthorization.Checked;
			if (this.bool_44)
			{
				this.string_26 = this.txtLoginUser.Text.Replace("\0", string.Empty);
				this.string_27 = this.txtPassword.Text.Replace("\0", string.Empty);
				if (string.IsNullOrEmpty(this.txtLoginUser.Text.Trim()))
				{
					this.bool_44 = false;
					this.string_26 = "";
					this.string_27 = "";
				}
			}
			this.method_27();
			base.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B3:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnCancelSettings_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	public void method_5()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("URLFilters.dat");
			if (File.Exists(text))
			{
				this.richSkipURLParsing.Text = "";
				string[] array = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = Settings_1.Class95.<>9__177_0) == null)
				{
					goto IL_18DB;
				}
				IL_1899:
				using (IEnumerator<string> enumerator = enumerable.Where(func).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text2 = enumerator.Current;
						this.richSkipURLParsing.AppendText(text2 + Environment.NewLine);
					}
					goto IL_0017;
				}
				IL_18DB:
				func = (Settings_1.Class95.<>9__177_0 = (string s) => s.Trim().Length > 0);
				goto IL_1899;
			}
			IL_0017:
			text = WebLeadExtactor.smethod_19("RTxtFilters.dat");
			if (File.Exists(text))
			{
				this.richTextRemoveText.Text = "";
				string[] array2 = File.ReadAllLines(text);
				IEnumerable<string> enumerable2 = array2;
				Func<string, bool> func2;
				if ((func2 = Settings_1.Class95.<>9__177_1) == null)
				{
					goto IL_195F;
				}
				IL_1916:
				using (IEnumerator<string> enumerator2 = enumerable2.Where(func2).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						string text3 = enumerator2.Current;
						this.richTextRemoveText.AppendText(text3 + Environment.NewLine);
					}
					goto IL_002D;
				}
				IL_195F:
				func2 = (Settings_1.Class95.<>9__177_1 = (string s) => s.Trim().Length > 0);
				goto IL_1916;
			}
			IL_002D:
			text = WebLeadExtactor.smethod_19("rpltxt.dat");
			if (File.Exists(text))
			{
				this.richReplaceTxt.Text = "";
				string[] array3 = File.ReadAllLines(text);
				IEnumerable<string> enumerable3 = array3;
				Func<string, bool> func3;
				if ((func3 = Settings_1.Class95.<>9__177_2) == null)
				{
					goto IL_19E3;
				}
				IL_199A:
				using (IEnumerator<string> enumerator3 = enumerable3.Where(func3).GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						string text4 = enumerator3.Current;
						this.richReplaceTxt.AppendText(text4 + Environment.NewLine);
					}
					goto IL_0043;
				}
				IL_19E3:
				func3 = (Settings_1.Class95.<>9__177_2 = (string s) => s.Trim().Length > 0);
				goto IL_199A;
			}
			IL_0043:
			text = WebLeadExtactor.smethod_19("omit.dat");
			if (File.Exists(text))
			{
				string[] array4 = File.ReadAllLines(text);
				this.richOmitPhoneContainging.Text = "";
				IEnumerable<string> enumerable4 = array4;
				Func<string, bool> func4;
				if ((func4 = Settings_1.Class95.<>9__177_3) == null)
				{
					goto IL_1A67;
				}
				IL_1A1E:
				using (IEnumerator<string> enumerator4 = enumerable4.Where(func4).GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						string text5 = enumerator4.Current;
						this.richOmitPhoneContainging.AppendText(text5 + Environment.NewLine);
					}
					goto IL_0059;
				}
				IL_1A67:
				func4 = (Settings_1.Class95.<>9__177_3 = (string s) => s.Trim().Length > 0);
				goto IL_1A1E;
			}
			IL_0059:
			text = WebLeadExtactor.smethod_19("omitemail.dat");
			if (File.Exists(text))
			{
				this.richOmitEamilsContainging.Text = "";
				string[] array5 = File.ReadAllLines(text);
				IEnumerable<string> enumerable5 = array5;
				Func<string, bool> func5;
				if ((func5 = Settings_1.Class95.<>9__177_4) == null)
				{
					goto IL_1AEB;
				}
				IL_1AA2:
				using (IEnumerator<string> enumerator5 = enumerable5.Where(func5).GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						string text6 = enumerator5.Current;
						this.richOmitEamilsContainging.AppendText(text6 + Environment.NewLine);
					}
					goto IL_006F;
				}
				IL_1AEB:
				func5 = (Settings_1.Class95.<>9__177_4 = (string s) => s.Trim().Length > 0);
				goto IL_1AA2;
			}
			IL_006F:
			text = WebLeadExtactor.smethod_19("usragt.dat");
			if (File.Exists(text) && this.comboBoxUserAgent.Items.Count < 1)
			{
				string[] array6 = File.ReadAllLines(text);
				IEnumerable<string> enumerable6 = array6;
				Func<string, bool> func6;
				if ((func6 = Settings_1.Class95.<>9__177_5) == null)
				{
					goto IL_1B73;
				}
				IL_1B2E:
				using (IEnumerator<string> enumerator6 = enumerable6.Where(func6).GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						string text7 = enumerator6.Current;
						this.comboBoxUserAgent.Items.Add(text7);
					}
					goto IL_008B;
				}
				IL_1B73:
				func6 = (Settings_1.Class95.<>9__177_5 = (string s) => s.Trim().Length > 0);
				goto IL_1B2E;
			}
			IL_008B:
			text = WebLeadExtactor.smethod_19("ratesymb.dat");
			if (File.Exists(text))
			{
				this.richTextAtRateOfSymbol.Text = "";
				string[] array7 = File.ReadAllLines(text);
				IEnumerable<string> enumerable7 = array7;
				Func<string, bool> func7;
				if ((func7 = Settings_1.Class95.<>9__177_6) == null)
				{
					goto IL_1BF7;
				}
				IL_1BAE:
				using (IEnumerator<string> enumerator7 = enumerable7.Where(func7).GetEnumerator())
				{
					while (enumerator7.MoveNext())
					{
						string text8 = enumerator7.Current;
						this.richTextAtRateOfSymbol.AppendText(text8 + Environment.NewLine);
					}
					goto IL_00A1;
				}
				IL_1BF7:
				func7 = (Settings_1.Class95.<>9__177_6 = (string s) => s.Trim().Length > 0);
				goto IL_1BAE;
			}
			IL_00A1:
			this.string_23 = this.richTextAtRateOfSymbol.Text;
			text = WebLeadExtactor.smethod_19("dotsymb.dat");
			if (File.Exists(text))
			{
				this.richTextDotSymbol.Text = "";
				string[] array8 = File.ReadAllLines(text);
				IEnumerable<string> enumerable8 = array8;
				Func<string, bool> func8;
				if ((func8 = Settings_1.Class95.<>9__177_7) == null)
				{
					goto IL_1C7B;
				}
				IL_1C32:
				using (IEnumerator<string> enumerator8 = enumerable8.Where(func8).GetEnumerator())
				{
					while (enumerator8.MoveNext())
					{
						string text9 = enumerator8.Current;
						this.richTextDotSymbol.AppendText(text9 + Environment.NewLine);
					}
					goto IL_00C8;
				}
				IL_1C7B:
				func8 = (Settings_1.Class95.<>9__177_7 = (string s) => s.Trim().Length > 0);
				goto IL_1C32;
			}
			IL_00C8:
			this.string_22 = this.richTextDotSymbol.Text;
			text = WebLeadExtactor.smethod_19("pgh.dat");
			if (File.Exists(text))
			{
				this.richTextBoxParsePageonlyHaving.Text = "";
				string[] array9 = File.ReadAllLines(text);
				IEnumerable<string> enumerable9 = array9;
				Func<string, bool> func9;
				if ((func9 = Settings_1.Class95.<>9__177_8) == null)
				{
					goto IL_1CFF;
				}
				IL_1CB6:
				using (IEnumerator<string> enumerator9 = enumerable9.Where(func9).GetEnumerator())
				{
					while (enumerator9.MoveNext())
					{
						string text10 = enumerator9.Current;
						this.richTextBoxParsePageonlyHaving.AppendText(text10 + Environment.NewLine);
					}
					goto IL_00EF;
				}
				IL_1CFF:
				func9 = (Settings_1.Class95.<>9__177_8 = (string s) => s.Trim().Length > 0);
				goto IL_1CB6;
			}
			IL_00EF:
			this.string_24 = this.richTextBoxParsePageonlyHaving.Text.Trim();
			string text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bParsePageonlyIfHasAllKeywords", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox = this.chkParsePageonlyIfHasAllKeywords;
				this.bool_25 = false;
				checkBox.Checked = false;
			}
			else
			{
				CheckBox checkBox2 = this.chkParsePageonlyIfHasAllKeywords;
				this.bool_25 = true;
				checkBox2.Checked = true;
			}
			text = WebLeadExtactor.smethod_19("urlh.dat");
			if (File.Exists(text))
			{
				this.richOnlyParseURLHaving.Text = "";
				string[] array10 = File.ReadAllLines(text);
				IEnumerable<string> enumerable10 = array10;
				Func<string, bool> func10;
				if ((func10 = Settings_1.Class95.<>9__177_9) == null)
				{
					goto IL_1D9E;
				}
				IL_1D55:
				using (IEnumerator<string> enumerator10 = enumerable10.Where(func10).GetEnumerator())
				{
					while (enumerator10.MoveNext())
					{
						string text12 = enumerator10.Current;
						this.richOnlyParseURLHaving.AppendText(text12 + Environment.NewLine);
					}
					goto IL_0167;
				}
				IL_1D9E:
				func10 = (Settings_1.Class95.<>9__177_9 = (string s) => s.Trim().Length > 0);
				goto IL_1D55;
			}
			IL_0167:
			text = WebLeadExtactor.smethod_19("urlnh.dat");
			if (File.Exists(text))
			{
				this.richOnlyParseURLNotHaving.Text = "";
				string[] array11 = File.ReadAllLines(text);
				IEnumerable<string> enumerable11 = array11;
				Func<string, bool> func11;
				if ((func11 = Settings_1.Class95.<>9__177_10) == null)
				{
					goto IL_1E22;
				}
				IL_1DD9:
				using (IEnumerator<string> enumerator11 = enumerable11.Where(func11).GetEnumerator())
				{
					while (enumerator11.MoveNext())
					{
						string text13 = enumerator11.Current;
						this.richOnlyParseURLNotHaving.AppendText(text13 + Environment.NewLine);
					}
					goto IL_017D;
				}
				IL_1E22:
				func11 = (Settings_1.Class95.<>9__177_10 = (string s) => s.Trim().Length > 0);
				goto IL_1DD9;
			}
			IL_017D:
			text = WebLeadExtactor.smethod_19("purlifp.dat");
			if (File.Exists(text))
			{
				this.richCrawlURLIfPageHas.Text = "";
				string[] array12 = File.ReadAllLines(text);
				IEnumerable<string> enumerable12 = array12;
				Func<string, bool> func12;
				if ((func12 = Settings_1.Class95.<>9__177_11) == null)
				{
					goto IL_1EA6;
				}
				IL_1E5D:
				using (IEnumerator<string> enumerator12 = enumerable12.Where(func12).GetEnumerator())
				{
					while (enumerator12.MoveNext())
					{
						string text14 = enumerator12.Current;
						this.richCrawlURLIfPageHas.AppendText(text14 + Environment.NewLine);
					}
					goto IL_0193;
				}
				IL_1EA6:
				func12 = (Settings_1.Class95.<>9__177_11 = (string s) => s.Trim().Length > 0);
				goto IL_1E5D;
			}
			IL_0193:
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bCrawlURLIfPageHasAllKeywords", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox3 = this.chkCrawlURLIfPageHasAllKeywords;
				this.bool_46 = false;
				checkBox3.Checked = false;
			}
			else
			{
				CheckBox checkBox4 = this.chkCrawlURLIfPageHasAllKeywords;
				this.bool_46 = true;
				checkBox4.Checked = true;
			}
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bCrawlURLIfPageTitleHas", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox5 = this.chkCrawlURLIfPageTitleHas;
				this.bool_45 = false;
				checkBox5.Checked = false;
			}
			else
			{
				CheckBox checkBox6 = this.chkCrawlURLIfPageTitleHas;
				this.bool_45 = true;
				checkBox6.Checked = true;
			}
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bOnlyParseURLHaving", "False", 100, WebLeadExtactor.smethod_19("contactypes.ini"));
			this.chkOnlyParseURLHaving.Checked = (this.bool_0 = text11.Contains("True"));
			text = WebLeadExtactor.smethod_19("exclude.dat");
			if (File.Exists(text))
			{
				this.richTextBoxExclude.Text = "";
				string[] array13 = File.ReadAllLines(text);
				IEnumerable<string> enumerable13 = array13;
				Func<string, bool> func13;
				if ((func13 = Settings_1.Class95.<>9__177_12) == null)
				{
					goto IL_1F60;
				}
				IL_1F17:
				using (IEnumerator<string> enumerator13 = enumerable13.Where(func13).GetEnumerator())
				{
					while (enumerator13.MoveNext())
					{
						string text15 = enumerator13.Current;
						this.richTextBoxExclude.AppendText(text15 + Environment.NewLine);
					}
					goto IL_0285;
				}
				IL_1F60:
				func13 = (Settings_1.Class95.<>9__177_12 = (string s) => s.Trim().Length > 0);
				goto IL_1F17;
			}
			IL_0285:
			this.string_30 = this.richTextBoxExclude.Text.Trim();
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bExcludeIfPageHasAllKeywords", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox7 = this.chkExcludeIfPageHasAllKeywords;
				this.bool_48 = false;
				checkBox7.Checked = false;
			}
			else
			{
				CheckBox checkBox8 = this.chkExcludeIfPageHasAllKeywords;
				this.bool_48 = true;
				checkBox8.Checked = true;
			}
			text = WebLeadExtactor.smethod_19("emailmust.dat");
			if (File.Exists(text))
			{
				this.richEmailMustHave.Text = "";
				string[] array14 = File.ReadAllLines(text);
				IEnumerable<string> enumerable14 = array14;
				Func<string, bool> func14;
				if ((func14 = Settings_1.Class95.<>9__177_13) == null)
				{
					goto IL_1FFF;
				}
				IL_1FB6:
				using (IEnumerator<string> enumerator14 = enumerable14.Where(func14).GetEnumerator())
				{
					while (enumerator14.MoveNext())
					{
						string text16 = enumerator14.Current;
						this.richEmailMustHave.AppendText(text16 + Environment.NewLine);
					}
					goto IL_02FD;
				}
				IL_1FFF:
				func14 = (Settings_1.Class95.<>9__177_13 = (string s) => s.Trim().Length > 0);
				goto IL_1FB6;
			}
			IL_02FD:
			this.String_9 = this.richEmailMustHave.Text;
			text = WebLeadExtactor.smethod_19("emailContain.dat");
			if (File.Exists(text))
			{
				this.richEmailMustContain.Text = "";
				string[] array15 = File.ReadAllLines(text);
				IEnumerable<string> enumerable15 = array15;
				Func<string, bool> func15;
				if ((func15 = Settings_1.Class95.<>9__177_14) == null)
				{
					goto IL_2083;
				}
				IL_203A:
				using (IEnumerator<string> enumerator15 = enumerable15.Where(func15).GetEnumerator())
				{
					while (enumerator15.MoveNext())
					{
						string text17 = enumerator15.Current;
						this.richEmailMustContain.AppendText(text17 + Environment.NewLine);
					}
					goto IL_0324;
				}
				IL_2083:
				func15 = (Settings_1.Class95.<>9__177_14 = (string s) => s.Trim().Length > 0);
				goto IL_203A;
			}
			IL_0324:
			this.String_10 = this.richEmailMustContain.Text;
			this.String_15 = this.richCrawlURLIfPageHas.Text.Trim();
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bCrawlURLIfPageHasAllKeywords", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox9 = this.chkCrawlURLIfPageHasAllKeywords;
				this.bool_46 = false;
				checkBox9.Checked = false;
			}
			else
			{
				CheckBox checkBox10 = this.chkCrawlURLIfPageHasAllKeywords;
				this.bool_46 = true;
				checkBox10.Checked = true;
			}
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bCrawlURLIfPageTitleHas", "False", 10000, WebLeadExtactor.smethod_19("contactypes.ini"));
			if (!text11.Contains("True"))
			{
				CheckBox checkBox11 = this.chkCrawlURLIfPageTitleHas;
				this.bool_45 = false;
				checkBox11.Checked = false;
			}
			else
			{
				CheckBox checkBox12 = this.chkCrawlURLIfPageTitleHas;
				this.bool_45 = true;
				checkBox12.Checked = true;
			}
			text = WebLeadExtactor.smethod_19("code.ini");
			text11 = WebLeadExtactor.smethod_22("CheckBoxes", "bOnlyParseURLHaving", "False", 100, text);
			this.chkOnlyParseURLHaving.Checked = (this.bool_0 = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("PhoneNumberLen", "MobileMinLen", "8", 10000, text);
			this.cmbBoxMobilePhoneMinLen.SelectedIndex = this.cmbBoxMobilePhoneMinLen.Items.IndexOf(Convert.ToInt32(text11));
			this.int_3 = Convert.ToInt32(this.cmbBoxMobilePhoneMinLen.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("PhoneNumberLen", "MobileMaxLen", "12", 10000, text);
			this.cmbBoxMobilePhoneMaxLen.SelectedIndex = this.cmbBoxMobilePhoneMaxLen.Items.IndexOf(Convert.ToInt32(text11));
			this.int_5 = Convert.ToInt32(this.cmbBoxMobilePhoneMaxLen.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("PhoneNumberLen", "LandLineMinLen", "8", 10000, text);
			this.cmbLandLineMinLen.SelectedIndex = this.cmbLandLineMinLen.Items.IndexOf(Convert.ToInt32(text11));
			this.int_2 = Convert.ToInt32(this.cmbLandLineMinLen.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("PhoneNumberLen", "LandLineMaxLen", "12", 10000, text);
			this.cmbLandLineMaxLen.SelectedIndex = this.cmbLandLineMaxLen.Items.IndexOf(Convert.ToInt32(text11));
			this.int_4 = Convert.ToInt32(this.cmbLandLineMaxLen.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "proxyTestWebSite", "http://www.google.com", 10000, text);
			this.String_1 = (this.textBoxProxyTestingWebsite.Text = text11.Replace("\0", string.Empty));
			text11 = WebLeadExtactor.smethod_22("SpacialChars", "Dots", "3", 10000, text);
			this.cmBoxDots.SelectedIndex = this.cmBoxDots.Items.IndexOf(Convert.ToInt32(text11));
			this.int_9 = Convert.ToInt32(this.cmBoxDots.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("SpacialChars", "Commas", "1", 10000, text);
			this.cmBoxComma.SelectedIndex = this.cmBoxComma.Items.IndexOf(Convert.ToInt32(text11));
			this.int_10 = Convert.ToInt32(this.cmBoxComma.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("SpacialChars", "Dashes", "3", 10000, text);
			this.cmboxDashes.SelectedIndex = this.cmboxDashes.Items.IndexOf(Convert.ToInt32(text11));
			this.int_7 = Convert.ToInt32(this.cmboxDashes.SelectedItem);
			text11 = WebLeadExtactor.smethod_22("SpacialChars", "Spaces", "3", 10000, text);
			this.cmBoxSpaces.SelectedIndex = this.cmBoxSpaces.Items.IndexOf(Convert.ToInt32(text11));
			this.int_8 = Convert.ToInt32(this.cmBoxSpaces.SelectedItem);
			text = WebLeadExtactor.smethod_19("contactypes.ini");
			text11 = WebLeadExtactor.smethod_22("ContactType", "chkEmail", "True", 100, text);
			this.chkEmail.Checked = (this.bool_7 = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("ContactType", "chkPhone", "True", 100, text);
			this.chkPhone.Checked = (this.bool_8 = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("ContactType", "chkFax", "True", 100, text);
			this.chkFax.Checked = (this.bool_9 = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("ContactType", "chkMustInternationalCode", "True", 100, text);
			this.chkNumberWithInternationCodes.Checked = (this.bool_11 = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("ContactType", "chkWhatsapp", "True", 100, text);
			this.chkWhatsapp.Checked = (this.bool_12 = text11.Contains("True"));
			this.string_15 = (this.txtSepFax.Text = WebLeadExtactor.smethod_22("Separator", "strSepFax", ",*;*:* *.*-*", 10000, text));
			text = WebLeadExtactor.smethod_19("Code.ini");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MatchTitleLevelKeywords", "False", 10000, text);
			this.bool_22 = (this.chkParsePageonlyHasInTitle.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "ExcludeTitle", "False", 10000, text);
			this.bool_49 = (this.chkchkExcludeIfPageTileHas.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "UserAgent", "3", 10000, text);
			this.comboBoxUserAgent.SelectedIndex = Convert.ToInt32(text11);
			this.string_16 = this.comboBoxUserAgent.SelectedItem.ToString();
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxPagesPerSearch", "10000000", 10000, text);
			this.textBoxMaxPagesPerSearch.Text = text11;
			this.long_0 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxPagesPerSearchEngine", "10000", 10000, text);
			this.textBoxMaxSearchEnginePages.Text = text11;
			this.long_1 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxPerDomain", "10000000", 10000, text);
			this.textBoxMaxPerDomain.Text = text11;
			this.long_2 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "SearchEngineMinDelay", "3000", 10000, text);
			this.txtSearchEngineMinDelay.Text = text11;
			this.long_4 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "SearchEngineMaxDelay", "15000", 10000, text);
			this.txtSearchEngineMaxDelay.Text = text11;
			this.long_5 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "Delay", "1000", 10000, text);
			this.textBoxDelay.Text = text11;
			this.long_3 = Convert.ToInt64(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bMaxEmailsPerDomain", "false", 10000, text);
			this.bool_20 = (this.checkBoxMaxEmailsPerDomain.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "iMaxEmailAddressPerDomain", "1000", 10000, text);
			this.textBoxMaxEmailsPerDomain.Text = text11;
			this.int_16 = Convert.ToInt32(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bStopCrawlingDomainWithNoResults", "false", 10000, text);
			this.bool_21 = (this.chkStopCrawlingDomainWithNoResults.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "CrawlingCountPerdomainWithNoResults", "50", 10000, text);
			this.txtCrawlingCountPerdomainWithNoResults.Text = text11;
			this.int_17 = Convert.ToInt32(text11);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "RandUserAgent", "False", 10000, text);
			this.checkBoxUserRandom.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "ClearLogs", "True", 10000, text);
			this.checkBoxClearLogs.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "ExtractExcelWord", "True", 10000, text);
			this.checkExtractExcelWord.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "ExtractLinksFromTextAlso", "True", 10000, text);
			this.chkExtractLinksFromTextAlso.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bLoadLastSearchAndData", "False", 10000, text);
			this.bool_26 = (this.checkBoxLoadLastSearchAndData.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bSaveUnprocesssedLinks", "True", 10000, text);
			this.bool_27 = (this.checkBoxSaveUnprocesssedLinks.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bSaveFetchedLinks", "True", 10000, text);
			this.bool_28 = (this.checkBoxSaveFetchedLinks.Checked = text11.Contains("True"));
			this.bool_29 = (this.checkBoxKeepLastSearhPathMySelf.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "iAutoSaveNumRecords", "100", 10000, text);
			this.textBoxAutoSaveNumRecords.Text = text11;
			if (text11.Length > 0)
			{
				this.int_18 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bAutoSaveGrid", "True", 10000, text);
			this.bool_30 = (this.checkBoxAutoSaveGrid.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "AutoSave", "True", 10000, text);
			this.bool_31 = (this.checkBoxAutoSave.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "iMaxEmailAddressPerDomain", "10000", 10000, text);
			this.textBoxMaxEmailsPerDomain.Text = text11;
			if (text11.Length > 0)
			{
				this.int_16 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "FetchMobiles", "True", 10000, text);
			this.bool_32 = (this.checkBoxExtractMobile.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "FetchLandlines", "True", 10000, text);
			this.bool_33 = (this.checkBoxExtractLandLine.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "DashDateYearFirst", "True", 10000, text);
			this.chkboxDashDateYearFirst.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "DashDateYearLast", "True", 10000, text);
			this.chkboxDashDateYearLast.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MatchEmailDomainWith", "False", 10000, text);
			this.bool_47 = (this.chkMatchEmailDomainWith.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bValidateEmailRuntime", "False", 10000, text);
			this.bool_10 = (this.chkValidateEmailExtractionTime.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "ExtrationOptionOnCaptcha", "1", 10, text);
			this.method_4(Convert.ToInt32(text11));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "UseBrowserToLoadSearchEnginePage", "True", 10000, text);
			this.bool_14 = (this.chkUseBrowserToLoadSearchEnginePage.Checked = text11.Contains("True"));
			this.chkScrollSearchEnginePage.Enabled = this.chkUseBrowserToLoadSearchEnginePage.Checked;
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bScrollSearchEnginePage", "False", 10, text);
			this.chkScrollSearchEnginePage.Checked = text11.Contains("True");
			this.bool_15 = this.chkScrollSearchEnginePage.Checked && this.chkUseBrowserToLoadSearchEnginePage.Checked;
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "AutoAdjustSearchEngineDelayTiming", "True", 10000, text);
			this.bool_16 = (this.chkAutoAdjustSearchEngineDelayTiming.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bUseBrowserforAllWebsites", "False", 10, text);
			this.bool_17 = (this.chkUseBrowserToScrapePages.Checked = text11.Contains("True"));
			this.method_22();
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bDonotLoadImages", "False", 10, text);
			this.bool_19 = (this.chkDonotLoadImages.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bScrollAllWebsitesPage", "True", 10, text);
			this.chkScrollWebsitePage.Checked = text11.Contains("True");
			this.bool_18 = this.chkScrollWebsitePage.Checked && this.chkUseBrowserToScrapePages.Checked;
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "scrollStep", "200", 10000, text);
			this.txtScrollSteps.Text = text11;
			this.int_13 = Convert.ToInt32(this.txtScrollSteps.Text);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "scrollDelay", "200", 10000, text);
			this.txtScrollStepDelay.Text = text11;
			this.int_14 = Convert.ToInt32(this.txtScrollStepDelay.Text);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "nAjaxDelay", "300", 10000, text);
			this.textBoxAjaxDelay.Text = text11;
			this.int_15 = Convert.ToInt32(this.textBoxAjaxDelay.Text);
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "nBrowserInstanceCounter", "0", 10000, text);
			if (text11.Length > 0)
			{
				this.int_11 = Convert.ToInt32(text11) + 1;
				this.comboBoxConcurrentProfileViews.SelectedIndex = this.int_11 - 1;
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "nNumScrollPages", "10", 10000, text);
			if (text11.Length > 0)
			{
				this.int_12 = Convert.ToInt32(text11);
				this.cmbNumScrollPages.SelectedIndex = this.int_12;
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "EmailMaxLength", "30", 10000, text);
			this.txtEmailMaxLength.Text = text11;
			if (text11.Length > 0)
			{
				this.int_24 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "DomainPartLen", "30", 10000, text);
			this.txtDomainPartLen.Text = text11;
			if (text11.Length > 0)
			{
				this.int_25 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "DotDateYearFirst", "False", 10000, text);
			this.chkboxDotDateYearFirst.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bRemoveHtml", "True", 10000, text);
			this.bool_1 = (this.chkRemoveHTML.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "SubstituteId", "0", 10000, text);
			if (text11.Length >= 0)
			{
				this.int_6 = (this.cmbSubstitute.SelectedIndex = Convert.ToInt32(text11));
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bRemoveCSS", "True", 10000, text);
			this.bool_2 = (this.chkRemoveCSS.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bEmailRemoveCSS", "False", 10000, text);
			this.bool_4 = (this.chkEmailRemoveCSS.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bEmailRemoveJavascript", "False", 10000, text);
			this.bool_5 = (this.chkEmailRemoveJavascript.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bGetPhoneFromLinks", "False", 10, text);
			this.bool_3 = (this.chkGetPhoneFromLinks.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bRemoveJavascript", "True", 10000, text);
			this.bool_6 = (this.chkRemoveJavascript.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "DotDateYearLast", "False", 10000, text);
			this.chkboxDotDateYearLast.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "YeartoYear", "False", 10000, text);
			this.chkboxYeartoYear.Checked = text11.Contains("True");
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bRespectRobots", "False", 10000, text);
			this.bool_38 = (this.checkBoxRespectRobots.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "bNeverAllowRecrawling", "True", 10000, text);
			this.bool_39 = (this.checkBoxRecrawling.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "CookiesEnable", "True", 10000, text);
			this.bool_36 = (this.chkCookiesEnable.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "EnableAutoDecompression", "True", 10000, text);
			this.bool_50 = (this.chkEnableAutoDecompression.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "SSLCertificateValidation", "False", 10000, text);
			this.bool_37 = (this.chkSSLCertificateValidation.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "RespectMetaRobotsNoFollow", "False", 10000, text);
			this.bool_40 = (this.chkRespectMetaRobotsNoFollow.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "RespectHttpXRobotsTagHeaderNoFollowEnabled", "False", 10000, text);
			this.bool_41 = (this.chkRespectHttpXRobotsTagHeaderNoFollowEnabled.Checked = text11.Contains("True"));
			this.bool_42 = this.chkRespectAnchorRelNoFollowEnabled.Checked;
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "RespectAnchorRelNoFollowEnabled", "False", 10000, text);
			this.bool_42 = (this.chkRespectAnchorRelNoFollowEnabled.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "IsIgnoreRobotsDotTextIfRootDisallowed", "False", 10000, text);
			this.bool_43 = (this.chkIsIgnoreRobotsDotTextIfRootDisallowed.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "RequestAuthorization", "False", 10000, text);
			this.bool_44 = (this.chkRequestAuthorization.Checked = text11.Contains("True"));
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxConnectionPerDomain", "0", 10000, text);
			this.txtMaxConnectionPerDomain.Text = text11;
			if (text11.Length > 0)
			{
				this.int_20 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxLinkstoCrawlPerPage", "0", 10000, text);
			this.txtMaxLinkstoCrawlPerPage.Text = text11;
			if (text11.Length > 0)
			{
				this.int_21 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "MaxMemoryLimit", "0", 10000, text);
			this.txtMaxMemoryLimit.Text = text11;
			if (text11.Length > 0)
			{
				this.int_22 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "PageRequestTimeout", "0", 10000, text);
			this.txtPageRequestTimeout.Text = text11;
			if (text11.Length <= 0 || Convert.ToInt32(text11) >= 300)
			{
				this.txtPageRequestTimeout.Text = "0";
				this.int_23 = 0;
			}
			else
			{
				this.int_23 = Convert.ToInt32(text11);
			}
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "httpLoginUser", "", 10000, text);
			this.string_26 = (this.txtLoginUser.Text = text11.Replace("\0", string.Empty));
			this.string_27 = this.txtPassword.Text;
			text11 = WebLeadExtactor.smethod_22("AdvanceSettings", "httpPassword", "", 10000, text);
			this.string_27 = (this.txtPassword.Text = text11.Replace("\0", string.Empty));
			this.string_29 = this.method_19();
			text11 = WebLeadExtactor.smethod_22("EmailsMatchSide", "MustHaveEmailsMatchSide", "1", 10000, text);
			this.cmbMustHaveEmailsMatchSide.SelectedIndex = Convert.ToInt32(text11);
			this.int_27 = Convert.ToInt32(this.cmbMustHaveEmailsMatchSide.SelectedIndex);
			text11 = WebLeadExtactor.smethod_22("EmailsMatchSide", "OmitEamilsContaingingMatchSide", "2", 10000, text);
			this.cmbOmitEamilsContaingingMatchSide.SelectedIndex = Convert.ToInt32(text11);
			this.int_26 = Convert.ToInt32(this.cmbOmitEamilsContaingingMatchSide.SelectedIndex);
			this.method_8();
			this.method_3();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B4:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void method_6()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("PhoneFilters.dat");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				foreach (string text2 in array)
				{
					this.TxtBoxRegex.AppendText(text2 + Environment.NewLine);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B5:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public bool method_7()
	{
		try
		{
			this.String_12 = this.richOnlyParseURLNotHaving.Text;
			this.string_29 = this.method_19();
			this.String_0 = this.richSkipURLParsing.Text;
			this.String_13 = this.richTextRemoveText.Text;
			this.String_14 = this.richReplaceTxt.Text;
			this.String_9 = this.richEmailMustHave.Text;
			this.String_10 = this.richEmailMustContain.Text;
			this.String_2 = this.richOnlyParseURLHaving.Text;
			this.bool_0 = this.chkOnlyParseURLHaving.Checked;
			this.String_4 = this.richOmitPhoneContainging.Text;
			this.String_15 = this.richCrawlURLIfPageHas.Text.Trim();
			this.string_24 = this.richTextBoxParsePageonlyHaving.Text.Trim();
			this.bool_25 = this.chkParsePageonlyIfHasAllKeywords.Checked;
			this.string_30 = this.richTextBoxExclude.Text.Trim();
			this.bool_48 = this.chkExcludeIfPageHasAllKeywords.Checked;
			this.String_5 = this.richCountryCode.Text;
			this.String_6 = this.richMobileCode.Text;
			this.String_7 = this.richLandLineCode.Text;
			this.bool_32 = this.checkBoxExtractMobile.Checked;
			this.bool_33 = this.checkBoxExtractLandLine.Checked;
			this.String_8 = this.richOmitEamilsContainging.Text;
			this.String_11 = this.TxtBoxRegex.Text;
			this.int_3 = Convert.ToInt32(this.cmbBoxMobilePhoneMinLen.SelectedItem);
			this.int_5 = Convert.ToInt32(this.cmbBoxMobilePhoneMaxLen.SelectedItem);
			this.int_2 = Convert.ToInt32(this.cmbLandLineMinLen.SelectedItem);
			this.int_4 = Convert.ToInt32(this.cmbLandLineMaxLen.SelectedItem);
			this.bool_34 = this.chkLocalDialingCode.Checked;
			this.bool_35 = this.chkNeverExtractNumberWithZero.Enabled && this.chkNeverExtractNumberWithZero.Checked;
			this.long_4 = Convert.ToInt64(this.txtSearchEngineMinDelay.Text);
			this.long_5 = Convert.ToInt64(this.txtSearchEngineMaxDelay.Text);
			this.bool_20 = this.checkBoxMaxEmailsPerDomain.Checked;
			this.int_16 = Convert.ToInt32(this.textBoxMaxEmailsPerDomain.Text);
			this.int_7 = Convert.ToInt32(this.cmboxDashes.SelectedItem);
			this.int_8 = Convert.ToInt32(this.cmBoxSpaces.SelectedItem);
			this.int_9 = Convert.ToInt32(this.cmBoxDots.SelectedItem);
			this.int_10 = Convert.ToInt32(this.cmBoxComma.SelectedItem);
			this.bool_47 = this.chkMatchEmailDomainWith.Checked;
			this.bool_10 = this.chkValidateEmailExtractionTime.Checked;
			this.bool_14 = this.chkUseBrowserToLoadSearchEnginePage.Checked;
			this.bool_15 = this.chkScrollSearchEnginePage.Checked && this.chkUseBrowserToLoadSearchEnginePage.Checked;
			this.bool_16 = this.chkAutoAdjustSearchEngineDelayTiming.Checked;
			this.bool_18 = this.chkScrollWebsitePage.Checked && this.chkUseBrowserToScrapePages.Checked;
			this.bool_19 = this.chkDonotLoadImages.Checked;
			this.int_13 = Convert.ToInt32(this.txtScrollSteps.Text);
			this.int_14 = Convert.ToInt32(this.txtScrollStepDelay.Text);
			this.int_15 = Convert.ToInt32(this.textBoxAjaxDelay.Text);
			this.int_11 = this.comboBoxConcurrentProfileViews.SelectedIndex + 1;
			this.int_12 = this.cmbNumScrollPages.SelectedIndex;
			this.int_24 = Convert.ToInt32(this.txtEmailMaxLength.Text);
			this.int_25 = Convert.ToInt32(this.txtDomainPartLen.Text);
			this.bool_22 = this.chkParsePageonlyHasInTitle.Checked;
			this.bool_49 = this.chkchkExcludeIfPageTileHas.Checked;
			this.string_25 = "";
			foreach (object obj in this.listBoxCoutnryDoamins.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				this.string_25 += ((!(this.string_25 != "")) ? listViewItem.SubItems[1].Text.Trim().ToLower() : ("!" + listViewItem.SubItems[1].Text.Trim().ToLower()));
			}
			this.string_16 = ((!this.checkBoxUserRandom.Checked) ? this.comboBoxUserAgent.SelectedItem.ToString() : this.comboBoxUserAgent.Items[this.random_0.Next(0, this.comboBoxUserAgent.Items.Count - 1)].ToString());
			this.bool_24 = this.checkBoxClearLogs.Checked;
			this.bool_13 = this.checkExtractExcelWord.Checked;
			this.long_0 = Convert.ToInt64(this.textBoxMaxPagesPerSearch.Text);
			this.long_1 = Convert.ToInt64(this.textBoxMaxSearchEnginePages.Text);
			this.long_2 = Convert.ToInt64(this.textBoxMaxPerDomain.Text);
			this.long_3 = Convert.ToInt64(this.textBoxDelay.Text);
			this.int_16 = Convert.ToInt32(this.textBoxMaxEmailsPerDomain.Text);
			this.bool_20 = this.checkBoxMaxEmailsPerDomain.Checked;
			this.bool_21 = this.chkStopCrawlingDomainWithNoResults.Checked;
			this.int_17 = Convert.ToInt32(this.txtCrawlingCountPerdomainWithNoResults.Text);
			this.method_8();
			this.string_22 = this.richTextDotSymbol.Text;
			this.string_23 = this.richTextAtRateOfSymbol.Text;
			this.bool_31 = this.checkBoxAutoSave.Checked;
			if (this.bool_31)
			{
				this.bool_26 = this.checkBoxLoadLastSearchAndData.Checked;
				this.bool_27 = this.checkBoxSaveUnprocesssedLinks.Checked;
				this.bool_28 = this.checkBoxSaveFetchedLinks.Checked;
				this.bool_29 = this.checkBoxKeepLastSearhPathMySelf.Checked;
				this.bool_30 = this.checkBoxAutoSaveGrid.Checked;
				if (this.bool_30)
				{
					this.int_18 = Convert.ToInt32(this.textBoxAutoSaveNumRecords.Text);
				}
			}
			this.bool_23 = this.chkUseProxies.Checked;
			if (this.bool_23)
			{
				if (this.listBoxProxySettings.Items.Count >= 1)
				{
					if (this.listBoxProxySettings.CheckedItems.Count < 1)
					{
						MessageBox.Show("You have not checked any proxy server in list box.");
						return false;
					}
					this.string_17 = "";
					this.string_18 = "";
					this.string_19 = "";
					this.string_20 = "";
					this.string_21 = "";
					using (IEnumerator enumerator2 = this.listBoxProxySettings.CheckedItems.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							ListViewItem listViewItem2 = (ListViewItem)obj2;
							if (!string.IsNullOrEmpty(this.string_17))
							{
								this.string_21 += "\r";
								this.string_21 += listViewItem2.SubItems[2].Text.Trim();
								this.string_17 += "\r";
								this.string_17 += listViewItem2.SubItems[1].Text.Trim();
								this.string_18 += "\r";
								this.string_18 += listViewItem2.SubItems[3].Text.Trim();
								this.string_19 += "\r";
								this.string_19 += listViewItem2.SubItems[4].Text.Trim();
								this.string_20 += "\r";
								this.string_20 += listViewItem2.SubItems[5].Text.Trim();
							}
							else
							{
								this.string_21 = listViewItem2.SubItems[2].Text.Trim();
								this.string_17 = listViewItem2.SubItems[1].Text.Trim();
								this.string_18 = listViewItem2.SubItems[3].Text.Trim();
								this.string_19 = listViewItem2.SubItems[4].Text.Trim();
								this.string_20 = listViewItem2.SubItems[5].Text.Trim();
							}
						}
						goto IL_0601;
					}
				}
				MessageBox.Show("Please add proxy server in proxy list or set proxy server to defult.");
				return false;
			}
			IL_0601:
			this.bool_36 = this.chkCookiesEnable.Checked;
			this.bool_50 = this.chkEnableAutoDecompression.Checked;
			this.bool_37 = this.chkSSLCertificateValidation.Checked;
			this.bool_38 = this.checkBoxRespectRobots.Checked;
			this.bool_39 = this.checkBoxRecrawling.Checked;
			this.bool_40 = this.chkRespectMetaRobotsNoFollow.Checked;
			this.bool_41 = this.chkRespectHttpXRobotsTagHeaderNoFollowEnabled.Checked;
			this.bool_42 = this.chkRespectAnchorRelNoFollowEnabled.Checked;
			this.bool_43 = this.chkIsIgnoreRobotsDotTextIfRootDisallowed.Checked;
			this.bool_44 = this.chkRequestAuthorization.Checked;
			this.int_27 = Convert.ToInt32(this.cmbMustHaveEmailsMatchSide.SelectedIndex);
			this.int_26 = Convert.ToInt32(this.cmbOmitEamilsContaingingMatchSide.SelectedIndex);
			if (this.txtMaxConnectionPerDomain.Text.Length > 0)
			{
				this.int_20 = Convert.ToInt32(this.txtMaxConnectionPerDomain.Text);
			}
			if (this.txtMaxLinkstoCrawlPerPage.Text.Length > 0)
			{
				this.int_21 = Convert.ToInt32(this.txtMaxLinkstoCrawlPerPage.Text);
			}
			if (this.txtMaxMemoryLimit.Text.Length > 0)
			{
				this.int_22 = Convert.ToInt32(this.txtMaxMemoryLimit.Text);
			}
			if (this.txtPageRequestTimeout.Text.Length <= 0 || Convert.ToInt32(this.txtPageRequestTimeout.Text) >= 300)
			{
				this.txtPageRequestTimeout.Text = "0";
				this.int_23 = 0;
			}
			else
			{
				this.int_23 = Convert.ToInt32(this.txtPageRequestTimeout.Text);
			}
			this.string_26 = this.txtLoginUser.Text.Replace("\0", string.Empty);
			this.string_27 = this.txtPassword.Text.Replace("\0", string.Empty);
			if (string.IsNullOrEmpty(this.txtLoginUser.Text.Trim()))
			{
				this.bool_44 = false;
				this.string_26 = "";
				this.string_27 = "";
			}
			this.string_15 = this.txtSepFax.Text.Replace("\0", "");
			this.method_3();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B6:" + ex.StackTrace + "  " + ex.Source);
		}
		return true;
	}

	public bool IsGetLinksFromText()
	{
		return this.chkExtractLinksFromTextAlso.Checked;
	}

	private void BtnSavePermanently_Click(object sender, EventArgs e)
	{
		try
		{
			string text = Regex.Replace(this.richSkipURLParsing.Text, "\\t|\\n|\\r", "\r");
			string[] array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("URLFilters.dat"), array);
			text = Regex.Replace(this.richCrawlURLIfPageHas.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("purlifp.dat"), array);
			WebLeadExtactor.smethod_23("CheckBoxes", "bCrawlURLIfPageHasAllKeywords", (!this.chkCrawlURLIfPageHasAllKeywords.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_46 = this.chkCrawlURLIfPageHasAllKeywords.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "ExtrationOptionOnCaptcha", this.method_3().ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "UseBrowserToLoadSearchEnginePage", (!this.chkUseBrowserToLoadSearchEnginePage.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_14 = this.chkUseBrowserToLoadSearchEnginePage.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bScrollSearchEnginePage", (!this.chkScrollSearchEnginePage.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_15 = this.chkScrollSearchEnginePage.Checked && this.chkUseBrowserToLoadSearchEnginePage.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bUseBrowserforAllWebsites", (!this.chkUseBrowserToScrapePages.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_17 = this.chkUseBrowserToScrapePages.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bDonotLoadImages", (!this.chkDonotLoadImages.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_19 = this.chkDonotLoadImages.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bScrollAllWebsitesPage", (!this.chkScrollWebsitePage.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_18 = this.chkScrollWebsitePage.Checked && this.chkUseBrowserToScrapePages.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "scrollStep", this.txtScrollSteps.Text, WebLeadExtactor.smethod_19("Code.ini"));
			this.int_13 = Convert.ToInt32(this.txtScrollSteps.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "scrollDelay", this.txtScrollStepDelay.Text, WebLeadExtactor.smethod_19("Code.ini"));
			this.int_14 = Convert.ToInt32(this.txtScrollStepDelay.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "nAjaxDelay", this.textBoxAjaxDelay.Text, WebLeadExtactor.smethod_19("Code.ini"));
			this.int_15 = Convert.ToInt32(this.textBoxAjaxDelay.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "nBrowserInstanceCounter", this.comboBoxConcurrentProfileViews.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			this.int_11 = this.comboBoxConcurrentProfileViews.SelectedIndex + 1;
			WebLeadExtactor.smethod_23("AdvanceSettings", "nNumScrollPages", this.cmbNumScrollPages.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			this.int_12 = this.cmbNumScrollPages.SelectedIndex;
			WebLeadExtactor.smethod_23("CheckBoxes", "bOnlyParseURLHaving", (!this.chkOnlyParseURLHaving.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_0 = this.chkOnlyParseURLHaving.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "AutoAdjustSearchEngineDelayTiming", (!this.chkAutoAdjustSearchEngineDelayTiming.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_16 = this.chkAutoAdjustSearchEngineDelayTiming.Checked;
			WebLeadExtactor.smethod_23("CheckBoxes", "bCrawlURLIfPageTitleHas", (!this.chkCrawlURLIfPageTitleHas.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_45 = this.chkCrawlURLIfPageTitleHas.Checked;
			text = Regex.Replace(this.richTextRemoveText.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("RTxtFilters.dat"), array);
			text = Regex.Replace(this.richTextRemoveText.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("RTxtFilters.dat"), array);
			text = Regex.Replace(this.richReplaceTxt.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("rpltxt.dat"), array);
			text = Regex.Replace(this.TxtBoxRegex.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("PhoneFilters.dat"), array);
			text = Regex.Replace(this.richTextBoxParsePageonlyHaving.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("pgh.dat"), array);
			WebLeadExtactor.smethod_23("CheckBoxes", "bParsePageonlyIfHasAllKeywords", (!this.chkParsePageonlyIfHasAllKeywords.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_25 = this.chkParsePageonlyIfHasAllKeywords.Checked;
			text = Regex.Replace(this.richOnlyParseURLHaving.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("urlh.dat"), array);
			text = Regex.Replace(this.richOnlyParseURLNotHaving.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("urlnh.dat"), array);
			text = Regex.Replace(this.richOmitPhoneContainging.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("omit.dat"), array);
			text = Regex.Replace(this.richTextBoxExclude.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("exclude.dat"), array);
			WebLeadExtactor.smethod_23("CheckBoxes", "bExcludeIfPageHasAllKeywords", (!this.chkExcludeIfPageHasAllKeywords.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_48 = this.chkExcludeIfPageHasAllKeywords.Checked;
			text = Regex.Replace(this.richOmitEamilsContainging.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("omitemail.dat"), array);
			text = Regex.Replace(this.richTextAtRateOfSymbol.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("ratesymb.dat"), array);
			text = Regex.Replace(this.richTextDotSymbol.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("dotsymb.dat"), array);
			text = Regex.Replace(this.richEmailMustHave.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("emailmust.dat"), array);
			this.String_9 = this.richEmailMustHave.Text;
			text = Regex.Replace(this.richEmailMustContain.Text, "\\t|\\n|\\r", "\r");
			array = text.Split(new char[] { '\r' });
			File.WriteAllLines(WebLeadExtactor.smethod_19("emailContain.dat"), array);
			this.String_10 = this.richEmailMustContain.Text;
			WebLeadExtactor.smethod_23("PhoneNumberLen", "MobileMinLen", this.cmbBoxMobilePhoneMinLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("PhoneNumberLen", "MobileMaxLen", this.cmbBoxMobilePhoneMaxLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("PhoneNumberLen", "LandLineMinLen", this.cmbLandLineMinLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("PhoneNumberLen", "LandLineMaxLen", this.cmbLandLineMaxLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "ExtractExcelWord", (!this.checkExtractExcelWord.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "ExtractLinksFromTextAlso", (!this.chkExtractLinksFromTextAlso.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("SpacialChars", "Spaces", this.cmBoxSpaces.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("SpacialChars", "Dashes", this.cmboxDashes.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("SpacialChars", "Dots", this.cmBoxDots.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("SpacialChars", "Commas", this.cmBoxComma.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("EmailsMatchSide", "MustHaveEmailsMatchSide", this.cmbMustHaveEmailsMatchSide.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			this.int_27 = Convert.ToInt32(this.cmbMustHaveEmailsMatchSide.SelectedIndex);
			WebLeadExtactor.smethod_23("EmailsMatchSide", "OmitEamilsContaingingMatchSide", this.cmbOmitEamilsContaingingMatchSide.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			this.int_26 = Convert.ToInt32(this.cmbOmitEamilsContaingingMatchSide.SelectedIndex);
			this.bool_7 = this.chkEmail.Checked;
			WebLeadExtactor.smethod_23("ContactType", "chkEmail", (!this.chkEmail.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_8 = this.chkPhone.Checked;
			WebLeadExtactor.smethod_23("ContactType", "chkPhone", (!this.chkPhone.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_9 = this.chkFax.Checked;
			this.bool_11 = this.chkNumberWithInternationCodes.Checked;
			WebLeadExtactor.smethod_23("ContactType", "chkMustInternationalCode", (!this.chkNumberWithInternationCodes.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			WebLeadExtactor.smethod_23("ContactType", "chkWhatsapp", (!this.chkWhatsapp.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_12 = this.chkWhatsapp.Checked;
			WebLeadExtactor.smethod_23("ContactType", "chkYahoo", (!this.chkYahoo.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("contactypes.ini"));
			this.bool_22 = this.chkParsePageonlyHasInTitle.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "MatchTitleLevelKeywords", (!this.chkParsePageonlyHasInTitle.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_49 = this.chkchkExcludeIfPageTileHas.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "ExcludeTitle", (!this.chkchkExcludeIfPageTileHas.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.int_16 = Convert.ToInt32(this.textBoxMaxEmailsPerDomain.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "iMaxEmailAddressPerDomain", this.textBoxMaxEmailsPerDomain.Text, WebLeadExtactor.smethod_19("code.ini"));
			this.string_15 = this.txtSepFax.Text.Replace("\0", "");
			WebLeadExtactor.smethod_23("Separator", "strSepFax", this.string_15, WebLeadExtactor.smethod_19("contactypes.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "MatchEmailDomainWith", (!this.chkMatchEmailDomainWith.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bValidateEmailRuntime", (!this.chkValidateEmailExtractionTime.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "UserAgent", this.comboBoxUserAgent.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RandUserAgent", (!this.checkBoxUserRandom.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "MaxPagesPerSearch", this.textBoxMaxPagesPerSearch.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "MaxPagesPerSearchEngine", this.textBoxMaxSearchEnginePages.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "SearchEngineMinDelay", this.txtSearchEngineMinDelay.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "SearchEngineMaxDelay", this.txtSearchEngineMaxDelay.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "MaxPerDomain", this.textBoxMaxPerDomain.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "Delay", this.textBoxDelay.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bMaxEmailsPerDomain", (!this.checkBoxMaxEmailsPerDomain.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "iMaxEmailAddressPerDomain", this.textBoxMaxEmailsPerDomain.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bStopCrawlingDomainWithNoResults", (!this.chkStopCrawlingDomainWithNoResults.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "CrawlingCountPerdomainWithNoResults", this.txtCrawlingCountPerdomainWithNoResults.Text, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "ClearLogs", (!this.checkBoxClearLogs.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_26 = this.checkBoxLoadLastSearchAndData.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bLoadLastSearchAndData", (!this.checkBoxLoadLastSearchAndData.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_27 = this.checkBoxSaveUnprocesssedLinks.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bSaveUnprocesssedLinks", (!this.checkBoxSaveUnprocesssedLinks.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_28 = this.checkBoxSaveFetchedLinks.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bSaveFetchedLinks", (!this.checkBoxSaveFetchedLinks.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_29 = this.checkBoxKeepLastSearhPathMySelf.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bKeepLastSearhPathMySelf", (!this.checkBoxKeepLastSearhPathMySelf.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.int_18 = Convert.ToInt32(this.textBoxAutoSaveNumRecords.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "iAutoSaveNumRecords", this.textBoxAutoSaveNumRecords.Text, WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_30 = this.checkBoxAutoSaveGrid.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "bAutoSaveGrid", (!this.checkBoxAutoSaveGrid.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_31 = this.checkBoxAutoSave.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "AutoSave", (!this.checkBoxAutoSave.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_32 = this.checkBoxExtractMobile.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "FetchMobiles", (!this.checkBoxExtractMobile.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.bool_32 = this.checkBoxExtractLandLine.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "FetchLandlines", (!this.checkBoxExtractLandLine.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bRemoveHtml", (!this.chkRemoveHTML.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "SubstituteId", this.cmbSubstitute.SelectedIndex.ToString(), WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bRemoveCSS", (!this.chkRemoveCSS.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bEmailRemoveCSS", (!this.chkEmailRemoveCSS.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bEmailRemoveJavascript", (!this.chkEmailRemoveJavascript.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bGetPhoneFromLinks", (!this.chkGetPhoneFromLinks.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bRemoveJavascript", (!this.chkRemoveJavascript.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "DashDateYearFirst", (!this.chkboxDashDateYearFirst.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "DashDateYearLast", (!this.chkboxDashDateYearLast.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "DotDateYearFirst", (!this.chkboxDotDateYearFirst.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "DotDateYearLast", (!this.chkboxDotDateYearLast.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "YeartoYear", (!this.chkboxYeartoYear.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.string_25 = "";
			foreach (object obj in this.listBoxCoutnryDoamins.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				this.string_25 += ((!(this.string_25 != "")) ? listViewItem.SubItems[1].Text.Trim().ToLower() : ("!" + listViewItem.SubItems[1].Text.Trim().ToLower()));
			}
			WebLeadExtactor.smethod_23("AdvanceSettings", "TopLevelDomains", this.string_25, WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "CookiesEnable", (!this.chkCookiesEnable.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "EnableAutoDecompression", (!this.chkEnableAutoDecompression.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bRespectRobots", (!this.checkBoxRespectRobots.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "bNeverAllowRecrawling", (!this.checkBoxRecrawling.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "SSLCertificateValidation", (!this.chkSSLCertificateValidation.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RespectRobot", (!this.checkBoxRespectRobots.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RespectMetaRobotsNoFollow", (!this.chkRespectMetaRobotsNoFollow.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RespectHttpXRobotsTagHeaderNoFollowEnabled", (!this.chkRespectHttpXRobotsTagHeaderNoFollowEnabled.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RespectAnchorRelNoFollowEnabled", (!this.chkRespectAnchorRelNoFollowEnabled.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "IsIgnoreRobotsDotTextIfRootDisallowed", (!this.chkIsIgnoreRobotsDotTextIfRootDisallowed.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "RequestAuthorization", (!this.chkRequestAuthorization.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
			this.int_24 = Convert.ToInt32(this.txtEmailMaxLength.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "EmailMaxLength", this.txtEmailMaxLength.Text, WebLeadExtactor.smethod_19("Code.ini"));
			this.int_25 = Convert.ToInt32(this.txtDomainPartLen.Text);
			WebLeadExtactor.smethod_23("AdvanceSettings", "DomainPartLen", this.txtDomainPartLen.Text, WebLeadExtactor.smethod_19("Code.ini"));
			if (this.txtMaxConnectionPerDomain.Text.Length > 0)
			{
				WebLeadExtactor.smethod_23("AdvanceSettings", "MaxConnectionPerDomain", this.txtMaxConnectionPerDomain.Text, WebLeadExtactor.smethod_19("Code.ini"));
			}
			if (this.txtMaxLinkstoCrawlPerPage.Text.Length > 0)
			{
				WebLeadExtactor.smethod_23("AdvanceSettings", "MaxLinkstoCrawlPerPage", this.txtMaxLinkstoCrawlPerPage.Text, WebLeadExtactor.smethod_19("Code.ini"));
			}
			if (this.txtMaxMemoryLimit.Text.Length > 0)
			{
				WebLeadExtactor.smethod_23("AdvanceSettings", "MaxMemoryLimit", this.txtMaxMemoryLimit.Text, WebLeadExtactor.smethod_19("Code.ini"));
			}
			if (this.txtPageRequestTimeout.Text.Length <= 0 || Convert.ToInt32(this.txtPageRequestTimeout.Text) >= 300)
			{
				this.txtPageRequestTimeout.Text = "15";
				WebLeadExtactor.smethod_23("AdvanceSettings", "PageRequestTimeout", "15", WebLeadExtactor.smethod_19("Code.ini"));
				MessageBox.Show("Maximum page timeout is 300 seconds and default is 15 seconds");
			}
			else
			{
				WebLeadExtactor.smethod_23("AdvanceSettings", "PageRequestTimeout", this.txtPageRequestTimeout.Text, WebLeadExtactor.smethod_19("Code.ini"));
			}
			WebLeadExtactor.smethod_23("AdvanceSettings", "proxyTestWebSite", this.textBoxProxyTestingWebsite.Text.Replace("\0", string.Empty), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "httpLoginUser", this.txtLoginUser.Text.Replace("\0", string.Empty), WebLeadExtactor.smethod_19("Code.ini"));
			WebLeadExtactor.smethod_23("AdvanceSettings", "httpPassword", this.txtPassword.Text.Replace("\0", string.Empty), WebLeadExtactor.smethod_19("Code.ini"));
			if (this.comboBoxCountry.SelectedIndex > 0)
			{
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "ExtractMobile", (!this.checkBoxExtractMobile.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "ExtractLandLine", (!this.checkBoxExtractLandLine.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "NumberWithInternationCodes", (!this.chkNumberWithInternationCodes.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "MNL", this.cmbBoxMobilePhoneMinLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "MXL", this.cmbBoxMobilePhoneMaxLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "LMNL", this.cmbLandLineMinLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "LMXL", this.cmbLandLineMaxLen.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "LocalDialingCode", (!this.chkLocalDialingCode.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "bNeverExtractNumberWithZero", (!this.chkNeverExtractNumberWithZero.Enabled || !this.chkNeverExtractNumberWithZero.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DASHES", this.cmboxDashes.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DOTS", this.cmBoxDots.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "SPACES", this.cmBoxSpaces.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "COMMA", this.cmBoxComma.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DashDateYearFirst", (!this.chkboxDashDateYearFirst.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DashDateYearLast", (!this.chkboxDashDateYearLast.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DotDateYearLast", (!this.chkboxDotDateYearLast.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "DotDateYearFirst", (!this.chkboxDotDateYearFirst.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "YeartoYear", (!this.chkboxYeartoYear.Checked) ? "" : "True", WebLeadExtactor.smethod_19("code.ini"));
			}
			WebLeadExtactor.smethod_23("CurrentCountry", "CountryName", this.comboBoxCountry.SelectedItem.ToString(), WebLeadExtactor.smethod_19("code.ini"));
			this.method_8();
			this.method_27();
			this.method_3();
			MessageBox.Show("Settings Saved permanently.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("B7:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_8()
	{
		try
		{
			if (this.list_0.Count > 0)
			{
				this.list_0.Clear();
			}
			if (this.chkboxDashDateYearFirst.Checked)
			{
				this.list_0.Add("\\d{4}-\\d{2}-\\d{2}");
			}
			if (this.chkboxDashDateYearLast.Checked)
			{
				this.list_0.Add("\\d{2}-\\d{2}-\\d{4}");
			}
			if (this.chkboxDotDateYearFirst.Checked)
			{
				this.list_0.Add("\\d{4}.\\d{2}.\\d{2}");
			}
			if (this.chkboxDotDateYearLast.Checked)
			{
				this.list_0.Add("\\d{2}.\\d{2}.\\d{4}");
			}
			if (this.chkboxYeartoYear.Checked)
			{
				this.list_0.Add("\\d{4}-\\d{4}");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B8:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void BtnSaveINI_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.comboBoxCountry.SelectedIndex != 0)
			{
				string text = Regex.Replace(this.richMobileCode.Text, "\\t|\\n|\\r| ", " ");
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "MC", text, WebLeadExtactor.smethod_19("Code.ini"));
				text = Regex.Replace(this.richLandLineCode.Text, "\\t|\\n|\\r| ", " ");
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "LC", text, WebLeadExtactor.smethod_19("Code.ini"));
				text = Regex.Replace(this.richCountryCode.Text, "\\t|\\n|\\r| ", " ");
				WebLeadExtactor.smethod_23(this.comboBoxCountry.SelectedItem.ToString(), "CC", text, WebLeadExtactor.smethod_19("Code.ini"));
				MessageBox.Show("Codes saved successfully.");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B9:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_9()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("Code.ini");
			string text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "MC", "", 1000000, text);
			string text3 = Regex.Replace(text2, "\\t|\\n|\\r| ", "\t");
			this.richMobileCode.Text = text3;
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "LC", "", 1000000, text);
			text3 = Regex.Replace(text2, "\\t|\\n|\\r| ", "\t");
			this.richLandLineCode.Text = text3;
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "CC", "", 1000000, text);
			text3 = Regex.Replace(text2, "\\t|\\n|\\r| ", "\t");
			this.richCountryCode.Text = text3;
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "ExtractMobile", "True", 10, text);
			this.checkBoxExtractMobile.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "ExtractLandLine", "True", 10, text);
			this.checkBoxExtractLandLine.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "NumberWithInternationCodes", "", 10, text);
			this.chkNumberWithInternationCodes.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "MNL", "9", 10, text);
			this.cmbBoxMobilePhoneMinLen.SelectedIndex = this.cmbBoxMobilePhoneMinLen.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "MXL", "11", 10, text);
			this.cmbBoxMobilePhoneMaxLen.SelectedIndex = this.cmbBoxMobilePhoneMaxLen.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "LMNL", "9", 10, text);
			this.cmbLandLineMinLen.SelectedIndex = this.cmbLandLineMinLen.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "LMXL", "11", 10, text);
			this.cmbLandLineMaxLen.SelectedIndex = this.cmbLandLineMaxLen.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "LocalDialingCode", "True", 10, text);
			this.bool_34 = (this.chkLocalDialingCode.Checked = text2.Contains("True"));
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "bNeverExtractNumberWithZero", "False", 10, text);
			this.chkNeverExtractNumberWithZero.Checked = text2.Contains("True");
			this.bool_35 = this.chkNeverExtractNumberWithZero.Enabled && this.chkNeverExtractNumberWithZero.Checked;
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DASHES", "3", 10, text);
			this.cmboxDashes.SelectedIndex = this.cmboxDashes.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DOTS", "3", 10, text);
			this.cmBoxDots.SelectedIndex = this.cmBoxDots.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "SPACES", "3", 10, text);
			this.cmBoxSpaces.SelectedIndex = this.cmBoxSpaces.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "COMMA", "3", 10, text);
			this.cmBoxComma.SelectedIndex = this.cmBoxComma.FindStringExact(text2);
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DashDateYearFirst", "True", 10, text);
			this.chkboxDashDateYearFirst.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DashDateYearLast", "True", 10, text);
			this.chkboxDashDateYearLast.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DotDateYearLast", "", 10, text);
			this.chkboxDotDateYearLast.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "DotDateYearFirst", "", 10, text);
			this.chkboxDotDateYearFirst.Checked = text2.Contains("True");
			text2 = WebLeadExtactor.smethod_22(this.comboBoxCountry.SelectedItem.ToString(), "YeartoYear", "", 10, text);
			this.chkboxYeartoYear.Checked = text2.Contains("True");
		}
		catch (Exception ex)
		{
			MessageBox.Show("B10:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void comboBoxCountry_SelectedIndexChanged(object sender, EventArgs e)
	{
		this.method_9();
	}

	public void method_10(int tab)
	{
		try
		{
			this.tabSettings.SelectedIndex = tab;
		}
		catch (Exception ex)
		{
			MessageBox.Show("B11:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_11(object sender, EventArgs e)
	{
		try
		{
			if (!this.chkUseProxies.Checked)
			{
				TextBoxBase textBoxBase = this.textBoxProxyAddress;
				this.textBoxProxyPortNumber.ReadOnly = true;
				textBoxBase.ReadOnly = true;
				this.chkBoxProxyAuthentication.Enabled = false;
				TextBoxBase textBoxBase2 = this.textBoxProxyUsername;
				this.textBoxProxyPassword.ReadOnly = true;
				textBoxBase2.ReadOnly = true;
				Control control = this.btnAddProxy;
				this.btnEditProxy.Enabled = false;
				control.Enabled = false;
				this.listBoxProxySettings.Enabled = false;
			}
			else
			{
				TextBoxBase textBoxBase3 = this.textBoxProxyAddress;
				this.textBoxProxyPortNumber.ReadOnly = false;
				textBoxBase3.ReadOnly = false;
				this.chkBoxProxyAuthentication.Enabled = true;
				this.textBoxProxyUsername.ReadOnly = (this.textBoxProxyPassword.ReadOnly = !this.chkBoxProxyAuthentication.Checked);
				Control control2 = this.btnAddProxy;
				this.btnEditProxy.Enabled = true;
				control2.Enabled = true;
				this.listBoxProxySettings.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B12:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnSaveTopDomain_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(this.txtCountryName.Text.Trim()) || string.IsNullOrEmpty(this.txtTopLevelDomain.Text.Trim()))
			{
				MessageBox.Show("Empty fields cannot be saved in top level domains.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			WebLeadExtactor.smethod_23(this.txtCountryName.Text.Trim(), "CD", this.txtTopLevelDomain.Text.Trim(), WebLeadExtactor.smethod_19("cntry.ini"));
			if (this.int_19 <= -1)
			{
				ListViewItem listViewItem = this.listBoxCoutnryDoamins.Items.Add(this.txtCountryName.Text);
				listViewItem.SubItems.Add(this.txtTopLevelDomain.Text);
			}
			else
			{
				ListViewItem listViewItem2 = this.listBoxCoutnryDoamins.Items[this.int_19];
				listViewItem2.SubItems[0].Text = this.txtCountryName.Text;
				listViewItem2.SubItems[1].Text = this.txtTopLevelDomain.Text;
				this.int_19 = -1;
			}
			this.txtCountryName.Text = "";
			this.txtTopLevelDomain.Text = "";
		}
		catch (Exception)
		{
		}
	}

	private void listBoxCoutnryDoamins_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			int num = this.listBoxCoutnryDoamins.SelectedItems.Count - 1;
			if (num >= 0)
			{
				ListViewItem listViewItem = this.listBoxCoutnryDoamins.SelectedItems[num];
				this.txtCountryName.Text = listViewItem.SubItems[0].Text;
				this.txtTopLevelDomain.Text = listViewItem.SubItems[1].Text;
				this.int_19 = this.listBoxCoutnryDoamins.SelectedItems[num].Index;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B14:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnClearSelectedCountries_Click(object sender, EventArgs e)
	{
		try
		{
			foreach (object obj in this.listBoxCoutnryDoamins.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				listViewItem.Checked = false;
			}
			this.txtClearCountries.Text = "";
		}
		catch (Exception ex)
		{
			MessageBox.Show("B15:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void method_12()
	{
		this.txtClearCountries.Text = "";
	}

	private void listBoxCoutnryDoamins_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		try
		{
			if (!e.Item.Checked)
			{
				this.txtClearCountries.Text = this.txtClearCountries.Text.Replace(string.Concat(new string[]
				{
					Environment.NewLine,
					e.Item.SubItems[0].Text,
					" [",
					e.Item.SubItems[1].Text,
					"]"
				}), "").Replace(e.Item.SubItems[0].Text + " [" + e.Item.SubItems[1].Text + "]", "");
			}
			else
			{
				TextBox textBox = this.txtClearCountries;
				textBox.Text += ((!(this.txtClearCountries.Text.Trim() == "")) ? string.Concat(new string[]
				{
					Environment.NewLine,
					e.Item.SubItems[0].Text,
					" [",
					e.Item.SubItems[1].Text,
					"]"
				}) : (e.Item.SubItems[0].Text + " [" + e.Item.SubItems[1].Text + "]"));
			}
		}
		catch (Exception)
		{
		}
	}

	public void textBoxProxyPassword_GotFocus(object sender, EventArgs e)
	{
		try
		{
			if (!sender.Equals(this.textBoxProxyAddress) || !(this.textBoxProxyAddress.Text == this.string_34))
			{
				if (!sender.Equals(this.textBoxProxyPortNumber) || !(this.textBoxProxyPortNumber.Text == this.string_33))
				{
					if (!sender.Equals(this.textBoxProxyUsername) || !(this.textBoxProxyUsername.Text == this.string_32))
					{
						if (sender.Equals(this.textBoxProxyPassword) && this.textBoxProxyPassword.Text == this.string_31)
						{
							this.textBoxProxyPassword.Text = "";
							this.textBoxProxyPassword.ForeColor = SystemColors.WindowText;
							this.textBoxProxyPassword.Font = new Font(this.Font, FontStyle.Regular);
						}
					}
					else
					{
						this.textBoxProxyUsername.Text = "";
						this.textBoxProxyUsername.ForeColor = SystemColors.WindowText;
						this.textBoxProxyUsername.Font = new Font(this.Font, FontStyle.Regular);
					}
				}
				else
				{
					this.textBoxProxyPortNumber.Text = "";
					this.textBoxProxyPortNumber.ForeColor = SystemColors.WindowText;
					this.textBoxProxyPortNumber.Font = new Font(this.Font, FontStyle.Regular);
				}
			}
			else
			{
				this.textBoxProxyAddress.Text = "";
				this.textBoxProxyAddress.ForeColor = SystemColors.WindowText;
				this.textBoxProxyAddress.Font = new Font(this.Font, FontStyle.Regular);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B17:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void textBoxProxyPassword_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (!sender.Equals(this.textBoxProxyAddress) || !(this.textBoxProxyAddress.Text == ""))
			{
				if (!sender.Equals(this.textBoxProxyPortNumber) || !(this.textBoxProxyPortNumber.Text == ""))
				{
					if (!sender.Equals(this.textBoxProxyUsername) || !(this.textBoxProxyUsername.Text == ""))
					{
						if (sender.Equals(this.textBoxProxyPassword) && this.textBoxProxyPassword.Text == "")
						{
							this.textBoxProxyPassword.Text = this.string_31;
							this.textBoxProxyPassword.ForeColor = SystemColors.GrayText;
							this.textBoxProxyPassword.Font = new Font(this.Font, FontStyle.Italic);
						}
					}
					else
					{
						this.textBoxProxyUsername.Text = this.string_32;
						this.textBoxProxyUsername.ForeColor = SystemColors.GrayText;
						this.textBoxProxyUsername.Font = new Font(this.Font, FontStyle.Italic);
					}
				}
				else
				{
					this.textBoxProxyPortNumber.Text = this.string_33;
					this.textBoxProxyPortNumber.ForeColor = SystemColors.GrayText;
					this.textBoxProxyPortNumber.Font = new Font(this.Font, FontStyle.Italic);
				}
			}
			else
			{
				this.textBoxProxyAddress.Text = this.string_34;
				this.textBoxProxyAddress.ForeColor = SystemColors.GrayText;
				this.textBoxProxyAddress.Font = new Font(this.Font, FontStyle.Italic);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B18:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDelProxy_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to delete selected proxies", "Proxy settings Error", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No)
			{
				this.listBoxProxySettings.Invoke(new MethodInvoker(delegate
				{
					foreach (object obj in this.listBoxProxySettings.CheckedItems)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						listViewItem.Remove();
					}
					this.listBoxProxySettings.Refresh();
				}));
				this.labelStopping.Invoke(new MethodInvoker(delegate
				{
					this.labelStopping.Visible = false;
				}));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B19:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnAddProxy_Click(object sender, EventArgs e)
	{
		try
		{
			string text = this.textBoxProxyAddress.Text;
			string text2 = this.textBoxProxyPortNumber.Text;
			string text3 = this.textBoxProxyUsername.Text;
			string text4 = this.textBoxProxyPassword.Text;
			if (text4 == this.string_31)
			{
				text4 = "";
			}
			if (!(text == this.string_34) && text.Trim().Length > 0)
			{
				if (!(text == this.string_33) && text2.Trim().Length > 0)
				{
					if (!this.chkBoxProxyAuthentication.Checked)
					{
						text4 = (text3 = "");
					}
					else if (text3 == this.string_32 || text3.Trim().Length <= 0)
					{
						MessageBox.Show("Username is required.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
					string[] array = text.Trim().Split(new char[] { '\n' });
					if (array.Length > 1)
					{
						if (text2.Trim().Split(new char[] { '\n' }).Length > 1 && text2.Trim().Split(new char[] { '\n' }).Length != array.Length)
						{
							MessageBox.Show("Port number should be only one if all the proxies have same port number or if each proxy has different port number then number of ports should be same as number of IP addresses.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							return;
						}
						if (this.chkBoxProxyAuthentication.Checked)
						{
							if (text3.Split(new char[] { '\n' }).Length > 1 && text3.Split(new char[] { '\n' }).Length != array.Length)
							{
								MessageBox.Show("Username should be only one if all the proxies has same username or if each proxy has different username then number of usernames should be same as number of  IP addresses.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								return;
							}
							if (text4.Split(new char[] { '\n' }).Length > 1 && text4.Split(new char[] { '\n' }).Length != array.Length)
							{
								MessageBox.Show("Password should be only one if all the proxies has same Password or if each proxy has different Password then number of Password should be same as number of proxies.");
								return;
							}
						}
					}
					string[] array2 = text2.Split(new char[] { '\n' });
					string[] array3 = text3.Split(new char[] { '\n' });
					string[] array4 = text4.Split(new char[] { '\n' });
					if (this.list_1.Count != 0)
					{
						if (array.Length != this.list_1.Count)
						{
							MessageBox.Show("Proxies edited count donot match. You can not add/remove proxies during editing process.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							return;
						}
						for (int i = 0; i < this.list_1.Count; i++)
						{
							ListViewItem listViewItem = this.listBoxProxySettings.Items[this.list_1[i]];
							listViewItem.SubItems[1].Text = array[i].Trim();
							listViewItem.SubItems[2].Text = this.comboBoxProxyType.Text;
							if (array2.Length != array.Length)
							{
								listViewItem.SubItems[3].Text = array2[0].Trim();
							}
							else
							{
								listViewItem.SubItems[3].Text = array2[i].Trim();
							}
							if (array3.Length != array.Length)
							{
								listViewItem.SubItems[4].Text = array3[0].Trim();
							}
							else
							{
								listViewItem.SubItems[4].Text = array3[i].Trim();
							}
							if (array4.Length != array.Length)
							{
								listViewItem.SubItems[5].Text = array4[0].Trim();
							}
							else
							{
								listViewItem.SubItems[5].Text = array4[i].Trim();
							}
						}
					}
					else
					{
						for (int j = 0; j < array.Length; j++)
						{
							ListViewItem listViewItem2 = this.listBoxProxySettings.FindItemWithText(array[j].Trim());
							if (listViewItem2 == null || !this.listBoxProxySettings.Items.Contains(listViewItem2))
							{
								ListViewItem listViewItem3 = this.listBoxProxySettings.Items.Add(new ListViewItem(""));
								listViewItem3.Checked = true;
								listViewItem3.SubItems.Add(array[j]);
								listViewItem3.SubItems.Add(this.comboBoxProxyType.Text);
								if (array2.Length != array.Length)
								{
									listViewItem3.SubItems.Add(array2[0].Trim());
								}
								else
								{
									listViewItem3.SubItems.Add(array2[j].Trim());
								}
								if (array3.Length != array.Length)
								{
									listViewItem3.SubItems.Add(array3[0].Trim());
								}
								else
								{
									listViewItem3.SubItems.Add(array3[j].Trim());
								}
								if (array4.Length != array.Length)
								{
									listViewItem3.SubItems.Add(array4[0].Trim());
								}
								else
								{
									listViewItem3.SubItems.Add(array4[j].Trim());
								}
							}
						}
					}
					this.textBoxProxyAddress.Text = "";
					this.textBoxProxyPortNumber.Text = "";
					this.textBoxProxyUsername.Text = "";
					this.textBoxProxyPassword.Text = "";
					this.list_1.Clear();
				}
				else
				{
					MessageBox.Show("Proxy server port number is required.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("IP Address/Proxy server required.", "Proxy settings Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception)
		{
		}
	}

	private void btnEditProxy_Click(object sender, EventArgs e)
	{
		try
		{
			this.textBoxProxyAddress.Text = "";
			this.textBoxProxyPortNumber.Text = "";
			this.textBoxProxyUsername.Text = "";
			this.textBoxProxyPassword.Text = "";
			this.textBoxProxyAddress.ForeColor = SystemColors.WindowText;
			this.textBoxProxyAddress.Font = new Font(this.Font, FontStyle.Regular);
			this.textBoxProxyPortNumber.ForeColor = SystemColors.WindowText;
			this.textBoxProxyPortNumber.Font = new Font(this.Font, FontStyle.Regular);
			this.textBoxProxyUsername.ForeColor = SystemColors.WindowText;
			this.textBoxProxyUsername.Font = new Font(this.Font, FontStyle.Regular);
			this.textBoxProxyPassword.ForeColor = SystemColors.WindowText;
			this.textBoxProxyPassword.Font = new Font(this.Font, FontStyle.Regular);
			this.list_1.Clear();
			foreach (ListViewItem listViewItem in this.listBoxProxySettings.CheckedItems)
			{
				if (!(this.textBoxProxyAddress.Text == ""))
				{
					TextBox textBox = this.textBoxProxyAddress;
					textBox.Text = textBox.Text + "\r\n" + listViewItem.SubItems[1].Text;
					try
					{
						if (!(listViewItem.SubItems[2].Text == "http"))
						{
							if (!(listViewItem.SubItems[2].Text == "https"))
							{
								if (!(listViewItem.SubItems[2].Text == "socks4"))
								{
									if (listViewItem.SubItems[2].Text == "socks5")
									{
										this.comboBoxProxyType.SelectedIndex = 3;
									}
								}
								else
								{
									this.comboBoxProxyType.SelectedIndex = 2;
								}
							}
							else
							{
								this.comboBoxProxyType.SelectedIndex = 1;
							}
						}
						else
						{
							this.comboBoxProxyType.SelectedIndex = 0;
						}
						goto IL_0263;
					}
					catch
					{
						goto IL_0263;
					}
					IL_0208:
					if (listViewItem.SubItems[5].Text.Length <= 0)
					{
						goto IL_0226;
					}
					TextBox textBox2 = this.textBoxProxyPassword;
					textBox2.Text = textBox2.Text + "\r\n" + listViewItem.SubItems[5].Text;
					goto IL_0226;
					IL_0263:
					TextBox textBox3 = this.textBoxProxyPortNumber;
					textBox3.Text = textBox3.Text + "\r\n" + listViewItem.SubItems[3].Text;
					if (listViewItem.SubItems[4].Text.Length > 0)
					{
						TextBox textBox4 = this.textBoxProxyUsername;
						textBox4.Text = textBox4.Text + "\r\n" + listViewItem.SubItems[4].Text;
						goto IL_0208;
					}
					goto IL_0208;
				}
				else
				{
					this.textBoxProxyAddress.Text = listViewItem.SubItems[1].Text;
					try
					{
						if (listViewItem.SubItems[2].Text == "http")
						{
							this.comboBoxProxyType.SelectedIndex = 0;
						}
						if (!(listViewItem.SubItems[2].Text == "https"))
						{
							if (!(listViewItem.SubItems[2].Text == "socks4"))
							{
								if (listViewItem.SubItems[2].Text == "socks5")
								{
									this.comboBoxProxyType.SelectedIndex = 3;
								}
							}
							else
							{
								this.comboBoxProxyType.SelectedIndex = 2;
							}
						}
						else
						{
							this.comboBoxProxyType.SelectedIndex = 1;
						}
					}
					catch
					{
					}
					this.textBoxProxyPortNumber.Text = listViewItem.SubItems[3].Text;
					this.textBoxProxyUsername.Text = listViewItem.SubItems[4].Text;
					this.textBoxProxyPassword.Text = listViewItem.SubItems[5].Text;
				}
				IL_0226:
				this.list_1.Add(listViewItem.Index);
				this.chkBoxProxyAuthentication.Checked = this.textBoxProxyUsername.Text.Trim().Length > 0 || this.textBoxProxyPassword.Text.Trim().Length > 0;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_13()
	{
		try
		{
			File.Delete(WebLeadExtactor.smethod_19("prxy.ini"));
			for (int i = this.listBoxProxySettings.Items.Count - 1; i >= 0; i--)
			{
				ListViewItem listViewItem = this.listBoxProxySettings.Items[i];
				WebLeadExtactor.smethod_23(listViewItem.SubItems[1].Text.Trim(), "proxyType", listViewItem.SubItems[2].Text, WebLeadExtactor.smethod_19("prxy.ini"));
				WebLeadExtactor.smethod_23(listViewItem.SubItems[1].Text.Trim(), "port", listViewItem.SubItems[3].Text, WebLeadExtactor.smethod_19("prxy.ini"));
				WebLeadExtactor.smethod_23(listViewItem.SubItems[1].Text.Trim(), "user", listViewItem.SubItems[4].Text, WebLeadExtactor.smethod_19("prxy.ini"));
				WebLeadExtactor.smethod_23(listViewItem.SubItems[1].Text.Trim(), "pass", listViewItem.SubItems[5].Text, WebLeadExtactor.smethod_19("prxy.ini"));
				WebLeadExtactor.smethod_23(listViewItem.SubItems[1].Text.Trim(), "checked", (!listViewItem.Checked) ? "false" : "true", WebLeadExtactor.smethod_19("prxy.ini"));
			}
		}
		catch (Exception)
		{
		}
	}

	private void listBoxProxySettings_DoubleClick(object sender, EventArgs e)
	{
		this.btnEditProxy_Click(null, null);
	}

	private void method_14()
	{
		string text = WebLeadExtactor.smethod_19("prxy.ini");
		if (File.Exists(text))
		{
			string[] array = File.ReadAllLines(text);
			IEnumerable<string> enumerable = array;
			Func<string, bool> func;
			if ((func = Settings_1.Class95.<>9__206_0) == null)
			{
				goto IL_01B6;
			}
			IL_002C:
			IEnumerable<string> enumerable2 = enumerable.Where(func);
			Func<string, bool> func2;
			if ((func2 = Settings_1.Class95.<>9__206_1) == null)
			{
				func2 = (Settings_1.Class95.<>9__206_1 = (string s) => s.LastIndexOf('[') == 0);
			}
			IEnumerable<string> enumerable3 = enumerable2.Where(func2);
			Func<string, bool> func3;
			if ((func3 = Settings_1.Class95.<>9__206_2) == null)
			{
				func3 = (Settings_1.Class95.<>9__206_2 = (string s) => s.LastIndexOf(']') > 2);
			}
			using (IEnumerator<string> enumerator = enumerable3.Where(func3).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					string text3 = text2.Replace(']', ' ').Replace('[', ' ').Trim();
					ListViewItem listViewItem = this.listBoxProxySettings.Items.Add("");
					listViewItem.SubItems.Add(text3);
					listViewItem.SubItems.Add(WebLeadExtactor.smethod_22(text3, "proxyType", "", 10000, WebLeadExtactor.smethod_19("prxy.ini")));
					listViewItem.SubItems.Add(WebLeadExtactor.smethod_22(text3, "port", "", 10000, WebLeadExtactor.smethod_19("prxy.ini")));
					listViewItem.SubItems.Add(WebLeadExtactor.smethod_22(text3, "user", "", 10000, WebLeadExtactor.smethod_19("prxy.ini")));
					listViewItem.SubItems.Add(WebLeadExtactor.smethod_22(text3, "pass", "", 10000, WebLeadExtactor.smethod_19("prxy.ini")));
					string text4 = WebLeadExtactor.smethod_22(text3, "checked", "false", 10000, WebLeadExtactor.smethod_19("prxy.ini"));
					if (text4.Length > 0 && text4.Contains("true"))
					{
						listViewItem.Checked = true;
					}
				}
				return;
			}
			IL_01B6:
			func = (Settings_1.Class95.<>9__206_0 = (string s) => s.Trim() != string.Empty);
			goto IL_002C;
		}
	}

	private void chkBoxProxyAuthentication_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			this.textBoxProxyUsername.ReadOnly = (this.textBoxProxyPassword.ReadOnly = !this.chkBoxProxyAuthentication.Checked);
		}
		catch (Exception ex)
		{
			MessageBox.Show("B24:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void textBoxProxyPortNumber_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_15(object sender, EventArgs e)
	{
		try
		{
			this.textBoxAutoSaveNumRecords.Enabled = this.checkBoxAutoSaveGrid.Checked;
		}
		catch (Exception ex)
		{
			MessageBox.Show("B26:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_16(object sender, EventArgs e)
	{
		try
		{
			this.checkBoxLoadLastSearchAndData.Enabled = (this.checkBoxSaveUnprocesssedLinks.Enabled = (this.checkBoxSaveFetchedLinks.Enabled = (this.checkBoxAutoSaveGrid.Enabled = this.checkBoxAutoSave.Checked)));
			this.checkBoxKeepLastSearhPathMySelf.Checked = this.checkBoxAutoSave.Checked;
			this.bool_22 = this.chkParsePageonlyHasInTitle.Checked;
			this.bool_0 = this.chkOnlyParseURLHaving.Checked;
		}
		catch (Exception ex)
		{
			MessageBox.Show("B27:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_17(string string_35, string string_36, int int_30, string string_37, string string_38)
	{
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.textBoxProxyTestingWebsite.Text.Trim());
			httpWebRequest.AllowAutoRedirect = true;
			httpWebRequest.UserAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 14_1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
			WebProxy webProxy = new WebProxy(((!string_35.Contains("https")) ? ((!string_35.Contains("socks4")) ? ((!string_35.Contains("socks5")) ? "http://" : "socks5://") : "socks4://") : "https://") + string_36 + ":" + int_30.ToString());
			if (string_37.Length > 0)
			{
				webProxy.Credentials = new NetworkCredential(string_37, string_38);
			}
			httpWebRequest.Proxy = webProxy;
			httpWebRequest.Accept = "*/*";
			httpWebRequest.MaximumAutomaticRedirections = 3;
			httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
			httpWebRequest.Timeout = 10000;
			if (httpWebRequest != null)
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			}
		}
		catch (WebException ex)
		{
			this.labelStopping.Text = string.Concat(new string[]
			{
				"Proxy with IP: ",
				string_36,
				":",
				int_30.ToString(),
				" has failed with error code: ",
				ex.Message
			});
			return false;
		}
		catch (Exception ex2)
		{
			this.labelStopping.Text = string.Concat(new string[]
			{
				"Proxy with IP: ",
				string_36,
				":",
				int_30.ToString(),
				" has failed with error code: ",
				ex2.Message
			});
			return false;
		}
		return true;
	}

	private void method_18()
	{
		try
		{
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = true;
			}));
			this.listBoxProxySettings.Invoke(new MethodInvoker(delegate
			{
				using (IEnumerator enumerator = this.listBoxProxySettings.CheckedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ListViewItem li = (ListViewItem)enumerator.Current;
						this.labelStopping.Invoke(new MethodInvoker(delegate
						{
							this.labelStopping.Text = "Checking proxy: " + li.SubItems[0].Text.Trim() + ":" + li.SubItems[1].Text.Trim();
						}));
						Thread.Sleep(1);
						Application.DoEvents();
						li.ForeColor = ((!this.method_17(li.SubItems[2].Text.Trim(), li.SubItems[1].Text.Trim(), Convert.ToInt32(li.SubItems[3].Text.Trim()), li.SubItems[4].Text.Trim(), li.SubItems[5].Text.Trim())) ? Color.Red : Color.Green);
						this.listBoxProxySettings.Refresh();
					}
				}
			}));
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = false;
			}));
		}
		catch (Exception)
		{
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = false;
			}));
			this.BtnCheckProxies.Invoke(new MethodInvoker(delegate
			{
				this.BtnCheckProxies.Enabled = true;
			}));
		}
		this.labelStopping.Invoke(new MethodInvoker(delegate
		{
			this.labelStopping.Visible = false;
		}));
		this.BtnCheckProxies.Invoke(new MethodInvoker(delegate
		{
			this.BtnCheckProxies.Enabled = true;
		}));
	}

	private void checkBoxMaxEmailsPerDomain_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			this.textBoxMaxEmailsPerDomain.Enabled = this.checkBoxMaxEmailsPerDomain.Checked;
		}
		catch (Exception ex)
		{
			MessageBox.Show("B29:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkStopCrawlingDomainWithNoResults_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			this.txtCrawlingCountPerdomainWithNoResults.Enabled = this.chkStopCrawlingDomainWithNoResults.Checked;
		}
		catch (Exception ex)
		{
			MessageBox.Show("B30:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void BtnCheckProxies_Click(object sender, EventArgs e)
	{
		try
		{
			this.BtnCheckProxies.Enabled = false;
			new Thread(new ThreadStart(this.method_18))
			{
				IsBackground = true
			}.Start();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B31:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnAddMimeType_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.txtMIMEType.Text.Trim().Length > 0)
			{
				string[] array = this.txtMIMEType.Text.Trim().Split(new char[] { '\n' });
				if (this.list_1.Count != 0)
				{
					if (array.Length != this.list_2.Count)
					{
						MessageBox.Show("MimeType Count not matching.", "Mime Type Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
					for (int i = 0; i < this.list_2.Count; i++)
					{
						ListViewItem listViewItem = this.listViewMimeTypes.Items[this.list_2[i]];
						listViewItem.SubItems[0].Text = array[i].Trim();
					}
				}
				else
				{
					for (int j = 0; j < array.Length; j++)
					{
						ListViewItem listViewItem2 = this.listViewMimeTypes.FindItemWithText(array[j].Trim());
						if (listViewItem2 == null || !this.listViewMimeTypes.Items.Contains(listViewItem2))
						{
							ListViewItem listViewItem3 = this.listViewMimeTypes.Items.Add(new ListViewItem(array[j]));
							listViewItem3.Checked = true;
						}
					}
				}
				this.method_27();
				this.txtMIMEType.Text = "";
				this.list_2.Clear();
			}
			else
			{
				MessageBox.Show("Please add Mime Type.", "Mime Type", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B32:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnEditMimeType_Click(object sender, EventArgs e)
	{
		try
		{
			this.txtMIMEType.Text = "";
			foreach (object obj in this.listViewMimeTypes.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (!(this.txtMIMEType.Text == ""))
				{
					TextBox textBox = this.txtMIMEType;
					textBox.Text = textBox.Text + "\r\n" + listViewItem.SubItems[0].Text;
				}
				else
				{
					this.txtMIMEType.Text = listViewItem.SubItems[0].Text;
				}
				this.list_2.Add(listViewItem.Index);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B33:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private string method_19()
	{
		string text2;
		try
		{
			string text = "";
			foreach (object obj in this.listViewMimeTypes.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (!(text == ""))
				{
					text = text + "," + listViewItem.SubItems[0].Text;
				}
				else
				{
					text = listViewItem.SubItems[0].Text;
				}
			}
			text2 = text;
		}
		catch (Exception)
		{
			text2 = "text/html,text/plain,text/css,text/javascript,application/javascript,application/x-javascript,text/xml,application/json,application/rss+xml,application/xml";
		}
		return text2;
	}

	private void txtPageRequestTimeout_Leave(object sender, EventArgs e)
	{
		try
		{
			if (this.txtPageRequestTimeout.Text != "" && Convert.ToInt32(this.txtPageRequestTimeout.Text) > 300)
			{
				this.txtPageRequestTimeout.Text = "15";
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B33:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnRestoreDefaults_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(this, "On restoring defults settings, your settings will be overwritten. Are you sure to restore default settings?", "Resotre Default Settings", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No)
			{
				string text = WebLeadExtactor.smethod_19("");
				if (Directory.Exists(text) && Directory.Exists(text + "/rsf"))
				{
					FileInfo[] files = new DirectoryInfo(text + ((!text.EndsWith("/")) ? "/" : "") + "rsf/").GetFiles("*.*");
					foreach (FileInfo fileInfo in files)
					{
						fileInfo.CopyTo(text + ((!text.EndsWith("/")) ? "/" : "") + fileInfo.Name, true);
					}
					this.method_5();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B34:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkUseBrowserToLoadSearchEnginePage_CheckedChanged(object sender, EventArgs e)
	{
		this.chkScrollSearchEnginePage.Enabled = this.chkUseBrowserToLoadSearchEnginePage.Checked;
		if (this.chkUseBrowserToScrapePages.Checked)
		{
			this.chkUseBrowserToLoadSearchEnginePage.Checked = true;
		}
	}

	private void BTNImport_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Open as text file|*.txt",
			FilterIndex = 1,
			RestoreDirectory = true,
			CheckPathExists = true,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			string[] array = File.ReadAllLines(openFileDialog.FileName);
			foreach (string text in array)
			{
				if (!(text.Trim() == string.Empty))
				{
					string text2 = text.Trim();
					if (text2.Length > 0)
					{
						string[] array3 = text2.Split(new char[] { ':' });
						if (array3.Count<string>() >= 3 && !(array3[0] == "") && !(array3[1] == "") && !(array3[2] == ""))
						{
							ListViewItem listViewItem = this.listBoxProxySettings.FindItemWithText(array3[1].Trim());
							if (listViewItem == null || !this.listBoxProxySettings.Items.Contains(listViewItem))
							{
								ListViewItem listViewItem2 = this.listBoxProxySettings.Items.Add(new ListViewItem(""));
								listViewItem2.SubItems.Add(array3[1].Trim());
								listViewItem2.SubItems.Add(array3[0].Trim());
								listViewItem2.SubItems.Add(array3[2].Trim());
								listViewItem2.SubItems.Add((array3.Count<string>() <= 3) ? "" : array3[3].Trim());
								listViewItem2.SubItems.Add((array3.Count<string>() <= 4) ? "" : array3[4].Trim());
							}
						}
					}
				}
			}
		}
	}

	private void btnSaveproxiesSetting_Click(object sender, EventArgs e)
	{
		this.method_13();
		MessageBox.Show("Proxies sucessfully saved.");
	}

	private void listBoxProxySettings_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
	{
		if (e.ColumnIndex != 0)
		{
			e.DrawDefault = true;
		}
		else
		{
			e.DrawBackground();
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(e.Header.Tag);
			}
			catch (Exception)
			{
			}
			if (this.listBoxProxySettings.CheckedItems.Count == 0 || this.listBoxProxySettings.CheckedItems.Count < this.listBoxProxySettings.Items.Count)
			{
				flag = false;
			}
			CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(e.Bounds.Left + 4, e.Bounds.Top + 4), (!flag) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
		}
	}

	private void listBoxProxySettings_DrawItem(object sender, DrawListViewItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void listBoxProxySettings_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void chkAutoAdjustSearchEngineDelayTiming_CheckedChanged(object sender, EventArgs e)
	{
		this.lblCrawlDelay.Enabled = (this.lblMinDelay.Enabled = (this.txtSearchEngineMinDelay.Enabled = (this.lblMaxDelay.Enabled = (this.txtSearchEngineMaxDelay.Enabled = this.chkAutoAdjustSearchEngineDelayTiming.Checked))));
	}

	private void listViewCaptcha_Resize(object sender, EventArgs e)
	{
		if (this.listViewCaptcha != null && this.listViewCaptcha.Columns.Count > 0)
		{
			this.listViewCaptcha.Columns[1].Width = this.listViewCaptcha.Width - 140;
		}
	}

	private void btnEditCaptchaRecord_Click(object sender, EventArgs e)
	{
		try
		{
			string text = this.txtCaptchaDomain.Text.Trim().Replace("https://", "").Replace("http://", "")
				.Replace("www.", "");
			if (!(text == ""))
			{
				string text2 = Regex.Replace(this.textBoxCaptcha.Text, "\\t|\\n|\\r", "\r");
				if (!(text2 == ""))
				{
					if (this.int_29 != -1)
					{
						string[] array = text2.Split(new char[] { '\r' });
						ListViewItem listViewItem = this.listViewCaptcha.Items[this.int_29];
						listViewItem.SubItems[0].Text = text;
						if (array[0] != "")
						{
							if (listViewItem.SubItems.Count <= 1)
							{
								listViewItem.SubItems.Add(array[0]);
							}
							else
							{
								listViewItem.SubItems[1].Text = array[0];
							}
						}
						if (array.Count<string>() > 1)
						{
							for (int i = 1; i < array.Length; i++)
							{
								if (array[i] != "")
								{
									ListViewItem listViewItem2 = this.listViewCaptcha.Items.Add(new ListViewItem(text));
									listViewItem2.SubItems.Add(array[i]);
								}
							}
						}
					}
					else
					{
						string[] array2 = text2.Split(new char[] { '\r' });
						for (int j = 0; j < array2.Length; j++)
						{
							if (array2[j] != "")
							{
								ListViewItem listViewItem3 = this.listViewCaptcha.Items.Add(new ListViewItem(text));
								listViewItem3.SubItems.Add(array2[j]);
							}
						}
					}
					this.txtCaptchaDomain.Text = "";
					this.textBoxCaptcha.Text = "";
					this.int_29 = -1;
					this.method_21();
				}
				else
				{
					MessageBox.Show("Please add captcha keyword.", "Captcha Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Please add domain.", "Domain Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Cap32:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnAddCapchaRecord_Click(object sender, EventArgs e)
	{
		try
		{
			using (IEnumerator enumerator = this.listViewCaptcha.SelectedItems.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					ListViewItem listViewItem = (ListViewItem)enumerator.Current;
					if (listViewItem.SubItems.Count > 0)
					{
						this.txtCaptchaDomain.Text = listViewItem.SubItems[0].Text;
					}
					if (listViewItem.SubItems.Count > 1)
					{
						this.textBoxCaptcha.Text = listViewItem.SubItems[1].Text;
					}
					this.int_29 = listViewItem.Index;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Cap33:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDelCaptchaRecord_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to delete the selected captcha keyword", "keywords delete", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No)
			{
				this.listViewCaptcha.Invoke(new MethodInvoker(delegate
				{
					foreach (object obj in this.listViewCaptcha.SelectedItems)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						listViewItem.Remove();
					}
					this.listViewCaptcha.Refresh();
				}));
				this.method_21();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B41:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_20()
	{
		try
		{
			string[] array = new string[] { "!~!@!!" };
			string text = WebLeadExtactor.smethod_19("captcha.dat");
			if (File.Exists(text))
			{
				string[] array2 = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array2;
				Func<string, bool> func;
				if ((func = Settings_1.Class95.<>9__233_0) == null)
				{
					goto IL_010E;
				}
				IL_0039:
				IEnumerable<string> enumerable2 = enumerable.Where(func);
				Func<string, bool> func2;
				if ((func2 = Settings_1.Class95.<>9__233_1) == null)
				{
					func2 = (Settings_1.Class95.<>9__233_1 = (string s) => s.Contains("[") && s.Contains("]"));
				}
				using (IEnumerator<string> enumerator = enumerable2.Where(func2).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text2 = enumerator.Current;
						string text3 = text2.Replace("[", "").Replace("]", "");
						string text4 = WebLeadExtactor.smethod_22(text3, "captchaKeyword", "", 10000, WebLeadExtactor.smethod_19("captcha.dat"));
						string[] array3 = text4.Split(array, StringSplitOptions.None);
						foreach (string text5 in array3)
						{
							ListViewItem listViewItem = this.listViewCaptcha.Items.Add(new ListViewItem(text3));
							listViewItem.SubItems.Add(text5);
						}
					}
					goto IL_0146;
				}
				IL_010E:
				func = (Settings_1.Class95.<>9__233_0 = (string s) => s.Trim().Length > 0);
				goto IL_0039;
			}
			IL_0146:;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Cap2:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_21()
	{
		try
		{
			File.Delete(WebLeadExtactor.smethod_19("captcha.dat"));
			string text = WebLeadExtactor.smethod_19("captcha.dat");
			string text2 = "!~!@!!";
			for (int i = 0; i < this.listViewCaptcha.Items.Count; i++)
			{
				ListViewItem listViewItem = this.listViewCaptcha.Items[i];
				string text3 = WebLeadExtactor.smethod_22(listViewItem.SubItems[0].Text, "captchaKeyword", "", 10000, WebLeadExtactor.smethod_19("captcha.dat"));
				if (string.IsNullOrEmpty(text3))
				{
					text3 = listViewItem.SubItems[1].Text.Trim().Replace("\n", text2);
				}
				else
				{
					text3 = text3 + text2 + listViewItem.SubItems[1].Text.Trim().Replace("\n", text2);
				}
				WebLeadExtactor.smethod_23(listViewItem.SubItems[0].Text.Trim(), "captchaKeyword", text3, text);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Cap1:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void listBoxProxySettings_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		if (e.Column == 0)
		{
			bool flag = false;
			try
			{
				if ((flag = Convert.ToBoolean(this.listBoxProxySettings.Columns[e.Column].Tag)) && this.listBoxProxySettings.CheckedItems.Count < this.listBoxProxySettings.Items.Count)
				{
					flag = !flag;
				}
			}
			catch (Exception)
			{
			}
			this.listBoxProxySettings.Columns[e.Column].Tag = !flag;
			foreach (object obj in this.listBoxProxySettings.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				listViewItem.Checked = !flag;
			}
			this.listBoxProxySettings.Refresh();
			this.listBoxProxySettings.Invalidate();
		}
	}

	private void listBoxProxySettings_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		this.listBoxProxySettings.Refresh();
	}

	private void chkScrollWebsitePage_CheckedChanged(object sender, EventArgs e)
	{
		if (this.chkUseBrowserToScrapePages.Checked)
		{
			this.lblNumScrollPages.Enabled = (this.cmbNumScrollPages.Enabled = (this.lblScrollPoints.Enabled = (this.lblScrollSteps.Enabled = (this.txtScrollStepDelay.Enabled = (this.txtScrollSteps.Enabled = this.chkScrollWebsitePage.Checked)))));
		}
	}

	private void method_22()
	{
		this.lblAjaxDelay.Enabled = (this.textBoxAjaxDelay.Enabled = (this.chkScrollWebsitePage.Enabled = (this.comboBoxConcurrentProfileViews.Enabled = (this.labelDetailProfileViewsNumber.Enabled = this.chkUseBrowserToScrapePages.Checked))));
		this.lblNumScrollPages.Enabled = (this.cmbNumScrollPages.Enabled = (this.lblScrollPoints.Enabled = (this.lblScrollSteps.Enabled = (this.txtScrollStepDelay.Enabled = (this.txtScrollSteps.Enabled = this.chkScrollWebsitePage.Checked && this.chkUseBrowserToScrapePages.Checked)))));
		if (this.chkUseBrowserToScrapePages.Checked)
		{
			this.chkUseBrowserToLoadSearchEnginePage.Checked = true;
		}
	}

	private void chkUseBrowserToScrapePages_CheckedChanged(object sender, EventArgs e)
	{
		this.method_22();
	}

	private void method_23(object sender, EventArgs e)
	{
		try
		{
			this.textBoxProxyAddress.Text = "";
			this.textBoxProxyPortNumber.Text = "";
			this.textBoxProxyUsername.Text = "";
			this.textBoxProxyPassword.Text = "";
			this.list_1.Clear();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B35:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkLocalDialingCode_CheckedChanged(object sender, EventArgs e)
	{
		this.chkNeverExtractNumberWithZero.Enabled = this.chkLocalDialingCode.Checked;
	}

	private void method_24()
	{
		try
		{
			this.listViewCaptcha_Resize(null, null);
		}
		catch (Exception ex)
		{
			MessageBox.Show("B36:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkRemoveHTML_CheckedChanged(object sender, EventArgs e)
	{
		this.chkGetPhoneFromLinks.Visible = this.chkRemoveHTML.Checked;
	}

	private void method_25(Control.ControlCollection controlCollection_0, string string_35, float float_0)
	{
		try
		{
			foreach (object obj in controlCollection_0)
			{
				Control control = (Control)obj;
				if (control.Controls != null)
				{
					this.method_25(control.Controls, string_35, float_0);
				}
				if (control != null)
				{
					control.Font = new Font(string_35, float_0, control.Font.Style);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B37:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnFontSettings_Click(object sender, EventArgs e)
	{
		try
		{
			FontDialog fontDialog = new FontDialog();
			string text = WebLeadExtactor.smethod_22("FontSettings", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
			if (text != "")
			{
				string text2 = WebLeadExtactor.smethod_22("FontSettings", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
				string text3 = WebLeadExtactor.smethod_22("FontSettings", "FontStyle", "Normal", 100, WebLeadExtactor.smethod_19("settings.ini"));
				FontStyle fontStyle = ((!text3.Contains("Regular")) ? ((!text3.Contains("Italic")) ? ((!text3.Contains("Bold")) ? ((!text3.Contains("Bold") || !text3.Contains("Italic")) ? FontStyle.Regular : (FontStyle.Bold | FontStyle.Italic)) : FontStyle.Bold) : FontStyle.Italic) : FontStyle.Regular);
				fontDialog.Font = new Font(text, float.Parse(text2, CultureInfo.InvariantCulture.NumberFormat), fontStyle);
			}
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				this.method_25(base.Controls, fontDialog.Font.Name, fontDialog.Font.Size);
				WebLeadExtactor.smethod_23("FontSettings", "FontName", fontDialog.Font.Name, WebLeadExtactor.smethod_19("settings.ini"));
				WebLeadExtactor.smethod_23("FontSettings", "FontSize", fontDialog.Font.Size.ToString(), WebLeadExtactor.smethod_19("settings.ini"));
				WebLeadExtactor.smethod_23("FontSettings", "FontStyle", fontDialog.Font.Style.ToString(), WebLeadExtactor.smethod_19("settings.ini"));
				this.method_24();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B38:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_26(Control.ControlCollection controlCollection_0)
	{
		try
		{
			foreach (object obj in controlCollection_0)
			{
				Control control = (Control)obj;
				if (control.Controls != null)
				{
					this.method_26(control.Controls);
				}
				if (control != null && (control is TextBox || control is RichTextBox || control is ComboBox))
				{
					control.BringToFront();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B39:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void Settings_1_Load(object sender, EventArgs e)
	{
		try
		{
			string text = WebLeadExtactor.smethod_22("FontSettings", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
			if (text != "")
			{
				string text2 = WebLeadExtactor.smethod_22("FontSettings", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
				string text3 = WebLeadExtactor.smethod_22("FontSettings", "FontStyle", "Normal", 100, WebLeadExtactor.smethod_19("settings.ini"));
				if (!text3.Contains("Regular"))
				{
					if (!text3.Contains("Italic"))
					{
						if (!text3.Contains("Bold"))
						{
							if (text3.Contains("Bold") && text3.Contains("Italic"))
							{
							}
						}
					}
				}
				this.method_25(base.Controls, text, float.Parse(text2, CultureInfo.InvariantCulture.NumberFormat));
			}
			this.method_26(base.Controls);
			this.method_24();
		}
		catch (Exception ex)
		{
			MessageBox.Show("B40:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDelMimeType_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to delete selected Mime Types", "Mime Types", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No)
			{
				this.listViewMimeTypes.Invoke(new MethodInvoker(delegate
				{
					foreach (object obj in this.listViewMimeTypes.SelectedItems)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						listViewItem.Remove();
					}
					this.listViewMimeTypes.Refresh();
				}));
				this.method_27();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B41:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_27()
	{
		try
		{
			File.Delete(WebLeadExtactor.smethod_19("mime.ini"));
			string text = WebLeadExtactor.smethod_19("mime.ini");
			for (int i = 0; i < this.listViewMimeTypes.Items.Count; i++)
			{
				ListViewItem listViewItem = this.listViewMimeTypes.Items[i];
				WebLeadExtactor.smethod_23(listViewItem.SubItems[0].Text.Trim(), "checked", (!listViewItem.Checked) ? "false" : "true", text);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B42:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_28()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("mime.ini");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = Settings_1.Class95.<>9__250_0) == null)
				{
					func = (Settings_1.Class95.<>9__250_0 = (string s) => s.Trim() != string.Empty);
				}
				IEnumerable<string> enumerable2 = enumerable.Where(func);
				Func<string, bool> func2;
				if ((func2 = Settings_1.Class95.<>9__250_1) == null)
				{
					func2 = (Settings_1.Class95.<>9__250_1 = (string s) => s.LastIndexOf('[') == 0);
				}
				IEnumerable<string> enumerable3 = enumerable2.Where(func2);
				Func<string, bool> func3;
				if ((func3 = Settings_1.Class95.<>9__250_2) == null)
				{
					func3 = (Settings_1.Class95.<>9__250_2 = (string s) => s.LastIndexOf(']') > 2);
				}
				foreach (string text2 in enumerable3.Where(func3))
				{
					string text3 = text2.Replace(']', ' ').Replace('[', ' ').Trim();
					ListViewItem listViewItem = this.listViewMimeTypes.Items.Add(text3);
					string text4 = WebLeadExtactor.smethod_22(text3, "checked", "false", 10000, text);
					if (text4.Length > 0 && text4.Contains("true"))
					{
						listViewItem.Checked = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B43:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkUseProxies_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.chkUseProxies.Checked)
			{
				if (this.listBoxProxySettings.Items.Count > 0)
				{
					if (this.listBoxProxySettings.CheckedItems.Count <= 0)
					{
						MessageBox.Show("Please check the proxies in proxies list box that you want to use.");
						this.chkUseProxies.Checked = false;
					}
				}
				else
				{
					MessageBox.Show("Please add the proxies in proxies list box that you want to use.");
					this.chkUseProxies.Checked = false;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B44:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnTestBeforeAdding_Click(object sender, EventArgs e)
	{
		try
		{
			MessageBox.Show((!this.method_17(this.comboBoxProxyType.Text, this.textBoxProxyAddress.Text, Convert.ToInt32(this.textBoxProxyPortNumber.Text.Trim()), this.textBoxProxyUsername.Text.Trim(), this.textBoxProxyPassword.Text)) ? "Proxy NOT working" : "Proxy working");
		}
		catch (Exception ex)
		{
			MessageBox.Show("B45:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void tabSettings_DrawItem(object sender, DrawItemEventArgs e)
	{
		try
		{
			e.DrawBackground();
			Color color = Color.FromArgb(221, 84, 81);
			Color.FromArgb((int)color.R, (int)color.G, (int)color.B);
			if (e.Index != this.tabSettings.SelectedIndex)
			{
				if (e.Index != 0)
				{
					if (e.Index != 1)
					{
						if (e.Index != 2)
						{
							if (e.Index != 3)
							{
								if (e.Index != 4)
								{
									if (e.Index != 5)
									{
										if (e.Index != 6)
										{
											if (e.Index != 7)
											{
												if (e.Index == 8)
												{
													TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(56, 1, 118));
												}
											}
											else
											{
												TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(32, 115, 4));
											}
										}
										else
										{
											TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(51, 77, 56));
										}
									}
									else
									{
										TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(56, 1, 118));
									}
								}
								else
								{
									TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(32, 115, 4));
								}
							}
							else
							{
								TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(51, 77, 56));
							}
						}
						else
						{
							TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(56, 1, 118));
						}
					}
					else
					{
						TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(32, 115, 4));
					}
				}
				else
				{
					TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(51, 77, 56));
				}
			}
			else
			{
				TextRenderer.DrawText(e.Graphics, this.tabSettings.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(255, 255, 255));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("B46:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_29()
	{
		try
		{
			if (this.listViewCaptcha.Items.Count > 0)
			{
				this.concurrentDictionary_0 = new ConcurrentDictionary<string, object>();
				for (int i = 0; i < this.listViewCaptcha.Items.Count; i++)
				{
					ListViewItem listViewItem = this.listViewCaptcha.Items[i];
					if (listViewItem != null && listViewItem.SubItems.Count > 1 && listViewItem.SubItems[0].Text != "" && listViewItem.SubItems[1].Text != "")
					{
						object obj;
						if (!this.concurrentDictionary_0.ContainsKey(listViewItem.SubItems[0].Text) || !this.concurrentDictionary_0.TryGetValue(listViewItem.SubItems[0].Text, out obj))
						{
							List<string> list = new List<string> { listViewItem.SubItems[1].Text };
							this.concurrentDictionary_0.TryAdd(listViewItem.SubItems[0].Text.ToString(), list);
						}
						else
						{
							((List<string>)obj).Add(listViewItem.SubItems[1].Text);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Cap22:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void method_30()
	{
		this.concurrentDictionary_0.Clear();
	}

	public void method_31()
	{
		this.method_29();
	}

	private bool method_32(string string_35, string string_36)
	{
		try
		{
			if (this.concurrentDictionary_0 != null && this.concurrentDictionary_0.Count > 0)
			{
				Uri uri = new Uri(string_35);
				string text = uri.Host.Replace("www.", "");
				Func<string, bool> <>9__0;
				foreach (KeyValuePair<string, object> keyValuePair in this.concurrentDictionary_0)
				{
					if (text.Contains(keyValuePair.Key) || keyValuePair.Key.Contains(text))
					{
						List<string> list = (List<string>)keyValuePair.Value;
						bool flag;
						if (list != null && list.Count > 0)
						{
							IEnumerable<string> enumerable = list;
							Func<string, bool> func;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = (string w) => string_36.Contains(w));
							}
							flag = enumerable.Any(func);
						}
						else
						{
							flag = false;
						}
						if (!flag)
						{
							break;
						}
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public bool method_33(string url, string page)
	{
		return this.method_32(url, page);
	}

	public bool IsRandomUserAgentString()
	{
		return this.checkBoxUserRandom.Checked;
	}

	public void GetRandomUserAgentString()
	{
		try
		{
			this.string_16 = this.comboBoxUserAgent.Items[this.random_0.Next(0, this.comboBoxUserAgent.Items.Count - 1)].ToString();
		}
		catch
		{
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_2;

	public bool bool_0 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_3;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_6;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_11;

	public int int_0 = 0;

	public int int_1 = 0;

	public int int_2 = 8;

	public int int_3 = 8;

	public int int_4 = 12;

	public int int_5 = 12;

	public bool bool_1;

	public int int_6 = 0;

	public bool bool_2;

	public bool bool_3;

	public bool bool_4;

	public bool bool_5;

	public bool bool_6;

	public int int_7 = 3;

	public int int_8 = 3;

	public int int_9 = 3;

	public int int_10 = 1;

	public bool bool_7 = true;

	public bool bool_8 = true;

	public bool bool_9 = true;

	public bool bool_10 = true;

	public bool bool_11 = true;

	public bool bool_12 = false;

	public bool bool_13 = true;

	public bool bool_14;

	public bool bool_15;

	public bool bool_16;

	public bool bool_17;

	public bool bool_18;

	public bool bool_19 = false;

	public int int_11 = 1;

	public int int_12 = 10;

	public int int_13 = 200;

	public int int_14 = 200;

	public int int_15 = 300;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_12;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_13;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string string_14;

	public string string_15;

	public bool bool_20;

	public bool bool_21;

	public bool bool_22;

	public int int_16;

	public int int_17;

	public string string_16;

	public long long_0;

	public long long_1;

	public long long_2;

	public long long_3;

	public bool bool_23 = false;

	public string string_17;

	public string string_18;

	public string string_19;

	public string string_20;

	public string string_21;

	private Random random_0 = new Random();

	public bool bool_24;

	public string string_22;

	public string string_23;

	public string string_24;

	public bool bool_25 = false;

	public bool bool_26;

	public bool bool_27;

	public bool bool_28;

	public bool bool_29;

	public int int_18;

	public bool bool_30;

	public bool bool_31;

	public long long_4;

	public long long_5;

	public bool bool_32;

	public bool bool_33;

	public bool bool_34;

	public bool bool_35;

	public List<string> list_0 = new List<string>();

	public string string_25;

	private int int_19 = -1;

	public bool bool_36;

	public bool bool_37;

	public bool bool_38;

	public bool bool_39;

	public bool bool_40;

	public bool bool_41;

	public bool bool_42;

	public bool bool_43;

	public bool bool_44;

	public int int_20;

	public int int_21;

	public int int_22;

	public int int_23;

	public string string_26;

	public string string_27;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string string_28;

	public bool bool_45 = false;

	public bool bool_46 = false;

	public int int_24 = 30;

	public int int_25 = 30;

	public bool bool_47;

	public string string_29;

	public string string_30;

	public bool bool_48 = false;

	public bool bool_49;

	public bool bool_50;

	public int int_26 = 2;

	public int int_27 = 1;

	private WebLeadExtactor p;

	private int int_28 = 1;

	private string string_31 = "Click to add Password. Password should be only one if all the proxies have same Password or if each proxy has different Password then number of Password should be same as number of proxies.";

	private string string_32 = "Click to add Username. Username should be only one if all the proxies have same username or if each proxy has different username then number of usernames should be same as number of proxies.";

	private string string_33 = "Click to add port number. Port number should be only one if all the proxies have same port number or if each proxy has different port number then number of proxies should be same as number of ports.";

	private string string_34 = "Click to add proxy. Each proxy address should be per line";

	private List<int> list_1 = new List<int>();

	private List<int> list_2 = new List<int>();

	private int int_29 = -1;

	private ConcurrentDictionary<string, object> concurrentDictionary_0 = null;

	[CompilerGenerated]
	[Serializable]
	private sealed class Class95
	{
		internal bool method_0(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool method_1(string s)
		{
			return s.Contains("[") && s.Contains("]");
		}

		internal bool method_2(string s)
		{
			return !s.Contains("PhoneNumberLen") && !s.Contains("SpacialChars") && !s.Contains("AdvanceSettings");
		}

		internal bool method_3(string s)
		{
			return s.Trim() != string.Empty;
		}

		internal bool method_4(string s)
		{
			return s.LastIndexOf('[') == 0;
		}

		internal bool method_5(string s)
		{
			return s.LastIndexOf(']') > 2;
		}

		internal bool <LoadUrlFitlers>b__177_0(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_1(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_2(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_3(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_4(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_5(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_6(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_7(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_8(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_9(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_10(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_11(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_12(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_13(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <LoadUrlFitlers>b__177_14(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <ReadProxies>b__206_0(string s)
		{
			return s.Trim() != string.Empty;
		}

		internal bool <ReadProxies>b__206_1(string s)
		{
			return s.LastIndexOf('[') == 0;
		}

		internal bool <ReadProxies>b__206_2(string s)
		{
			return s.LastIndexOf(']') > 2;
		}

		internal bool <ReadCaptchaFile>b__233_0(string s)
		{
			return s.Trim().Length > 0;
		}

		internal bool <ReadCaptchaFile>b__233_1(string s)
		{
			return s.Contains("[") && s.Contains("]");
		}

		internal bool <ReadMimeTypes>b__250_0(string s)
		{
			return s.Trim() != string.Empty;
		}

		internal bool <ReadMimeTypes>b__250_1(string s)
		{
			return s.LastIndexOf('[') == 0;
		}

		internal bool <ReadMimeTypes>b__250_2(string s)
		{
			return s.LastIndexOf(']') > 2;
		}

		public static readonly Settings_1.Class95 class95_0 = new Settings_1.Class95();

		public static Func<string, bool> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_3;

		public static Func<string, bool> func_4;

		public static Func<string, bool> func_5;

		public static Func<string, bool> <>9__177_0;

		public static Func<string, bool> <>9__177_1;

		public static Func<string, bool> <>9__177_2;

		public static Func<string, bool> <>9__177_3;

		public static Func<string, bool> <>9__177_4;

		public static Func<string, bool> <>9__177_5;

		public static Func<string, bool> <>9__177_6;

		public static Func<string, bool> <>9__177_7;

		public static Func<string, bool> <>9__177_8;

		public static Func<string, bool> <>9__177_9;

		public static Func<string, bool> <>9__177_10;

		public static Func<string, bool> <>9__177_11;

		public static Func<string, bool> <>9__177_12;

		public static Func<string, bool> <>9__177_13;

		public static Func<string, bool> <>9__177_14;

		public static Func<string, bool> <>9__206_0;

		public static Func<string, bool> <>9__206_1;

		public static Func<string, bool> <>9__206_2;

		public static Func<string, bool> <>9__233_0;

		public static Func<string, bool> <>9__233_1;

		public static Func<string, bool> <>9__250_0;

		public static Func<string, bool> <>9__250_1;

		public static Func<string, bool> <>9__250_2;
	}

	[CompilerGenerated]
	private sealed class Class96
	{
		internal bool method_0(string filter)
		{
			return this.string_0.ToLower().EndsWith(filter);
		}

		public string string_0;
	}

	[CompilerGenerated]
	private sealed class Class97
	{
		internal void <TestingThread>b__7()
		{
			this.<>4__this.labelStopping.Text = "Checking proxy: " + this.li.SubItems[0].Text.Trim() + ":" + this.li.SubItems[1].Text.Trim();
		}

		public ListViewItem li;

		public Settings_1 <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class98
	{
		internal bool <SearchPageCaptcha>b__0(string w)
		{
			return this.page.Contains(w);
		}

		public string page;

		public Func<string, bool> <>9__0;
	}
}
