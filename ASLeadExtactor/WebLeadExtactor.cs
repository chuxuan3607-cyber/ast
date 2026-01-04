using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Configuration;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using Abot.Crawler;
using Abot.Poco;
using ASLeadExtactor;
using ASLeadExtactor.Properties;
using CefSharp;
using HtmlAgilityPack;
using LinkProcessorLeadLib;
using log4net.Config;
using Microsoft.Win32;
using NetFwTypeLib;

public partial class WebLeadExtactor : Form
{
	public WebLeadExtactor()
	{
		try
		{
			try
			{
				this.InitializeComponent();
				WebLeadExtactor.bool_15 = !Process.GetCurrentProcess().MainModule.FileName.EndsWith("ASLeadExtactor.exe");
				if (!WebLeadExtactor.bool_15 || !File.Exists("phone.ico"))
				{
					if (File.Exists("logo.ico"))
					{
						base.Icon = new Icon("logo.ico");
						NotifyIcon notifyIcon = new NotifyIcon();
						notifyIcon.Icon = new Icon("logo.ico");
					}
				}
				else
				{
					base.Icon = new Icon("phone.ico");
					NotifyIcon notifyIcon2 = new NotifyIcon();
					notifyIcon2.Icon = new Icon("phone.ico");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Exception 4:" + ex.StackTrace + "  " + ex.Source);
			}
			try
			{
				this.regex_1 = new Regex("\\+?[\\d()]+(?:[ ,.\\-][\\d()]+){0,12}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
				this.regex_0 = new Regex("([a-zA-Z0-9_\\-\\.]{1,30})@([a-zA-Z0-9_\\-\\.]{1,40})\\.([a-zA-Z]{2,5})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			}
			catch (Exception ex2)
			{
				MessageBox.Show("Exception 2:" + ex2.StackTrace + "  " + ex2.Source);
			}
			try
			{
				this.regionalSettings_0 = new RegionalSettings(this);
			}
			catch (Exception ex3)
			{
				MessageBox.Show("Exception 1000:" + ex3.StackTrace + "  " + ex3.Source);
			}
			try
			{
				this.matchRegionalSettings_0 = new MatchRegionalSettings(this);
				base.Controls.Add(this.matchRegionalSettings_0);
				this.matchRegionalSettings_0.Visible = false;
				this.matchCrawlSettings_0 = new MatchCrawlSettings(this);
				base.Controls.Add(this.matchCrawlSettings_0);
				this.matchCrawlSettings_0.Visible = false;
			}
			catch (Exception ex4)
			{
				MessageBox.Show("Exception 10030:" + ex4.StackTrace + "  " + ex4.Source);
			}
			try
			{
				WebLeadExtactor.webLeadExtactor_0 = this;
				this.method_11("LinkProcessorLead.dll");
				if (WebLeadExtactor.bool_15)
				{
					this.Text = "Cute Web Phone Extractor Advance [ 3.1.81 ]";
					this.labelPhoneExtractor.Text = "Top Lead Extractor";
					this.radioFetchOnlyEmails.Text = "Extractor Phone from files";
					this.int_12 = this.crawler_0.GridPropertyB;
					this.toolStripButtonDomainValidation.Visible = false;
					this.toolStripSeparator5.Visible = false;
					this.panelStatistics.BackgroundImage = Resources.Toolbar;
					this.panelStatistics.BackColor = Color.Transparent;
					this.btnShowLogWindow.BackColor = Color.Transparent;
					this.panelOtherSoftware.BackgroundImage = Resources.Toolbar;
					this.panelOtherSoftware.BackColor = Color.Transparent;
					this.panelOpenOptions.BackColor = Color.FromArgb(251, 252, 252);
				}
				this.settings_1_0 = new Settings_1(this);
				this.saveOptions_0 = new SaveOptions();
				WebLeadExtactor.smethod_27();
				if (WebLeadExtactor.int_19 > 50)
				{
					MessageBox.Show("You can run maximum 50 instances of the software at a time.");
					Process currentProcess = Process.GetCurrentProcess();
					currentProcess.Kill();
					if (currentProcess != null)
					{
						currentProcess.Close();
					}
					if (currentProcess != null)
					{
						currentProcess.Dispose();
					}
				}
				this.txtKeyWordBox.GotFocus += this.txtKeyWordBox_GotFocus;
				this.txtKeyWordBox.LostFocus += this.txtKeyWordBox_LostFocus;
				this.txtKeyWordBox.Text = this.string_9;
				this.txtKeyWordBox.SelectAll();
				this.txtKeyWordBox.SelectionAlignment = HorizontalAlignment.Center;
				this.txtKeyWordBox.ForeColor = Color.Gray;
				this.txtKeyWordBox.Font = new Font(this.txtKeyWordBox.Font.Name, 13f, FontStyle.Italic);
			}
			catch (Exception ex5)
			{
				MessageBox.Show("Exception 1:" + ex5.StackTrace + "  " + ex5.Source);
			}
			try
			{
				this.crawler_0.verdpth = WebLeadExtactor.smethod_19("");
				AutoSavePath.smethod_0();
			}
			catch (Exception ex6)
			{
				MessageBox.Show("Exception 2:" + ex6.StackTrace + "  " + ex6.Source);
			}
			try
			{
				string text = this.crawler_0.ReadConfig("ApplicationSettings", "FWAdded", "False", 1000, WebLeadExtactor.smethod_19("Code.ini"));
				string text2 = Process.GetCurrentProcess().ProcessName + ".exe";
				if (text.Contains("False"))
				{
					string text3 = Process.GetCurrentProcess().MainModule.FileName.Replace(text2, "");
					if (File.Exists(Process.GetCurrentProcess().MainModule.FileName) && !this.method_7(text3 + text2, NET_FW_RULE_DIRECTION_.NET_FW_RULE_DIR_IN, NET_FW_ACTION_.NET_FW_ACTION_ALLOW, "1", true))
					{
						this.method_7(text3 + text2, NET_FW_RULE_DIRECTION_.NET_FW_RULE_DIR_OUT, NET_FW_ACTION_.NET_FW_ACTION_ALLOW, "1", false);
					}
					this.crawler_0.WriteConfig("ApplicationSettings", "FWAdded", "True", WebLeadExtactor.smethod_19("Code.ini"));
				}
			}
			catch (Exception ex7)
			{
				MessageBox.Show("Exception 3:" + ex7.StackTrace + "  " + ex7.Source);
			}
			try
			{
				this.lblSalesNavigator.Text = "⚥ " + this.lblSalesNavigator.Text;
				this.labelUnitedLeadScraper.Text = "⚥ " + this.labelUnitedLeadScraper.Text;
				this.labelSMSGadget.Text = "⚥ " + this.labelSMSGadget.Text;
				this.labelPhoneExtractor.Text = "⚥ " + this.labelPhoneExtractor.Text;
				this.label8.Text = "⚥ " + this.label8.Text;
				this.lblLinkedInLeadExtractor.Text = "⚥ " + this.lblLinkedInLeadExtractor.Text;
				this.lblRecruiterExtractor.Text = "⚥ " + this.lblRecruiterExtractor.Text;
				this.lblCompanyExtractor.Text = "⚥ " + this.lblCompanyExtractor.Text;
				this.labelAnysiteScraper.Text = "⚥ " + this.labelAnysiteScraper.Text;
			}
			catch (Exception ex8)
			{
				MessageBox.Show("Exception 7:" + ex8.StackTrace + "  " + ex8.Source);
			}
			try
			{
				this.panelGridContainer.Dock = DockStyle.Fill;
				this.contactGridView.Dock = DockStyle.Fill;
				this.panelBrowserContainer.Parent = this;
			}
			catch (Exception ex9)
			{
				MessageBox.Show("Exception 9:" + ex9.StackTrace + "  " + ex9.Source);
			}
			try
			{
				this.method_65();
				this.listViewOutboxErrorMsg.Visible = false;
				base.ResizeRedraw = true;
			}
			catch (Exception ex10)
			{
				MessageBox.Show("Exception 10:" + ex10.StackTrace + "  " + ex10.Source);
			}
			try
			{
				this.int_3 = (int)base.Handle;
				for (int i = 0; i < 101; i++)
				{
					if (i > 0)
					{
						this.cmbNumProcesses.Items.Add(i.ToString());
						this.cmbParserThreads.Items.Add(i.ToString());
					}
					this.cmbDigLevel.Items.Add(i.ToString());
					this.cmbExternalLinkDepth.Items.Add(i.ToString());
				}
				this.cmbNumProcesses.SelectedIndex = this.cmbNumProcesses.Items.IndexOf("10");
				this.cmbParserThreads.SelectedIndex = this.cmbParserThreads.Items.IndexOf("10");
				this.cmbDigLevel.SelectedIndex = this.cmbDigLevel.Items.IndexOf("3");
				this.cmbExternalLinkDepth.SelectedIndex = this.cmbExternalLinkDepth.Items.IndexOf("2");
			}
			catch (Exception ex11)
			{
				MessageBox.Show("Exception 11:" + ex11.StackTrace + "  " + ex11.Source);
			}
			try
			{
				this.crawler_0.GridProptery = this.int_12;
				this.string_6 = this.crawler_0.GetImportInfo.Split(new char[] { '|' });
				this.bool_11 = this.method_5();
				if (!this.bool_11)
				{
					this.string_6 = this.crawler_0.GetImportInfo.Replace("https:", "http:").Split(new char[] { '|' });
				}
				this.int_18 = this.crawler_0.nxyz232;
				this.int_16 = this.crawler_0.GetConnVal;
				this.int_17 = this.crawler_0.GetnConnVal;
				this.int_33 = this.crawler_0.GridPrinting;
				ColumnHeader columnHeader = new ColumnHeader
				{
					Text = "Top Domain",
					Width = 50
				};
				ColumnHeader columnHeader2 = new ColumnHeader
				{
					Text = "Keywords",
					Width = 50
				};
				ColumnHeader columnHeader3 = new ColumnHeader
				{
					Text = "Country",
					Width = 50
				};
				ColumnHeader columnHeader4 = new ColumnHeader
				{
					Text = "Region",
					Width = 50
				};
				ColumnHeader columnHeader5 = new ColumnHeader
				{
					Text = "City",
					Width = 50
				};
				ColumnHeader columnHeader6 = new ColumnHeader
				{
					Text = "Province",
					Width = 50
				};
				this.listBoxKeywords.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader, columnHeader4, columnHeader5, columnHeader6, columnHeader3 });
				this.listBoxKeywords.View = View.Details;
				this.listBoxKeywords.GridLines = true;
				this.listBoxKeywords.FullRowSelect = true;
				this.stopSearchToolStripMenuItem.Enabled = false;
				ColumnHeader columnHeader7 = new ColumnHeader
				{
					Text = "Search Engine",
					Width = this.listBoxSearchEngine.Width / 2 - 20
				};
				this.listBoxSearchEngine.Columns.AddRange(new ColumnHeader[] { columnHeader7 });
				columnHeader7 = new ColumnHeader
				{
					Text = "Country",
					Width = this.listBoxSearchEngine.Width / 2 - 10
				};
				this.listBoxSearchEngine.Columns.AddRange(new ColumnHeader[] { columnHeader7 });
				columnHeader7 = new ColumnHeader
				{
					Text = "Site",
					Width = 0
				};
				this.listBoxSearchEngine.Columns.AddRange(new ColumnHeader[] { columnHeader7 });
				this.listBoxSearchEngine.View = View.Details;
				this.listBoxSearchEngine.CheckBoxes = true;
				this.listBoxSearchEngine.FullRowSelect = true;
				this.listBoxSearchEngine.GridLines = true;
				this.listBoxSearchEngine.SmallImageList = this.imageList_1;
			}
			catch (Exception ex12)
			{
				MessageBox.Show("Exception 12:" + ex12.StackTrace + "  " + ex12.Source);
			}
			try
			{
				this.method_8();
				string text4 = this.crawler_0.ReadConfig("SaveIndex", "filterIndex", "1", 1000, WebLeadExtactor.smethod_19("Code.ini"));
				this.int_9 = ((!this.method_91(text4)) ? 1 : Convert.ToInt32(text4));
				this.listURL.Columns.AddRange(new ColumnHeader[]
				{
					new ColumnHeader
					{
						Text = "Websites List [ Double click row to edit ] [ To Copy CTRL+C ]",
						Width = this.listURL.Width - 30
					}
				});
				this.listURL.View = View.Details;
				this.listURL.GridLines = true;
				this.listURL.FullRowSelect = true;
				DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
				this.contactGridView.Columns.Add(dataGridViewImageColumn);
				dataGridViewImageColumn.HeaderText = "";
				dataGridViewImageColumn.Name = "img";
				this.contactGridView.Columns[0].Width = 20;
				DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn
				{
					HeaderText = "Contact"
				};
				this.contactGridView.Columns.Add(dataGridViewTextBoxColumn);
				DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
				{
					HeaderText = "Page Title"
				};
				this.contactGridView.Columns.Add(dataGridViewTextBoxColumn2);
				DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn
				{
					HeaderText = "Web Site (Double Click to Open Page)"
				};
				this.contactGridView.Columns.Add(dataGridViewTextBoxColumn3);
				this.contactGridView.Columns[0].Width = 100;
				DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn
				{
					HeaderText = "type"
				};
				this.contactGridView.Columns.Add(dataGridViewTextBoxColumn4);
				this.contactGridView.RowHeadersWidth = 70;
				this.crawler_0.SDYVer = WebLeadExtactor.smethod_26();
				this.contactGridView.Columns[4].Visible = false;
				this.contactGridView.ReadOnly = true;
			}
			catch (Exception ex13)
			{
				MessageBox.Show("Exception 1:" + ex13.StackTrace + "  " + ex13.Source);
			}
			try
			{
				this.panelProgress.Hide();
				this.settings_1_0.method_5();
				this.settings_1_0.method_6();
				WebLeadExtactor.smethod_18(true);
				base.HelpRequested += this.WebLeadExtactor_HelpRequested;
				this.solidBrush_0 = new SolidBrush(this.contactGridView.RowHeadersDefaultCellStyle.ForeColor)
				{
					Color = Color.SteelBlue
				};
				this.labelStopping.Visible = false;
				this.panelProgress.Visible = true;
				this.panelProgress.BringToFront();
				this.method_6();
			}
			catch (Exception ex14)
			{
				MessageBox.Show("Exception 13:" + ex14.StackTrace + "  " + ex14.Source);
			}
			try
			{
				ColumnHeader columnHeader8 = new ColumnHeader
				{
					Text = "Files List [ Double click row to edit ] [ To Copy CTRL+C ]",
					Width = this.listViewFiles.Width - 25
				};
				this.listViewFiles.Columns.AddRange(new ColumnHeader[] { columnHeader8 });
				this.listViewFiles.View = View.Details;
				this.listViewFiles.GridLines = true;
				this.listViewFiles.FullRowSelect = true;
			}
			catch (Exception ex15)
			{
				MessageBox.Show("Exception 10:" + ex15.StackTrace + "  " + ex15.Source);
			}
			try
			{
				this.panelToolBarOnBrowser.Parent = this;
				Point location = this.panelToolBarOnBrowser.Location;
				this.panelToolBarOnBrowser.Visible = false;
				this.panelOptionsBrowser.Parent = this;
				this.panelOptionsBrowser.Visible = false;
				this.panelOptionsBrowser.BorderStyle = BorderStyle.FixedSingle;
				this.list_0 = new List<DetailBrowser>();
				this.panelBrowserContainer.Visible = false;
			}
			catch (Exception ex16)
			{
				MessageBox.Show("Exception Br:" + ex16.StackTrace + "  " + ex16.Source);
			}
		}
		catch (Exception ex17)
		{
			MessageBox.Show("STRT: " + ex17.StackTrace);
		}
	}

	private void method_0(object sender, EventArgs e)
	{
		this.list_0[Convert.ToInt32(((Button)sender).Text)].BackColor = SystemColors.ButtonHighlight;
	}

	private void method_1(object sender, EventArgs e)
	{
		this.list_0[Convert.ToInt32(((Button)sender).Text)].BackColor = SystemColors.ButtonFace;
	}

	private void method_2(bool bool_24 = false)
	{
		try
		{
			int num;
			if (!bool_24)
			{
				if (!this.settings_1_0.bool_14 || this.settings_1_0.bool_17)
				{
					num = this.settings_1_0.int_11;
				}
				else
				{
					num = 1;
				}
			}
			else
			{
				num = 1;
			}
			this.settings_1_0.method_1();
			if (this.list_0.Count <= 0 || this.list_0.Count < this.settings_1_0.int_11)
			{
				for (int i = this.list_0.Count; i < num; i++)
				{
					DetailBrowser detailBrowser = new DetailBrowser(this, i, this.settings_1_0.bool_23, this.settings_1_0.int_23, this.settings_1_0);
					detailBrowser.method_22();
					detailBrowser.Dock = DockStyle.Fill;
					this.list_0.Add(detailBrowser);
					this.panelBrowserContainer.Controls.Add(detailBrowser);
					Button button = new Button();
					this.list_21.Add(button);
					this.panelBottom.Controls.Add(button);
					button.Text = i.ToString();
					button.Visible = true;
					button.AutoSize = false;
					button.MouseEnter += this.method_0;
					button.MouseLeave += this.method_1;
					button.ForeColor = Color.Red;
					Font font = new Font("Calbri", 2f, FontStyle.Regular);
					button.Font = font;
					button.FlatAppearance.BorderSize = 1;
					button.BackColor = Color.GhostWhite;
					button.FlatAppearance.BorderColor = Color.Chocolate;
					button.FlatStyle = FlatStyle.Flat;
					button.ImageAlign = ContentAlignment.MiddleCenter;
					button.Cursor = Cursors.Hand;
					button.BackgroundImage = Resources.internet_explorer;
					button.Top = 0;
					button.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
					button.Height = this.btnToggleGridBrowser.Height;
					button.Width = this.btnToggleGridBrowser.Width;
					button.BackgroundImageLayout = ImageLayout.Stretch;
					button.TextAlign = ContentAlignment.TopCenter;
					button.TextImageRelation = TextImageRelation.ImageAboveText;
					button.Click += this.btnToggleGridBrowser_Click;
					this.panelBrowserContainer.Visible = true;
					this.panelGrid.Visible = false;
					this.list_0[i].BringToFront();
					int num2 = 0;
					do
					{
						Thread.Sleep(100);
						Application.DoEvents();
						num2 += 100;
					}
					while (num2 <= 200);
				}
				this.panelBrowserContainer.Visible = false;
				this.panelGrid.Visible = true;
				this.panelBottom_Resize(null, null);
				this.method_63();
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					this.list_0[j].method_22();
					this.list_0[j].method_0(this.settings_1_0.bool_23, this.settings_1_0.int_23);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("139: " + ex.StackTrace + ex.Source + ex.Message);
		}
	}

	private void panelBottom_Resize(object sender, EventArgs e)
	{
		try
		{
			this.btnToggleGridBrowser.BackgroundImage = Resources.grid_16;
			Point location = this.btnToggleGridBrowser.Location;
			int num = this.panelBottom.Height / 2;
			int num2 = 4;
			for (int i = 0; i < this.list_21.Count; i++)
			{
				this.list_21[i].Location = new Point(this.btnToggleGridBrowser.Width + num2 + (location.X + this.list_21[i].Width) * i + i + 2, num - this.list_21[i].Height / 2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_3()
	{
		try
		{
			if (this.int_20 != -1)
			{
				base.SuspendLayout();
				this.int_20 = -1;
				this.toolStripToolbar.Parent = this.panelToolbar;
				this.panelToolBarOnBrowser.Visible = false;
				this.radioSameSite.Text = "Scan only added websites";
				this.radioLinkedSites.Text = "Scan linked websites with added websites";
				this.radioSamePage.Text = "Scan only added URLs pages";
				this.panelOptionsChild.BackgroundImage = (this.panelOpenOptions.BackgroundImage = Resources.Optionsbar);
				this.panelOptionsChild.BackgroundImage = (this.panelOpenOptions.BackgroundImage = null);
				this.panelOptionsChild.Parent = this.panelOpenOptions;
				this.panelOptionsBrowser.Visible = false;
				this.tableLayoutPanelMain.Visible = true;
				this.panelBrowserContainer.Visible = false;
				this.method_63();
				base.ResumeLayout();
			}
		}
		catch
		{
		}
	}

	private void method_4(int int_35)
	{
		try
		{
			if (this.int_20 != int_35)
			{
				base.SuspendLayout();
				this.int_20 = int_35;
				this.panelToolBarOnBrowser.Visible = true;
				this.toolStripToolbar.Parent = this.panelToolBarOnBrowser;
				this.radioSameSite.Text = "Scan only this website";
				this.radioLinkedSites.Text = "Scan linked websites with this website";
				this.radioSamePage.Text = "Scan only displayed page";
				this.panelOptionsBrowser.Visible = true;
				this.panelOptionsChild.Parent = this.panelOptionsBrowser;
				this.panelOptionsChild.BackgroundImage = (this.panelOpenOptions.BackgroundImage = Resources.Optionsbar);
				this.tableLayoutPanelMain.Visible = false;
				this.panelBrowserContainer.Visible = true;
				this.list_0[this.int_20].BringToFront();
				if (this.toolStripButtonSearch.Text == "Search Now")
				{
					byte b = this.list_0[this.int_20].IsSearchEngineTab();
					if (b != 1)
					{
						if (b == 2)
						{
							this.WebEmailOptions.SelectedIndex = 1;
						}
					}
					else
					{
						this.WebEmailOptions.SelectedIndex = 0;
					}
				}
				this.btnToggleGridBrowser.BackgroundImage = Resources.grid_16;
				this.method_63();
				base.ResumeLayout();
			}
		}
		catch
		{
		}
	}

	private void btnToggleGridBrowser_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(((Button)sender).Text != ""))
			{
				this.method_3();
			}
			else
			{
				this.method_4(Convert.ToInt32(((Button)sender).Text));
			}
		}
		catch (Exception)
		{
		}
	}

	private bool method_5()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Version FROM Win32_OperatingSystem");
			if (managementObjectSearcher != null)
			{
				using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ManagementBaseObject managementBaseObject = enumerator.Current;
						ManagementObject managementObject = (ManagementObject)managementBaseObject;
						PropertyDataCollection properties = managementObject.Properties;
						foreach (PropertyData propertyData in properties)
						{
							if (propertyData.Name == "Version" && !string.IsNullOrEmpty(propertyData.Value.ToString()))
							{
								string[] array = propertyData.Value.ToString().Split(new char[] { '.' });
								if (array.Length != 0 && Convert.ToInt32(array[0]) >= 10)
								{
									if (managementObject != null)
									{
										managementObject.Dispose();
									}
									if (managementObjectSearcher != null)
									{
										managementObjectSearcher.Dispose();
									}
									return true;
								}
							}
						}
						if (managementObject != null)
						{
							managementObject.Dispose();
						}
					}
					goto IL_0012;
				}
				goto IL_0121;
			}
			IL_0012:
			if (managementObjectSearcher != null)
			{
				managementObjectSearcher.Dispose();
			}
			IL_0121:;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 12:" + ex.StackTrace + "  " + ex.Source);
		}
		return false;
	}

	private void method_6()
	{
		try
		{
			ToolTip toolTip = new ToolTip
			{
				ToolTipTitle = "Help",
				UseFading = true,
				UseAnimation = true,
				IsBalloon = true,
				ShowAlways = true,
				AutoPopDelay = 15000,
				InitialDelay = 1000,
				ReshowDelay = 500
			};
			toolTip.SetToolTip(this.btnShowLogWindow, "Toggle between Log Window and Feedback window.");
			toolTip.SetToolTip(this.btnClearLogs, "Clear Logs Window.");
			toolTip.SetToolTip(this.chkAnyDepth, "Extract data from whole website with any depth level.");
			toolTip.SetToolTip(this.lblDepthLevel, "Depth level means how many clicks required to reach a page on a website. \r\nIn other words: Maximum levels below root page to crawl. If value is 0, the homepage will be crawled but none of its links will be crawled. If the level is 1, the homepage and its links will be crawled but none of the links links will be crawled.");
			toolTip.SetToolTip(this.cmbDigLevel, "Depth level means how many clicks required to reach a page on a website. \r\nIn other words: Maximum levels below root page to crawl. If value is 0, the homepage will be crawled but none of its links will be crawled. If the level is 1, the homepage and its links will be crawled but none of the links links will be crawled.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A2:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_7(string string_12, NET_FW_RULE_DIRECTION_ net_FW_RULE_DIRECTION__0, NET_FW_ACTION_ net_FW_ACTION__0, string string_13, bool bool_24 = true)
	{
		try
		{
			INetFwRule firewallRule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));
			firewallRule.Action = net_FW_ACTION__0;
			firewallRule.Enabled = true;
			firewallRule.InterfaceTypes = "All";
			firewallRule.ApplicationName = string_12;
			firewallRule.Name = Path.GetFileName(string_12);
			INetFwPolicy2 netFwPolicy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));
			if (bool_24 && netFwPolicy.Rules.Cast<INetFwRule>().Any((INetFwRule rule) => rule.Name.IndexOf(firewallRule.Name) != -1))
			{
				return true;
			}
			firewallRule.Direction = net_FW_RULE_DIRECTION__0;
			if (!(string_13 == "1"))
			{
				netFwPolicy.Rules.Remove(firewallRule.Name);
			}
			else
			{
				netFwPolicy.Rules.Add(firewallRule);
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void WebLeadExtactor_HelpRequested(object sender, HelpEventArgs e)
	{
		try
		{
			Help.ShowHelp(this, "Help.chm");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A3:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_8()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("se.ini");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = WebLeadExtactor.Class1.<>9__107_0) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__107_0 = (string s) => s.Trim() != string.Empty);
				}
				IEnumerable<string> enumerable2 = enumerable.Where(func);
				Func<string, bool> func2;
				if ((func2 = WebLeadExtactor.Class1.<>9__107_1) == null)
				{
					func2 = (WebLeadExtactor.Class1.<>9__107_1 = (string s) => s.LastIndexOf('[') == 0);
				}
				IEnumerable<string> enumerable3 = enumerable2.Where(func2);
				Func<string, bool> func3;
				if ((func3 = WebLeadExtactor.Class1.<>9__107_2) == null)
				{
					func3 = (WebLeadExtactor.Class1.<>9__107_2 = (string s) => s.LastIndexOf(']') > 2);
				}
				foreach (string text2 in enumerable3.Where(func3))
				{
					string text3 = text2.Replace(']', ' ').Replace('[', ' ').Trim();
					int num = 5;
					if (text3.IndexOf("google", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text3.IndexOf("yahoo", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text3.IndexOf("bing", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text3.IndexOf("yandex", StringComparison.OrdinalIgnoreCase) < 0)
								{
									if (text3.IndexOf("ask", StringComparison.OrdinalIgnoreCase) < 0)
									{
										if (text3.IndexOf("baidu", StringComparison.OrdinalIgnoreCase) < 0)
										{
											if (text3.IndexOf("mail", StringComparison.OrdinalIgnoreCase) < 0)
											{
												if (text3.IndexOf("rambler", StringComparison.OrdinalIgnoreCase) >= 0)
												{
													num = 7;
												}
											}
											else
											{
												num = 6;
											}
										}
										else
										{
											num = 2;
										}
									}
									else
									{
										num = 0;
									}
								}
								else
								{
									num = 10;
								}
							}
							else
							{
								num = 3;
							}
						}
						else
						{
							num = 9;
						}
					}
					else
					{
						num = 5;
					}
					ListViewItem listViewItem = this.listBoxSearchEngine.Items.Add(text3, num);
					string text4 = this.crawler_0.ReadConfig(text3, "Country", "", 1000, text);
					listViewItem.SubItems.Add(text4);
					text4 = this.crawler_0.ReadConfig(text3, "URL", "", 1000, text);
					listViewItem.SubItems.Add(text4);
					text4 = this.crawler_0.ReadConfig(text3, "checked", "False", 100, WebLeadExtactor.smethod_19("se.ini"));
					if (text4.Contains("True"))
					{
						listViewItem.Checked = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A4:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_9()
	{
		bool flag;
		try
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			flag = current != null && new WindowsPrincipal(current).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A4:" + ex.StackTrace + "  " + ex.Source);
			flag = false;
		}
		return flag;
	}

	private bool method_10(string string_12)
	{
		if (!this.method_9())
		{
			if (MessageBox.Show("UAC is enabled and you will not be able to save changes in configurations and settings permanently with normal access rights. " + Environment.NewLine + Environment.NewLine + "Would you like to run the software with admininstrator rights?", "Runas Administrator [" + string_12 + "]", MessageBoxButtons.YesNo) == DialogResult.No)
			{
				return false;
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				UseShellExecute = true,
				WorkingDirectory = Environment.CurrentDirectory,
				FileName = Application.ExecutablePath,
				Verb = "runas"
			};
			try
			{
				Process.Start(processStartInfo);
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("A5:" + ex.StackTrace + "  " + ex.Source);
				return true;
			}
		}
		return false;
	}

	private void method_11(string string_12)
	{
		try
		{
			this.crawler_0 = (Crawler)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("77B1697A-3952-454D-9308-E4FEC0873D7E")));
		}
		catch (Exception)
		{
			StreamWriter streamWriter = new StreamWriter(File.Open(AppDomain.CurrentDomain.BaseDirectory + "reg.bat", FileMode.Create));
			StringBuilder stringBuilder = new StringBuilder();
			string text = "regsvr32 \"" + AppDomain.CurrentDomain.BaseDirectory + string_12 + "\" /s";
			stringBuilder.Append(text);
			stringBuilder.AppendLine("");
			streamWriter.Write(stringBuilder);
			stringBuilder.Clear();
			streamWriter.Close();
			Process process = Process.Start(AppDomain.CurrentDomain.BaseDirectory + "reg.bat");
			if (process != null)
			{
				goto IL_0139;
			}
			IL_00B2:
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "reg.bat"))
			{
				File.Delete(AppDomain.CurrentDomain.BaseDirectory + "reg.bat");
			}
			try
			{
				this.crawler_0 = (Crawler)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("77B1697A-3952-454D-9308-E4FEC0873D7E")));
				goto IL_0162;
			}
			catch (Exception)
			{
				MessageBox.Show(string.Concat(new string[]
				{
					string_12,
					" is not registered. Please register the dll.",
					Environment.NewLine,
					"To Register the dll; open command prompt with administrator rights and execute the command:",
					Environment.NewLine,
					text
				}));
				Process currentProcess = Process.GetCurrentProcess();
				currentProcess.Kill();
				goto IL_0162;
			}
			goto IL_0139;
			IL_0162:
			return;
			IL_0139:
			process.WaitForExit();
			goto IL_00B2;
		}
	}

	private List<string> GetNewLinks(string content)
	{
		Regex regex = new Regex("(?<=<a\\s*?href=(?:'|\"))[^'\"]*?(?=(?:'|\"))");
		List<string> newLinks = new List<string>();
		try
		{
			IEnumerable<object> enumerable = regex.Matches(content).Cast<object>();
			Func<object, bool> <>9__0;
			Func<object, bool> func;
			if ((func = <>9__0) == null)
			{
				goto IL_006D;
			}
			IL_0031:
			using (IEnumerator<object> enumerator = enumerable.Where(func).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					newLinks.Add(obj.ToString());
				}
				goto IL_0085;
			}
			goto IL_006D;
			IL_0085:
			goto IL_00AE;
			IL_006D:
			func = (<>9__0 = (object match) => !newLinks.Contains(match.ToString()));
			goto IL_0031;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A6:" + ex.StackTrace + "  " + ex.Source);
		}
		IL_00AE:
		return newLinks;
	}

	private void btnAddURL_Click(object sender, EventArgs e)
	{
		try
		{
			string text = this.textBoxURL.Text.Trim();
			if (text.Length > 0)
			{
				string text2 = Regex.Replace(text, "\\t|\\n|\\r", " ");
				string[] array = text2.Split(new char[] { ' ' });
				bool flag = false;
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = WebLeadExtactor.Class1.<>9__112_0) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__112_0 = (string webUri) => webUri.Trim().Length > 3);
				}
				foreach (string text3 in enumerable.Where(func))
				{
					string text4 = ((text3.Contains("https://") || text3.Contains("http://")) ? text3 : ("http://" + text3));
					if (Regex.Match(text4.Trim(), "(http|ftp|https):\\/\\/[\\w\\-_]+(\\.[\\w\\-_]+)+([\\w\\-\\.,@?^=%&amp;:/~\\+#]*[\\w\\-\\@?^=%&amp;/~\\+#])?").Success)
					{
						ListViewItem listViewItem = this.listURL.FindItemWithText(text4.Trim());
						if (listViewItem != null && this.listURL.Items.Contains(listViewItem))
						{
							flag = true;
						}
						else
						{
							this.listURL.Items.Add(new ListViewItem(text4.Trim()));
						}
					}
					else
					{
						flag = true;
					}
				}
				if (flag)
				{
					MessageBox.Show("Software has removed repeated and invalid URLs");
				}
				this.textBoxURL.Text = "";
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A7:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnImportURL_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Open as text file|*.txt;*.CSV;",
			FilterIndex = 1,
			RestoreDirectory = true,
			CheckPathExists = true,
			CheckFileExists = true
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			int num = 0;
			string[] array = File.ReadAllLines(openFileDialog.FileName);
			foreach (string text in array)
			{
				if (!(text.Trim() == string.Empty))
				{
					string text2 = text.Trim();
					if (text2.Length > 0)
					{
						string text3 = Regex.Replace(text2, "\\t|\\n|\\r", " ");
						string[] array3 = text3.Split(new char[] { ' ' });
						this.labelStopping.Invoke(new MethodInvoker(delegate
						{
							this.labelStopping.Visible = true;
							this.labelStopping.Text = "Software is adding websites list in software queque. Please wait...";
						}));
						this.contactGridView.Invoke(new MethodInvoker(delegate
						{
							this.labelStopping.Left = (this.contactGridView.Parent.Width - this.labelStopping.Width) / 2;
							this.labelStopping.Top = (this.contactGridView.Parent.Height - this.labelStopping.Height) / 2;
						}));
						IEnumerable<string> enumerable = array3;
						Func<string, bool> func;
						if ((func = WebLeadExtactor.Class1.<>9__113_3) == null)
						{
							func = (WebLeadExtactor.Class1.<>9__113_3 = (string webUri) => webUri.Trim().Length > 3);
						}
						foreach (string text4 in enumerable.Where(func))
						{
							string completeUrl = ((text4.Contains("https://") || text4.Contains("http://")) ? text4 : ("http://" + text4));
							if (Regex.Match(completeUrl.Trim(), "(http|ftp|https):\\/\\/[\\w\\-_]+(\\.[\\w\\-_]+)+([\\w\\-\\.,@?^=%&amp;:/~\\+#]*[\\w\\-\\@?^=%&amp;/~\\+#])?").Success)
							{
								ListViewItem listViewItem = this.listURL.FindItemWithText(completeUrl.Trim());
								if (listViewItem == null || !this.listURL.Items.Contains(listViewItem))
								{
									try
									{
										new Uri(completeUrl).Host.ToLower();
									}
									catch (Exception)
									{
										this.labelStopping.Invoke(new MethodInvoker(delegate
										{
											this.labelStopping.Text = "Wrong URL:" + completeUrl;
										}));
										Application.DoEvents();
										continue;
									}
									this.listURL.Items.Add(new ListViewItem(completeUrl.Trim()));
									num++;
									if (num % 100 == 0)
									{
										this.labelStopping.Text = num.ToString() + " URLs loaded. Please Wait...";
										Application.DoEvents();
										this.labelStopping.Visible = true;
									}
								}
							}
						}
						this.labelStopping.Invoke(new MethodInvoker(delegate
						{
							this.labelStopping.Visible = false;
						}));
					}
				}
			}
		}
	}

	private void btnSaveURL_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.listURL.Items.Count > 0)
			{
				if (this.crawler_0.CheckGridVals() == this.int_33)
				{
					if (this.toolStripButtonActivate.Text != "Registered")
					{
						this.method_116(true, false, "");
					}
					SaveFileDialog saveFileDialog = new SaveFileDialog
					{
						Filter = "Save as text file|*.txt",
						FilterIndex = 1,
						RestoreDirectory = true
					};
					if (saveFileDialog.ShowDialog() == DialogResult.OK)
					{
						IEnumerable<ListViewItem> enumerable = this.listURL.Items.Cast<ListViewItem>();
						Func<ListViewItem, string> func;
						if ((func = WebLeadExtactor.Class1.<>9__114_0) == null)
						{
							func = (WebLeadExtactor.Class1.<>9__114_0 = (ListViewItem listItem) => listItem.SubItems[0].Text);
						}
						List<string> list = enumerable.Select(func).ToList<string>();
						File.WriteAllLines(saveFileDialog.FileName, list);
					}
				}
			}
			else
			{
				MessageBox.Show("Empty List can not be saved.");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A8:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDelSelected_Click(object sender, EventArgs e)
	{
		try
		{
			for (int i = this.listURL.SelectedItems.Count - 1; i >= 0; i--)
			{
				ListViewItem listViewItem = this.listURL.SelectedItems[i];
				this.listURL.Items.Remove(listViewItem);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A9:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnEmptyList_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to clear the websites/pages list?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				for (int i = this.listURL.Items.Count - 1; i >= 0; i--)
				{
					ListViewItem listViewItem = this.listURL.Items[i];
					this.listURL.Items.Remove(listViewItem);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A10:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_12(ListViewItem listViewItem_0)
	{
		for (int i = 0; i < this.listBoxKeywords.Items.Count; i++)
		{
			if (this.listBoxKeywords.Items[i].SubItems[0].Text == listViewItem_0.SubItems[0].Text && this.listBoxKeywords.Items[i].SubItems[1].Text == listViewItem_0.SubItems[1].Text && this.listBoxKeywords.Items[i].SubItems[2].Text == listViewItem_0.SubItems[2].Text && this.listBoxKeywords.Items[i].SubItems[3].Text == listViewItem_0.SubItems[3].Text)
			{
				return true;
			}
		}
		return false;
	}

	private void btnAddKeyword_Click(object sender, EventArgs e)
	{
		try
		{
			string text = this.txtKeyWordBox.Text.Trim();
			if (this.string_9 == this.txtKeyWordBox.Text.Trim() || this.txtKeyWordBox.Text.Contains("\a Click to enter each keyword per line \a"))
			{
				text = "";
			}
			if (text.Length > 0)
			{
				string[] array = text.Split(new char[] { '\n' });
				string text2 = "";
				string text3 = "";
				List<string> list = null;
				string text4 = "";
				if (this.regionalSettings_0.method_13() != "Target All Countries")
				{
					this.string_7 = this.regionalSettings_0.method_13();
					text3 = this.regionalSettings_0.method_14();
					if (text3 != "")
					{
						list = this.regionalSettings_0.method_15();
					}
				}
				if (this.regionalSettings_0.method_16().Trim() != "")
				{
					text2 = this.regionalSettings_0.method_16().Trim();
				}
				if (string.IsNullOrEmpty(this.settings_1_0.string_25.Trim()) && this.regionalSettings_0.method_17())
				{
					try
					{
						if (this.string_7.Replace("\"", "") != "" && this.string_7.Replace("\"", "") != "Target All Countries")
						{
							text4 = WebLeadExtactor.smethod_22(this.string_7.Replace("\"", ""), "CD", "", 100, WebLeadExtactor.smethod_19("cntry.ini")).Trim();
						}
						goto IL_00CA;
					}
					catch
					{
						goto IL_00CA;
					}
					goto IL_02A4;
				}
				IL_00CA:
				string[] array2 = array;
				int num = 0;
				IL_00D0:
				if (num >= array2.Length)
				{
					this.txtKeyWordBox.Text = "";
					return;
				}
				string text5 = array2[num];
				if (!string.IsNullOrEmpty(this.settings_1_0.string_25.Trim()))
				{
					goto IL_02A4;
				}
				if (list != null)
				{
					using (List<string>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string text6 = enumerator.Current;
							ListViewItem listViewItem = new ListViewItem((text5.StartsWith("\"") || text5.EndsWith("\"") || !this.regionalSettings_0.method_18()) ? text5 : ("\"" + text5 + "\""));
							listViewItem.SubItems.Add(text4);
							listViewItem.SubItems.Add(text2);
							listViewItem.SubItems.Add(text6.Trim());
							listViewItem.SubItems.Add(text3);
							listViewItem.SubItems.Add(this.string_7);
							if (listViewItem == null || !this.method_12(listViewItem))
							{
								this.listBoxKeywords.Items.Add(listViewItem);
							}
						}
						goto IL_0180;
					}
					goto IL_05D9;
				}
				if (!text5.StartsWith("\""))
				{
					goto IL_05D9;
				}
				IL_011A:
				string text7 = text5;
				IL_011C:
				ListViewItem listViewItem2 = new ListViewItem(text7);
				listViewItem2.SubItems.Add(text4);
				listViewItem2.SubItems.Add(text2);
				listViewItem2.SubItems.Add("");
				listViewItem2.SubItems.Add(text3);
				listViewItem2.SubItems.Add(this.string_7);
				if (listViewItem2 != null && this.method_12(listViewItem2))
				{
					goto IL_0180;
				}
				this.listBoxKeywords.Items.Add(listViewItem2);
				goto IL_0180;
				IL_05D9:
				if (!text5.EndsWith("\"") && this.regionalSettings_0.method_18())
				{
					text7 = "\"" + text5 + "\"";
					goto IL_011C;
				}
				goto IL_011A;
				IL_0180:
				num++;
				goto IL_00D0;
				IL_02A4:
				string[] array3 = this.settings_1_0.string_25.Trim().Split(new char[] { '!' });
				string[] array4 = array3;
				int i = 0;
				while (i < array4.Length)
				{
					string text8 = array4[i];
					if (list != null)
					{
						using (List<string>.Enumerator enumerator2 = list.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								string text9 = enumerator2.Current;
								ListViewItem listViewItem3 = new ListViewItem((text5.StartsWith("\"") || text5.EndsWith("\"") || !this.regionalSettings_0.method_18()) ? text5 : ("\"" + text5 + "\""));
								listViewItem3.SubItems.Add(text8.Trim());
								listViewItem3.SubItems.Add(text2);
								listViewItem3.SubItems.Add(text9.Trim());
								listViewItem3.SubItems.Add(text3);
								listViewItem3.SubItems.Add(this.string_7);
								if (listViewItem3 == null || !this.method_12(listViewItem3))
								{
									this.listBoxKeywords.Items.Add(listViewItem3);
								}
							}
							goto IL_0365;
						}
						goto IL_0479;
					}
					if (text5.StartsWith("\""))
					{
						goto IL_02FA;
					}
					goto IL_0479;
					IL_0365:
					i++;
					continue;
					IL_02FC:
					string text10;
					ListViewItem listViewItem4 = new ListViewItem(text10);
					listViewItem4.SubItems.Add(text8.Trim());
					listViewItem4.SubItems.Add(text2);
					listViewItem4.SubItems.Add("");
					listViewItem4.SubItems.Add(text3);
					listViewItem4.SubItems.Add(this.string_7);
					if (listViewItem4 != null && this.method_12(listViewItem4))
					{
						goto IL_0365;
					}
					this.listBoxKeywords.Items.Add(listViewItem4);
					goto IL_0365;
					IL_02FA:
					text10 = text5;
					goto IL_02FC;
					IL_0479:
					if (!text5.EndsWith("\"") && this.regionalSettings_0.method_18())
					{
						text10 = "\"" + text5 + "\"";
						goto IL_02FC;
					}
					goto IL_02FA;
				}
				goto IL_0180;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A11:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_13()
	{
		try
		{
			this.stopwatch_0 = new Stopwatch();
			this.stopwatch_0.Start();
			while (this.method_71(false))
			{
				this.method_70();
				Thread.Sleep(1000);
			}
			this.stopwatch_0.Stop();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A12:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_14(IWebProxy iwebProxy_0)
	{
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.settings_1_0.String_1);
			httpWebRequest.Proxy = iwebProxy_0;
			httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/60.0.3112.78 Safari/537.36";
			httpWebRequest.Accept = "*/*";
			httpWebRequest.Timeout = 2000;
			try
			{
				httpWebRequest.GetResponse();
			}
			catch (Exception)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A13:" + ex.StackTrace + "  " + ex.Source);
		}
		return true;
	}

	private void method_15()
	{
		try
		{
			this.concurrentDictionary_0 = new ConcurrentDictionary<string, object>();
			this.concurrentDictionary_1 = new ConcurrentDictionary<string, Tuple<int, int>>();
			this.int_2 = 0;
			if (this.contactGridView.RowCount > 0)
			{
				for (int i = 0; i < this.contactGridView.Rows.Count; i++)
				{
					try
					{
						if (this.contactGridView.Rows[i].Cells[1].Value != null && (!this.contactGridView.Rows[i].Cells[1].Value.Equals("") || !this.contactGridView.Rows[i].Cells[3].Value.Equals("")))
						{
							if (!WebLeadExtactor.bool_15 && this.contactGridView.Rows[i].Cells[1].Value.ToString().Contains("@"))
							{
								this.concurrentDictionary_0.TryAdd(this.contactGridView.Rows[i].Cells[1].Value.ToString(), null);
							}
							else
							{
								this.concurrentDictionary_0.TryAdd(Regex.Replace(this.contactGridView.Rows[i].Cells[1].Value.ToString(), "[^0-9]", ""), null);
							}
							this.concurrentDictionary_0.TryAdd(this.contactGridView.Rows[i].Cells[1].Value.ToString(), null);
							if (this.contactGridView.Rows[i].Cells[3].Value != null && !this.contactGridView.Rows[i].Cells[3].Value.Equals(""))
							{
								string text = this.contactGridView.Rows[i].Cells[3].Value.ToString();
								string text2 = this.method_46(text);
								this.concurrentDictionary_1.TryAdd(text2, Tuple.Create<int, int>(0, 0));
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A14:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private IWebCrawler method_16(bool bool_24, bool bool_25 = false)
	{
		IWebCrawler webCrawler;
		try
		{
			if (!bool_25)
			{
				this.method_15();
			}
			int num = 2;
			if (bool_24)
			{
				if (this.chkCrawlDomainFoundOnSearchEngineOnly.Checked)
				{
					num = 1;
				}
			}
			else if (!this.radioSameSite.Checked)
			{
				if (this.radioSamePage.Checked)
				{
					num = 3;
				}
			}
			else
			{
				num = 1;
			}
			CrawlConfiguration crawlConfiguration = new CrawlConfiguration();
			crawlConfiguration.CrawlTimeoutSeconds = 0;
			crawlConfiguration.DownloadableContentTypes = ((!(this.settings_1_0.string_29 == "")) ? this.settings_1_0.string_29 : "text/html, text/plain, text/css, text/javascript, application/javascript");
			crawlConfiguration.IsExternalPageCrawlingEnabled = true;
			crawlConfiguration.IsExternalPageLinksCrawlingEnabled = true;
			crawlConfiguration.MaxRetryCount = ((!this.settings_1_0.bool_39) ? 0 : 2);
			crawlConfiguration.IsMaxEmailsPerDomainEnabled = this.settings_1_0.bool_20;
			crawlConfiguration.IsStopCrawlingDomainWithNoResults = this.settings_1_0.bool_21;
			int num2;
			if (this.chkAnyDepth.Checked && !bool_24 && !this.radioSamePage.Checked)
			{
				if (this.WebEmailOptions.SelectedIndex == 1 || this.WebEmailOptions.SelectedIndex == 3)
				{
					num2 = 5000;
					goto IL_00BE;
				}
			}
			num2 = Convert.ToInt32(this.cmbDigLevel.SelectedItem);
			IL_00BE:
			crawlConfiguration.MaxCrawlDepth = num2;
			if (bool_24 && !this.chkCrawlDomainFoundOnSearchEngineOnly.Checked)
			{
				goto IL_049D;
			}
			if (!bool_24)
			{
				if (this.radioLinkedSites.Checked)
				{
					goto IL_049D;
				}
			}
			int num3 = 0;
			IL_00D1:
			crawlConfiguration.ExternalWebsiteCrawlDepth = num3;
			crawlConfiguration.crawlType = num;
			crawlConfiguration.IsOnlyParseURLHaving = this.settings_1_0.bool_0 && this.settings_1_0.String_2.Length > 0;
			crawlConfiguration.MaxConcurrentThreads = Convert.ToInt32(this.cmbNumProcesses.SelectedItem);
			crawlConfiguration.IsBrowserCrawlingEnabledForAllWebsites = this.settings_1_0.bool_17;
			crawlConfiguration.bScrollAllPage = this.settings_1_0.bool_17 && this.settings_1_0.bool_18;
			crawlConfiguration.bAutoAdjustSearchEngineDelayTiming = this.settings_1_0.bool_16;
			crawlConfiguration.bScrollEnginePage = this.settings_1_0.bool_14 && this.settings_1_0.bool_15;
			CrawlConfiguration crawlConfiguration2 = crawlConfiguration;
			if (!this.settings_1_0.bool_13)
			{
				crawlConfiguration2.DownloadableContentTypes = crawlConfiguration2.DownloadableContentTypes.Replace("application/vnd.openxmlformats-officedocument.wordprocessingml.document,", "").Replace("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "");
			}
			crawlConfiguration2.IsExtractLinksFromText = this.settings_1_0.IsGetLinksFromText();
			if (bool_24)
			{
				if (this.chkCrawlDomainFoundOnSearchEngineOnly.Checked)
				{
					crawlConfiguration2.IsExternalPageCrawlingEnabled = true;
					crawlConfiguration2.IsExternalPageLinksCrawlingEnabled = false;
					crawlConfiguration2.MaxCrawlDepth = Convert.ToInt32(this.cmbDigLevel.SelectedItem);
					crawlConfiguration2.ExternalWebsiteCrawlDepth = 0;
				}
				else
				{
					crawlConfiguration2.IsExternalPageCrawlingEnabled = true;
					crawlConfiguration2.IsExternalPageLinksCrawlingEnabled = true;
					crawlConfiguration2.MaxCrawlDepth = Convert.ToInt32(this.cmbDigLevel.SelectedItem);
					crawlConfiguration2.ExternalWebsiteCrawlDepth = Convert.ToInt32(this.cmbExternalLinkDepth.SelectedItem);
				}
			}
			else
			{
				crawlConfiguration2.MaxConcurrentThreads = ((!this.method_91(this.cmbNumProcesses.SelectedItem.ToString())) ? 10 : Convert.ToInt32(this.cmbNumProcesses.SelectedItem));
				this.int_4 = num;
				switch (num)
				{
				case 1:
					crawlConfiguration2.IsExternalPageCrawlingEnabled = true;
					crawlConfiguration2.IsExternalPageLinksCrawlingEnabled = false;
					crawlConfiguration2.ExternalWebsiteCrawlDepth = 0;
					crawlConfiguration2.MaxCrawlDepth = ((!this.chkAnyDepth.Checked) ? Convert.ToInt32(this.cmbDigLevel.SelectedItem) : 5000);
					break;
				case 2:
					crawlConfiguration2.IsExternalPageCrawlingEnabled = true;
					crawlConfiguration2.IsExternalPageLinksCrawlingEnabled = true;
					crawlConfiguration2.MaxCrawlDepth = ((!this.chkAnyDepth.Checked) ? Convert.ToInt32(this.cmbDigLevel.SelectedItem) : 5000);
					crawlConfiguration2.ExternalWebsiteCrawlDepth = Convert.ToInt32(this.cmbExternalLinkDepth.SelectedItem);
					break;
				case 3:
					crawlConfiguration2.IsExternalPageCrawlingEnabled = false;
					crawlConfiguration2.IsExternalPageLinksCrawlingEnabled = false;
					crawlConfiguration2.MaxCrawlDepth = 0;
					crawlConfiguration2.ExternalWebsiteCrawlDepth = 0;
					break;
				}
			}
			crawlConfiguration2.IsRespectRobotsDotTextEnabled = false;
			crawlConfiguration2.IsUriRecrawlingEnabled = false;
			crawlConfiguration2.MaxPagesToCrawl = this.settings_1_0.long_0;
			crawlConfiguration2.MaxPagesToCrawlPerSearchEngine = this.settings_1_0.long_1;
			crawlConfiguration2.MaxPagesToCrawlPerDomain = this.settings_1_0.long_2;
			crawlConfiguration2.MinCrawlDelayPerDomainMilliSeconds = this.settings_1_0.long_3;
			crawlConfiguration2.MinSearchEningeMinCrawlDelayPerDomainMilliSeconds = this.settings_1_0.long_4;
			crawlConfiguration2.MinSearchEningeMaxCrawlDelayPerDomainMilliSeconds = this.settings_1_0.long_5;
			crawlConfiguration2.GetSetUserAgentString(this.settings_1_0.string_16, true);
			crawlConfiguration2.IsSaveLinksEnabled = this.settings_1_0.bool_31 && this.settings_1_0.bool_27;
			crawlConfiguration2.IsRespectRobotsDotTextEnabled = this.settings_1_0.bool_38;
			if (this.settings_1_0.bool_38)
			{
				crawlConfiguration2.RobotsDotTextUserAgentString = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/99.0.4883.82 Safari/537.36";
			}
			crawlConfiguration2.IsSendingCookiesEnabled = this.settings_1_0.bool_36;
			crawlConfiguration2.IsHttpRequestAutomaticDecompressionEnabled = this.settings_1_0.bool_50;
			crawlConfiguration2.IsSslCertificateValidationEnabled = this.settings_1_0.bool_37;
			crawlConfiguration2.IsRespectRobotsDotTextEnabled = this.settings_1_0.bool_38;
			crawlConfiguration2.IsRespectMetaRobotsNoFollowEnabled = this.settings_1_0.bool_40;
			crawlConfiguration2.IsRespectHttpXRobotsTagHeaderNoFollowEnabled = this.settings_1_0.bool_41;
			crawlConfiguration2.IsRespectAnchorRelNoFollowEnabled = this.settings_1_0.bool_42;
			crawlConfiguration2.IsIgnoreRobotsDotTextIfRootDisallowedEnabled = this.settings_1_0.bool_43;
			crawlConfiguration2.IsAlwaysLogin = this.settings_1_0.bool_44;
			crawlConfiguration2.HttpServicePointConnectionLimit = ((this.settings_1_0.int_20 <= 0) ? 2 : this.settings_1_0.int_20);
			crawlConfiguration2.MaxLinksPerPage = this.settings_1_0.int_21;
			crawlConfiguration2.MaxMemoryUsageInMb = this.settings_1_0.int_22;
			crawlConfiguration2.HttpRequestTimeoutInSeconds = ((this.settings_1_0.int_23 <= 0 || this.settings_1_0.int_23 >= 300) ? 10 : this.settings_1_0.int_23);
			crawlConfiguration2.LoginUser = this.settings_1_0.string_26;
			crawlConfiguration2.LoginPassword = this.settings_1_0.string_27;
			crawlConfiguration2.IsCrawlDomainFoundOnSearchEngineOnly = this.chkCrawlDomainFoundOnSearchEngineOnly.Checked;
			crawlConfiguration2.autoSaveDirectory = AutoSavePath.string_0;
			crawlConfiguration2.bPhoneExtractorOnly = WebLeadExtactor.bool_15;
			crawlConfiguration2.bUseBrowserforSearchEngine = this.settings_1_0.bool_14;
			if (!this.settings_1_0.bool_23 || this.settings_1_0.string_17.Length <= 0)
			{
				crawlConfiguration2.ProxyServer = null;
			}
			else
			{
				string[] array = this.settings_1_0.string_17.Split(new char[] { '\r' });
				string[] array2 = this.settings_1_0.string_18.Split(new char[] { '\r' });
				string[] array3 = this.settings_1_0.string_19.Split(new char[] { '\r' });
				string[] array4 = this.settings_1_0.string_20.Split(new char[] { '\r' });
				string[] array5 = this.settings_1_0.string_21.Split(new char[] { '\r' });
				int num4 = 0;
				foreach (string text in array)
				{
					if (this.method_91(array2[num4]))
					{
						WebProxy webProxy = new WebProxy((!array5[num4].Contains("https")) ? ((!array5[num4].Contains("socks4")) ? ((!array5[num4].Contains("socks5")) ? ("http://" + text + ":" + Convert.ToInt32(array2[num4]).ToString()) : "socks5://") : "socks4://") : "https://");
						if (array3.Length > num4 && array3[num4].Length > 0)
						{
							webProxy.Credentials = new NetworkCredential(array3[num4], array4[num4]);
						}
						this.method_27("Loading your settings, please wait...");
						Thread.Sleep(1);
						Application.DoEvents();
						crawlConfiguration2.ProxyServer.Add(webProxy);
						num4++;
					}
				}
			}
			crawlConfiguration2.ConfigurationExtensions.Add("Somekey1", "SomeValue1");
			crawlConfiguration2.ConfigurationExtensions.Add("Somekey2", "SomeValue2");
			return new PoliteWebCrawler(crawlConfiguration2, null, null, null, null, null, null, null, null, bool_25);
			IL_049D:
			num3 = Convert.ToInt32(this.cmbExternalLinkDepth.SelectedItem);
			goto IL_00D1;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A15:" + ex.StackTrace + "  " + ex.Source);
			webCrawler = null;
		}
		return webCrawler;
	}

	private void DoWork(List<string> urlList, bool isSearchEngineEmailCrawling, IWebCrawler crawler, int searchTab)
	{
		try
		{
			WebLeadExtactor.Class5 @class = new WebLeadExtactor.Class5();
			@class.<>4__this = this;
			base.Invoke(new MethodInvoker(delegate
			{
				this.iwebCrawler_0.ScanOnlySearchEngine(this.WebEmailOptions.SelectedIndex == 0 && this.chkScanSearchEngineOnly.Checked);
			}));
			XmlConfigurator.Configure();
			if (searchTab == 1 && (this.int_4 == 1 || this.int_4 == 2))
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				foreach (string text in urlList)
				{
					try
					{
						string text2 = new Uri(text).Host.ToLower();
						list.Add(text2);
					}
					catch (Exception ex)
					{
						MessageBox.Show("Invalid URL:" + text + " Exception " + ex.Message);
						list2.Add(text);
					}
				}
				if (list.Count > 0)
				{
					goto IL_0193;
				}
				IL_014C:
				if (list2.Count <= 0)
				{
					goto IL_0034;
				}
				using (List<string>.Enumerator enumerator2 = list2.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						string text3 = enumerator2.Current;
						urlList.Remove(text3);
					}
					goto IL_0034;
				}
				IL_0193:
				this.iwebCrawler_0.ParentSearchDomains(list);
				goto IL_014C;
			}
			IL_0034:
			Uri uri2 = WebLeadExtactor.smethod_2(urlList[urlList.Count - 1]);
			urlList.RemoveAt(urlList.Count - 1);
			if (searchTab == 1 && !string.IsNullOrEmpty(this.settings_1_0.string_25))
			{
				this.iwebCrawler_0.ParentSitesLinks(urlList);
			}
			if (urlList.Count > 0)
			{
				this.iwebCrawler_0.AddLinksToCrawl(urlList);
			}
			int i = 0;
			this.method_27("Loading URLs in crawl queque. Please wait....");
			while (i < 100)
			{
				Thread.Sleep(1);
				Application.DoEvents();
				i++;
			}
			if (this.settings_1_0.String_0 != null)
			{
				string text4 = Regex.Replace(this.settings_1_0.String_0.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array = text4.Split(new char[] { '\r' });
				IEnumerable<string> enumerable = array;
				Func<string, string> func;
				if ((func = WebLeadExtactor.Class1.<>9__124_3) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__124_3 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable2 = enumerable.Select(func);
				Func<string, bool> func2;
				if ((func2 = WebLeadExtactor.Class1.<>9__124_4) == null)
				{
					func2 = (WebLeadExtactor.Class1.<>9__124_4 = (string str) => str.Length > 0);
				}
				List<string> list3 = enumerable2.Where(func2).ToList<string>();
				if (list3.Any<string>())
				{
					this.iwebCrawler_0.FilterURLList(list3);
				}
			}
			@class.filterKeywordsList = null;
			if (this.settings_1_0.String_15 != null)
			{
				string text5 = Regex.Replace(this.settings_1_0.String_15.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array2 = text5.Split(new char[] { '\r' });
				WebLeadExtactor.Class5 class2 = @class;
				IEnumerable<string> enumerable3 = array2;
				Func<string, string> func3;
				if ((func3 = WebLeadExtactor.Class1.<>9__124_5) == null)
				{
					func3 = (WebLeadExtactor.Class1.<>9__124_5 = (string w) => w.Trim());
				}
				IEnumerable<string> enumerable4 = enumerable3.Select(func3);
				Func<string, bool> func4;
				if ((func4 = WebLeadExtactor.Class1.<>9__124_6) == null)
				{
					func4 = (WebLeadExtactor.Class1.<>9__124_6 = (string str) => str.Length > 0);
				}
				class2.filterKeywordsList = enumerable4.Where(func4).ToList<string>();
			}
			if (searchTab == 0)
			{
				base.Invoke(new MethodInvoker(delegate
				{
					if (@class.<>4__this.chkCrawlPageFilters.Checked)
					{
						string text9 = @class.<>4__this.matchCrawlSettings_0.method_0().Trim();
						if (text9 != "")
						{
							string text10 = Regex.Replace(text9.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array6 = text10.Split(new char[] { '\r' });
							List<string> filterKeywordsList = @class.filterKeywordsList;
							IEnumerable<string> enumerable11 = array6;
							Func<string, string> func11;
							if ((func11 = WebLeadExtactor.Class1.<>9__124_7) == null)
							{
								func11 = (WebLeadExtactor.Class1.<>9__124_7 = (string uri) => uri.Trim());
							}
							IEnumerable<string> enumerable12 = enumerable11.Select(func11);
							Func<string, bool> func12;
							if ((func12 = WebLeadExtactor.Class1.<>9__124_8) == null)
							{
								func12 = (WebLeadExtactor.Class1.<>9__124_8 = (string str) => str.Length > 0);
							}
							filterKeywordsList.AddRange(enumerable12.Where(func12).ToList<string>());
						}
					}
				}));
			}
			if (@class.filterKeywordsList != null && @class.filterKeywordsList.Any<string>())
			{
				this.iwebCrawler_0.PageHasKeywords(@class.filterKeywordsList, this.settings_1_0.bool_46, this.settings_1_0.bool_45);
			}
			if (this.settings_1_0.string_30 != null)
			{
				string text6 = Regex.Replace(this.settings_1_0.string_30.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array3 = text6.Split(new char[] { '\r' });
				IEnumerable<string> enumerable5 = array3;
				Func<string, string> func5;
				if ((func5 = WebLeadExtactor.Class1.<>9__124_9) == null)
				{
					func5 = (WebLeadExtactor.Class1.<>9__124_9 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable6 = enumerable5.Select(func5);
				Func<string, bool> func6;
				if ((func6 = WebLeadExtactor.Class1.<>9__124_10) == null)
				{
					func6 = (WebLeadExtactor.Class1.<>9__124_10 = (string str) => str.Length > 0);
				}
				List<string> list4 = enumerable6.Where(func6).ToList<string>();
				this.list_16 = ((!list4.Any<string>()) ? null : list4);
			}
			if (this.settings_1_0.String_2 != null)
			{
				string text7 = Regex.Replace(this.settings_1_0.String_2.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array4 = text7.Split(new char[] { '\r' });
				IEnumerable<string> enumerable7 = array4;
				Func<string, string> func7;
				if ((func7 = WebLeadExtactor.Class1.<>9__124_11) == null)
				{
					func7 = (WebLeadExtactor.Class1.<>9__124_11 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable8 = enumerable7.Select(func7);
				Func<string, bool> func8;
				if ((func8 = WebLeadExtactor.Class1.<>9__124_12) == null)
				{
					func8 = (WebLeadExtactor.Class1.<>9__124_12 = (string str) => str.Length > 0);
				}
				List<string> list5 = enumerable8.Where(func8).ToList<string>();
				if (list5.Any<string>())
				{
					this.iwebCrawler_0.FilterPageURLMustHaveList(list5);
				}
			}
			if (this.settings_1_0.String_12 != null)
			{
				string text8 = Regex.Replace(this.settings_1_0.String_12.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array5 = text8.Split(new char[] { '\r' });
				IEnumerable<string> enumerable9 = array5;
				Func<string, string> func9;
				if ((func9 = WebLeadExtactor.Class1.<>9__124_13) == null)
				{
					func9 = (WebLeadExtactor.Class1.<>9__124_13 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable10 = enumerable9.Select(func9);
				Func<string, bool> func10;
				if ((func10 = WebLeadExtactor.Class1.<>9__124_14) == null)
				{
					func10 = (WebLeadExtactor.Class1.<>9__124_14 = (string str) => str.Length > 0);
				}
				List<string> list6 = enumerable10.Where(func10).ToList<string>();
				if (list6.Any<string>())
				{
					this.iwebCrawler_0.FilterPageURLMustNotHaveList(list6);
				}
			}
			if (!string.IsNullOrEmpty(this.settings_1_0.string_25))
			{
				this.iwebCrawler_0.TopLevelDomainsToCrawl(this.settings_1_0.string_25);
			}
			this.iwebCrawler_0.SetSearchEngineEmailCrawling(isSearchEngineEmailCrawling);
			this.iwebCrawler_0.PageCrawlStartingAsync += WebLeadExtactor.smethod_3;
			this.iwebCrawler_0.PageCrawlCompletedAsync += WebLeadExtactor.smethod_4;
			this.iwebCrawler_0.PageCrawlDisallowedAsync += WebLeadExtactor.smethod_9;
			this.iwebCrawler_0.PageLinksCrawlDisallowedAsync += WebLeadExtactor.smethod_5;
			this.iwebCrawler_0.SearchEnginePageLink += WebLeadExtactor.smethod_6;
			this.iwebCrawler_0.ESearchComplete += WebLeadExtactor.smethod_0;
			this.iwebCrawler_0.Crawl(uri2, null);
			this.iwebCrawler_0.StopCrawler();
			this.method_71(true);
			WebLeadExtactor.webLeadExtactor_0.method_19();
			IWebCrawler webCrawler = this.iwebCrawler_0;
			if (webCrawler != null)
			{
				webCrawler.Dispose();
			}
			base.Invoke(new MethodInvoker(delegate
			{
				this.lblURLQouque.Text = "0";
			}));
		}
		catch (Exception)
		{
		}
	}

	private void DoWorkOnBrowser(List<string> keywordsList, bool isSearchEngineEmailCrawling, IWebCrawler crawler, int searchTab, int lActiveBrowserID)
	{
		try
		{
			WebLeadExtactor.Class6 @class = new WebLeadExtactor.Class6();
			@class.<>4__this = this;
			List<string> list = new List<string> { this.list_0[lActiveBrowserID].method_37() };
			base.Invoke(new MethodInvoker(delegate
			{
				this.iwebCrawler_0.ScanOnlySearchEngine(this.WebEmailOptions.SelectedIndex == 0 && this.chkScanSearchEngineOnly.Checked);
			}));
			XmlConfigurator.Configure();
			if (searchTab == 1 && (this.int_4 == 1 || this.int_4 == 2))
			{
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				foreach (string text in list)
				{
					try
					{
						string text2 = new Uri(text).Host.ToLower();
						list2.Add(text2);
					}
					catch (Exception ex)
					{
						MessageBox.Show("Invalid URL:" + text + " Exception " + ex.Message);
						list3.Add(text);
					}
				}
				if (list2.Count > 0)
				{
					goto IL_01B1;
				}
				IL_016A:
				if (list3.Count <= 0)
				{
					goto IL_0052;
				}
				using (List<string>.Enumerator enumerator2 = list3.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						string text3 = enumerator2.Current;
						list.Remove(text3);
					}
					goto IL_0052;
				}
				IL_01B1:
				this.iwebCrawler_0.ParentSearchDomains(list2);
				goto IL_016A;
			}
			IL_0052:
			WebLeadExtactor.smethod_2(list[list.Count - 1]);
			list.RemoveAt(list.Count - 1);
			if (searchTab == 1 && !string.IsNullOrEmpty(this.settings_1_0.string_25))
			{
				this.iwebCrawler_0.ParentSitesLinks(list);
			}
			if (list.Count > 0)
			{
				this.iwebCrawler_0.AddLinksToCrawl(list);
			}
			int i = 0;
			this.method_27("Loading URLs in crawl queque. Please wait....");
			while (i < 100)
			{
				Thread.Sleep(1);
				Application.DoEvents();
				i++;
			}
			if (this.settings_1_0.String_0 != null)
			{
				string text4 = Regex.Replace(this.settings_1_0.String_0.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array = text4.Split(new char[] { '\r' });
				IEnumerable<string> enumerable = array;
				Func<string, string> func;
				if ((func = WebLeadExtactor.Class1.<>9__125_3) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__125_3 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable2 = enumerable.Select(func);
				Func<string, bool> func2;
				if ((func2 = WebLeadExtactor.Class1.<>9__125_4) == null)
				{
					func2 = (WebLeadExtactor.Class1.<>9__125_4 = (string str) => str.Length > 0);
				}
				List<string> list4 = enumerable2.Where(func2).ToList<string>();
				if (list4.Any<string>())
				{
					this.iwebCrawler_0.FilterURLList(list4);
				}
			}
			@class.filterKeywordsList = null;
			if (this.settings_1_0.String_15 != null)
			{
				string text5 = Regex.Replace(this.settings_1_0.String_15.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array2 = text5.Split(new char[] { '\r' });
				WebLeadExtactor.Class6 class2 = @class;
				IEnumerable<string> enumerable3 = array2;
				Func<string, string> func3;
				if ((func3 = WebLeadExtactor.Class1.<>9__125_5) == null)
				{
					func3 = (WebLeadExtactor.Class1.<>9__125_5 = (string w) => w.Trim());
				}
				IEnumerable<string> enumerable4 = enumerable3.Select(func3);
				Func<string, bool> func4;
				if ((func4 = WebLeadExtactor.Class1.<>9__125_6) == null)
				{
					func4 = (WebLeadExtactor.Class1.<>9__125_6 = (string str) => str.Length > 0);
				}
				class2.filterKeywordsList = enumerable4.Where(func4).ToList<string>();
			}
			if (searchTab == 0)
			{
				base.Invoke(new MethodInvoker(delegate
				{
					if (@class.<>4__this.chkCrawlPageFilters.Checked)
					{
						string text9 = @class.<>4__this.matchCrawlSettings_0.method_0().Trim();
						if (text9 != "")
						{
							string text10 = Regex.Replace(text9.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array6 = text10.Split(new char[] { '\r' });
							List<string> filterKeywordsList = @class.filterKeywordsList;
							IEnumerable<string> enumerable11 = array6;
							Func<string, string> func11;
							if ((func11 = WebLeadExtactor.Class1.<>9__125_7) == null)
							{
								func11 = (WebLeadExtactor.Class1.<>9__125_7 = (string uri) => uri.Trim());
							}
							IEnumerable<string> enumerable12 = enumerable11.Select(func11);
							Func<string, bool> func12;
							if ((func12 = WebLeadExtactor.Class1.<>9__125_8) == null)
							{
								func12 = (WebLeadExtactor.Class1.<>9__125_8 = (string str) => str.Length > 0);
							}
							filterKeywordsList.AddRange(enumerable12.Where(func12).ToList<string>());
						}
					}
				}));
			}
			if (@class.filterKeywordsList != null && @class.filterKeywordsList.Any<string>())
			{
				this.iwebCrawler_0.PageHasKeywords(@class.filterKeywordsList, this.settings_1_0.bool_46, this.settings_1_0.bool_45);
			}
			if (this.settings_1_0.string_30 != null)
			{
				string text6 = Regex.Replace(this.settings_1_0.string_30.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array3 = text6.Split(new char[] { '\r' });
				IEnumerable<string> enumerable5 = array3;
				Func<string, string> func5;
				if ((func5 = WebLeadExtactor.Class1.<>9__125_9) == null)
				{
					func5 = (WebLeadExtactor.Class1.<>9__125_9 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable6 = enumerable5.Select(func5);
				Func<string, bool> func6;
				if ((func6 = WebLeadExtactor.Class1.<>9__125_10) == null)
				{
					func6 = (WebLeadExtactor.Class1.<>9__125_10 = (string str) => str.Length > 0);
				}
				List<string> list5 = enumerable6.Where(func6).ToList<string>();
				this.list_16 = ((!list5.Any<string>()) ? null : list5);
			}
			if (this.settings_1_0.String_2 != null)
			{
				string text7 = Regex.Replace(this.settings_1_0.String_2.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array4 = text7.Split(new char[] { '\r' });
				IEnumerable<string> enumerable7 = array4;
				Func<string, string> func7;
				if ((func7 = WebLeadExtactor.Class1.<>9__125_11) == null)
				{
					func7 = (WebLeadExtactor.Class1.<>9__125_11 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable8 = enumerable7.Select(func7);
				Func<string, bool> func8;
				if ((func8 = WebLeadExtactor.Class1.<>9__125_12) == null)
				{
					func8 = (WebLeadExtactor.Class1.<>9__125_12 = (string str) => str.Length > 0);
				}
				List<string> list6 = enumerable8.Where(func8).ToList<string>();
				if (list6.Any<string>())
				{
					this.iwebCrawler_0.FilterPageURLMustHaveList(list6);
				}
			}
			if (this.settings_1_0.String_12 != null)
			{
				string text8 = Regex.Replace(this.settings_1_0.String_12.ToLower(), "\\t|\\n|\\r", "\r");
				string[] array5 = text8.Split(new char[] { '\r' });
				IEnumerable<string> enumerable9 = array5;
				Func<string, string> func9;
				if ((func9 = WebLeadExtactor.Class1.<>9__125_13) == null)
				{
					func9 = (WebLeadExtactor.Class1.<>9__125_13 = (string uri) => uri.Trim());
				}
				IEnumerable<string> enumerable10 = enumerable9.Select(func9);
				Func<string, bool> func10;
				if ((func10 = WebLeadExtactor.Class1.<>9__125_14) == null)
				{
					func10 = (WebLeadExtactor.Class1.<>9__125_14 = (string str) => str.Length > 0);
				}
				List<string> list7 = enumerable10.Where(func10).ToList<string>();
				if (list7.Any<string>())
				{
					this.iwebCrawler_0.FilterPageURLMustNotHaveList(list7);
				}
			}
			if (!string.IsNullOrEmpty(this.settings_1_0.string_25))
			{
				this.iwebCrawler_0.TopLevelDomainsToCrawl(this.settings_1_0.string_25);
			}
			this.iwebCrawler_0.SetSearchEngineEmailCrawling(isSearchEngineEmailCrawling);
			this.list_0[lActiveBrowserID].method_6();
			this.iwebCrawler_0.PageCrawlStartingAsync += WebLeadExtactor.smethod_3;
			this.iwebCrawler_0.PageCrawlCompletedAsync += WebLeadExtactor.smethod_4;
			this.iwebCrawler_0.PageCrawlDisallowedAsync += WebLeadExtactor.smethod_9;
			this.iwebCrawler_0.PageLinksCrawlDisallowedAsync += WebLeadExtactor.smethod_5;
			this.iwebCrawler_0.SearchEnginePageLink += WebLeadExtactor.smethod_6;
			this.iwebCrawler_0.ESearchComplete += WebLeadExtactor.smethod_0;
			this.iwebCrawler_0.Crawl(new Uri("https://www.dummywebsiteURLNotFound.kkk"), null);
			this.iwebCrawler_0.StopCrawler();
			this.method_71(true);
			WebLeadExtactor.webLeadExtactor_0.method_19();
			IWebCrawler webCrawler = this.iwebCrawler_0;
			if (webCrawler != null)
			{
				webCrawler.Dispose();
			}
			base.Invoke(new MethodInvoker(delegate
			{
				this.lblURLQouque.Text = "0";
			}));
		}
		catch (Exception)
		{
		}
	}

	public void method_17(string url)
	{
		try
		{
			string text = new Uri(url).Host.ToLower();
			this.iwebCrawler_0.AddParentDomain(text);
		}
		catch
		{
		}
	}

	public void method_18(string source, string strURL, long rowNumber)
	{
		if (this.iwebCrawler_0 != null && rowNumber > -1L)
		{
			this.iwebCrawler_0.PassSearchEnginePage(source, strURL, rowNumber);
		}
	}

	private static void smethod_0(object object_11, SearchComplete searchComplete_0)
	{
		WebLeadExtactor.webLeadExtactor_0.method_71(true);
	}

	private void method_19()
	{
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				if (!this.panelProgress.Visible && !this.bool_16)
				{
					this.method_3();
				}
				WebLeadExtactor.bool_8 = true;
				WebLeadExtactor.bool_9 = true;
				if (!this.bool_12)
				{
					this.method_99();
				}
				this.bool_12 = true;
				try
				{
					if (this.method_71(false) && this.thread_1 != null && this.thread_1.ThreadState == global::System.Threading.ThreadState.Running)
					{
						this.method_71(true);
					}
				}
				catch
				{
				}
				this.txtParsingURL.Invoke(new MethodInvoker(delegate
				{
					this.txtParsingURL.Visible = false;
				}));
				WebLeadExtactor.int_1 = 0;
				if (this.streamWriter_1 != null)
				{
					this.streamWriter_1.Close();
					this.streamWriter_1 = null;
				}
				this.method_20(false);
				this.WebEmailOptions.Invoke(new MethodInvoker(delegate
				{
					foreach (object obj in this.WebEmailOptions.Controls)
					{
						Control control = (Control)obj;
						control.Enabled = true;
					}
				}));
				this.panelProgress.Invoke(new MethodInvoker(delegate
				{
					this.panelProgress.Visible = false;
				}));
				base.Invoke(new MethodInvoker(delegate
				{
					this.method_96(true);
				}));
				if (this.iwebCrawler_0 != null)
				{
					try
					{
						this.long_1 = this.iwebCrawler_0.UrlInQueque(true);
						if (this.long_1 != -1L)
						{
							this.long_0 = this.long_1;
							if (this.long_1 >= 100L)
							{
								this.lblURLQouque.Invoke(new MethodInvoker(delegate
								{
									this.lblURLQouque.Text = this.long_1.ToString() ?? "";
								}));
							}
							else
							{
								this.lblURLQouque.Invoke(new MethodInvoker(delegate
								{
									this.lblURLQouque.Text = 0.ToString() ?? "";
								}));
							}
						}
					}
					catch
					{
					}
				}
			}));
		}
		catch (Exception)
		{
		}
	}

	private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			this.settings_1_0.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A17:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void helpToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("Help.chm");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A18:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void exitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			base.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A19:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			About about = new About(WebLeadExtactor.bool_15, "3.1.81");
			about.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A20:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_20(bool bool_24)
	{
		try
		{
			int num = base.ClientSize.Height + 7 - this.MainMenuStrip.Height - this.WebEmailOptions.Height - this.toolStripToolbar.Height - this.panelBottom.Height;
			if (bool_24)
			{
				if (!this.panelProgress.Visible)
				{
					this.panelProgress.Invoke(new MethodInvoker(delegate
					{
						this.panelProgress.Visible = true;
					}));
					this.panelProgress.Invoke(new MethodInvoker(delegate
					{
						this.panelProgress.BringToFront();
					}));
					this.txtParsingURL.Invoke(new MethodInvoker(delegate
					{
						this.txtParsingURL.Visible = true;
					}));
					this.Refresh();
				}
			}
			else if (this.panelProgress.Visible)
			{
				this.panelProgress.Invoke(new MethodInvoker(delegate
				{
					this.panelProgress.Visible = false;
				}));
				this.txtParsingURL.Invoke(new MethodInvoker(delegate
				{
					this.txtParsingURL.Visible = false;
				}));
			}
			this.panelBottom.Refresh();
		}
		catch
		{
		}
	}

	private void method_21()
	{
		try
		{
			int num = 0;
			WebLeadExtactor.bool_9 = true;
			this.method_20(false);
			while (!WebLeadExtactor.bool_8)
			{
				Thread.Sleep(100);
				num += 100;
				if (num > 90000)
				{
					this.labelStopping.Invoke(new MethodInvoker(delegate
					{
						this.labelStopping.Visible = false;
					}));
					this.iwebCrawler_0.CloseDBConnection();
					break;
				}
			}
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = false;
			}));
			this.iwebCrawler_0.CloseDBConnection();
			WebLeadExtactor.webLeadExtactor_0.method_22();
		}
		catch (Exception)
		{
		}
	}

	private void method_22()
	{
		try
		{
			if (!this.bool_12)
			{
				goto IL_00AF;
			}
			IL_000F:
			this.bool_12 = true;
			this.thread_0.Abort();
			this.panelProgress.Invoke(new MethodInvoker(delegate
			{
				this.panelProgress.Hide();
			}));
			WebLeadExtactor.int_1 = 0;
			this.stopwatch_0.Stop();
			this.bool_1 = false;
			using (IEnumerator enumerator = this.WebEmailOptions.Controls.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Control ctl = (Control)enumerator.Current;
					ctl.Invoke(new MethodInvoker(delegate
					{
						ctl.Enabled = true;
					}));
				}
				goto IL_00BA;
			}
			goto IL_00AF;
			IL_00BA:
			goto IL_00BF;
			IL_00AF:
			this.method_99();
			goto IL_000F;
		}
		catch
		{
		}
		IL_00BF:
		try
		{
			this.method_96(true);
		}
		catch
		{
		}
		try
		{
			if (this.streamWriter_1 != null)
			{
				this.streamWriter_1.Close();
				this.streamWriter_1 = null;
			}
		}
		catch (Exception)
		{
		}
	}

	private void stopSearchToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to stop the " + (WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor") + "?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				if (!this.bool_14)
				{
					try
					{
						if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
						{
							this.thread_0.Resume();
						}
					}
					catch
					{
					}
					try
					{
						if (this.btnPause.Text.Contains("Resume"))
						{
							if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
							{
								this.thread_0.Resume();
							}
							this.btnPause.Text = "    Pause";
							this.bool_2 = false;
							this.btnPause.Image = Resources.pause;
							Thread.Sleep(1000);
						}
					}
					catch
					{
					}
					try
					{
						if (this.short_2 == 0)
						{
							this.labelStopping.Invoke(new MethodInvoker(delegate
							{
								this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
								this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
								this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
								this.labelStopping.Visible = true;
								this.labelStopping.BringToFront();
							}));
						}
					}
					catch
					{
					}
					try
					{
						WebLeadExtactor.bool_9 = true;
						this.iwebCrawler_0.StopCrawler();
						new Thread(new ThreadStart(this.method_21))
						{
							IsBackground = true
						}.Start();
						if (!this.panelProgress.Visible)
						{
							this.method_3();
						}
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
						{
							this.thread_0.Resume();
						}
						this.bool_13 = true;
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A21:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void method_23(int browserID, bool bbrowserStop)
	{
		try
		{
			this.bool_16 = true;
			base.Invoke(new MethodInvoker(delegate
			{
				this.method_4(browserID);
			}));
			this.iwebCrawler_0.HardStop();
			this.method_19();
			if (bbrowserStop)
			{
				base.Invoke(new MethodInvoker(delegate
				{
					this.method_4(browserID);
					MessageBox.Show(this, "Please resolve the captcha.");
				}));
			}
		}
		catch
		{
		}
	}

	public void PromptToResolveCaptcha(int browserID, bool bCaptchaAppearedNow = false)
	{
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				WebLeadExtactor.int_21 = ((!bCaptchaAppearedNow) ? (-1) : browserID);
				WebLeadExtactor.bool_17 = bCaptchaAppearedNow;
				this.iwebCrawler_0.SetCaptchaAppreared(bCaptchaAppearedNow);
				if (bCaptchaAppearedNow)
				{
					this.method_4(browserID);
				}
			}));
		}
		catch
		{
		}
	}

	private void method_24()
	{
		try
		{
			this.thread_0.Suspend();
			this.btnPause.Text = "      Resume";
			this.btnStop.Enabled = false;
			this.bool_2 = true;
			this.btnPause.Image = Resources.resume;
			using (IEnumerator enumerator = this.WebEmailOptions.Controls.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Control ctl = (Control)enumerator.Current;
					ctl.Invoke(new MethodInvoker(delegate
					{
						ctl.Enabled = true;
					}));
				}
			}
			this.method_26(true);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A22:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_25()
	{
		try
		{
			this.thread_0.Resume();
			this.btnPause.Text = "    Pause";
			this.bool_2 = false;
			this.btnStop.Enabled = true;
			this.btnPause.Image = Resources.pause;
			foreach (object obj in this.WebEmailOptions.Controls)
			{
				Control control = (Control)obj;
				control.Enabled = false;
			}
			this.method_26(false);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A23:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_26(bool bool_24 = true)
	{
		try
		{
			this.toolStripButtonAbout.Enabled = bool_24;
			this.toolStripButtonSave.Enabled = bool_24;
			this.toolStripButtonActivate.Enabled = bool_24;
			this.toolStripButtonFilter.Enabled = bool_24;
			this.toolStripButtonHelp.Enabled = bool_24;
			this.toolStripButtonQuit.Enabled = bool_24;
			this.loadLastSearchResultsToolStripMenuItem.Enabled = bool_24;
			this.openLogFileToolStripMenuItem.Enabled = bool_24;
			this.showAutosaveDirectoriesLIstToolStripMenuItem.Enabled = bool_24;
			this.toolStripMenuItemErrorFile.Enabled = bool_24;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A24:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnPause_Click(object sender, EventArgs e)
	{
		try
		{
			string text = this.btnPause.Text;
			string text2 = text;
			if (text2 == "      Resume")
			{
				if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
				{
					this.method_25();
				}
			}
			else if (text2 == "    Pause" && (this.thread_0.ThreadState == global::System.Threading.ThreadState.Running || this.thread_0.ThreadState == global::System.Threading.ThreadState.WaitSleepJoin))
			{
				this.method_24();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A25:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private static IWebCrawler smethod_1()
	{
		try
		{
			return new PoliteWebCrawler();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A27:" + ex.StackTrace + "  " + ex.Source);
		}
		return null;
	}

	private static Uri smethod_2(string string_12)
	{
		try
		{
			if (string_12.Length < 1)
			{
				MessageBox.Show("Please enter URL", "Message");
			}
			else
			{
				if (string.IsNullOrWhiteSpace(string_12))
				{
					throw new ApplicationException("Site url to crawl is as a required parameter");
				}
				return new Uri(string_12);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A28:" + ex.StackTrace + "  " + ex.Source);
		}
		return null;
	}

	private void method_27(string string_12)
	{
		try
		{
			this.txtParsingURL.Invoke(new MethodInvoker(delegate
			{
				this.txtParsingURL.Text = string_12;
			}));
		}
		catch (Exception ex)
		{
			MessageBox.Show("A29:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_28(string string_12)
	{
		try
		{
			if (this.method_71(false))
			{
				this.method_27(string_12);
				this.lblURLQouque.Invoke(new MethodInvoker(delegate
				{
					this.long_1 = this.iwebCrawler_0.UrlInQueque(false);
					if (this.long_1 != -1L)
					{
						Control control = this.lblURLQouque;
						long num = (this.long_0 = this.long_1);
						string text;
						if ((text = num.ToString()) == null)
						{
							text = "";
						}
						control.Text = text;
					}
				}));
			}
		}
		catch
		{
		}
	}

	private void method_29()
	{
		if (!this.settings_1_0.bool_20)
		{
			goto IL_0089;
		}
		bool flag = false;
		IL_000E:
		if (!flag)
		{
			try
			{
				new List<string>();
				IEnumerable<KeyValuePair<string, Tuple<int, int>>> enumerable = this.concurrentDictionary_1.Where((KeyValuePair<string, Tuple<int, int>> k) => k.Value.Item1 >= this.settings_1_0.int_16);
				foreach (KeyValuePair<string, Tuple<int, int>> keyValuePair in enumerable)
				{
					Tuple<int, int> tuple;
					this.concurrentDictionary_1.TryGetValue(keyValuePair.Key, out tuple);
					this.iwebCrawler_0.DonotCrawlDomain(keyValuePair.Key);
					Application.DoEvents();
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
			goto IL_0089;
		}
		return;
		IL_0089:
		flag = !this.settings_1_0.bool_21;
		goto IL_000E;
	}

	private static void smethod_3(object object_11, PageCrawlStartingArgs pageCrawlStartingArgs_0)
	{
		try
		{
			WebLeadExtactor.webLeadExtactor_0.method_28(pageCrawlStartingArgs_0.PageToCrawl.Uri.AbsoluteUri);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A30:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public string method_30(string str, int enc)
	{
		string text;
		try
		{
			int num = str.Length;
			char[] array = str.ToCharArray();
			while (--num >= 0)
			{
				array[num] = (char)((int)array[num] ^ enc);
			}
			text = new string(array);
		}
		catch
		{
			text = "";
		}
		return text;
	}

	public string method_31(string HTML, bool bRemoveCSS, bool bRemoveJS)
	{
		try
		{
			string text = "";
			if (!bRemoveCSS || !bRemoveJS)
			{
				if (!bRemoveJS)
				{
					if (bRemoveCSS)
					{
						text = "<(style)\\b[^>]*?>.*?</\\1>";
					}
				}
				else
				{
					text = "<(script)\\b[^>]*?>.*?</\\1>";
				}
			}
			else
			{
				text = "<(script|style)\\b[^>]*?>.*?</\\1>";
			}
			return Regex.Replace(HTML, text, "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		}
		catch (Exception)
		{
		}
		return HTML;
	}

	public string method_32(string htmlString)
	{
		string text2;
		try
		{
			try
			{
				Regex regex = new Regex("<!--(?:[^-]|-(?!->))*-->", RegexOptions.Compiled | RegexOptions.Singleline);
				htmlString = regex.Replace(htmlString, "");
			}
			catch
			{
			}
			string text = "";
			global::HtmlAgilityPack.HtmlDocument htmlDocument = new global::HtmlAgilityPack.HtmlDocument();
			htmlDocument.LoadHtml(htmlString);
			if (this.settings_1_0.bool_3)
			{
				try
				{
					IEnumerable<HtmlNode> enumerable = htmlDocument.DocumentNode.SelectNodes("//a");
					Func<HtmlNode, bool> func;
					if ((func = WebLeadExtactor.Class1.<>9__157_0) == null)
					{
						func = (WebLeadExtactor.Class1.<>9__157_0 = (HtmlNode x) => x.Attributes["href"] != null);
					}
					IEnumerable<HtmlNode> enumerable2 = enumerable.Where(func);
					if (enumerable2 != null)
					{
						foreach (HtmlNode htmlNode in enumerable2)
						{
							text = text + htmlNode.Attributes["href"].Value + "\n";
						}
					}
				}
				catch
				{
				}
			}
			text2 = Regex.Replace(this.method_31(htmlString, this.settings_1_0.bool_2, this.settings_1_0.bool_6), "<(.|\\n)*?>", "\n") + "\n" + text;
		}
		catch
		{
			text2 = htmlString;
		}
		return text2;
	}

	private string method_33(string string_12)
	{
		string text;
		try
		{
			text = Regex.Replace(string_12, "<!--(\\n|.)*-->", "");
		}
		catch
		{
			text = string_12;
		}
		return text;
	}

	private string method_34(string string_12)
	{
		string text;
		try
		{
			text = Regex.Replace(string_12, "<svg(.|\\n)*?/svg>", "");
		}
		catch
		{
			text = string_12;
		}
		return text;
	}

	private short method_35(int int_35, string string_12, string string_13, string string_14, string string_15, bool bool_24 = false)
	{
		short retVal = 1;
		try
		{
			if (!this.bool_14 && this.settings_1_0.bool_20 && !bool_24 && this.method_49(string_15, 0, true))
			{
				return 1;
			}
			int image = int_35;
			int num = image;
			if (num != 1 && num != 3)
			{
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return 1;
				}
			}
			else if (!this.concurrentDictionary_0.TryAdd(Regex.Replace(string_12, "[^0-9]", ""), null))
			{
				return 1;
			}
			this.contactGridView.Invoke(new MethodInvoker(delegate
			{
				this.int_2 = this.contactGridView.RowCount - 1;
				this.contactGridView.Rows.Insert(this.int_2, Array.Empty<object>());
				this.contactGridView[0, this.int_2].Value = this.imageList_0.Images[int_35];
				this.contactGridView[1, this.int_2].Value = string_12;
				this.contactGridView[2, this.int_2].Value = string_14;
				this.contactGridView[3, this.int_2].Value = string_15;
				this.contactGridView[4, this.int_2].Value = int_35;
				retVal = 1;
				if (string_15 != "" && this.method_49(string_15, 1, true))
				{
					retVal = 3;
				}
			}));
		}
		catch (Exception)
		{
			return retVal;
		}
		return retVal;
	}

	private string method_36(string string_12)
	{
		string text;
		try
		{
			int num = 0;
			char[] array = string_12.ToCharArray();
			for (int i = 0; i < string_12.Length - 1; i++)
			{
				if (char.IsLetterOrDigit(array[i]) || array[i] == '+' || array[i] == '(')
				{
					num = i;
					break;
				}
			}
			int num2 = string_12.Length - 1;
			for (int num3 = string_12.Length - 1; num3 >= 0; num3--)
			{
				if (char.IsLetterOrDigit(array[num3]))
				{
					num2 = num3;
					break;
				}
			}
			text = string_12.Substring(num, num2);
		}
		catch
		{
			text = string_12;
		}
		return text;
	}

	private bool method_37(string string_12, bool bool_24, bool bool_25 = false)
	{
		try
		{
			if (!bool_25 && this.settings_1_0.bool_35 && !string_12.StartsWith("0"))
			{
				return false;
			}
			int num = string_12.Count(new Func<char, bool>(char.IsDigit));
			if (bool_25 || !string_12.StartsWith("0"))
			{
				if (bool_25 || string_12.StartsWith("0"))
				{
					if (!bool_25 || string_12.StartsWith("0"))
					{
						if (!bool_25 || !string_12.StartsWith("0"))
						{
							if (!this.bool_5 && this.settings_1_0.bool_32 && !bool_24 && num >= this.settings_1_0.int_3 && num <= this.settings_1_0.int_5)
							{
								return true;
							}
							if (!this.bool_4 && this.settings_1_0.bool_33 && bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_4)
							{
								return true;
							}
							if (this.settings_1_0.bool_32 && !bool_24 && num >= this.settings_1_0.int_3 && num <= this.settings_1_0.int_5 - 1)
							{
								return true;
							}
							if (this.settings_1_0.bool_33 && bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_4 - 1)
							{
								return true;
							}
						}
						else
						{
							if (this.settings_1_0.bool_32 && !bool_24 && num >= this.settings_1_0.int_3 && num <= this.settings_1_0.int_5 + ((!this.settings_1_0.bool_34) ? 0 : 1))
							{
								return true;
							}
							if (this.settings_1_0.bool_33 && bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_4 + ((!this.settings_1_0.bool_34) ? 0 : 1))
							{
								return true;
							}
						}
					}
					else
					{
						if (this.settings_1_0.bool_32 && !bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_5)
						{
							return true;
						}
						if (this.settings_1_0.bool_33 && bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_4)
						{
							return true;
						}
					}
				}
				else
				{
					if (this.settings_1_0.bool_32 && !bool_24 && num <= this.settings_1_0.int_5)
					{
						return true;
					}
					if (this.settings_1_0.bool_33 && bool_24 && num >= this.settings_1_0.int_2 && num <= this.settings_1_0.int_4)
					{
						return true;
					}
				}
			}
			else
			{
				if (this.settings_1_0.bool_32 && !bool_24 && num >= this.settings_1_0.int_3 + 1 && num <= this.settings_1_0.int_5 + ((!this.settings_1_0.bool_34) ? 0 : 1))
				{
					return true;
				}
				if (!this.settings_1_0.bool_33 || !bool_24 || num < this.settings_1_0.int_2 + 1 || num > this.settings_1_0.int_4 + ((!this.settings_1_0.bool_34) ? 0 : 1))
				{
					return false;
				}
				return true;
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	private bool method_38(string string_12)
	{
		try
		{
			if (this.list_11.Count > 0)
			{
				switch (this.int_8)
				{
				case 0:
					if (this.list_11.Any(new Func<string, bool>(string_12.StartsWith)))
					{
						return false;
					}
					break;
				case 1:
					if (this.list_11.Any(new Func<string, bool>(string_12.EndsWith)))
					{
						return false;
					}
					break;
				case 2:
					if (this.list_11.Any(new Func<string, bool>(string_12.Contains)))
					{
						return false;
					}
					break;
				}
			}
			if (this.list_12.Count > 0)
			{
				switch (this.int_8)
				{
				case 0:
					if (this.list_12.Any(new Func<string, bool>(string_12.StartsWith)))
					{
						return true;
					}
					break;
				case 1:
					if (this.list_12.Any(new Func<string, bool>(string_12.EndsWith)))
					{
						return true;
					}
					break;
				case 2:
					if (this.list_12.Any(new Func<string, bool>(string_12.Contains)))
					{
						return true;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private bool method_39(string string_12, ref string string_13, ref bool bool_24)
	{
		try
		{
			string text = Regex.Replace(string_12.Trim(), "[^\\d+]", "");
			if (text.Distinct<char>().Count<char>() < 3)
			{
				return false;
			}
			if (text.Contains('+') && !text.StartsWith("+"))
			{
				return false;
			}
			bool flag = true;
			int num = string_12.Count(new Func<char, bool>(char.IsDigit));
			bool flag2;
			if (!this.settings_1_0.bool_11)
			{
				flag2 = false;
			}
			else
			{
				int num2 = num;
				IEnumerable<string> enumerable = this.list_10;
				Func<string, int> func;
				if ((func = WebLeadExtactor.Class1.<>9__164_0) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__164_0 = (string y) => y.Length);
				}
				flag2 = num2 < enumerable.Min(func) + this.int_6;
			}
			if (flag2)
			{
				return false;
			}
			if (this.list_10.Count > 0)
			{
				if (string_12.StartsWith("+"))
				{
					if (!this.list_10.Any(new Func<string, bool>(string_12.StartsWith)))
					{
						return false;
					}
					Func<char, bool> func2;
					if ((func2 = WebLeadExtactor.Class1.<>9__164_1) == null)
					{
						func2 = (WebLeadExtactor.Class1.<>9__164_1 = (char f) => f == '+');
					}
					if (string_12.Count(func2) > 1)
					{
						return false;
					}
				}
				switch (this.int_8)
				{
				case 0:
					if (!this.list_10.Any(new Func<string, bool>(text.StartsWith)))
					{
						flag = false;
					}
					break;
				case 1:
					if (!this.list_10.Any(new Func<string, bool>(text.EndsWith)))
					{
						flag = false;
					}
					break;
				case 2:
					if (!this.list_10.Any(new Func<string, bool>(text.Contains)))
					{
						flag = false;
					}
					break;
				}
				bool_24 = flag;
				if (flag && this.settings_1_0.bool_33 && this.settings_1_0.bool_32)
				{
					bool flag3 = false;
					if (flag)
					{
						try
						{
							foreach (string text2 in this.list_10)
							{
								switch (this.int_8)
								{
								case 0:
									if (text.StartsWith(text2))
									{
										string_13 = (text = text.Remove(0, text2.Length).Trim());
										flag3 = true;
									}
									break;
								case 1:
									if (this.list_10.Any(new Func<string, bool>(text.EndsWith)))
									{
										string_13 = (text = text.Remove(text.Length - text2.Length - 1, text2.Length).Trim());
										flag3 = true;
									}
									break;
								case 2:
									if (this.list_10.Any(new Func<string, bool>(text.Contains)))
									{
										string_13 = (text = text.Replace(text2, "").Trim());
										flag3 = true;
									}
									break;
								}
								if (flag3)
								{
									break;
								}
							}
							goto IL_01A1;
						}
						catch (Exception)
						{
							return false;
						}
						goto IL_0390;
					}
					IL_01A1:
					return this.method_37(text, this.method_38(string_13), flag3);
				}
			}
			if (flag)
			{
				goto IL_0390;
			}
			IL_0081:
			if (this.list_12.Count <= 0)
			{
				goto IL_049F;
			}
			IL_0092:
			bool flag4;
			if (this.settings_1_0.bool_33)
			{
				flag4 = this.settings_1_0.bool_32;
				goto IL_00A3;
			}
			IL_00A2:
			flag4 = false;
			IL_00A3:
			if (flag4)
			{
				flag = true;
				if (this.list_11.Count > 0)
				{
					switch (this.int_8)
					{
					case 0:
						if (!this.list_11.Any(new Func<string, bool>(text.StartsWith)))
						{
							flag = false;
						}
						break;
					case 1:
						if (!this.list_11.Any(new Func<string, bool>(text.EndsWith)))
						{
							flag = false;
						}
						break;
					case 2:
						if (!this.list_11.Any(new Func<string, bool>(text.Contains)))
						{
							flag = false;
						}
						break;
					}
					if (flag)
					{
						return this.method_37(text, false, false);
					}
				}
				flag = true;
				if (this.list_12.Count > 0)
				{
					switch (this.int_8)
					{
					case 0:
						if (!this.list_12.Any(new Func<string, bool>(text.StartsWith)))
						{
							flag = false;
						}
						break;
					case 1:
						if (!this.list_12.Any(new Func<string, bool>(text.EndsWith)))
						{
							flag = false;
						}
						break;
					case 2:
						if (!this.list_12.Any(new Func<string, bool>(text.Contains)))
						{
							flag = false;
						}
						break;
					}
					if (flag)
					{
						return this.method_37(text, true, false);
					}
				}
			}
			if (!this.settings_1_0.bool_33 && this.settings_1_0.bool_32 && this.list_11.Count > 0)
			{
				switch (this.int_8)
				{
				case 0:
					if (!this.list_11.Any(new Func<string, bool>(text.StartsWith)))
					{
						return false;
					}
					break;
				case 1:
					if (!this.list_11.Any(new Func<string, bool>(text.EndsWith)))
					{
						return false;
					}
					break;
				case 2:
					if (!this.list_11.Any(new Func<string, bool>(text.Contains)))
					{
						return false;
					}
					break;
				}
				return this.method_37(text, false, false);
			}
			if (!this.settings_1_0.bool_33 || this.settings_1_0.bool_32 || this.list_12.Count <= 0)
			{
				goto IL_079B;
			}
			switch (this.int_8)
			{
			case 0:
				if (!this.list_12.Any(new Func<string, bool>(text.StartsWith)))
				{
					return false;
				}
				break;
			case 1:
				if (!this.list_12.Any(new Func<string, bool>(text.EndsWith)))
				{
					return false;
				}
				break;
			case 2:
				if (!this.list_12.Any(new Func<string, bool>(text.Contains)))
				{
					return false;
				}
				break;
			}
			return this.method_37(text, true, false);
			IL_0390:
			try
			{
				bool flag5 = false;
				foreach (string text3 in this.list_10)
				{
					switch (this.int_8)
					{
					case 0:
						if (text.StartsWith(text3))
						{
							string_13 = (text = text.Remove(0, text3.Length).Trim());
							flag5 = true;
						}
						break;
					case 1:
						if (this.list_10.Any(new Func<string, bool>(text.EndsWith)))
						{
							string_13 = (text = text.Remove(text.Length - text3.Length - 1, text3.Length).Trim());
							flag5 = true;
						}
						break;
					case 2:
						if (this.list_10.Any(new Func<string, bool>(text.Contains)))
						{
							string_13 = (text = text.Replace(text3, "").Trim());
							flag5 = true;
						}
						break;
					}
					if (flag5)
					{
						break;
					}
				}
				goto IL_0081;
			}
			catch (Exception)
			{
				return false;
			}
			IL_049F:
			if (this.list_11.Count > 0)
			{
				goto IL_0092;
			}
			goto IL_00A2;
		}
		catch (Exception)
		{
			return false;
		}
		IL_079B:
		return false;
	}

	private string method_40(string string_12)
	{
		try
		{
			string_12 = string_12.Trim();
			int num = 0;
			for (int i = 0; i < string_12.Length; i++)
			{
				if (string_12[i] != ' ')
				{
					if (string_12[i] > '/' && string_12[i] < '9')
					{
						num++;
					}
					if (num >= 8)
					{
						return string_12;
					}
				}
				else
				{
					string_12 = string_12.Remove(i, 1);
					i--;
				}
			}
		}
		catch
		{
		}
		return string_12;
	}

	private bool method_41(string string_12)
	{
		try
		{
			if (string_12.Contains("-") || string_12.Contains("."))
			{
				string_12 = this.method_40(string_12);
				if (this.settings_1_0.list_0.Any((string dateRegx) => Regex.Match(string_12.Trim(), dateRegx).Success))
				{
					foreach (string text in this.settings_1_0.list_0)
					{
						MatchCollection matchCollection = Regex.Matches(string_12, text);
						if (matchCollection.Count > 0)
						{
							string text2 = matchCollection[0].Groups[0].Value.ToLower().Trim();
							string[] array = text2.Split(new char[] { '-' });
							bool flag = false;
							int num = 0;
							if (array.Length == 3)
							{
								array[0] = Regex.Replace(array[0], "[^0-9]", "");
								array[1] = Regex.Replace(array[1], "[^0-9]", "");
								array[2] = Regex.Replace(array[2], "[^0-9]", "");
								if (array[1].Length == 2)
								{
									if (!this.method_91(array[1]) || Convert.ToInt32(array[1]) <= 0 || Convert.ToInt32(array[1]) >= 32)
									{
										return false;
									}
									num = 1;
								}
								int length = array[0].Length;
								int num2 = length;
								if (num2 != 2)
								{
									if (num2 == 4)
									{
										if (this.method_91(array[0]) && Convert.ToInt32(array[0]) > 1970 && Convert.ToInt32(array[0]) < 2028)
										{
											flag = true;
										}
									}
								}
								else if (this.method_91(array[0]) && Convert.ToInt32(array[0]) > 0 && Convert.ToInt32(array[0]) < 32)
								{
									num = 2;
								}
								int length2 = array[2].Length;
								int num3 = length2;
								if (num3 != 2)
								{
									if (num3 == 4)
									{
										if (this.method_91(array[2]) && Convert.ToInt32(array[2]) > 1970 && Convert.ToInt32(array[2]) < 2028)
										{
											flag = true;
										}
									}
								}
								else if (this.method_91(array[2]) && Convert.ToInt32(array[2]) > 0 && Convert.ToInt32(array[2]) < 32)
								{
									num = 2;
								}
								return num == 2 && flag;
							}
							if (array.Length == 2)
							{
								int num4 = Convert.ToInt32(array[0]);
								int num5 = Convert.ToInt32(array[1]);
								if (num4 <= 1870 || num4 >= 2060 || num5 <= 1870 || num5 >= 2060)
								{
									break;
								}
								return true;
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	private bool method_42(string string_12)
	{
		try
		{
			int i = 0;
			while (i < string_12.Length)
			{
				char c = string_12[i];
				if (c < '0')
				{
					goto IL_001B;
				}
				if (c > '9')
				{
					goto IL_001B;
				}
				goto IL_0032;
				IL_002A:
				bool flag;
				if (!flag)
				{
					i++;
					continue;
				}
				return false;
				IL_0032:
				flag = false;
				goto IL_002A;
				IL_001B:
				if (c != ' ' && c != '+' && c != '-' && c != '.' && c != ',' && c != ')')
				{
					flag = c != '(';
					goto IL_002A;
				}
				goto IL_0032;
			}
		}
		catch
		{
		}
		return true;
	}

	private bool method_43(string string_12)
	{
		try
		{
			if (string_12.StartsWith("+") || string_12.StartsWith("00") || string_12.StartsWith("011") || string_12.StartsWith("020") || string_12.StartsWith("010") || string_12.StartsWith("19") || string_12.StartsWith("09") || string_12.StartsWith("05") || string_12.StartsWith("99") || string_12.StartsWith("810"))
			{
				return true;
			}
			if (!this.method_42(string_12))
			{
				return false;
			}
			if (Regex.Matches(string_12, "[-]").Count > this.settings_1_0.int_7 || Regex.Matches(string_12, "[.]").Count > this.settings_1_0.int_9 || Regex.Matches(string_12, "[ ]").Count > this.settings_1_0.int_8 || Regex.Matches(string_12, ",").Count > this.settings_1_0.int_10)
			{
				return false;
			}
			if (!char.IsDigit(string_12[string_12.Length - 1]))
			{
				for (int i = string_12.Length - 1; i > 0; i--)
				{
					if (char.IsDigit(string_12[i]))
					{
						string_12 = string_12.Substring(0, i + 1);
						break;
					}
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private void method_44(string string_12, string string_13, string string_14, bool bool_24 = false)
	{
		try
		{
			if (!this.settings_1_0.bool_20 || !this.method_49(string_14, 0, true))
			{
				try
				{
					string_12 = WebUtility.HtmlDecode(string_12);
					string_12 = string_12.Replace("&#34;", "\"").Replace("&#38;", "&").Replace("&#60;", "<")
						.Replace("&#62;", ">")
						.Replace("%2F", "/")
						.Replace("&quot;", "\"")
						.Replace("&apos;", "'")
						.Replace("&amp;", "&")
						.Replace("&lt;", "<")
						.Replace("&gt;", ">")
						.Replace("&nbsp;", " ");
				}
				catch
				{
				}
				string text = "";
				try
				{
					text = ((this.settings_1_0.bool_2 || this.settings_1_0.bool_6) ? this.method_31(string_12, this.settings_1_0.bool_1, this.settings_1_0.bool_44) : string_12);
					text = this.method_34(text);
					if (this.settings_1_0.bool_1)
					{
						text = this.method_32(text);
					}
				}
				catch
				{
				}
				MatchCollection matchCollection = this.regex_1.Matches(text);
				Match[] array = new Match[matchCollection.Count];
				matchCollection.CopyTo(array, 0);
				List<Match> mc = array.Where((Match o) => o.ToString().Trim().Count(new Func<char, bool>(char.IsDigit)) >= this.int_6).ToList<Match>();
				bool flag = false;
				int num2;
				int i;
				for (i = 0; i < mc.Count; i = num2 + 1)
				{
					flag = false;
					string phone = Regex.Replace(mc[i].Groups[0].Value.ToLower().Trim(), "[^0-9+. ,-]", "");
					int num = phone.Count(new Func<char, bool>(char.IsDigit));
					if (num >= this.int_6)
					{
						if (num <= 15)
						{
							if ((this.list_1 == null || !this.list_1.Any((string w) => mc[i].Groups[0].Value.ToLower().Contains(w.ToLower()))) && Regex.Match(mc[i].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(mc[i].Groups[0].Value)))
							{
								if (this.list_3.Count <= 0 || Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success || this.list_3.Any((string rgx) => Regex.Match(phone, rgx).Success))
								{
									string text2 = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
									if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text2, ref flag))
									{
										if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(1, Regex.Replace(phone.Trim(), "[^0-9+ -]", ""), text2, string_13, string_14, false) == 3)
										{
										}
									}
								}
							}
						}
						else
						{
							MatchCollection matchCollection2 = Regex.Matches(mc[i].Groups[0].Value.ToLower().Trim(), "([+(]?\\d+[)]?)([-/.\\s]?\\d+)+");
							Func<string, bool> <>9__2;
							int j;
							for (j = 0; j < matchCollection2.Count; j = num2 + 1)
							{
								flag = false;
								phone = Regex.Replace(matchCollection2[j].Groups[0].Value.ToLower().Trim(), "[^0-9., +-]", "");
								num = phone.Count(new Func<char, bool>(char.IsDigit));
								if ((this.list_1 == null || !this.list_1.Any((string w) => mc[j].Groups[0].Value.ToLower().Contains(w.ToLower()))) && Regex.Match(matchCollection2[j].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(matchCollection2[j].Groups[0].Value)))
								{
									if (this.list_3.Count > 0 && !Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success)
									{
										IEnumerable<string> enumerable = this.list_3;
										Func<string, bool> func;
										if ((func = <>9__2) == null)
										{
											func = (<>9__2 = (string rgx) => Regex.Match(phone, rgx).Success);
										}
										if (!enumerable.Any(func))
										{
											goto IL_04D9;
										}
									}
									string text3 = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
									if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text3, ref flag))
									{
										if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(1, Regex.Replace(phone.Trim(), "[^0-9+ -]", ""), text3, string_13, string_14, false) == 3)
										{
										}
									}
								}
								IL_04D9:
								num2 = j;
							}
						}
					}
					num2 = i;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_45(string string_12, string string_13, string string_14)
	{
		try
		{
			if (!this.settings_1_0.bool_20 || !this.method_49(string_14, 0, true))
			{
				string text = this.method_32(string_12);
				if (this.list_7.Count > 0)
				{
					for (int k = 0; k < this.list_7.Count; k++)
					{
						text = Regex.Replace(text, this.list_7[k], this.list_8[k]);
					}
				}
				if (this.list_9.Count > 0)
				{
					IEnumerable<string> enumerable = this.list_9;
					string text2 = text;
					Func<string, string, string> func;
					if ((func = WebLeadExtactor.Class1.<>9__170_0) == null)
					{
						func = (WebLeadExtactor.Class1.<>9__170_0 = (string current, string varTxt) => Regex.Replace(current, varTxt, ""));
					}
					text = enumerable.Aggregate(text2, func);
				}
				string_12 = HttpUtility.HtmlDecode(string_12).Replace("&nbsp;", "");
				string text3 = ((this.settings_1_0.bool_2 || this.settings_1_0.bool_6) ? this.method_31(string_12, this.settings_1_0.bool_2, this.settings_1_0.bool_6) : string_12);
				text3 = ((!this.settings_1_0.bool_1) ? this.method_34(text3) : this.method_32(text3));
				MatchCollection matchCollection = this.regex_1.Matches(text3);
				Match[] array = new Match[matchCollection.Count];
				matchCollection.CopyTo(array, 0);
				List<Match> mc = array.Where((Match o) => o.ToString().Trim().Count(new Func<char, bool>(char.IsDigit)) >= this.int_6).ToList<Match>();
				int i2;
				int i;
				for (i = 0; i < mc.Count; i = i2 + 1)
				{
					bool flag = false;
					if (this.method_43(mc[i].Groups[0].Value.ToLower().Trim()))
					{
						string phone = Regex.Replace(mc[i].Groups[0].Value.ToLower().Trim(), "[^0-9+. ,-]", "");
						int num = phone.Count(new Func<char, bool>(char.IsDigit));
						if (num >= this.int_6)
						{
							if (num <= 15)
							{
								if ((this.list_1 == null || !this.list_1.Any((string w) => mc[i].Groups[0].Value.ToLower().Contains(w.ToLower()))) && Regex.Match(mc[i].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(mc[i].Groups[0].Value)))
								{
									if (this.list_3.Count <= 0 || Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success || this.list_3.Any((string rgx) => Regex.Match(phone, rgx).Success))
									{
										string text4 = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
										if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text4, ref flag))
										{
											if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(9, Regex.Replace(phone.Trim(), "[^0-9+-]", ""), text4, string_13, string_14, false) == 3)
											{
											}
										}
									}
								}
							}
							else
							{
								MatchCollection matchCollection2 = Regex.Matches(mc[i].Groups[0].Value.ToLower().Trim(), "([+(]?\\d+[)]?)([-/.\\s]?\\d+)+");
								Func<string, bool> <>9__6;
								for (int j = 0; j < matchCollection2.Count; j++)
								{
									flag = false;
									phone = Regex.Replace(matchCollection2[j].Groups[0].Value.ToLower().Trim(), "[^0-9., +-]", "");
									num = phone.Count(new Func<char, bool>(char.IsDigit));
									if (num < this.int_6 || num > this.int_7)
									{
										if (Regex.Matches(phone, "-").Count == 1)
										{
											goto IL_0747;
										}
										char c;
										if (Regex.Matches(phone, ",").Count != 1)
										{
											if (Regex.Matches(phone, ".").Count != 1)
											{
												if (Regex.Matches(phone, "[ ]").Count != 1)
												{
													goto IL_04C5;
												}
												c = ' ';
											}
											else
											{
												c = ',';
											}
										}
										else
										{
											c = ',';
										}
										IL_055B:
										string[] array2 = phone.Split(new char[] { c });
										using (IEnumerator<string> enumerator = (from splitPhone in array2
											where this.list_1 == null || !this.list_1.Any((string w) => splitPhone.ToLower().Contains(w.ToLower()))
											where Regex.Match(splitPhone, this.string_10).Success
											select splitPhone).GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												string splitPhone = enumerator.Current;
												if (!this.settings_1_0.list_0.Any<string>() || !this.method_41(splitPhone))
												{
													if (this.list_3.Count <= 0 || Regex.Match(splitPhone, "([+(]?\\d{0,2}[)]?)").Success || this.list_3.Any((string rgx) => Regex.Match(splitPhone, rgx).Success))
													{
														if (splitPhone.Count(new Func<char, bool>(char.IsDigit)) <= this.int_7)
														{
															string text5 = Regex.Replace(splitPhone.Trim(), "[^0-9+-]", "");
															if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text5, ref flag))
															{
																if ((this.settings_1_0.bool_11 && (!this.settings_1_0.bool_11 || !flag)) || this.method_35(9, Regex.Replace(splitPhone.Trim(), "[^0-9+-]", ""), text5, string_13, string_14, false) != 3)
																{
																}
															}
														}
													}
												}
											}
											goto IL_04C5;
										}
										IL_0747:
										c = '-';
										goto IL_055B;
									}
									if (Regex.Match(matchCollection2[j].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(matchCollection2[j].Groups[0].Value)))
									{
										if (this.list_3.Count > 0 && !Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success)
										{
											IEnumerable<string> enumerable2 = this.list_3;
											Func<string, bool> func2;
											if ((func2 = <>9__6) == null)
											{
												func2 = (<>9__6 = (string rgx) => Regex.Match(phone, rgx).Success);
											}
											if (!enumerable2.Any(func2))
											{
												goto IL_04C5;
											}
										}
										string text6 = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
										if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text6, ref flag))
										{
											if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(9, Regex.Replace(phone.Trim(), "[^0-9+-]", ""), text6, string_13, string_14, false) == 3)
											{
											}
										}
									}
									IL_04C5:;
								}
							}
						}
					}
					i2 = i;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private string method_46(string string_12)
	{
		try
		{
			string text = string_12.ToLower();
			return new Uri((text.Contains("http://") || text.Contains("https://")) ? text : ("http://" + text)).Host;
		}
		catch
		{
		}
		return "";
	}

	private void method_47(string string_12, string string_13, string string_14, bool bool_24 = false)
	{
		try
		{
			if (!this.settings_1_0.bool_20 || !this.method_49(string_14, 0, true))
			{
				try
				{
					string_12 = WebUtility.HtmlDecode(string_12);
					string_12 = string_12.Replace("&#34;", "\"").Replace("&#38;", "&").Replace("&#60;", "<")
						.Replace("&#62;", ">")
						.Replace("%2F", "/")
						.Replace("&quot;", "\"")
						.Replace("&apos;", "'")
						.Replace("&amp;", "&")
						.Replace("&lt;", "<")
						.Replace("&gt;", ">")
						.Replace("&nbsp;", " ");
				}
				catch
				{
				}
				string text = string_12;
				try
				{
					if (this.settings_1_0.bool_4 || this.settings_1_0.bool_5)
					{
						text = this.method_31(string_12, this.settings_1_0.bool_4, this.settings_1_0.bool_5);
					}
				}
				catch
				{
				}
				MatchCollection mc = this.regex_0.Matches(text);
				int j;
				int i;
				for (i = 0; i < mc.Count; i = j + 1)
				{
					if (this.method_48(mc[i].Groups[0].Value.ToLower()))
					{
						if (this.list_17 != null && this.list_17.Count > 0)
						{
							switch (this.settings_1_0.int_27)
							{
							case 0:
								if (!this.list_17.Any((string filter) => mc[i].Groups[0].Value.ToLower().StartsWith(filter)))
								{
									goto IL_025E;
								}
								break;
							case 1:
								if (!this.list_17.Any((string filter) => mc[i].Groups[0].Value.ToLower().EndsWith(filter)))
								{
									goto IL_025E;
								}
								break;
							case 2:
								if (!this.list_17.Any(new Func<string, bool>(mc[i].Groups[0].Value.ToLower().Contains)))
								{
									goto IL_025E;
								}
								break;
							}
						}
						if (this.list_2 != null && this.list_2.Count > 0)
						{
							switch (this.settings_1_0.int_26)
							{
							case 0:
								if (this.list_2.Any((string filter) => mc[i].Groups[0].Value.ToLower().StartsWith(filter)))
								{
									goto IL_025E;
								}
								break;
							case 1:
								if (this.list_2.Any((string filter) => mc[i].Groups[0].Value.ToLower().EndsWith(filter)))
								{
									goto IL_025E;
								}
								break;
							case 2:
								if (this.list_2.Any(new Func<string, bool>(mc[i].Groups[0].Value.ToLower().Contains)))
								{
									goto IL_025E;
								}
								break;
							}
						}
						if (this.list_18 == null || this.list_18.Count <= 0 || this.list_18.Any(new Func<string, bool>(mc[i].Groups[0].Value.ToLower().Contains)))
						{
							int num = 0;
							if (this.settings_1_0.bool_47)
							{
								string[] array = mc[i].Groups[0].Value.ToLower().Split(new char[] { '@' });
								if (array.Length > 1)
								{
									try
									{
										if (!string.IsNullOrEmpty(string_14) && !new Uri(string_14).Host.ToLower().Trim().Contains(array[1].ToLower().Trim()))
										{
											goto IL_025E;
										}
										goto IL_01D9;
									}
									catch
									{
										goto IL_01D9;
									}
									goto IL_050D;
								}
							}
							IL_01D9:
							if (this.concurrentDictionary_0.ContainsKey(mc[i].Groups[0].Value.ToLower()))
							{
								goto IL_025E;
							}
							if (!this.settings_1_0.bool_10)
							{
								this.method_35(num, mc[i].Groups[0].Value.ToLower(), "", string_13, string_14, bool_24);
								goto IL_025E;
							}
							IL_050D:
							try
							{
								string[] array2 = mc[i].Groups[0].Value.ToLower().Trim().Split(new char[] { '@' });
								if (!this.concurrentDictionary_2.ContainsKey(array2[1]))
								{
									if (!this.concurrentDictionary_3.ContainsKey(array2[1]))
									{
										WebLeadExtactor.Class0 class3 = new WebLeadExtactor.Class0();
										class3.string_0 = mc[i].Groups[0].Value.ToLower();
										class3.string_1 = string_13;
										class3.string_2 = string_14;
										this.concurrentQueue_0.Enqueue(class3);
									}
								}
								else
								{
									this.method_35(num, mc[i].Groups[0].Value.ToLower(), "", string_13, string_14, bool_24);
								}
								goto IL_025E;
							}
							catch
							{
								goto IL_025E;
							}
							break;
						}
					}
					IL_025E:
					j = i;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool method_48(string string_12)
	{
		try
		{
			string[] array = string_12.Split(new char[] { '@' });
			if (array.Length > 1)
			{
				if (this.settings_1_0.int_24 > 0 && array[0].Length > this.settings_1_0.int_24)
				{
					return false;
				}
				if (this.settings_1_0.int_25 > 0 && array[1].Length > this.settings_1_0.int_25)
				{
					return false;
				}
				if (!this.method_112(array[1]))
				{
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private bool method_49(string string_12, int int_35, bool bool_24 = true)
	{
		try
		{
			if (this.bool_14)
			{
				return true;
			}
			string text = this.method_46(string_12);
			if (text != "")
			{
				if (!this.concurrentDictionary_1.TryAdd(text, Tuple.Create<int, int>(int_35, 0)))
				{
					Tuple<int, int> tuple;
					this.concurrentDictionary_1.TryGetValue(text, out tuple);
					if (int_35 > 0)
					{
						this.concurrentDictionary_1[text] = Tuple.Create<int, int>(tuple.Item1 + int_35, (int_35 <= 0) ? tuple.Item2 : 0);
					}
					if (this.iwebCrawler_0 != null && bool_24 && this.settings_1_0.bool_20 && tuple.Item1 + int_35 >= this.settings_1_0.int_16)
					{
						if (!this.radioLinkedSites.Checked && this.iwebCrawler_0.DonotCrawlDomain(text))
						{
							string text2 = "Domain has reached maximum contacts limit ";
							int num = this.settings_1_0.int_16;
							this.method_69(text2 + num.ToString() + " per domain and no further crawling on this domain", text, WebLeadExtactor.Enum0.HAPPYMESSAGE);
						}
						return true;
					}
				}
				else if (bool_24 && this.settings_1_0.bool_21 && this.settings_1_0.bool_20 && int_35 >= this.settings_1_0.int_16)
				{
					if (!this.radioLinkedSites.Checked && this.iwebCrawler_0 != null && this.iwebCrawler_0.DonotCrawlDomain(text))
					{
						string text3 = "Domain has reached maximum contacts limit ";
						int num = this.settings_1_0.int_16;
						this.method_69(text3 + num.ToString() + " per domain and no further crawling on this domain", text, WebLeadExtactor.Enum0.HAPPYMESSAGE);
					}
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool method_50(string string_12)
	{
		try
		{
			string text = this.method_46(string_12);
			if (text != "")
			{
				if (!this.concurrentDictionary_1.TryAdd(text, Tuple.Create<int, int>(0, 1)))
				{
					Tuple<int, int> tuple;
					this.concurrentDictionary_1.TryGetValue(text, out tuple);
					if (tuple != null)
					{
						this.concurrentDictionary_1[text] = Tuple.Create<int, int>(tuple.Item1, tuple.Item2 + 1);
						if (this.settings_1_0.bool_21 && tuple.Item2 + 1 >= this.settings_1_0.int_17)
						{
							if (this.iwebCrawler_0.DonotCrawlDomain(text))
							{
								string text2 = "Software crawled ";
								int num = this.settings_1_0.int_17;
								this.method_69(text2 + num.ToString() + " pages but no contact found and removed from crawl list", text, WebLeadExtactor.Enum0.WARNING);
							}
							return false;
						}
					}
				}
				else if (this.settings_1_0.bool_21 && 1 >= this.settings_1_0.int_17)
				{
					if (this.iwebCrawler_0.DonotCrawlDomain(text))
					{
						string text3 = "Software crawled ";
						int num = this.settings_1_0.int_17;
						this.method_69(text3 + num.ToString() + " pages but no contact found and removed from crawl list", text, WebLeadExtactor.Enum0.WARNING);
					}
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private void method_51(string string_12, string string_13, string string_14)
	{
		try
		{
			WebLeadExtactor.Class25 @class = new WebLeadExtactor.Class25();
			if (!this.settings_1_0.bool_20 || !this.method_49(string_14, 0, true))
			{
				@class.param0 = this.method_32(string_12);
				if (this.list_7.Count > 0)
				{
					for (int k = 0; k < this.list_7.Count; k++)
					{
						@class.param0 = Regex.Replace(@class.param0, this.list_7[k], this.list_8[k]);
					}
				}
				if (this.list_9.Count > 0)
				{
					WebLeadExtactor.Class25 class2 = @class;
					IEnumerable<string> enumerable = this.list_9;
					string param = @class.param0;
					Func<string, string, string> func;
					if ((func = WebLeadExtactor.Class1.<>9__176_0) == null)
					{
						func = (WebLeadExtactor.Class1.<>9__176_0 = (string current, string varTxt) => Regex.Replace(current, varTxt, ""));
					}
					class2.param0 = enumerable.Aggregate(param, func);
				}
				bool flag = false;
				IEnumerable<string> enumerable2 = this.list_4;
				Func<string, MatchCollection> func2;
				if ((func2 = @class.<>9__1) == null)
				{
					func2 = (@class.<>9__1 = (string faxReg) => Regex.Matches(@class.param0, faxReg, RegexOptions.IgnoreCase));
				}
				using (IEnumerator<MatchCollection> enumerator = enumerable2.Select(func2).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						WebLeadExtactor.Class26 class3 = new WebLeadExtactor.Class26();
						class3.mc = enumerator.Current;
						flag = false;
						int num2;
						int i;
						for (i = 0; i < class3.mc.Count; i = num2 + 1)
						{
							flag = false;
							string phone = Regex.Replace(class3.mc[i].Groups[0].Value.ToLower().Trim(), "[^0-9+. ,-]", "");
							if (Regex.Matches(phone, "[-]").Count <= this.settings_1_0.int_7 && Regex.Matches(phone, "[.]").Count <= this.settings_1_0.int_9 && Regex.Matches(phone, "[ ]").Count <= this.settings_1_0.int_8 && Regex.Matches(phone, ",").Count <= this.settings_1_0.int_10)
							{
								int num = phone.Count(new Func<char, bool>(char.IsDigit));
								if (num >= this.int_6)
								{
									if (num <= this.int_7)
									{
										if ((this.list_1 == null || !this.list_1.Any((string w) => class3.mc[i].Groups[0].Value.ToLower().Contains(w.ToLower()))) && Regex.Match(class3.mc[i].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(class3.mc[i].Groups[0].Value)))
										{
											if (this.list_3.Count <= 0 || Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success || this.list_3.Any((string rgx) => Regex.Match(phone, rgx).Success))
											{
												if (phone.Count(new Func<char, bool>(char.IsDigit)) <= this.int_7)
												{
													string text = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
													if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text, ref flag))
													{
														if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(3, Regex.Replace(phone.Trim(), "[^0-9+-]", ""), text, string_13, string_14, false) == 3)
														{
														}
													}
												}
											}
										}
									}
									else
									{
										WebLeadExtactor.Class29 class6 = new WebLeadExtactor.Class29();
										class6.more = Regex.Matches(class3.mc[i].Groups[0].Value.ToLower().Trim(), "([+(]?\\d{0,2}[)]?)([-/.\\s]?\\d+)+");
										Func<string, bool> <>9__7;
										int j;
										for (j = 0; j < class6.more.Count; j = num2 + 1)
										{
											flag = false;
											phone = Regex.Replace(class6.more[j].Groups[0].Value.ToLower().Trim(), "[^0-9., +-]", "");
											num = phone.Count(new Func<char, bool>(char.IsDigit));
											if (num < this.int_6 || num > this.int_7)
											{
												if (Regex.Matches(phone, "-").Count == 1)
												{
													goto IL_0760;
												}
												char c;
												if (Regex.Matches(phone, ",").Count != 1)
												{
													if (Regex.Matches(phone, ".").Count != 1)
													{
														if (Regex.Matches(phone, "[ ]").Count != 1)
														{
															goto IL_04D2;
														}
														c = ' ';
													}
													else
													{
														c = ',';
													}
												}
												else
												{
													c = ',';
												}
												IL_0576:
												string[] array = phone.Split(new char[] { c });
												using (IEnumerator<string> enumerator2 = (from splitPhone in array
													where this.list_1 == null || !this.list_1.Any((string w) => splitPhone.ToLower().Contains(w.ToLower()))
													where Regex.Match(splitPhone, this.string_10).Success
													select splitPhone).GetEnumerator())
												{
													while (enumerator2.MoveNext())
													{
														string splitPhone = enumerator2.Current;
														if (!this.settings_1_0.list_0.Any<string>() || !this.method_41(splitPhone))
														{
															if (this.list_3.Count <= 0 || Regex.Match(splitPhone, "([+(]?\\d{0,2}[)]?)").Success || this.list_3.Any((string rgx) => Regex.Match(splitPhone, rgx).Success))
															{
																if (splitPhone.Count(new Func<char, bool>(char.IsDigit)) <= this.int_7)
																{
																	string text2 = Regex.Replace(splitPhone.Trim(), "[^0-9+-]", "");
																	if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(splitPhone, ref text2, ref flag))
																	{
																		if ((this.settings_1_0.bool_11 && (!this.settings_1_0.bool_11 || !flag)) || this.method_35(3, Regex.Replace(splitPhone.Trim(), "[^0-9+-]", ""), text2, string_13, string_14, false) != 3)
																		{
																		}
																	}
																}
															}
														}
													}
													goto IL_04D2;
												}
												IL_0760:
												c = '-';
												goto IL_0576;
											}
											if ((this.list_1 == null || !this.list_1.Any((string w) => class6.more[j].Groups[0].Value.ToLower().Contains(w.ToLower()))) && Regex.Match(class6.more[j].Groups[0].Value, this.string_10).Success && (!this.settings_1_0.list_0.Any<string>() || !this.method_41(class6.more[j].Groups[0].Value)))
											{
												if (this.list_3.Count > 0 && !Regex.Match(phone, "([+(]?\\d{0,2}[)]?)").Success)
												{
													IEnumerable<string> enumerable3 = this.list_3;
													Func<string, bool> func3;
													if ((func3 = <>9__7) == null)
													{
														func3 = (<>9__7 = (string rgx) => Regex.Match(phone, rgx).Success);
													}
													if (!enumerable3.Any(func3))
													{
														goto IL_04D2;
													}
												}
												if (phone.Count(new Func<char, bool>(char.IsDigit)) <= this.int_7)
												{
													string text3 = Regex.Replace(phone.Trim(), "[^0-9+-]", "");
													if ((this.list_12.Count <= 0 && this.list_11.Count <= 0 && this.list_10.Count <= 0) || this.method_39(phone, ref text3, ref flag))
													{
														if ((!this.settings_1_0.bool_11 || (this.settings_1_0.bool_11 && flag)) && this.method_35(3, Regex.Replace(phone.Trim(), "[^0-9+-]", ""), text3, string_13, string_14, false) == 3)
														{
														}
													}
												}
											}
											IL_04D2:
											num2 = j;
										}
									}
								}
							}
							num2 = i;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_52(string string_12, string string_13)
	{
		try
		{
			this.method_56();
			if (this.bool_19 || !this.method_79(0))
			{
				if (!this.bool_3)
				{
					string title = Regex.Match(string_12, "\\<title\\b[^>]*\\>\\s*(?<Title>[\\s\\S]*?)\\</title\\>", RegexOptions.IgnoreCase).Groups["Title"].Value;
					if (this.list_16 != null && this.list_16.Count > 0)
					{
						if (!this.settings_1_0.bool_49)
						{
							if (!this.settings_1_0.bool_48)
							{
								if (this.list_16.Any((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
								{
									return;
								}
							}
							else if (this.list_16.All((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
							{
								return;
							}
						}
						else if (!this.settings_1_0.bool_48)
						{
							if (this.list_16.Any((string w) => Regex.IsMatch(title, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
							{
								return;
							}
						}
						else if (this.list_16.All((string w) => Regex.IsMatch(title, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
						{
							return;
						}
					}
					if (this.list_13 == null || this.list_13.Count <= 0)
					{
						if (this.list_14 != null && this.list_14.Count > 0 && !this.list_14.Any((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
						{
							return;
						}
					}
					else
					{
						if (!this.list_13.Any((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
						{
							return;
						}
						if (this.list_14 != null && this.list_14.Count > 0 && !this.list_14.Any((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
						{
							return;
						}
					}
					if (this.list_15 != null && this.list_15.Count > 0)
					{
						if (!this.settings_1_0.bool_22)
						{
							if (!this.settings_1_0.bool_25)
							{
								if (!this.list_15.Any((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
								{
									return;
								}
							}
							else if (!this.list_15.All((string w) => Regex.IsMatch(string_12, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
							{
								return;
							}
						}
						else if (!this.settings_1_0.bool_25)
						{
							if (!this.list_15.Any((string w) => Regex.IsMatch(title, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
							{
								return;
							}
						}
						else if (!this.list_15.All((string w) => Regex.IsMatch(title, "\\b" + w + "\\b", RegexOptions.IgnoreCase)))
						{
							return;
						}
					}
					string text = string_13;
					if (string_13.Contains("google.com"))
					{
						Regex regex = new Regex("(?<==).*?(?=&)", RegexOptions.IgnoreCase);
						MatchCollection matchCollection = regex.Matches(string_13);
						for (int i = 0; i < matchCollection.Count; i++)
						{
							try
							{
								if (!(matchCollection[i].Groups[0].Value == string.Empty) && (matchCollection[i].Groups[0].Value.Contains("http") || matchCollection[i].Groups[0].Value.Contains(".")))
								{
									Uri uri = new Uri(matchCollection[i].Groups[0].Value);
									if (uri.IsAbsoluteUri)
									{
										text = matchCollection[i].Groups[0].Value.ToLower();
										break;
									}
								}
							}
							catch (Exception)
							{
							}
						}
					}
					if (string_12 != null)
					{
						if (this.list_19 != null)
						{
							goto IL_04F7;
						}
						bool flag = false;
						IL_0479:
						if (flag)
						{
							try
							{
								IEnumerable<string> enumerable = this.list_19;
								Func<string, bool> <>9__14;
								Func<string, bool> func;
								if ((func = <>9__14) == null)
								{
									goto IL_055E;
								}
								IL_0517:
								using (IEnumerator<string> enumerator = enumerable.Where(func).GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										string text2 = enumerator.Current;
										string_12 = string_12.Replace(text2, ".");
									}
									goto IL_0578;
								}
								goto IL_055E;
								IL_0578:
								goto IL_047E;
								IL_055E:
								func = (<>9__14 = (string symb) => string_12.Contains(symb));
								goto IL_0517;
							}
							catch (Exception)
							{
								goto IL_047E;
							}
							goto IL_0583;
						}
						IL_047E:
						if (this.list_20 != null)
						{
							goto IL_0583;
						}
						bool flag2 = false;
						IL_048A:
						if (flag2)
						{
							try
							{
								IEnumerable<string> enumerable2 = this.list_20;
								Func<string, bool> <>9__15;
								Func<string, bool> func2;
								if ((func2 = <>9__15) == null)
								{
									goto IL_05EA;
								}
								IL_05A3:
								using (IEnumerator<string> enumerator2 = enumerable2.Where(func2).GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										string text3 = enumerator2.Current;
										string_12 = string_12.Replace(text3, "@");
									}
									goto IL_0604;
								}
								goto IL_05EA;
								IL_0604:
								goto IL_048F;
								IL_05EA:
								func2 = (<>9__15 = (string symb) => string_12.Contains(symb));
								goto IL_05A3;
							}
							catch (Exception)
							{
								goto IL_048F;
							}
							goto IL_060F;
						}
						IL_048F:
						if (this.list_7.Count > 0)
						{
							goto IL_060F;
						}
						IL_04A2:
						if (this.list_9.Count > 0)
						{
							try
							{
								string_12 = this.list_9.Aggregate(string_12, (string current, string varTxt) => current.Replace(varTxt, string.Empty));
								goto IL_00CB;
							}
							catch (Exception)
							{
								goto IL_00CB;
							}
							goto IL_04F7;
						}
						goto IL_00CB;
						IL_060F:
						try
						{
							for (int j = 0; j < this.list_7.Count; j++)
							{
								string_12 = string_12.Replace(this.list_7[j], this.list_8[j]);
							}
							goto IL_04A2;
						}
						catch (Exception)
						{
							goto IL_04A2;
						}
						goto IL_0662;
						IL_0583:
						flag2 = this.list_20.Any<string>();
						goto IL_048A;
						IL_04F7:
						flag = this.list_19.Any<string>();
						goto IL_0479;
					}
					IL_00CB:
					if (!this.settings_1_0.bool_8)
					{
						goto IL_0662;
					}
					bool flag3 = true;
					IL_00DC:
					if (flag3)
					{
						this.method_44(string_12, title, text, false);
					}
					if (!WebLeadExtactor.bool_15 && this.settings_1_0.bool_7)
					{
						this.method_47(string_12, title, text, false);
					}
					this.lblFetchedEmails.Invoke(new MethodInvoker(delegate
					{
						this.lblFetchedEmails.Text = (this.contactGridView.RowCount - 1).ToString() ?? "";
					}));
					this.lblDomainCount.Invoke(new MethodInvoker(delegate
					{
						this.lblDomainCount.Text = this.concurrentDictionary_1.Count.ToString() ?? "";
					}));
					return;
					IL_0662:
					flag3 = WebLeadExtactor.bool_15;
					goto IL_00DC;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_53()
	{
		bool flag = true;
		try
		{
			while (this.method_71(false) || flag)
			{
				string text = "";
				string text2 = "";
				if ((flag = this.method_55("", "", ref text, ref text2, false)) && !string.IsNullOrEmpty(text))
				{
					try
					{
						this.method_52(text, text2);
						continue;
					}
					catch
					{
						continue;
					}
					break;
				}
				Thread.Sleep(1);
			}
		}
		catch (Exception)
		{
		}
	}

	public void method_54(string rawContent, string url, ref string rawContentFetch, ref string urlFetch, bool inserPage = true)
	{
		try
		{
			this.method_55(rawContent, url, ref rawContentFetch, ref rawContentFetch, true);
		}
		catch
		{
		}
	}

	private bool method_55(string string_12, string string_13, ref string string_14, ref string string_15, bool bool_24 = true)
	{
		bool flag = false;
		try
		{
			object obj = this.object_4;
			lock (obj)
			{
				if (!bool_24)
				{
					if (!this.list_5.Any<string>())
					{
						string_14 = null;
						string_15 = null;
					}
					else
					{
						string_14 = this.list_5[0];
						this.list_5.RemoveAt(0);
						string_15 = this.list_6[0];
						this.list_6.RemoveAt(0);
						flag = true;
					}
				}
				else
				{
					this.list_5.Add(string_12);
					this.list_6.Add(string_13);
				}
				if (this.list_5.Count <= 50 || !this.bool_10)
				{
					if (this.list_5.Count < 50 && !this.bool_10)
					{
						this.bool_10 = true;
						this.iwebCrawler_0.PauseCrawler(false);
					}
				}
				else
				{
					this.bool_10 = false;
					this.iwebCrawler_0.PauseCrawler(true);
				}
			}
			base.Invoke(new MethodInvoker(delegate
			{
				this.labelFetched.Text = this.list_5.Count.ToString() ?? "";
			}));
		}
		catch (Exception)
		{
		}
		return flag;
	}

	private void method_56()
	{
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				WebLeadExtactor.int_1++;
				this.lblURLParsed.Text = WebLeadExtactor.int_1.ToString() ?? "";
			}));
		}
		catch
		{
		}
	}

	public static void smethod_4(object sender, PageCrawlCompletedArgs e)
	{
		try
		{
			try
			{
				try
				{
					if (WebLeadExtactor.webLeadExtactor_0.settings_1_0.bool_21 && !string.IsNullOrEmpty(e.CrawledPage.Uri.ToString()) && !WebLeadExtactor.webLeadExtactor_0.method_50(e.CrawledPage.Uri.ToString()))
					{
						WebLeadExtactor.webLeadExtactor_0.method_56();
						return;
					}
				}
				catch
				{
				}
				if (e.CrawledPage == null || e.CrawledPage.HttpWebResponse == null || e.CrawledPage.HttpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					if (e.CrawledPage != null)
					{
						WebLeadExtactor.webLeadExtactor_0.method_56();
						WebLeadExtactor.webLeadExtactor_0.method_69((e.CrawledPage.HttpWebResponse == null) ? "ServerNotResponding" : e.CrawledPage.HttpWebResponse.StatusCode.ToString(), e.CrawledPage.Uri.ToString(), WebLeadExtactor.Enum0.ERRORMESSAGE);
					}
					else
					{
						WebLeadExtactor.webLeadExtactor_0.method_56();
						WebLeadExtactor.webLeadExtactor_0.method_69("ServerNotResponding", e.CrawledPage.Uri.ToString(), WebLeadExtactor.Enum0.WARNING);
					}
				}
				else
				{
					string text = "";
					if (WebLeadExtactor.webLeadExtactor_0.settings_1_0.bool_12 && e.CrawledPage.ParsedLinks != null)
					{
						try
						{
							string text2 = "";
							foreach (Uri uri in e.CrawledPage.ParsedLinks)
							{
								try
								{
									if (uri.AbsoluteUri.Contains("whatsapp.com") || uri.AbsoluteUri.Contains("wa.me"))
									{
										text2 = text2 + uri.AbsoluteUri + " ";
									}
								}
								catch
								{
								}
							}
							if (!string.IsNullOrEmpty(text2))
							{
								string value = Regex.Match(e.CrawledPage.Content.Text, "\\<title\\b[^>]*\\>\\s*(?<Title>[\\s\\S]*?)\\</title\\>", RegexOptions.IgnoreCase).Groups["Title"].Value;
								WebLeadExtactor.webLeadExtactor_0.method_45(text2, value, e.CrawledPage.Uri.ToString());
							}
							goto IL_011F;
						}
						catch
						{
							goto IL_011F;
						}
						goto IL_02E8;
					}
					IL_011F:
					WebLeadExtactor.webLeadExtactor_0.method_69(e.CrawledPage.HttpWebResponse.StatusCode.ToString(), e.CrawledPage.Uri.ToString(), WebLeadExtactor.Enum0.NORMALMESSAGE);
					if (!(e.CrawledPage.HttpWebResponse.ContentType == "application/pdf"))
					{
						if (!WebLeadExtactor.webLeadExtactor_0.settings_1_0.bool_13 || !(e.CrawledPage.HttpWebResponse.ContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document"))
						{
							if (WebLeadExtactor.webLeadExtactor_0.settings_1_0.bool_13 && e.CrawledPage.HttpWebResponse.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
							{
								if (e.CrawledPage.Content.Bytes != null)
								{
									goto IL_04AA;
								}
								bool flag = false;
								IL_0416:
								if (!flag)
								{
									goto IL_00D1;
								}
								object obj = WebLeadExtactor.webLeadExtactor_0.object_1;
								lock (obj)
								{
									string text3 = UtilFunctions.ReadExcelFileSAX(e.CrawledPage.Content.Bytes, e.CrawledPage.Uri.ToString(), WebLeadExtactor.webLeadExtactor_0);
									if (!string.IsNullOrEmpty(text3))
									{
										WebLeadExtactor.webLeadExtactor_0.method_55(text3, e.CrawledPage.Uri.ToString(), ref text, ref text, true);
										goto IL_00D1;
									}
									WebLeadExtactor.webLeadExtactor_0.method_56();
									return;
								}
								IL_04AA:
								flag = e.CrawledPage.Content.Bytes.Length < 3145728;
								goto IL_0416;
							}
							if (!string.IsNullOrEmpty(e.CrawledPage.Content.Text))
							{
								WebLeadExtactor.webLeadExtactor_0.method_55(e.CrawledPage.Content.Text, e.CrawledPage.Uri.ToString(), ref text, ref text, true);
								goto IL_00D1;
							}
							WebLeadExtactor.webLeadExtactor_0.method_56();
							return;
						}
						else
						{
							string text4 = UtilFunctions.ReadWordProcessing(e.CrawledPage.Content.Bytes);
							if (!string.IsNullOrEmpty(text4))
							{
								WebLeadExtactor.webLeadExtactor_0.method_55(text4, e.CrawledPage.Uri.ToString(), ref text, ref text, true);
								goto IL_00D1;
							}
							WebLeadExtactor.webLeadExtactor_0.method_56();
							return;
						}
					}
					IL_02E8:
					List<Uri> list = new List<Uri>();
					string text5 = UtilFunctions.ReadPDF(e.CrawledPage.Content.Bytes, ref list);
					if (!string.IsNullOrEmpty(text5))
					{
						if (list.Count > 0)
						{
							WebLeadExtactor.webLeadExtactor_0.iwebCrawler_0.AddWebsitesList(list, e.CrawledPage);
						}
						WebLeadExtactor.webLeadExtactor_0.method_55(text5, e.CrawledPage.Uri.ToString(), ref text, ref text, true);
					}
					else
					{
						WebLeadExtactor.webLeadExtactor_0.method_56();
					}
				}
				IL_00D1:;
			}
			catch
			{
				WebLeadExtactor.webLeadExtactor_0.method_56();
				WebLeadExtactor.webLeadExtactor_0.method_69("ServerNotResponding", e.CrawledPage.Uri.ToString(), WebLeadExtactor.Enum0.WARNING);
			}
		}
		catch
		{
		}
	}

	private static void smethod_5(object object_11, PageLinksCrawlDisallowedArgs pageLinksCrawlDisallowedArgs_0)
	{
	}

	private static void smethod_6(object object_11, SearchEngineLinkArgs searchEngineLinkArgs_0)
	{
		try
		{
			if (searchEngineLinkArgs_0 == null)
			{
				WebLeadExtactor.webLeadExtactor_0.method_27("Wait upto 10 seconds......... Software is loading pages from search engine");
			}
			else
			{
				WebLeadExtactor.webLeadExtactor_0.method_57(searchEngineLinkArgs_0.PageToCrawl.Uri.AbsoluteUri, searchEngineLinkArgs_0.crawledPage, (int)searchEngineLinkArgs_0.dbRowId);
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_57(string string_12, CrawledPage crawledPage_0, int int_35)
	{
		bool flag = false;
		if (!WebLeadExtactor.bool_8)
		{
			goto IL_0130;
		}
		bool flag2 = true;
		IL_0021:
		if (!flag2)
		{
			object obj = WebLeadExtactor.webLeadExtactor_0.object_2;
			lock (obj)
			{
				MethodInvoker <>9__0;
				while (!flag)
				{
					int num = 0;
					while (num < this.settings_1_0.int_11 && !this.method_134())
					{
						if (this.list_0[num].method_15(false, false) && (WebLeadExtactor.int_21 == -1 || num != WebLeadExtactor.int_21))
						{
							this.method_28(string_12);
							Control control = this.txtParsingURL;
							MethodInvoker methodInvoker;
							if ((methodInvoker = <>9__0) == null)
							{
								methodInvoker = (<>9__0 = delegate
								{
									this.txtParsingURL.Text = string_12;
								});
							}
							control.Invoke(methodInvoker);
							crawledPage_0.bBrowserPageLoadingStarted = true;
							this.list_0[num].method_15(true, false);
							this.list_0[num].method_21(string_12, crawledPage_0);
							flag = true;
							break;
						}
						num++;
					}
					Thread.Sleep(100);
				}
				return;
			}
			goto IL_0130;
		}
		crawledPage_0.pageLoadCompleted = true;
		return;
		IL_0130:
		flag2 = WebLeadExtactor.bool_9;
		goto IL_0021;
	}

	private static void smethod_7(object object_11, PagesCrawlHistoryArgs pagesCrawlHistoryArgs_0)
	{
	}

	private static void smethod_8(object object_11, MyBackupLinksOnStopArg myBackupLinksOnStopArg_0)
	{
		try
		{
		}
		catch (Exception)
		{
		}
	}

	private static void smethod_9(object object_11, PageCrawlDisallowedArgs pageCrawlDisallowedArgs_0)
	{
	}

	private void method_58()
	{
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey((!Environment.Is64BitOperatingSystem) ? "SOFTWARE\\\\Microsoft\\\\VisualStudio\\\\10.0\\\\VC\\\\VCRedist\\x86" : "SOFTWARE\\\\Wow6432Node\\\\Microsoft\\\\VisualStudio\\\\10.0\\\\VC\\\\VCRedist\\x86", true);
			if (registryKey != null)
			{
				string text = Convert.ToString(registryKey.GetValue("Installed"));
				if (text != "1")
				{
					CustomMessageWindows customMessageWindows = new CustomMessageWindows();
					customMessageWindows.ShowDialog();
				}
			}
			else
			{
				CustomMessageWindows customMessageWindows2 = new CustomMessageWindows();
				customMessageWindows2.ShowDialog();
			}
		}
		catch (Exception)
		{
		}
	}

	private bool method_59()
	{
		try
		{
			if (AutoSavePath.bool_0)
			{
				return true;
			}
			if (WebLeadExtactor.int_19 != 1)
			{
				AutoSavePath autoSavePath = new AutoSavePath(WebLeadExtactor.int_19, true);
				if (autoSavePath.ShowDialog() != DialogResult.OK)
				{
					AutoSavePath.string_0 = "";
					MessageBox.Show("Without Auto-save directory, software cannot restore extracted data later on your wish, therefore software needs Auto-save directory to the keep backup of the extracted data for later restore.");
					return false;
				}
				if (AutoSavePath.string_0 == "")
				{
					MessageBox.Show("You have not selected Auto-save folder.");
					return false;
				}
			}
			else if (AutoSavePath.smethod_2() <= 1)
			{
				if (AutoSavePath.string_0 == "")
				{
					MessageBox.Show("You have not selected Auto-save folder.");
					return false;
				}
			}
			else
			{
				AutoSavePath autoSavePath2 = new AutoSavePath(WebLeadExtactor.int_19, true);
				if (autoSavePath2.ShowDialog() != DialogResult.OK)
				{
					AutoSavePath.string_0 = "";
					MessageBox.Show("Without Auto-save directory, software cannot restore extracted data later, therefore software needs Auto-save directory to keep the backup of all the extracted data for later restore.");
					return false;
				}
				if (AutoSavePath.string_0 == "")
				{
					MessageBox.Show("Auto-save folder is empty.");
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private void method_60()
	{
		try
		{
			string text = WebLeadExtactor.smethod_19("EmSList.dat");
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				IEnumerable<string> enumerable = array;
				Func<string, bool> func;
				if ((func = WebLeadExtactor.Class1.<>9__192_0) == null)
				{
					goto IL_00C3;
				}
				IL_002A:
				using (IEnumerator<string> enumerator = enumerable.Where(func).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text2 = enumerator.Current;
						string text3 = Regex.Replace(text2, "\\t|\\n|\\r", " ");
						string[] array2 = text3.Split(new char[] { ' ' });
						foreach (string text4 in array2)
						{
							if (text4.Trim().Length > 0)
							{
								this.concurrentDictionary_2.TryAdd(text4.Trim().ToLower(), true);
							}
						}
					}
					goto IL_00DF;
				}
				IL_00C3:
				func = (WebLeadExtactor.Class1.<>9__192_0 = (string s) => s.Trim().Length > 0);
				goto IL_002A;
			}
			IL_00DF:;
		}
		catch
		{
		}
	}

	private void WebLeadExtactor_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				this.comboBoxCountry.Items.Add(" Target All Countries");
				this.comboBoxCountry.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Exception 6:" + ex.StackTrace + "  " + ex.Source);
			}
			this.method_60();
			try
			{
				int x = this.cmbNumProcesses.Location.X;
				Point point = this.chkCrawlDomainFoundOnSearchEngineOnly.Location;
				point.X = x;
				this.chkCrawlDomainFoundOnSearchEngineOnly.Location = point;
				point = this.checkBoxMustMathKeyword.Location;
				point.X = x;
				this.checkBoxMustMathKeyword.Location = point;
				this.radioSamePage.Location = this.chkCrawlDomainFoundOnSearchEngineOnly.Location;
				this.radioSameSite.Location = this.checkBoxMustMathKeyword.Location;
				this.WebEmailOptions.Height = this.WebEmailOptions.ItemSize.Height + this.tableLayoutSearchEngine.Height + this.tabSearchEngineOption.Padding.Top + this.tabSearchEngineOption.Padding.Bottom + 7;
			}
			catch
			{
			}
			try
			{
				string text = this.crawler_0.ReadConfig("ExtractorSettings", "CrawlDepthLevel", "3", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.cmbDigLevel.SelectedItem = text;
				text = this.crawler_0.ReadConfig("ExtractorSettings", "NumberOfThreads", "10", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.cmbNumProcesses.SelectedItem = text;
				text = this.crawler_0.ReadConfig("ExtractorSettings", "ParserThreads", "5", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.cmbParserThreads.SelectedItem = text;
				text = this.crawler_0.ReadConfig("ExtractorSettings", "ExternalLinkDepth", "2", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.cmbExternalLinkDepth.SelectedItem = text;
				text = this.crawler_0.ReadConfig("ExtractorSettings", "AnyDepth", "False", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.chkAnyDepth.Checked = text.Contains("True");
				this.WebEmailOptions.DrawMode = TabDrawMode.OwnerDrawFixed;
				this.WebEmailOptions.DrawItem += this.WebEmailOptions_DrawItem;
				this.contactGridView.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(this.contactGridView, true, null);
				this.listViewOutboxErrorMsg.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(this.listViewOutboxErrorMsg, true, null);
				this.listViewFiles.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(this.listViewFiles, true, null);
				text = this.crawler_0.ReadConfig("ExtractorSettings", "domainCrawlType", "SameSite", 100, WebLeadExtactor.smethod_19("Code.ini"));
				if (!(text == "SameSite"))
				{
					if (!(text == "LinkedSites"))
					{
						if (text == "SamePage")
						{
							this.radioSamePage.Checked = true;
						}
					}
					else
					{
						this.radioLinkedSites.Checked = true;
					}
				}
				else
				{
					this.radioSameSite.Checked = true;
				}
				text = this.crawler_0.ReadConfig("ExtractorSettings", "CrawSEDomains", "0", 100, WebLeadExtactor.smethod_19("code.ini"));
				this.chkCrawlDomainFoundOnSearchEngineOnly.Checked = text == "1";
				text = this.crawler_0.ReadConfig("ExtractorSettings", "MustMathKeyword", "0", 100, WebLeadExtactor.smethod_19("code.ini"));
				this.checkBoxMustMathKeyword.Checked = text == "1";
				text = this.crawler_0.ReadConfig("ExtractorSettings", "CrawlPageFilters", "0", 100, WebLeadExtactor.smethod_19("code.ini"));
				this.chkCrawlPageFilters.Checked = text == "1";
				text = this.crawler_0.ReadConfig("ExtractorSettings", "Keywords", "", 5000, WebLeadExtactor.smethod_19("Code.ini"));
				string text2 = text.Trim();
				if (text2 != "")
				{
					string[] array = text2.Split(new string[] { "!$^&~" }, StringSplitOptions.None);
					text2 = "";
					foreach (string text3 in array)
					{
						if (text3 != "")
						{
							text2 += ((!(text2 == "")) ? (Environment.NewLine + text3) : text3);
						}
					}
				}
				this.matchRegionalSettings_0.method_9(text2);
				text = this.crawler_0.ReadConfig("ExtractorSettings", "IsRegion", "0", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.matchRegionalSettings_0.method_4(text == "1");
				text = this.crawler_0.ReadConfig("ExtractorSettings", "IsCity", "0", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.matchRegionalSettings_0.method_5(text == "1");
				text = this.crawler_0.ReadConfig("ExtractorSettings", "IsProvice", "0", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.matchRegionalSettings_0.method_6(text == "1");
				text = this.crawler_0.ReadConfig("ExtractorSettings", "IsCountry", "0", 100, WebLeadExtactor.smethod_19("Code.ini"));
				this.matchRegionalSettings_0.method_7(text == "1");
				text = this.crawler_0.ReadConfig("ExtractorSettings", "CrawlMachKeywords", "", 5000, WebLeadExtactor.smethod_19("Code.ini"));
				text2 = text.Trim();
				if (text2 != "")
				{
					string[] array3 = text2.Split(new string[] { "!$^&~" }, StringSplitOptions.None);
					text2 = "";
					foreach (string text4 in array3)
					{
						if (text4 != "")
						{
							text2 += ((!(text2 == "")) ? (Environment.NewLine + text4) : text4);
						}
					}
				}
				this.matchCrawlSettings_0.method_1(text2);
			}
			catch (Exception ex2)
			{
				MessageBox.Show("L1:" + ex2.StackTrace + "  " + ex2.Source);
			}
			int num = 0;
			try
			{
				base.WindowState = FormWindowState.Maximized;
				this.panelBrowserContainer.Visible = true;
				this.panelBrowserContainer.Visible = false;
				this.panelGridContainer.Visible = true;
				this.method_20(false);
				base.KeyPreview = true;
				base.KeyDown += this.WebLeadExtactor_KeyDown;
				if (!this.backgroundWorker_1.IsBusy)
				{
					this.backgroundWorker_1.RunWorkerAsync();
				}
				string text5 = this.crawler_0.ReadConfig("ApplicationSettings", "ProperClose", "1", 10, WebLeadExtactor.smethod_19("Code.ini"));
				num = ((!this.method_91(text5)) ? 1 : Convert.ToInt32(text5));
				this.crawler_0.WriteConfig("ApplicationSettings", "ProperClose", "0", WebLeadExtactor.smethod_19("Code.ini"));
				text5 = this.crawler_0.ReadConfig("ApplicationSettings", "ShowErrorOnly", "False", 10, WebLeadExtactor.smethod_19("Code.ini"));
				this.chkShowErrorOnly.Checked = text5.Contains("True");
				text5 = this.crawler_0.ReadConfig("ApplicationSettings", "ffDem", "0", 10, WebLeadExtactor.smethod_19("Code.ini"));
				if (this.method_91(text5))
				{
					Convert.ToInt32(text5);
				}
			}
			catch (Exception ex3)
			{
				MessageBox.Show("L2:" + ex3.StackTrace + "  " + ex3.Source);
			}
			try
			{
				AutoSavePath.smethod_1(WebLeadExtactor.int_19);
				if (AutoSavePath.string_0 == "")
				{
					this.method_59();
				}
				string text6 = this.method_74();
				if (text6.Contains("!!!^^^"))
				{
					GClass1 gclass = new GClass1();
					text6 = gclass.method_0();
				}
				this.int_32 = this.crawler_0.Initialize(this.int_3, text6);
				this.int_25 = this.crawler_0.VerWXYZ;
				this.string_1 = this.crawler_0.xAllDone;
				this.bool_22 = true;
			}
			catch (Exception ex4)
			{
				MessageBox.Show("L2:" + ex4.StackTrace + "  " + ex4.Source);
			}
			try
			{
				string text7 = this.crawler_0.ReadConfig("FontsForm", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
				if (text7 != "")
				{
					string text8 = this.crawler_0.ReadConfig("FontsForm", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
					string text9 = this.crawler_0.ReadConfig("FontsForm", "FontStyle", "Normal", 100, WebLeadExtactor.smethod_19("settings.ini"));
					if (!text9.Contains("Regular"))
					{
						if (!text9.Contains("Italic"))
						{
							if (!text9.Contains("Bold"))
							{
								if (text9.Contains("Bold") && text9.Contains("Italic"))
								{
								}
							}
						}
					}
					WebLeadExtactor.smethod_24(base.Controls, text7, float.Parse(text8, CultureInfo.InvariantCulture.NumberFormat));
					this.method_123(text7, float.Parse(text8, CultureInfo.InvariantCulture.NumberFormat));
				}
				this.method_122(base.Controls);
				this.WebLeadExtactor_Resize(null, null);
				this.txtKeyWordBox.Font = new Font(this.txtKeyWordBox.Font.Name, 13f, FontStyle.Italic);
			}
			catch
			{
			}
			try
			{
				this.method_61();
			}
			catch
			{
			}
			try
			{
				this.method_2(true);
				if (this.int_32 == this.int_33)
				{
					this.method_116(true, false, "");
					if (!this.settings_1_0.bool_31 || !this.settings_1_0.bool_26)
					{
						if (num == 0 && MessageBox.Show("Last time software was not closed properly. Would you like to recover last search results?", "Last Search Issue", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
						{
							this.loadLastSearchResultsToolStripMenuItem_Click(null, null);
						}
					}
					else
					{
						this.loadLastSearchResultsToolStripMenuItem_Click(null, null);
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception ex5)
		{
			MessageBox.Show("A31:" + ex5.StackTrace + "  " + ex5.Source);
		}
	}

	private bool method_61()
	{
		try
		{
			using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32).OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full\\"))
			{
				if (registryKey == null || registryKey.GetValue("Release") == null)
				{
					MessageBox.Show(this, "Please install .NET Framework 4.6 or later version otherwise software will not work properly.", ".NET framework 4.6 or above required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
				int num = (int)registryKey.GetValue("Release");
				if (num < 393295)
				{
					MessageBox.Show(this, "Please install .NET Framework 4.6 or later version otherwise software will not work properly.", ".NET framework 4.6 or above required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void WebLeadExtactor_Resize(object sender, EventArgs e)
	{
		try
		{
			this.method_64();
			this.WebEmailOptions.PerformLayout();
			this.toolStripToolbar.PerformLayout();
			this.panelGrid.PerformLayout();
			this.panelGridContainer.PerformLayout();
			this.panelBrowserContainer.PerformLayout();
			this.panelInformation.PerformLayout();
			this.panelBottom.PerformLayout();
			this.method_63();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Size:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void WebLeadExtactor_Paint(object sender, PaintEventArgs e)
	{
		try
		{
			base.OnPaintBackground(e);
		}
		catch
		{
		}
	}

	private void listBoxKeywords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (!e.Control || e.KeyCode != Keys.C)
			{
				if (e.KeyData == Keys.Delete)
				{
					for (int i = ((ListView)sender).SelectedItems.Count - 1; i >= 0; i--)
					{
						ListViewItem listViewItem = ((ListView)sender).SelectedItems[i];
						((ListView)sender).Items.Remove(listViewItem);
					}
				}
			}
			else
			{
				ListView.SelectedListViewItemCollection selectedItems = ((ListView)sender).SelectedItems;
				IEnumerable<ListViewItem> enumerable = selectedItems.Cast<ListViewItem>();
				string text = "";
				Func<string, ListViewItem, string> func;
				if ((func = WebLeadExtactor.Class1.<>9__197_0) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__197_0 = (string current, ListViewItem item) => current + item.SubItems[0].Text);
				}
				string text2 = enumerable.Aggregate(text, func);
				Clipboard.SetText(text2);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A32:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnClearKeywordList_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure to clear the keywords list?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				for (int i = this.listBoxKeywords.Items.Count - 1; i >= 0; i--)
				{
					ListViewItem listViewItem = this.listBoxKeywords.Items[i];
					this.listBoxKeywords.Items.Remove(listViewItem);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A32:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_62()
	{
		try
		{
			int num = (this.listBoxKeywords.ClientSize.Width - 160) / 6;
			for (int i = 0; i < this.listBoxKeywords.Columns.Count; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						this.listBoxKeywords.Columns[i].Width = num;
					}
					else
					{
						this.listBoxKeywords.Columns[i].Width = num;
					}
				}
				else
				{
					this.listBoxKeywords.Columns[i].Width = num + 140;
				}
			}
		}
		catch
		{
		}
	}

	private void method_63()
	{
		try
		{
			this.method_62();
			this.tableLayoutPanelMain.Width = base.ClientRectangle.Width;
			this.tableLayoutPanelMain.Height = base.ClientRectangle.Height - this.MainMenuStrip.Height - this.panelBottom.Height;
			Point point = this.tableLayoutPanelMain.Location;
			this.panelBrowserContainer.Width = base.ClientRectangle.Width;
			this.panelBrowserContainer.Height = base.ClientRectangle.Height - this.MainMenuStrip.Height - this.panelToolBarOnBrowser.Height - this.panelOptionsBrowser.Height - this.panelBottom.Height;
			this.panelBrowserContainer.Location = this.tableLayoutPanelMain.Location;
			point.X = this.tableLayoutPanelMain.Location.X;
			point.Y = this.panelBrowserContainer.Location.Y + this.toolStripToolbar.Height + this.panelOpenOptions.Height + 4;
			this.panelBrowserContainer.Location = point;
			point = this.MainMenuStrip.Location;
			point.X = 0;
			point.Y = this.MainMenuStrip.Location.Y + this.MainMenuStrip.Height;
			this.panelToolBarOnBrowser.Location = point;
			this.panelToolBarOnBrowser.Width = this.panelToolbar.Width;
			this.panelToolBarOnBrowser.Height = this.panelToolbar.Height;
			point = this.panelToolBarOnBrowser.Location;
			point.X = 0;
			point.Y = this.panelToolBarOnBrowser.Location.Y + this.panelToolBarOnBrowser.Height;
			this.panelOptionsBrowser.Location = point;
			this.panelOptionsBrowser.Width = this.panelOpenOptions.Width;
			this.panelOptionsBrowser.Height = this.panelOpenOptions.Height;
			point.X = 0;
			point.Y = this.MainMenuStrip.Height + 1;
			this.tableLayoutPanelMain.Location = point;
			if (!this.bool_23)
			{
				int num = 12;
				using (Graphics graphics = base.CreateGraphics())
				{
					SizeF sizeF = graphics.MeasureString("S", this.WebEmailOptions.Font);
					num = (int)sizeF.Width;
					int num2 = (int)sizeF.Height;
				}
				this.tableLayoutSearchEngine.Height = this.tabSearchEngineOption.Height;
				this.tableLayoutPanelWebsitesList.Width = this.tabWebSitesOptions.Width;
				int num3 = this.comboBoxCountry.Location.X;
				Point point2 = this.labelCountry.Location;
				point2.X = num3 - this.labelCountry.Width;
				this.labelCountry.Location = point2;
				point2 = this.lblDepthLevel.Location;
				point2.X = num3 - this.lblDepthLevel.Width;
				this.lblDepthLevel.Location = point2;
				point2 = this.lblProcesses.Location;
				point2.X = num3 - this.lblProcesses.Width;
				this.lblProcesses.Location = point2;
				point2 = this.labelLinkedDepth.Location;
				point2.X = num3 - this.labelLinkedDepth.Width;
				this.labelLinkedDepth.Location = point2;
				point2 = this.chkCrawlDomainFoundOnSearchEngineOnly.Location;
				point2.X = num3;
				point2.Y = this.cmbParserThreads.Location.Y + this.cmbParserThreads.Height + 7;
				this.radioSameSite.Location = (this.chkCrawlDomainFoundOnSearchEngineOnly.Location = point2);
				num3 = this.comboBoxCountry.Location.X;
				point2 = this.chkScanSearchEngineOnly.Location;
				point2.X = num3 + this.cmbDigLevel.Width + 8;
				this.chkAnyDepth.Location = point2;
				int num4 = this.panelOpenOptions.Height / 2;
				point2 = this.lblDepthLevel.Location;
				point2.X = 2;
				point2.Y = num4 - this.lblDepthLevel.Height / 2;
				this.lblDepthLevel.Location = point2;
				point2 = this.cmbDigLevel.Location;
				point2.X = this.lblDepthLevel.Location.X + this.lblDepthLevel.Width;
				point2.Y = num4 - this.cmbDigLevel.Height / 2;
				this.cmbDigLevel.Location = point2;
				point2 = this.labelLinkedDepth.Location;
				point2.X = this.cmbDigLevel.Location.X + this.cmbDigLevel.Width + 2;
				point2.Y = num4 - this.labelLinkedDepth.Height / 2;
				this.labelLinkedDepth.Location = point2;
				point2 = this.cmbExternalLinkDepth.Location;
				point2.X = this.labelLinkedDepth.Location.X + this.labelLinkedDepth.Width;
				point2.Y = num4 - this.cmbExternalLinkDepth.Height / 2;
				this.cmbExternalLinkDepth.Location = point2;
				point2 = this.lblProcesses.Location;
				point2.X = this.cmbExternalLinkDepth.Location.X + this.cmbExternalLinkDepth.Width + 2;
				point2.Y = num4 - this.lblProcesses.Height / 2;
				this.lblProcesses.Location = point2;
				point2 = this.cmbNumProcesses.Location;
				point2.X = this.lblProcesses.Location.X + this.lblProcesses.Width;
				point2.Y = num4 - this.cmbNumProcesses.Height / 2;
				this.cmbNumProcesses.Location = point2;
				point2 = this.lblParser.Location;
				point2.X = this.cmbNumProcesses.Location.X + this.cmbNumProcesses.Width + 2;
				point2.Y = num4 - this.lblParser.Height / 2;
				this.lblParser.Location = point2;
				point2 = this.cmbParserThreads.Location;
				point2.X = this.lblParser.Location.X + this.lblParser.Width;
				point2.Y = num4 - this.cmbParserThreads.Height / 2;
				this.cmbParserThreads.Location = point2;
				this.panelOpenOptions.Visible = true;
				this.panelToolbar.BorderStyle = BorderStyle.FixedSingle;
				this.panelToolBarOnBrowser.BorderStyle = BorderStyle.FixedSingle;
				switch (this.WebEmailOptions.SelectedIndex)
				{
				case 0:
				{
					point2 = this.chkCrawlDomainFoundOnSearchEngineOnly.Location;
					point2.X = this.cmbParserThreads.Location.X + this.cmbParserThreads.Width + 10;
					point2.Y = num4 - this.chkCrawlDomainFoundOnSearchEngineOnly.Height / 2;
					this.chkCrawlDomainFoundOnSearchEngineOnly.Location = point2;
					point2 = this.checkBoxMustMathKeyword.Location;
					point2.X = this.chkCrawlDomainFoundOnSearchEngineOnly.Location.X + this.chkCrawlDomainFoundOnSearchEngineOnly.Width + 2;
					point2.Y = num4 - this.checkBoxMustMathKeyword.Height / 2;
					this.checkBoxMustMathKeyword.Location = point2;
					point2 = this.chkCrawlPageFilters.Location;
					point2.X = this.checkBoxMustMathKeyword.Location.X + this.checkBoxMustMathKeyword.Width + 2;
					point2.Y = num4 - this.chkCrawlPageFilters.Height / 2;
					this.chkCrawlPageFilters.Location = point2;
					this.panelOptionsLocation.Height = this.comboBoxCountry.Height + 8;
					this.panelOpenOptions.Height = this.cmbDigLevel.Height + 10;
					num4 = this.panelOptionsLocation.Height / 2;
					point2 = this.labelCountry.Location;
					point2.X = 0;
					point2.Y = num4 - this.labelCountry.Height / 2 + 1;
					this.labelCountry.Location = point2;
					point2 = this.comboBoxCountry.Location;
					point2.X = this.labelCountry.Location.X + this.labelCountry.Width;
					point2.Y = num4 - this.comboBoxCountry.Height / 2 + 1;
					this.comboBoxCountry.Location = point2;
					point2 = this.chkScanSearchEngineOnly.Location;
					point2.X = this.comboBoxCountry.Location.X + this.comboBoxCountry.Width + 18;
					point2.Y = num4 - this.chkScanSearchEngineOnly.Height / 2 + 1;
					this.chkScanSearchEngineOnly.Location = point2;
					this.chkCrawlDomainFoundOnSearchEngineOnly.Visible = true;
					this.chkAnyDepth.Visible = false;
					this.cmbDigLevel.Enabled = true;
					this.cmbExternalLinkDepth.Enabled = !this.chkCrawlDomainFoundOnSearchEngineOnly.Checked;
					Control control = this.radioSameSite;
					Control control2 = this.radioLinkedSites;
					this.radioSamePage.Visible = false;
					control2.Visible = false;
					control.Visible = false;
					Control control3 = this.comboBoxCountry;
					this.labelCountry.Visible = true;
					control3.Visible = true;
					Control control4 = this.chkScanSearchEngineOnly;
					Control control5 = this.chkCrawlDomainFoundOnSearchEngineOnly;
					Control control6 = this.checkBoxMustMathKeyword;
					this.chkCrawlPageFilters.Visible = true;
					control6.Visible = true;
					control5.Visible = true;
					control4.Visible = true;
					break;
				}
				case 1:
				{
					point2 = this.radioSameSite.Location;
					point2.X = this.cmbParserThreads.Location.X + this.cmbParserThreads.Width + 10;
					point2.Y = num4 - this.radioSameSite.Height / 2;
					this.radioSameSite.Location = point2;
					point2 = this.radioLinkedSites.Location;
					point2.X = this.radioSameSite.Location.X + this.radioSameSite.Width + 2;
					point2.Y = num4 - this.radioLinkedSites.Height / 2;
					this.radioLinkedSites.Location = point2;
					point2 = this.radioSamePage.Location;
					point2.X = this.radioLinkedSites.Location.X + this.radioLinkedSites.Width + 2;
					point2.Y = num4 - this.radioSamePage.Height / 2;
					this.radioSamePage.Location = point2;
					point2 = this.chkAnyDepth.Location;
					point2.X = 0;
					point2.Y = num4 - this.chkAnyDepth.Height / 2 + 1;
					this.chkAnyDepth.Location = point2;
					this.chkAnyDepth.Visible = true;
					this.cmbExternalLinkDepth.Enabled = this.radioLinkedSites.Checked;
					this.chkAnyDepth.Visible = !this.radioSamePage.Checked;
					this.cmbDigLevel.Enabled = !this.chkAnyDepth.Checked;
					Control control7 = this.radioSameSite;
					Control control8 = this.radioLinkedSites;
					this.radioSamePage.Visible = true;
					control8.Visible = true;
					control7.Visible = true;
					Control control9 = this.chkScanSearchEngineOnly;
					Control control10 = this.chkCrawlDomainFoundOnSearchEngineOnly;
					Control control11 = this.checkBoxMustMathKeyword;
					Control control12 = this.comboBoxCountry;
					Control control13 = this.labelCountry;
					this.chkCrawlPageFilters.Visible = false;
					control13.Visible = false;
					control12.Visible = false;
					control11.Visible = false;
					control10.Visible = false;
					control9.Visible = false;
					break;
				}
				case 2:
				{
					this.panelToolbar.BorderStyle = BorderStyle.None;
					this.panelOpenOptions.Visible = false;
					Point point3 = this.radioButtonOnlyURL.Location;
					point3.X = this.btnClearFilesList.Location.X + 3;
					this.radioButtonOnlyURL.Location = point3;
					point3 = this.radioFetchOnlyEmails.Location;
					point3.X = this.btnClearFilesList.Location.X + 3;
					this.radioFetchOnlyEmails.Location = point3;
					break;
				}
				}
				int num5 = 12;
				using (Graphics graphics2 = base.CreateGraphics())
				{
					num5 = (int)graphics2.MeasureString("S", this.lblSalesNavigator.Font).Width;
				}
				int num6 = this.pictureBox1.Height;
				if (Resources.DXR.Height > num6)
				{
					num6 = Resources.DXR.Height;
					this.pictureBox1.Height = num6;
					this.pictureBox1.Width = Resources.DXR.Width;
				}
				if (num6 < this.lblParsing.Height)
				{
					num6 = this.lblParsing.Height;
				}
				if (num6 < this.btnStop.Height)
				{
					num6 = this.btnStop.Height;
				}
				this.btnStop.Width = (this.btnPause.Width = num * 8);
				this.panelProgress.Width = this.pictureBox1.Width + this.lblParsing.Width + this.btnStop.Width + this.btnPause.Width;
				this.panelProgress.Height = num6;
				point = this.pictureBox1.Location;
				point.Y = this.panelProgress.Height / 2 - this.pictureBox1.Height / 2;
				point.X = 0;
				this.pictureBox1.Location = point;
				point = this.lblParsing.Location;
				point.Y = (this.panelProgress.Height - this.lblParsing.Height) / 2;
				point.X = this.pictureBox1.Width;
				this.lblParsing.Location = point;
				this.btnPause.Height = (this.btnStop.Height = this.panelProgress.Height);
				point = this.btnStop.Location;
				point.Y = -1;
				point.X = this.lblParsing.Location.X + this.lblParsing.Width;
				this.btnStop.Location = point;
				point = this.btnPause.Location;
				point.Y = -1;
				point.X = this.btnStop.Location.X + this.btnStop.Width;
				this.btnPause.Location = point;
				int num7 = 12;
				int num8 = 12;
				using (Graphics graphics3 = base.CreateGraphics())
				{
					SizeF sizeF2 = graphics3.MeasureString("S", this.labelStopping.Font);
					num7 = (int)sizeF2.Width;
					num8 = (int)sizeF2.Height;
				}
				this.labelStopping.Width = num7 * this.labelStopping.Text.Length / 2;
				this.labelStopping.Height = num8 * 2 + 4;
				this.panelInformation.Height = (this.panelGrid.Height = this.panelGrid.Parent.Height);
				this.panelGrid.Parent.Width = base.ClientRectangle.Width;
				this.panelInformation.Width = num5 * 25;
				this.panelGrid.Width = this.panelGrid.Parent.Width - this.panelInformation.Width;
				point = this.panelInformation.Location;
				point.Y = this.panelGrid.Location.Y;
				point.X = this.panelGrid.Width - 1;
				this.panelInformation.Location = point;
				this.panelStatistics.Height = this.btnVideoHowToUSe.Height;
				this.panelStatistics.Width = this.panelInformation.Width;
				this.panelStatistics.Width = this.panelInformation.Width - this.btnLogFullWindow.Width;
				point = this.panelStatistics.Location;
				point.Y = -1;
				point.X = -1;
				this.panelStatistics.Location = point;
				point = this.lblStatistics.Location;
				point.Y = this.panelStatistics.Height / 2 - this.lblStatistics.Height / 2 - 2;
				this.lblStatistics.Location = point;
				point = this.btnVideoHowToUSe.Location;
				point.Y = this.panelStatistics.Height / 2 - this.btnVideoHowToUSe.Height / 2 - 2;
				point.X = this.panelStatistics.Location.X + this.panelStatistics.Width - this.btnVideoHowToUSe.Width;
				this.btnVideoHowToUSe.Location = point;
				point = this.lblDomainCount.Location;
				point.Y = this.panelStatistics.Height + 5;
				point.X = this.panelStatistics.Width - this.panelStatistics.Width / 3;
				this.lblDomainCount.Location = point;
				point = this.lblStatsDomainCount.Location;
				point.Y = this.lblDomainCount.Location.Y;
				point.X = this.lblDomainCount.Location.X - this.lblStatsDomainCount.Width;
				this.lblStatsDomainCount.Location = point;
				point = this.lblFetchedEmails.Location;
				point.Y = this.lblDomainCount.Location.Y + this.lblDomainCount.Height + 8;
				point.X = this.lblDomainCount.Location.X;
				this.lblFetchedEmails.Location = point;
				point = this.lblStatsFetchCount.Location;
				point.Y = this.lblFetchedEmails.Location.Y;
				point.X = this.lblFetchedEmails.Location.X - this.lblStatsFetchCount.Width;
				this.lblStatsFetchCount.Location = point;
				point = this.lblURLParsed.Location;
				point.Y = this.lblFetchedEmails.Location.Y + this.lblFetchedEmails.Height + 8;
				point.X = this.lblFetchedEmails.Location.X;
				this.lblURLParsed.Location = point;
				point = this.lblStatsPagesParsed.Location;
				point.Y = this.lblURLParsed.Location.Y;
				point.X = this.lblURLParsed.Location.X - this.lblStatsPagesParsed.Width;
				this.lblStatsPagesParsed.Location = point;
				point = this.labelFetched.Location;
				point.Y = this.lblURLParsed.Location.Y + this.lblURLParsed.Height + 8;
				point.X = this.lblURLParsed.Location.X;
				this.labelFetched.Location = point;
				point = this.lblStatsPagesInQ.Location;
				point.Y = this.labelFetched.Location.Y;
				point.X = this.labelFetched.Location.X - this.lblStatsPagesInQ.Width;
				this.lblStatsPagesInQ.Location = point;
				point = this.lblURLQouque.Location;
				point.Y = this.labelFetched.Location.Y + this.labelFetched.Height + 8;
				point.X = this.labelFetched.Location.X;
				this.lblURLQouque.Location = point;
				point = this.lblStatsURLinQ.Location;
				point.Y = this.lblURLQouque.Location.Y;
				point.X = this.lblURLQouque.Location.X - this.lblStatsURLinQ.Width;
				this.lblStatsURLinQ.Location = point;
				this.panelOtherSoftware.Width = this.panelInformation.Width - this.btnLogFullWindow.Width;
				this.panelOtherSoftware.Height = ((this.lblOtherSoftwareLinks.Height <= this.btnShowLogWindow.Height) ? (this.btnShowLogWindow.Height + 4) : this.lblOtherSoftwareLinks.Height);
				point = this.panelOtherSoftware.Location;
				point.Y = this.lblStatsURLinQ.Location.Y + this.lblStatsURLinQ.Height + 8;
				point.X = -1;
				this.panelOtherSoftware.Location = point;
				this.listViewOutboxErrorMsg.Height = this.panelInformation.Height - this.panelOtherSoftware.Location.Y - this.panelOtherSoftware.Height;
				this.listViewOutboxErrorMsg.Width = this.panelInformation.Width - this.btnLogFullWindow.Width;
				this.btnLogFullWindow.Height = this.panelInformation.Height;
				point = this.btnLogFullWindow.Location;
				point.Y = this.panelStatistics.Location.Y;
				point.X = this.panelStatistics.Width;
				this.btnLogFullWindow.Location = point;
				point = this.btnClearLogs.Location;
				point.Y = this.panelOtherSoftware.Height / 2 - this.btnShowLogWindow.Height / 2;
				point.X = this.panelOtherSoftware.Location.X + this.panelOtherSoftware.Width - this.btnClearLogs.Width - this.btnShowLogWindow.Width - 12;
				this.btnClearLogs.Location = point;
				point = this.listViewOutboxErrorMsg.Location;
				point.Y = this.panelOtherSoftware.Location.Y + this.panelOtherSoftware.Height;
				point.X = -1;
				this.listViewOutboxErrorMsg.Location = point;
				point = this.lblOtherSoftwareLinks.Location;
				point.Y = this.panelOtherSoftware.Height / 2 - this.chkShowErrorOnly.Height / 2;
				this.chkShowErrorOnly.Location = (this.lblOtherSoftwareLinks.Location = point);
				point = this.btnShowLogWindow.Location;
				point.Y = this.panelOtherSoftware.Height / 2 - this.btnShowLogWindow.Height / 2;
				point.X = this.panelOtherSoftware.Location.X + this.panelOtherSoftware.Width - this.btnShowLogWindow.Width;
				this.btnShowLogWindow.Location = point;
				point = this.lblSalesNavigator.Location;
				point.Y = this.panelOtherSoftware.Location.Y + this.panelOtherSoftware.Height + 8;
				point.X = 10;
				this.lblSalesNavigator.Location = point;
				point = this.labelSMSGadget.Location;
				point.Y = this.lblSalesNavigator.Location.Y + this.lblSalesNavigator.Height + 8;
				point.X = 10;
				this.labelSMSGadget.Location = point;
				point = this.labelPhoneExtractor.Location;
				point.Y = this.labelSMSGadget.Location.Y + this.labelSMSGadget.Height + 8;
				point.X = 10;
				this.labelPhoneExtractor.Location = point;
				point = this.label8.Location;
				point.Y = this.labelPhoneExtractor.Location.Y + this.labelPhoneExtractor.Height + 8;
				point.X = 10;
				this.label8.Location = point;
				point = this.lblLinkedInLeadExtractor.Location;
				point.Y = this.label8.Location.Y + this.label8.Height + 5;
				point.X = 10;
				this.lblLinkedInLeadExtractor.Location = point;
				point = this.lblRecruiterExtractor.Location;
				point.Y = this.lblLinkedInLeadExtractor.Location.Y + this.lblLinkedInLeadExtractor.Height + 8;
				point.X = 10;
				this.lblRecruiterExtractor.Location = point;
				point = this.lblCompanyExtractor.Location;
				point.Y = this.lblRecruiterExtractor.Location.Y + this.lblRecruiterExtractor.Height + 8;
				point.X = 10;
				this.lblCompanyExtractor.Location = point;
				point = this.labelAnysiteScraper.Location;
				point.Y = this.lblCompanyExtractor.Location.Y + this.lblCompanyExtractor.Height + 8;
				point.X = 10;
				this.labelAnysiteScraper.Location = point;
				point = this.labelUnitedLeadScraper.Location;
				point.Y = this.labelAnysiteScraper.Location.Y + this.labelAnysiteScraper.Height + 8;
				point.X = 10;
				this.labelUnitedLeadScraper.Location = point;
				this.listURL.Columns[0].Width = this.listURL.Width - 25;
				point = this.panelBottom.Location;
				point.Y = base.ClientRectangle.Height - this.panelBottom.Height - 1;
				point.X = 0;
				this.panelBottom.Width = base.ClientRectangle.Width;
				this.panelBottom.Location = point;
				point = this.btnToggleGridBrowser.Location;
				point.Y = (this.panelBottom.Height - this.btnToggleGridBrowser.Height) / 2;
				point.X = 1;
				this.btnToggleGridBrowser.Location = point;
				point = this.lblComapanyInfo.Location;
				point.Y = (this.panelBottom.Height - this.lblComapanyInfo.Height) / 2;
				point.X = this.panelBottom.Width / 2 - this.lblComapanyInfo.Width / 2;
				this.lblComapanyInfo.Location = point;
				if (this.list_21.Count > 0)
				{
					this.txtParsingURL.Height = this.panelBottom.Height;
					point = this.txtParsingURL.Location;
					this.txtParsingURL.Width = this.panelBottom.Width - (this.list_21[this.list_21.Count - 1].Location.X + this.list_21[this.list_21.Count - 1].Width + this.lblTimeElapsed.Width + this.list_21.Count);
					point.X = this.list_21[this.list_21.Count - 1].Location.X + this.list_21[this.list_21.Count - 1].Width + 2;
					point.Y = -1;
					this.txtParsingURL.Location = point;
				}
				point = this.lblInternet.Location;
				point.Y = (this.panelBottom.Height - this.lblInternet.Height) / 2;
				point.X = this.panelBottom.Width / 2;
				this.lblInternet.Location = point;
				point = this.lblTimeElapsed.Location;
				point.Y = (this.panelBottom.Height - this.lblTimeElapsed.Height) / 2;
				point.X = this.panelBottom.Width - this.lblTimeElapsed.Width;
				this.lblTimeElapsed.Location = point;
				this.method_66();
			}
		}
		catch (Exception)
		{
		}
	}

	private void WebEmailOptions_DrawItem(object sender, DrawItemEventArgs e)
	{
		try
		{
			e.DrawBackground();
			Color color = Color.FromArgb(221, 84, 81);
			Color.FromArgb((int)color.R, (int)color.G, (int)color.B);
			if (e.Index != this.WebEmailOptions.SelectedIndex)
			{
				if (e.Index != 0)
				{
					if (e.Index != 1)
					{
						if (e.Index == 2)
						{
							TextRenderer.DrawText(e.Graphics, this.WebEmailOptions.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(6, 44, 244));
						}
					}
					else
					{
						TextRenderer.DrawText(e.Graphics, this.WebEmailOptions.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(32, 115, 4));
					}
				}
				else
				{
					TextRenderer.DrawText(e.Graphics, this.WebEmailOptions.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(138, 17, 129));
				}
			}
			else
			{
				TextRenderer.DrawText(e.Graphics, this.WebEmailOptions.TabPages[e.Index].Text, e.Font, e.Bounds, Color.FromArgb(255, 255, 255));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A33:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_64()
	{
		try
		{
			this.method_63();
			if (this.contactGridView.Columns.Count > 0)
			{
				this.contactGridView.Columns[0].Width = 20;
				this.contactGridView.Columns[1].Width = this.contactGridView.Width / 3 - 90;
				this.contactGridView.Columns[2].Width = this.contactGridView.Width / 3 - 20;
				this.contactGridView.Columns[3].Width = this.contactGridView.Width / 3 + 3;
				this.panelProgress.Invoke(new MethodInvoker(delegate
				{
					this.panelProgress.Left = (this.panelProgress.Parent.Width - this.panelProgress.Width) / 2;
					this.panelProgress.Top = (this.panelProgress.Parent.Height - this.panelProgress.Height) / 2;
				}));
			}
			if (this.listViewFiles.Columns.Count > 0)
			{
				this.listViewFiles.Invoke(new MethodInvoker(delegate
				{
					this.listViewFiles.Columns[0].Width = this.listViewFiles.Width - 25;
				}));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("GridResize:" + ex.Message);
		}
	}

	private void method_65()
	{
		try
		{
			ColumnHeader columnHeader = new ColumnHeader
			{
				Text = "Crawl Status"
			};
			this.listViewOutboxErrorMsg.Columns.AddRange(new ColumnHeader[] { columnHeader });
			columnHeader = new ColumnHeader
			{
				Text = "Page"
			};
			this.listViewOutboxErrorMsg.Columns.AddRange(new ColumnHeader[] { columnHeader });
			this.listViewOutboxErrorMsg.View = View.Details;
			this.listViewOutboxErrorMsg.GridLines = true;
			this.listViewOutboxErrorMsg.FullRowSelect = true;
			this.method_66();
		}
		catch
		{
		}
	}

	private void method_66()
	{
		try
		{
			if (this.listViewOutboxErrorMsg.Columns.Count > 1)
			{
				this.listViewOutboxErrorMsg.Columns[0].Width = 100;
				this.listViewOutboxErrorMsg.Columns[1].Width = this.listViewOutboxErrorMsg.Width - 24 - 100;
			}
		}
		catch
		{
		}
	}

	private void method_67(int int_35 = 0)
	{
		try
		{
			if (this.listViewOutboxErrorMsg.Visible && int_35 != 3)
			{
				this.lblOtherSoftwareLinks.Visible = true;
				Control control = this.btnClearLogs;
				this.listViewOutboxErrorMsg.Visible = false;
				control.Visible = false;
				this.listViewOutboxErrorMsg.BringToFront();
				this.chkShowErrorOnly.Visible = false;
			}
			else
			{
				this.lblOtherSoftwareLinks.Visible = false;
				this.chkShowErrorOnly.Location = this.lblOtherSoftwareLinks.Location;
				Control control2 = this.btnClearLogs;
				this.listViewOutboxErrorMsg.Visible = true;
				control2.Visible = true;
				this.listViewOutboxErrorMsg.BringToFront();
				this.chkShowErrorOnly.Visible = true;
			}
		}
		catch
		{
		}
	}

	private void method_68(string string_12, string string_13)
	{
		try
		{
			if (this.streamWriter_0 == null)
			{
				this.streamWriter_0 = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("ErrorURLs.txt"), FileMode.Append), Encoding.UTF8);
			}
			if (this.streamWriter_0 != null)
			{
				this.streamWriter_0.Write(string_12.PadRight(30) + string_13 + Environment.NewLine);
				this.streamWriter_0.Flush();
				this.streamWriter_0.Close();
				this.streamWriter_0 = null;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_69(string string_12, string string_13, WebLeadExtactor.Enum0 enum0_0 = WebLeadExtactor.Enum0.NORMALMESSAGE)
	{
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				try
				{
					this.listViewOutboxErrorMsg.BeginUpdate();
					if (enum0_0 == WebLeadExtactor.Enum0.ERRORMESSAGE || enum0_0 == WebLeadExtactor.Enum0.WARNING)
					{
						this.method_68(string_12, string_13);
					}
					if (!this.chkShowErrorOnly.Checked || enum0_0 != WebLeadExtactor.Enum0.NORMALMESSAGE)
					{
						ListViewItem listViewItem = new ListViewItem
						{
							Text = string_12
						};
						listViewItem.SubItems.Add(string_13);
						switch (enum0_0)
						{
						case WebLeadExtactor.Enum0.HAPPYMESSAGE:
							listViewItem.ForeColor = Color.DarkGreen;
							break;
						case WebLeadExtactor.Enum0.WARNING:
							listViewItem.ForeColor = Color.BlueViolet;
							break;
						case WebLeadExtactor.Enum0.ERRORMESSAGE:
							listViewItem.ForeColor = Color.Red;
							break;
						}
						this.listViewOutboxErrorMsg.Items.Add(listViewItem);
						if (this.listViewOutboxErrorMsg.Items.Count > 1000)
						{
							this.listViewOutboxErrorMsg.Clear();
							this.method_65();
						}
					}
				}
				finally
				{
					this.listViewOutboxErrorMsg.EndUpdate();
				}
			}));
		}
		catch
		{
		}
	}

	private void WebEmailOptions_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			this.method_64();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A34:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_70()
	{
		try
		{
			if (this.method_71(false))
			{
				TimeSpan elapsed = this.stopwatch_0.Elapsed;
				string elapsedTime = string.Format("Time Elapse: {0:00}:{1:00}:{2:00}", elapsed.Hours, elapsed.Minutes, elapsed.Seconds);
				if (this.lblTimeElapsed.InvokeRequired)
				{
					this.lblTimeElapsed.Invoke(new MethodInvoker(delegate
					{
						this.lblTimeElapsed.Text = elapsedTime;
					}));
				}
				if (!this.bool_14)
				{
					if (this.crawler_0.IsInternetAvailable() != 0)
					{
						if (!this.bool_2 && this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
						{
							try
							{
								this.thread_0.Resume();
							}
							catch
							{
							}
							this.lblInternet.Invoke(new MethodInvoker(delegate
							{
								this.lblInternet.Visible = false;
							}));
							this.lblTimeElapsed.Invoke(new MethodInvoker(delegate
							{
								this.lblParsing.Text = "Extraction is in progress";
							}));
						}
					}
					else if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Running || this.thread_0.ThreadState == global::System.Threading.ThreadState.WaitSleepJoin)
					{
						try
						{
							this.thread_0.Suspend();
						}
						catch
						{
						}
						this.lblInternet.Invoke(new MethodInvoker(delegate
						{
							this.lblInternet.Visible = true;
						}));
						this.lblTimeElapsed.Invoke(new MethodInvoker(delegate
						{
							this.lblParsing.BringToFront();
							this.lblParsing.Text = "No internet";
						}));
					}
				}
			}
		}
		catch
		{
		}
	}

	private bool method_71(bool bool_24 = false)
	{
		bool flag2;
		try
		{
			object obj = this.object_10;
			lock (obj)
			{
				if (bool_24)
				{
					this.bool_1 = false;
					this.labelStopping.Invoke(new MethodInvoker(delegate
					{
						this.labelStopping.Visible = false;
					}));
				}
				flag2 = this.bool_1;
			}
		}
		catch
		{
			flag2 = false;
		}
		return flag2;
	}

	private string method_72(string string_12)
	{
		try
		{
			if (!string_12.Contains("!!!^^^"))
			{
				MD5 md = new MD5CryptoServiceProvider();
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				byte[] bytes = asciiencoding.GetBytes(string_12);
				string text = this.method_73(md.ComputeHash(bytes));
				if (md != null)
				{
					md.Dispose();
				}
				return text;
			}
			return string_12;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A34:" + ex.StackTrace + "  " + ex.Source);
		}
		return string_12;
	}

	private string method_73(byte[] byte_0)
	{
		try
		{
			string text = string.Empty;
			foreach (byte b in byte_0)
			{
				int num = (int)b;
				int num2 = num & 15;
				int num3 = (num >> 4) & 15;
				if (num3 <= 9)
				{
					text += num3.ToString();
				}
				else
				{
					text += ((char)(num3 - 10 + 65)).ToString();
				}
				if (num2 <= 9)
				{
					text += num2.ToString();
				}
				else
				{
					text += ((char)(num2 - 10 + 65)).ToString();
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A35:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_10(string string_12, string string_13, string string_14)
	{
		string[] result = new string[] { "" };
		try
		{
			ManagementClass managementClass = new ManagementClass(string_12);
			ManagementObjectCollection instances = managementClass.GetInstances();
			IEnumerable<ManagementObject> enumerable = instances.Cast<ManagementObject>();
			Func<ManagementObject, bool> <>9__0;
			Func<ManagementObject, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (ManagementObject mo) => mo[string_14].ToString() == "True");
			}
			IEnumerable<ManagementObject> enumerable2 = enumerable.Where(func);
			Func<ManagementObject, bool> <>9__1;
			Func<ManagementObject, bool> func2;
			if ((func2 = <>9__1) == null)
			{
				func2 = (<>9__1 = (ManagementObject mo) => result[0] == "");
			}
			foreach (ManagementObject managementObject in enumerable2.Where(func2))
			{
				try
				{
					if (managementObject[string_13] == null)
					{
						if (managementObject != null)
						{
							managementObject.Dispose();
						}
						continue;
					}
					result[0] = managementObject[string_13].ToString();
					if (managementObject != null)
					{
						managementObject.Dispose();
					}
					if (instances != null)
					{
						instances.Dispose();
					}
					if (managementClass != null)
					{
						managementClass.Dispose();
					}
				}
				catch
				{
					continue;
				}
				break;
			}
			if (instances != null)
			{
				instances.Dispose();
			}
			if (managementClass != null)
			{
				managementClass.Dispose();
			}
		}
		catch
		{
			return "!!!^^^";
		}
		return result[0];
	}

	private static string smethod_11(string string_12, string string_13)
	{
		string[] result = new string[] { "" };
		try
		{
			ManagementClass managementClass = new ManagementClass(string_12);
			ManagementObjectCollection instances = managementClass.GetInstances();
			IEnumerable<ManagementBaseObject> enumerable = instances.Cast<ManagementBaseObject>();
			Func<ManagementBaseObject, bool> <>9__0;
			Func<ManagementBaseObject, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (ManagementBaseObject mo) => result[0] != null && result[0] == "");
			}
			foreach (ManagementBaseObject managementBaseObject in enumerable.Where(func))
			{
				try
				{
					if (managementBaseObject[string_13] == null)
					{
						if (managementBaseObject != null)
						{
							managementBaseObject.Dispose();
						}
						continue;
					}
					result[0] = managementBaseObject[string_13].ToString();
					if (managementBaseObject != null)
					{
						managementBaseObject.Dispose();
					}
				}
				catch
				{
					continue;
				}
				break;
			}
			if (instances != null)
			{
				instances.Dispose();
			}
			managementClass.Dispose();
		}
		catch
		{
			return "!!!^^^";
		}
		return result[0];
	}

	private static string smethod_12()
	{
		try
		{
			string text = WebLeadExtactor.smethod_11("Win32_Processor", "UniqueId");
			if (text == "")
			{
				text = WebLeadExtactor.smethod_11("Win32_Processor", "ProcessorId");
				if (text == "")
				{
					text = WebLeadExtactor.smethod_11("Win32_Processor", "Name");
					if (text == "")
					{
						text = WebLeadExtactor.smethod_11("Win32_Processor", "Manufacturer");
					}
					text += WebLeadExtactor.smethod_11("Win32_Processor", "MaxClockSpeed");
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A35:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_13()
	{
		try
		{
			return string.Concat(new string[]
			{
				WebLeadExtactor.smethod_11("Win32_BIOS", "Manufacturer"),
				WebLeadExtactor.smethod_11("Win32_BIOS", "SMBIOSBIOSVersion"),
				WebLeadExtactor.smethod_11("Win32_BIOS", "IdentificationCode"),
				WebLeadExtactor.smethod_11("Win32_BIOS", "SerialNumber"),
				WebLeadExtactor.smethod_11("Win32_BIOS", "ReleaseDate"),
				WebLeadExtactor.smethod_11("Win32_BIOS", "Version")
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("A35:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_14()
	{
		try
		{
			return WebLeadExtactor.smethod_11("Win32_DiskDrive", "Model") + WebLeadExtactor.smethod_11("Win32_DiskDrive", "Manufacturer") + WebLeadExtactor.smethod_11("Win32_DiskDrive", "Signature") + WebLeadExtactor.smethod_11("Win32_DiskDrive", "TotalHeads");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A36:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_15()
	{
		try
		{
			return WebLeadExtactor.smethod_11("Win32_BaseBoard", "Model") + WebLeadExtactor.smethod_11("Win32_BaseBoard", "Manufacturer") + WebLeadExtactor.smethod_11("Win32_BaseBoard", "Name") + WebLeadExtactor.smethod_11("Win32_BaseBoard", "SerialNumber");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A36:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_16()
	{
		try
		{
			return WebLeadExtactor.smethod_11("Win32_VideoController", "DriverVersion") + WebLeadExtactor.smethod_11("Win32_VideoController", "Name");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A36:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private static string smethod_17()
	{
		try
		{
			return WebLeadExtactor.smethod_10("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A36:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private string method_74()
	{
		try
		{
			if (!this.method_75())
			{
				return this.method_72(WebLeadExtactor.smethod_12() + WebLeadExtactor.smethod_13() + WebLeadExtactor.smethod_15());
			}
			string text = this.method_76();
			string text2 = this.method_77();
			if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text))
			{
				return this.method_72((!string.IsNullOrEmpty(text)) ? text : text2);
			}
			return this.method_72(WebLeadExtactor.smethod_12() + WebLeadExtactor.smethod_13() + WebLeadExtactor.smethod_15());
		}
		catch (Exception ex)
		{
			MessageBox.Show("A36:" + ex.StackTrace + "  " + ex.Source);
		}
		return "";
	}

	private bool method_75()
	{
		try
		{
			foreach (ManagementBaseObject managementBaseObject in new ManagementObjectSearcher("Select * from Win32_ComputerSystem").Get())
			{
				string text = managementBaseObject["Manufacturer"].ToString().ToLower();
				if (text.Contains("microsoft corporation") || text.Contains("vmware"))
				{
					if (managementBaseObject != null)
					{
						managementBaseObject.Dispose();
					}
					return true;
				}
				if (managementBaseObject["Model"] != null)
				{
					string text2 = managementBaseObject["Model"].ToString().ToLower();
					if (text2.Contains("virtual") || text2.Contains("microsoft corporation") || text2.Contains("vmware") || text2.Contains("virtualbox"))
					{
						if (managementBaseObject != null)
						{
							managementBaseObject.Dispose();
						}
						return true;
					}
					if (managementBaseObject != null)
					{
						managementBaseObject.Dispose();
					}
				}
			}
			return false;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public string method_76()
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd", "/c wmic csproduct get UUID")
			{
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			Process process = new Process
			{
				StartInfo = processStartInfo
			};
			process.Start();
			string text = process.StandardOutput.ReadToEnd().Replace("UUID", string.Empty).Trim()
				.ToUpper();
			if (process != null)
			{
				process.Dispose();
			}
			return text;
		}
		catch (Exception)
		{
		}
		return "";
	}

	private string method_77()
	{
		string text = string.Empty;
		try
		{
			IEnumerable<NetworkInterface> allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			Func<NetworkInterface, bool> func;
			if ((func = WebLeadExtactor.Class1.<>9__226_0) == null)
			{
				goto IL_004B;
			}
			IL_0013:
			using (IEnumerator<NetworkInterface> enumerator = allNetworkInterfaces.Where(func).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					NetworkInterface networkInterface = enumerator.Current;
					text += networkInterface.GetPhysicalAddress().ToString();
				}
				goto IL_0064;
			}
			goto IL_004B;
			IL_0064:
			return text;
			IL_004B:
			func = (WebLeadExtactor.Class1.<>9__226_0 = (NetworkInterface nic) => nic.OperationalStatus == OperationalStatus.Up);
			goto IL_0013;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A39:" + ex.StackTrace + "  " + ex.Source);
		}
		return text;
	}

	private void WebLeadExtactor_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (!this.method_71(false))
			{
				if (MessageBox.Show("Are you sure to close the " + (WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor") + "?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					this.crawler_0.WriteConfig("ApplicationSettings", "ProperClose", "1", WebLeadExtactor.smethod_19("Code.ini"));
					this.method_71(true);
					if (this.list_0.Count > 0)
					{
						for (int i = 0; i < this.list_0.Count; i++)
						{
							if (this.list_0[i] != null)
							{
								this.list_0[i].method_43();
							}
						}
					}
					Environment.Exit(1);
				}
				else
				{
					e.Cancel = true;
				}
			}
			else
			{
				MessageBox.Show((WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor") + " is fetching contacts. Please first stop it and try again to close the application.", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor");
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A40:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void contactGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void contactGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (this.contactGridView.CurrentRow != null && this.contactGridView.CurrentRow.Cells[3] != null && !this.contactGridView.CurrentRow.Cells[3].Value.Equals(""))
			{
				if (this.contactGridView.CurrentRow.Cells[3].Value.ToString().StartsWith("http://") || this.contactGridView.CurrentRow.Cells[3].Value.ToString().StartsWith("https://"))
				{
					Process.Start(this.contactGridView.CurrentRow.Cells[3].Value.ToString());
				}
				else
				{
					string text = "http://";
					object value = this.contactGridView.CurrentRow.Cells[3].Value;
					Process.Start(text + ((value == null) ? null : value.ToString()));
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A41:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void lblComapanyInfo_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A42:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDeleteSelectedListItems_Click(object sender, EventArgs e)
	{
		try
		{
			for (int i = this.listBoxKeywords.SelectedItems.Count - 1; i >= 0; i--)
			{
				ListViewItem listViewItem = this.listBoxKeywords.SelectedItems[i];
				this.listBoxKeywords.Items.Remove(listViewItem);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A43:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_78()
	{
		try
		{
			if (this.panelProgress.Visible)
			{
				if (this.bool_14)
				{
					this.method_22();
				}
				else
				{
					this.labelStopping.Invoke(new MethodInvoker(this.method_139));
					this.iwebCrawler_0.StopCrawler();
					new Thread(new ThreadStart(this.method_21))
					{
						IsBackground = true
					}.Start();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A44:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static bool smethod_18(bool enable)
	{
		try
		{
			Assembly assembly = Assembly.GetAssembly(typeof(SettingsSection));
			if (assembly != null)
			{
				Type type = assembly.GetType("System.Net.Configuration.SettingsSectionInternal");
				if (type != null)
				{
					object obj = type.InvokeMember("Section", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetProperty, null, null, new object[0]);
					if (obj != null)
					{
						FieldInfo field = type.GetField("useUnsafeHeaderParsing", BindingFlags.Instance | BindingFlags.NonPublic);
						if (field != null)
						{
							field.SetValue(obj, enable);
							return true;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void hTTPUnsafeparsingToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.hTTPUnsafeparsingToolStripMenuItem.CheckState != CheckState.Checked)
			{
				this.hTTPUnsafeparsingToolStripMenuItem.Checked = true;
				WebLeadExtactor.smethod_18(true);
			}
			else
			{
				this.hTTPUnsafeparsingToolStripMenuItem.Checked = false;
				WebLeadExtactor.smethod_18(false);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A46:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_79(int int_35 = 0)
	{
		try
		{
			object obj = this.object_7;
			lock (obj)
			{
				if (int_35 == 0)
				{
					return this.bool_6;
				}
				this.bool_6 = int_35 == 1;
			}
		}
		catch
		{
		}
		return false;
	}

	private void method_80()
	{
		try
		{
			if (!File.Exists("Lic.dat") && this.int_32 != this.int_33)
			{
				ServicePointManager.Expect100Continue = true;
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				WebClient webClient = new WebClient
				{
					UseDefaultCredentials = true
				};
				webClient.Headers.Add("user-agent", "ASTWebClient1.1");
				this.string_4 = this.crawler_0.GetWorkerProc();
				string text = this.crawler_0.LoadStats + this.string_4 + "&ver=" + ((!WebLeadExtactor.bool_15) ? "3.1.81" : "3.1.81");
				Stream stream = webClient.OpenRead(text);
				if (stream != null)
				{
					StreamReader streamReader = new StreamReader(stream);
					string text2 = streamReader.ReadToEnd();
					if (text2.Length > 10)
					{
						this.crawler_0.UpdateApp = text2;
					}
					if (stream != null)
					{
						stream.Close();
					}
					if (stream != null)
					{
						stream.Dispose();
					}
					if (streamReader != null)
					{
						streamReader.Close();
					}
					if (streamReader != null)
					{
						streamReader.Dispose();
					}
					if (webClient != null)
					{
						webClient.Dispose();
					}
					if (this.crawler_0.isNetActive == this.int_33)
					{
						this.crawler_0.WriteConfig("ApplicationSettings", "ffDem", "1", WebLeadExtactor.smethod_19("Code.ini"));
						this.method_116(true, false, "");
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void WebLeadExtactor_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.H && e.Control)
			{
				int num = this.method_84(this.int_13);
				if (num == (int)this.short_0 && this.bool_6)
				{
					if (!(this.string_2 != ""))
					{
						MessageBox.Show(base.Parent, "Your license is not being validated. Please check your internet connection and try again." + Environment.NewLine + Environment.NewLine + "If the issue still persist then contact at aslogger@ahmadsoftware.com", "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					else
					{
						MessageBox.Show(base.Parent, this.string_2, "Subscription Validation Issue", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
			}
		}
		catch
		{
		}
	}

	private bool method_81(int int_35, string string_12)
	{
		try
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			WebClient webClient = new WebClient
			{
				UseDefaultCredentials = true
			};
			webClient.Headers.Add("user-agent", "ASTWebClient1.1");
			Stream stream = webClient.OpenRead(string.Concat(new string[]
			{
				(int_35 != 0) ? ((!this.bool_11) ? "http://www.asextractor.com/register.php?transId=" : "https://www.asextractor.com/register.php?transId=") : ((!this.bool_11) ? "http://www.ahmadsoftware.com/register.php?transId=" : "https://www.ahmadsoftware.com/register.php?transId="),
				string_12,
				"&key=",
				this.crawler_0.GetWorkerProc(),
				(!WebLeadExtactor.bool_15) ? "&pid=80" : "&pid=27"
			}));
			if (stream == null)
			{
				return false;
			}
			StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadToEnd();
			stream.Close();
			if (string.IsNullOrEmpty(text))
			{
				return this.method_81(1, string_12);
			}
			if (text.Contains("!~!@!!"))
			{
				string[] array = text.Split(new string[] { "!~!@@!" }, StringSplitOptions.None);
				foreach (string text2 in array)
				{
					string[] array3 = text2.Split(this.string_8, StringSplitOptions.None);
					if (array3.Length > 3)
					{
						this.string_2 = "";
						string text3 = array3[0];
						string text4 = text3;
						if (!(text4 == "454") && !(text4 == "455") && !(text4 == "457") && !(text4 == "458") && !(text4 == "460"))
						{
							if (text4 == "456")
							{
								this.crawler_0.SetRKApp = array3[3];
							}
						}
						else
						{
							this.crawler_0.setConnection(this.int_16);
							this.method_116(false, false, "");
							MessageBox.Show(array3[5], array3[4], MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (int_35 != 1)
			{
				this.method_81(1, string_12);
			}
			else
			{
				MessageBox.Show("Error:" + ex.Message);
			}
			return false;
		}
		return true;
	}

	private int method_82(int int_35)
	{
		try
		{
			if (this.int_0 < 2)
			{
				if (int_35 == this.int_13)
				{
					this.int_23 = this.method_84(this.int_15);
					if (this.int_23 != 2)
					{
						this.method_116(false, false, "");
					}
					return this.int_23;
				}
				if (int_35 == this.int_15)
				{
					this.int_23 = this.method_84(this.int_14);
					if (this.int_23 != 2)
					{
						this.method_116(false, false, "");
					}
					return this.int_23;
				}
				if (this.int_28 <= this.int_26 && this.int_28 != this.int_27)
				{
					return (int)((this.crawler_0.GetConnection() == this.int_17) ? this.short_1 : this.short_0);
				}
				this.string_2 = "Your license is not being validated. Please check your internet connection and try again." + Environment.NewLine + Environment.NewLine + " If the issue still persist then contact at aslogger@ahmadsoftware.com";
				this.crawler_0.setConnection(this.int_16);
				return (int)((this.crawler_0.GetConnection() == this.int_16) ? this.short_0 : this.short_1);
			}
		}
		catch (Exception)
		{
			return (int)((this.crawler_0.GetConnection() == this.int_17) ? this.short_1 : this.short_0);
		}
		return (int)((this.crawler_0.GetConnection() == this.int_17) ? this.short_1 : this.short_0);
	}

	private void method_83()
	{
		try
		{
			string verXyZDt = this.crawler_0.verXyZDt;
			if (!(verXyZDt == "-1"))
			{
				DateTime dateTime = DateTime.ParseExact(DateTime.Now.Year.ToString().PadLeft(4, '0') + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0'), "yyyyMMdd", CultureInfo.InvariantCulture);
				DateTime dateTime2 = DateTime.ParseExact(verXyZDt, "yyyyMMdd", CultureInfo.InvariantCulture);
				TimeSpan timeSpan = dateTime - dateTime2;
				if (this.method_91(timeSpan.TotalDays.ToString()))
				{
					this.int_28 = Convert.ToInt32(timeSpan.TotalDays);
				}
			}
		}
		catch
		{
		}
	}

	private int method_84(int int_35)
	{
		try
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			WebClient webClient = new WebClient
			{
				UseDefaultCredentials = true
			};
			webClient.Headers.Add("user-agent", "ASTWebClient1.1");
			Stream stream = webClient.OpenRead(this.string_6[int_35] + this.string_4 + "&val=2");
			if (stream == null)
			{
				return 0;
			}
			StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadToEnd();
			stream.Close();
			if (string.IsNullOrEmpty(text))
			{
				return this.method_82(int_35);
			}
			string[] array = text.Split(this.string_8, StringSplitOptions.None);
			if (array.Length <= 1)
			{
				return this.method_82(int_35);
			}
			this.string_2 = "";
			string text2 = array[0];
			string text3 = text2;
			if (text3 == "454")
			{
				this.crawler_0.setConnection(this.int_16);
				this.method_86(array[3]);
				this.bool_19 = true;
				this.method_116(false, false, "");
				return (int)this.short_0;
			}
			if (text3 == "455")
			{
				this.crawler_0.setConnection(this.int_16);
				this.method_86(array[3]);
				this.method_116(false, false, "");
				return (int)this.short_0;
			}
			if (text3 == "456")
			{
				if (this.method_91(array[4]) && Convert.ToInt32(array[4]) == this.int_24)
				{
					this.crawler_0.VerXYZ = this.int_25;
				}
				if (array[1] == this.string_1)
				{
					this.crawler_0.setConnection(this.int_17);
					this.crawler_0.VerInter = 1;
					this.bool_19 = false;
					if (array.Length <= 5)
					{
						this.method_116(true, true, "");
					}
					else
					{
						this.method_116(true, true, array[5]);
					}
					return (int)this.short_1;
				}
				if (this.int_28 <= this.int_26 && this.int_28 != this.int_27)
				{
					return (int)this.short_1;
				}
				this.method_86(array[3]);
				this.method_85(int_35);
				this.method_116(false, false, "");
				return (int)this.short_0;
			}
			else
			{
				if (text3 == "457")
				{
					this.crawler_0.setConnection(this.int_16);
					this.method_116(false, false, "");
					this.method_86(array[3]);
					return (int)this.short_0;
				}
				if (text3 == "458")
				{
					this.crawler_0.setConnection(this.int_16);
					this.method_116(false, false, "");
					this.method_86(array[3]);
					return (int)this.short_0;
				}
			}
		}
		catch (Exception)
		{
			return this.method_82(int_35);
		}
		return (int)((this.crawler_0.GetConnection() == this.int_17) ? this.short_1 : this.short_0);
	}

	private int method_85(int int_35)
	{
		this.int_23 = (int)this.short_0;
		try
		{
			base.Invoke(new Action(delegate
			{
				this.int_0++;
				this.crawler_0.setConnection(this.int_16);
				if (this.int_0 > 2)
				{
					if (this.string_2 == "")
					{
						this.string_2 = "Your license is not validating online. Please check your internet connection and click on \"Activate Full Version\" button and reregister the software otherwise contact support at aslogger@ahmadsoftware.com with purchasing information. Support person will contact you to resolve the issue.";
					}
					this.int_23 = (int)this.short_0;
				}
				if (this.int_0 >= 4)
				{
					if (this.string_2 == "")
					{
						this.string_2 = "Your license is not validating online. Please check your internet connection and click on \"Activate Full Version\" button and reregister the software otherwise contact support at aslogger@ahmadsoftware.com with purchasing information. Support person will contact you to resolve the issue.";
					}
				}
				else if (int_35 != this.int_13)
				{
					if (int_35 != this.int_15)
					{
						if (int_35 == this.int_14)
						{
							this.int_23 = this.method_84(this.int_13);
						}
					}
					else
					{
						this.int_23 = this.method_84(this.int_14);
					}
				}
				else
				{
					this.int_23 = this.method_84(this.int_15);
				}
			}));
		}
		catch (Exception)
		{
		}
		if (this.int_23 == (int)this.short_0)
		{
			this.method_116(false, false, "");
		}
		return this.int_23;
	}

	private void method_86(string string_12)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_12))
			{
				this.string_2 = string_12;
			}
		}
		catch (Exception)
		{
		}
	}

	private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			this.int_0 = 0;
			this.string_2 = "";
			this.method_83();
			this.bool_18 = false;
			int num = this.method_84(this.int_13);
			if (num != 0)
			{
				this.method_79(num);
			}
			int num2 = 0;
			int num3 = 0;
			while (!this.method_79(0))
			{
				Thread.Sleep(1000);
				num2 += 1000;
				if (this.bool_18)
				{
					num = this.method_84(this.int_13);
					this.bool_18 = false;
				}
				if (num2 >= this.int_18)
				{
					num2 = 0;
					num3++;
					this.int_0 = 0;
					this.string_2 = "";
					if (num3 >= 200)
					{
						num3 = 0;
						num = this.method_84(this.int_13);
						if (num != 0)
						{
							this.method_79(num);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (this.bool_6)
			{
				if (!(this.string_2 != ""))
				{
					MessageBox.Show(base.Parent, "Your registration for this computer has been canceled due to transfer of license to new computer or refunding amount or any reason. Your software copy will not work properly." + Environment.NewLine + "Please contact support@ahmadsoftware.com with your purchase information.", "Subscription Validation");
				}
				else
				{
					MessageBox.Show(base.Parent, this.string_2, "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
		}
		catch
		{
		}
	}

	private void fileToolStripMenuItem_DropDownClosed(object sender, EventArgs e)
	{
		try
		{
			this.fileToolStripMenuItem.ForeColor = Color.White;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A47:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void fileToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
	{
		this.fileToolStripMenuItem.ForeColor = Color.Black;
	}

	private void toolsToolStripMenuItem_DropDownClosed(object sender, EventArgs e)
	{
		this.toolsToolStripMenuItem.ForeColor = Color.White;
	}

	private void toolsToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
	{
		this.toolsToolStripMenuItem.ForeColor = Color.Black;
	}

	private void helpToolStripMenuItem_DropDownClosed(object sender, EventArgs e)
	{
		this.helpToolStripMenuItem.ForeColor = Color.White;
	}

	private void helpToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
	{
		this.helpToolStripMenuItem.ForeColor = Color.Black;
	}

	private void lblSalesNavigator_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://ahmadsoftware.com/97/linkedin-sale-navigator-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A49:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void labelSMSGadget_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/115/google-map-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A48:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void labelPhoneExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/90/top-lead-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A50:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void label8_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/69/cute-web-email-address-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A50:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void lblLinkedInLeadExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://ahmadsoftware.com/94/linkedin-lead-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A50:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void lblRecruiterExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://ahmadsoftware.com/99/linkedin-recruiter-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A50:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void lblCompanyExtractor_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://ahmadsoftware.com/98/linkedin-company-extractor.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("A50:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void toolStripButtonSettings_Click(object sender, EventArgs e)
	{
		try
		{
			this.settings_1_0.method_12();
			this.settings_1_0.ShowDialog();
			if (this.settings_1_0.bool_23)
			{
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A51:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_87()
	{
		try
		{
			this.method_3();
			this.short_2 += 1;
			if (this.short_2 > 1)
			{
				this.method_71(true);
				this.method_22();
				this.method_96(true);
			}
			try
			{
				if (!this.panelGridContainer.Visible)
				{
					this.panelGridContainer.Visible = true;
					this.panelBrowserContainer.Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Stop:" + ex.Message);
			}
			if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
			{
				this.thread_0.Resume();
			}
			if (MessageBox.Show("Are you sure to stop the crawler?", "Web Extractor", MessageBoxButtons.YesNo) != DialogResult.Yes)
			{
				return;
			}
			if (this.btnPause.Text.Contains("Resume"))
			{
				if (this.thread_0.ThreadState == global::System.Threading.ThreadState.Suspended)
				{
					this.thread_0.Resume();
				}
				this.btnPause.Text = "    Pause";
				this.bool_2 = false;
				this.btnPause.Image = Resources.pause;
				Thread.Sleep(1000);
			}
		}
		catch
		{
			this.method_96(true);
		}
		try
		{
			if (!this.bool_14)
			{
				this.labelStopping.Invoke(new MethodInvoker(delegate
				{
					this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
					this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
					this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
				}));
			}
			WebLeadExtactor.bool_9 = true;
			this.iwebCrawler_0.StopCrawler();
			new Thread(new ThreadStart(this.method_21))
			{
				IsBackground = true
			}.Start();
		}
		catch
		{
			this.method_96(true);
		}
	}

	private string method_88(ListViewItem listViewItem_0, bool bool_24 = true)
	{
		try
		{
			string text = "";
			if (listViewItem_0.SubItems[1].Text != null && listViewItem_0.SubItems[1].Text.Trim().Length > 0)
			{
				text = "site:" + listViewItem_0.SubItems[1].Text.Trim();
			}
			if (listViewItem_0.SubItems[0].Text != null && listViewItem_0.SubItems[0].Text.Trim().Length > 0)
			{
				if (listViewItem_0.SubItems[1].Text.Trim().Length <= 0)
				{
					text += listViewItem_0.SubItems[0].Text.Trim();
				}
				else
				{
					text = text + " " + listViewItem_0.SubItems[0].Text.Trim();
				}
			}
			if (listViewItem_0.SubItems[2].Text != null && listViewItem_0.SubItems[2].Text.Trim().Length > 0)
			{
				text = text + " in " + listViewItem_0.SubItems[2].Text.Trim();
			}
			if (listViewItem_0.SubItems[3].Text != null && listViewItem_0.SubItems[3].Text.Trim().Length > 0)
			{
				if (listViewItem_0.SubItems[3].Text.Trim().Length <= 0 || !text.Contains(" in "))
				{
					text = text + " in " + listViewItem_0.SubItems[3].Text.Trim();
				}
				else
				{
					text = text + ", " + listViewItem_0.SubItems[3].Text.Trim();
				}
			}
			if (listViewItem_0.SubItems[4].Text != null && listViewItem_0.SubItems[4].Text.Trim().Length > 0)
			{
				if (listViewItem_0.SubItems[4].Text.Trim().Length <= 0 || !text.Contains(" in "))
				{
					text = text + " in " + listViewItem_0.SubItems[2].Text.Trim();
				}
				else
				{
					text = text + ", " + listViewItem_0.SubItems[4].Text.Trim();
				}
			}
			if (listViewItem_0.SubItems[0].Text != null && listViewItem_0.SubItems[5].Text.Trim().Length > 0)
			{
				if (listViewItem_0.SubItems[5].Text.Trim().Length <= 0 || !text.Contains(" in "))
				{
					text = text + " in " + listViewItem_0.SubItems[5].Text.Trim();
				}
				else
				{
					text = text + ", " + listViewItem_0.SubItems[5].Text.Trim();
				}
			}
			return text;
		}
		catch
		{
		}
		return "";
	}

	private string method_89(int int_35)
	{
		try
		{
			string text = this.list_0[int_35].method_37();
			string text2 = "[?&]([^=]+)=([^&]+)";
			MatchCollection matchCollection = Regex.Matches(text, text2);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups[1].Value;
				string text3 = match.Groups[2].Value;
				string text4 = value;
				string text5 = text4;
				if (text5 == "p")
				{
					if (text.Contains("search.yahoo."))
					{
						text3 = match.Groups[2].Value;
						if (!string.IsNullOrEmpty(text3))
						{
							return HttpUtility.UrlDecode(text3);
						}
						return "";
					}
				}
				else if (text5 == "q")
				{
					if (text.Contains("ask.com") || text.Contains("bing.") || text.Contains("google."))
					{
						text3 = match.Groups[2].Value;
						if (!string.IsNullOrEmpty(text3))
						{
							return HttpUtility.UrlDecode(text3);
						}
						return "";
					}
				}
				else if (text5 == "wd")
				{
					if (text.Contains("baidu.com"))
					{
						text3 = match.Groups[2].Value;
						if (!string.IsNullOrEmpty(text3))
						{
							return HttpUtility.UrlDecode(text3);
						}
						return "";
					}
				}
				else if (text5 == "query")
				{
					if (text.Contains("rambler."))
					{
						text3 = match.Groups[2].Value;
						if (!string.IsNullOrEmpty(text3))
						{
							return HttpUtility.UrlDecode(text3);
						}
						return "";
					}
				}
				else if (text5 == "text" && text.Contains("yandex."))
				{
					text3 = match.Groups[2].Value;
					if (!string.IsNullOrEmpty(text3))
					{
						return HttpUtility.UrlDecode(text3);
					}
					return "";
				}
			}
		}
		catch
		{
			return "";
		}
		return "";
	}

	private void method_90()
	{
		try
		{
			int lActiveBrowserID = this.int_20;
			this.method_3();
			if (!(this.list_0[lActiveBrowserID].method_37() == ""))
			{
				string text = "";
				bool flag;
				if (!(flag = this.list_0[lActiveBrowserID].IsSearchEngineTab() == 1))
				{
					if (this.list_0[lActiveBrowserID].method_37().Contains("https://www.bing.com/maps") || this.list_0[lActiveBrowserID].method_37().Contains("https://www.google.com/maps/"))
					{
						flag = true;
					}
				}
				else
				{
					text = this.method_89(lActiveBrowserID);
					if (text == "")
					{
						MessageBox.Show(this, "Please do the search on the search engine page then try again.", "Search Keyword");
						return;
					}
				}
				List<string> list = new List<string> { this.list_0[lActiveBrowserID].method_37() };
				List<string> keywordsList = new List<string> { text };
				bool isSearchEngineEmailCrawling = false;
				string text2 = "";
				if (this.list_15 != null && this.list_15.Any<string>())
				{
					this.list_15.Clear();
				}
				WebLeadExtactor.bool_8 = false;
				this.bool_12 = false;
				this.list_13 = null;
				this.list_14 = null;
				if (flag)
				{
					new Regex("[^a-zA-Z0-9 -:=]");
					if (this.list_14 == null)
					{
						this.list_14 = new List<string>();
					}
					if (this.checkBoxMustMathKeyword.Checked)
					{
						string text3 = this.matchRegionalSettings_0.method_8().Trim();
						if (text3 != "")
						{
							string text4 = Regex.Replace(text3.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array = text4.Split(new char[] { '\r' });
							IEnumerable<string> enumerable = array;
							Func<string, string> func;
							if ((func = WebLeadExtactor.Class1.<>9__276_1) == null)
							{
								func = (WebLeadExtactor.Class1.<>9__276_1 = (string uri) => uri.Trim());
							}
							IEnumerable<string> enumerable2 = enumerable.Select(func);
							Func<string, bool> func2;
							if ((func2 = WebLeadExtactor.Class1.<>9__276_2) == null)
							{
								func2 = (WebLeadExtactor.Class1.<>9__276_2 = (string str) => str.Length > 0);
							}
							this.list_13 = enumerable2.Where(func2).ToList<string>();
						}
					}
					if (this.list_14 != null && this.list_14.Count <= 0)
					{
						this.list_14 = null;
					}
					if (this.list_13 != null && this.list_13.Count <= 0)
					{
						this.list_13 = null;
					}
					isSearchEngineEmailCrawling = true;
				}
				this.list_5.Clear();
				this.list_6.Clear();
				if (!WebLeadExtactor.bool_15)
				{
					if (!this.settings_1_0.bool_8)
					{
						goto IL_0193;
					}
				}
				bool flag2;
				if (this.settings_1_0.String_5.Trim().Length == 0 && this.settings_1_0.String_6.Trim().Length == 0)
				{
					flag2 = this.settings_1_0.String_7.Trim().Length == 0;
					goto IL_0194;
				}
				IL_0193:
				flag2 = false;
				IL_0194:
				if (flag2)
				{
					MessageBox.Show("Please select the country for which you want to extract the phone numbers. To get best results country code and area codes are must", "Configurations", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					this.settings_1_0.method_10(1);
					this.settings_1_0.ShowDialog();
					if (this.settings_1_0.String_5.Trim().Length == 0 && this.settings_1_0.String_6.Trim().Length == 0 && this.settings_1_0.String_7.Trim().Length == 0)
					{
						MessageBox.Show("You have not added country codes, area codes and software cannot extract without codes", "Configurations", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
				}
				this.int_6 = ((!this.settings_1_0.bool_33 || !this.settings_1_0.bool_32) ? ((!this.settings_1_0.bool_33) ? this.settings_1_0.int_3 : this.settings_1_0.int_2) : Math.Min(this.settings_1_0.int_2, this.settings_1_0.int_3));
				this.int_7 = ((!this.settings_1_0.bool_33 || !this.settings_1_0.bool_32) ? ((!this.settings_1_0.bool_33) ? this.settings_1_0.int_5 : this.settings_1_0.int_4) : Math.Max(this.settings_1_0.int_4, this.settings_1_0.int_5));
				this.int_8 = this.settings_1_0.int_1;
				if (this.WebEmailOptions.SelectedIndex == 2 || list.Count != 0)
				{
					this.string_10 = "^\\D*(?:\\d\\D*){" + this.int_6.ToString() + ",}$";
					if (!this.panelProgress.Visible)
					{
						this.method_20(true);
					}
					if (this.settings_1_0.String_4 != null)
					{
						string text5 = Regex.Replace(this.settings_1_0.String_4, "\\t|\\n|\\r", " ");
						string[] array2 = text5.Split(new char[] { ' ' });
						this.list_1 = new List<string>();
						IEnumerable<string> enumerable3 = array2;
						Func<string, string> func3;
						if ((func3 = WebLeadExtactor.Class1.<>9__276_3) == null)
						{
							goto IL_0D15;
						}
						IL_0CC4:
						IEnumerable<string> enumerable4 = enumerable3.Select(func3);
						Func<string, bool> func4;
						if ((func4 = WebLeadExtactor.Class1.<>9__276_4) == null)
						{
							func4 = (WebLeadExtactor.Class1.<>9__276_4 = (string str) => str.Length > 0);
						}
						using (IEnumerator<string> enumerator = enumerable4.Where(func4).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								string text6 = enumerator.Current;
								this.list_1.Add(text6.ToLower());
							}
							goto IL_026B;
						}
						IL_0D15:
						func3 = (WebLeadExtactor.Class1.<>9__276_3 = (string em) => em.Trim());
						goto IL_0CC4;
					}
					IL_026B:
					string text7 = Regex.Replace(this.settings_1_0.String_11, "\\t|\\n|\\r", "\r");
					string[] array3 = text7.Split(new char[] { '\r' });
					if (this.list_3 != null && this.list_3.Any<string>())
					{
						this.list_3.Clear();
					}
					IEnumerable<string> enumerable5 = array3;
					Func<string, bool> func5;
					if ((func5 = WebLeadExtactor.Class1.<>9__276_5) == null)
					{
						func5 = (WebLeadExtactor.Class1.<>9__276_5 = (string reg) => reg != "");
					}
					foreach (string text8 in enumerable5.Where(func5))
					{
						this.list_3.Add(text8);
					}
					if (this.list_10 != null && this.list_10.Any<string>())
					{
						this.list_10.Clear();
					}
					string text9 = Regex.Replace(this.settings_1_0.String_5, "\\t| |\\n|\\r", "\r");
					string[] array4 = text9.Split(new char[] { '\r' });
					IEnumerable<string> enumerable6 = array4;
					Func<string, bool> func6;
					if ((func6 = WebLeadExtactor.Class1.<>9__276_6) == null)
					{
						func6 = (WebLeadExtactor.Class1.<>9__276_6 = (string cond) => cond != "");
					}
					foreach (string text10 in enumerable6.Where(func6))
					{
						this.list_10.Add(text10.Trim());
					}
					if (this.list_11 != null && this.list_11.Any<string>())
					{
						this.list_11.Clear();
					}
					text9 = Regex.Replace(this.settings_1_0.String_6, "\\t| |\\n|\\r", "\r");
					array4 = text9.Split(new char[] { '\r' });
					IEnumerable<string> enumerable7 = array4;
					Func<string, bool> func7;
					if ((func7 = WebLeadExtactor.Class1.<>9__276_7) == null)
					{
						func7 = (WebLeadExtactor.Class1.<>9__276_7 = (string cond) => cond != "");
					}
					foreach (string text11 in enumerable7.Where(func7))
					{
						this.list_11.Add(text11.Trim());
					}
					if (this.list_12 != null && this.list_12.Any<string>())
					{
						this.list_12.Clear();
					}
					text9 = Regex.Replace(this.settings_1_0.String_7, "\\t| |\\n|\\r", "\r");
					array4 = text9.Split(new char[] { '\r' });
					IEnumerable<string> enumerable8 = array4;
					Func<string, bool> func8;
					if ((func8 = WebLeadExtactor.Class1.<>9__276_8) == null)
					{
						func8 = (WebLeadExtactor.Class1.<>9__276_8 = (string cond) => cond != "");
					}
					foreach (string text12 in enumerable8.Where(func8))
					{
						this.list_12.Add(text12.Trim());
					}
					foreach (string text13 in this.list_12)
					{
						if (text13.StartsWith("0"))
						{
							this.bool_4 = true;
							break;
						}
					}
					foreach (string text14 in this.list_11)
					{
						if (text14.StartsWith("0"))
						{
							this.bool_5 = true;
							break;
						}
					}
					if (!WebLeadExtactor.bool_15 && this.settings_1_0.String_8 != null)
					{
						string text15 = Regex.Replace(this.settings_1_0.String_8, "\\t|\\n|\\r| ", "\r");
						string[] array5 = text15.Split(new char[] { '\r' });
						this.list_2 = new List<string>();
						IEnumerable<string> enumerable9 = array5;
						Func<string, string> func9;
						if ((func9 = WebLeadExtactor.Class1.<>9__276_9) == null)
						{
							goto IL_0EE0;
						}
						IL_0E8F:
						IEnumerable<string> enumerable10 = enumerable9.Select(func9);
						Func<string, bool> func10;
						if ((func10 = WebLeadExtactor.Class1.<>9__276_10) == null)
						{
							func10 = (WebLeadExtactor.Class1.<>9__276_10 = (string str) => str.Length > 0);
						}
						using (IEnumerator<string> enumerator8 = enumerable10.Where(func10).GetEnumerator())
						{
							while (enumerator8.MoveNext())
							{
								string text16 = enumerator8.Current;
								this.list_2.Add(text16.ToLower());
							}
							goto IL_0544;
						}
						IL_0EE0:
						func9 = (WebLeadExtactor.Class1.<>9__276_9 = (string em) => em.Trim());
						goto IL_0E8F;
					}
					IL_0544:
					if (this.list_17 != null && this.list_17.Any<string>())
					{
						this.list_17.Clear();
					}
					if (this.settings_1_0.String_9 != null)
					{
						string text17 = Regex.Replace(this.settings_1_0.String_9.ToLower(), "\\t|\\n|\\r", "\r");
						string[] array6 = text17.Split(new char[] { '\r' });
						IEnumerable<string> enumerable11 = array6;
						Func<string, string> func11;
						if ((func11 = WebLeadExtactor.Class1.<>9__276_11) == null)
						{
							func11 = (WebLeadExtactor.Class1.<>9__276_11 = (string uri) => uri.Trim().ToLower());
						}
						IEnumerable<string> enumerable12 = enumerable11.Select(func11);
						Func<string, bool> func12;
						if ((func12 = WebLeadExtactor.Class1.<>9__276_12) == null)
						{
							func12 = (WebLeadExtactor.Class1.<>9__276_12 = (string str) => str.Length > 0);
						}
						this.list_17 = enumerable12.Where(func12).ToList<string>();
					}
					if (!WebLeadExtactor.bool_15)
					{
						if (this.list_18 != null && this.list_18.Any<string>())
						{
							this.list_18.Clear();
						}
						if (this.settings_1_0.String_10 != null)
						{
							string text18 = Regex.Replace(this.settings_1_0.String_10.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array7 = text18.Split(new char[] { '\r' });
							IEnumerable<string> enumerable13 = array7;
							Func<string, string> func13;
							if ((func13 = WebLeadExtactor.Class1.<>9__276_13) == null)
							{
								func13 = (WebLeadExtactor.Class1.<>9__276_13 = (string uri) => uri.Trim().ToLower());
							}
							IEnumerable<string> enumerable14 = enumerable13.Select(func13);
							Func<string, bool> func14;
							if ((func14 = WebLeadExtactor.Class1.<>9__276_14) == null)
							{
								func14 = (WebLeadExtactor.Class1.<>9__276_14 = (string str) => str.Length > 0);
							}
							this.list_18 = enumerable14.Where(func14).ToList<string>();
						}
					}
					if (!string.IsNullOrEmpty(this.settings_1_0.string_25))
					{
						string[] array8 = this.settings_1_0.string_25.Split(new char[] { '!' });
						foreach (string text19 in array8)
						{
							if (text19.Trim().Length > 1 && !this.list_17.Contains(text19.Trim().ToLower()))
							{
								this.list_17.Add(text19.Trim().ToLower());
							}
						}
					}
					this.list_4.Clear();
					this.list_4.Add("(?<=Fax\\s*[No]{0,2}[Number]{0,6}\\s*[" + this.settings_1_0.string_15 + "]*\\s*)([0-9\\.\\-_:,]{4,20})");
					WebLeadExtactor.int_1 = 0;
					if (this.settings_1_0.bool_24)
					{
						try
						{
							File.WriteAllText(WebLeadExtactor.smethod_19("log.txt"), string.Empty);
							goto IL_05D3;
						}
						catch (Exception)
						{
							goto IL_05D3;
						}
						goto IL_1140;
					}
					IL_05D3:
					if (this.settings_1_0.string_24 != null)
					{
						goto IL_1140;
					}
					IL_05E6:
					string text20 = Regex.Replace(this.settings_1_0.String_14, "\\t| |\\n|\\r", "\r");
					string[] array10 = text20.Split(new char[] { '\r' });
					this.list_7.Clear();
					this.list_8.Clear();
					IEnumerable<string> enumerable15 = array10;
					Func<string, bool> func15;
					if ((func15 = WebLeadExtactor.Class1.<>9__276_17) == null)
					{
						func15 = (WebLeadExtactor.Class1.<>9__276_17 = (string line) => line.Trim().Length > 1);
					}
					foreach (string text21 in enumerable15.Where(func15))
					{
						string text22 = "";
						string text23 = "";
						bool flag3 = false;
						for (int j = 0; j < text21.Length; j++)
						{
							if (flag3 || text21[j] != '=' || j <= 0 || text21[j - 1] == '\\')
							{
								if (flag3)
								{
									text23 += text21[j].ToString();
								}
								else
								{
									text22 += text21[j].ToString();
								}
							}
							else
							{
								flag3 = true;
							}
						}
						this.list_7.Add(text22.Replace("\\=", "="));
						this.list_8.Add(text23.Replace("\\=", "="));
					}
					if (this.settings_1_0.String_13 != null)
					{
						this.list_9.Clear();
						string text24 = Regex.Replace(this.settings_1_0.String_13.ToLower(), "\\t|\\n|\\r", "\r");
						string[] array11 = text24.Split(new char[] { '\r' });
						IEnumerable<string> enumerable16 = array11;
						Func<string, string> func16;
						if ((func16 = WebLeadExtactor.Class1.<>9__276_18) == null)
						{
							func16 = (WebLeadExtactor.Class1.<>9__276_18 = (string uri) => uri.Trim());
						}
						IEnumerable<string> enumerable17 = enumerable16.Select(func16);
						Func<string, bool> func17;
						if ((func17 = WebLeadExtactor.Class1.<>9__276_19) == null)
						{
							func17 = (WebLeadExtactor.Class1.<>9__276_19 = (string str) => str.Length > 0);
						}
						this.list_9 = enumerable17.Where(func17).ToList<string>();
					}
					if (!WebLeadExtactor.bool_15)
					{
						if (this.list_19 != null && this.list_19.Any<string>())
						{
							this.list_19.Clear();
						}
						if (this.list_20 != null && this.list_20.Any<string>())
						{
							this.list_20.Clear();
						}
						if (this.settings_1_0.string_22 != null)
						{
							string text25 = Regex.Replace(this.settings_1_0.string_22.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array12 = text25.Split(new char[] { '\r' });
							IEnumerable<string> enumerable18 = array12;
							Func<string, string> func18;
							if ((func18 = WebLeadExtactor.Class1.<>9__276_20) == null)
							{
								func18 = (WebLeadExtactor.Class1.<>9__276_20 = (string uri) => uri);
							}
							IEnumerable<string> enumerable19 = enumerable18.Select(func18);
							Func<string, bool> func19;
							if ((func19 = WebLeadExtactor.Class1.<>9__276_21) == null)
							{
								func19 = (WebLeadExtactor.Class1.<>9__276_21 = (string str) => str.Length > 0);
							}
							List<string> list2 = enumerable19.Where(func19).ToList<string>();
							this.list_19 = ((!list2.Any<string>()) ? null : list2);
						}
						if (this.settings_1_0.string_23 != null)
						{
							string text26 = Regex.Replace(this.settings_1_0.string_23.ToLower(), "\\t|\\n|\\r", "\r");
							string[] array13 = text26.Split(new char[] { '\r' });
							IEnumerable<string> enumerable20 = array13;
							Func<string, string> func20;
							if ((func20 = WebLeadExtactor.Class1.<>9__276_22) == null)
							{
								func20 = (WebLeadExtactor.Class1.<>9__276_22 = (string uri) => uri);
							}
							IEnumerable<string> enumerable21 = enumerable20.Select(func20);
							Func<string, bool> func21;
							if ((func21 = WebLeadExtactor.Class1.<>9__276_23) == null)
							{
								func21 = (WebLeadExtactor.Class1.<>9__276_23 = (string str) => str.Length > 0);
							}
							List<string> list3 = enumerable21.Where(func21).ToList<string>();
							this.list_20 = ((!list3.Any<string>()) ? null : list3);
						}
					}
					this.txtParsingURL.Invoke(new MethodInvoker(delegate
					{
						this.method_27("Loading configurations settings and previous history. Please wait...");
					}));
					this.method_102();
					this.bool_1 = true;
					if (this.WebEmailOptions.SelectedIndex != 2)
					{
						this.bool_14 = false;
						this.bool_13 = true;
						this.method_104();
						if (this.int_11 != 0)
						{
							this.method_103();
							this.method_99();
						}
						else
						{
							this.method_92();
							this.method_103();
							this.method_99();
						}
						this.method_103();
						this.method_99();
						bool flag4 = false;
						int tab = this.WebEmailOptions.SelectedIndex;
						if (!this.settings_1_0.bool_39)
						{
							if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								flag4 = true;
							}
						}
						else if (this.int_10 != tab)
						{
							if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								flag4 = true;
							}
						}
						else
						{
							switch (this.WebEmailOptions.SelectedIndex)
							{
							case 0:
								if (!(this.string_5 != text2))
								{
									if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
									{
										flag4 = true;
									}
								}
								else if (this.long_0 <= 0L)
								{
									if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
									{
										flag4 = true;
									}
								}
								else
								{
									if (MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
									{
										flag4 = true;
									}
									this.string_5 = text2;
								}
								break;
							case 1:
							case 3:
								switch (this.int_4)
								{
								case 1:
									if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
									{
										flag4 = true;
									}
									break;
								case 2:
									if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
									{
										flag4 = true;
									}
									break;
								}
								break;
							}
						}
						if (!flag4)
						{
							try
							{
								this.streamWriter_0 = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("ErrorURLs.txt"), FileMode.Create), Encoding.UTF8);
								this.streamWriter_0.Close();
								this.streamWriter_0 = null;
								goto IL_082A;
							}
							catch (Exception)
							{
								goto IL_082A;
							}
							goto IL_1888;
						}
						IL_082A:
						if (this.settings_1_0.method_0())
						{
							goto IL_1888;
						}
						if (this.settings_1_0.bool_14)
						{
							this.method_2(false);
							if (this.list_0.Count > 0)
							{
								this.list_0[0].method_1(this.settings_1_0);
							}
						}
						IL_084A:
						this.iwebCrawler_0 = this.method_16(isSearchEngineEmailCrawling, flag4);
						if (isSearchEngineEmailCrawling)
						{
							this.iwebCrawler_0.SetKeywordsList(keywordsList);
						}
						this.thread_0 = new Thread(delegate
						{
							this.DoWorkOnBrowser(keywordsList, isSearchEngineEmailCrawling, this.iwebCrawler_0, tab, lActiveBrowserID);
						});
						this.thread_0.IsBackground = true;
						this.method_29();
						if (isSearchEngineEmailCrawling && this.settings_1_0.bool_16)
						{
							this.iwebCrawler_0.IsSearchEngineURLQEmpty(true, true);
							new Thread(delegate
							{
								this.iwebCrawler_0.SearchEngineURLThread();
							})
							{
								IsBackground = true
							}.Start();
						}
						this.thread_0.Start();
						WebLeadExtactor.bool_17 = false;
						WebLeadExtactor.int_21 = -1;
						this.iwebCrawler_0.SetCaptchaAppreared(false);
						this.int_10 = this.WebEmailOptions.SelectedIndex;
						if (this.settings_1_0.bool_10)
						{
							new Thread(new ThreadStart(this.method_114))
							{
								IsBackground = true
							}.Start();
						}
						int num = Convert.ToInt32(this.cmbParserThreads.SelectedItem);
						if (num < Convert.ToInt32(this.cmbNumProcesses.SelectedItem) / 5)
						{
							num = Convert.ToInt32(this.cmbNumProcesses.SelectedItem) / 5;
							this.cmbParserThreads.SelectedIndex = this.cmbParserThreads.Items.IndexOf(num.ToString());
						}
						for (int k = 0; k < num; k++)
						{
							new Thread(new ThreadStart(this.method_53))
							{
								IsBackground = true
							}.Start();
						}
						if (!isSearchEngineEmailCrawling)
						{
							this.iwebCrawler_0.IsSearchEngineURLQEmpty(true, true);
							goto IL_14F9;
						}
						goto IL_14F9;
						IL_1888:
						this.method_2(false);
						this.cmbNumProcesses.SelectedIndex = this.settings_1_0.int_11 - 1;
						if (this.list_0.Count > 0)
						{
							this.list_0[0].method_1(this.settings_1_0);
							goto IL_084A;
						}
						goto IL_084A;
					}
					else
					{
						if (this.int_11 == 0)
						{
							goto IL_159E;
						}
						this.method_103();
						this.method_99();
					}
					IL_14BD:
					this.bool_14 = true;
					this.bool_13 = false;
					this.thread_0 = new Thread(new ThreadStart(this.method_124));
					this.thread_0.IsBackground = true;
					this.thread_0.Start();
					IL_14F9:
					this.method_67(3);
					this.thread_1 = new Thread(new ThreadStart(this.method_13));
					this.thread_1.IsBackground = true;
					this.thread_1.Start();
					new Thread(new ThreadStart(this.method_98))
					{
						IsBackground = true
					}.Start();
					using (IEnumerator enumerator10 = this.WebEmailOptions.Controls.GetEnumerator())
					{
						while (enumerator10.MoveNext())
						{
							object obj = enumerator10.Current;
							Control control = (Control)obj;
							control.Enabled = false;
						}
						goto IL_19F6;
					}
					goto IL_159E;
					IL_19F6:
					this.method_96(false);
					return;
					IL_159E:
					this.method_92();
					this.method_103();
					this.method_99();
					goto IL_14BD;
					IL_1140:
					if (this.list_15 == null)
					{
						this.list_15 = new List<string>();
					}
					string text27 = Regex.Replace(this.settings_1_0.string_24.ToLower(), "\\t|\\n|\\r", "\r");
					string[] array14 = text27.Split(new char[] { '\r' });
					IEnumerable<string> enumerable22 = array14;
					Func<string, string> func22;
					if ((func22 = WebLeadExtactor.Class1.<>9__276_15) == null)
					{
						func22 = (WebLeadExtactor.Class1.<>9__276_15 = (string uri) => uri.Trim());
					}
					IEnumerable<string> enumerable23 = enumerable22.Select(func22);
					Func<string, bool> func23;
					if ((func23 = WebLeadExtactor.Class1.<>9__276_16) == null)
					{
						func23 = (WebLeadExtactor.Class1.<>9__276_16 = (string str) => str.Length > 0);
					}
					List<string> list4 = enumerable23.Where(func23).ToList<string>();
					if (!list4.Any<string>())
					{
						this.list_15 = null;
						goto IL_05E6;
					}
					this.list_15.AddRange(list4);
					goto IL_05E6;
				}
				else
				{
					MessageBox.Show("URL List is empty.");
				}
			}
			else
			{
				MessageBox.Show(this, "Please display the page in the search from where you want to start extraction.", "Search Page");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception: " + ex.Message + Environment.NewLine + ex.StackTrace);
		}
	}

	private void toolStripButtonSearch_Click(object sender, EventArgs e)
	{
		try
		{
			WebLeadExtactor.bool_9 = false;
			this.bool_16 = false;
			if (!(this.toolStripButtonSearch.Text == "Stop Search"))
			{
				this.short_2 = 0;
				if (!(AutoSavePath.string_0 == "") || this.method_59())
				{
					if (this.bool_19 || !this.method_79(0))
					{
						this.panelProgress.Invoke(new MethodInvoker(delegate
						{
							this.panelProgress.Left = (this.panelProgress.Parent.Width - this.panelProgress.Width) / 2;
							this.panelProgress.Top = (this.panelProgress.Parent.Height - this.panelProgress.Height) / 2;
						}));
						this.bool_3 = false;
						bool flag = false;
						if (this.crawler_0.IsInternetAvailable() != 0 || this.WebEmailOptions.SelectedIndex == 2)
						{
							if (this.settings_1_0.method_7())
							{
								if (!this.panelBrowserContainer.Visible)
								{
									List<string> uriList = new List<string>();
									List<string> list = new List<string>();
									bool isSearchEngineEmailCrawling = false;
									this.int_6 = ((this.settings_1_0.int_3 <= this.settings_1_0.int_2) ? this.settings_1_0.int_3 : this.settings_1_0.int_2);
									this.int_7 = ((this.settings_1_0.int_5 <= this.settings_1_0.int_4) ? this.settings_1_0.int_4 : this.settings_1_0.int_5);
									string text = "";
									if (this.list_15 != null && this.list_15.Any<string>())
									{
										this.list_15.Clear();
									}
									WebLeadExtactor.bool_8 = false;
									this.bool_12 = false;
									this.list_13 = null;
									this.list_14 = null;
									switch (this.WebEmailOptions.SelectedIndex)
									{
									case 0:
									{
										if (this.listBoxKeywords.Items.Count < 1)
										{
											MessageBox.Show("Please add Keywords to search Contacts.");
											return;
										}
										if (this.listBoxSearchEngine.CheckedItems.Count == 0)
										{
											MessageBox.Show("Please select one or more search engines from search engine list.");
											return;
										}
										using (IEnumerator enumerator = this.listBoxSearchEngine.CheckedItems.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												ListViewItem listItem = (ListViewItem)enumerator.Current;
												if (listItem.SubItems[0].Text.IndexOf("Bing", StringComparison.OrdinalIgnoreCase) < 0)
												{
													if (listItem.SubItems[0].Text.IndexOf("Google", StringComparison.OrdinalIgnoreCase) < 0)
													{
														if (listItem.SubItems[0].Text.IndexOf("Yahoo", StringComparison.OrdinalIgnoreCase) < 0)
														{
															if (listItem.SubItems[0].Text.IndexOf("ASk", StringComparison.OrdinalIgnoreCase) < 0)
															{
																if (listItem.SubItems[0].Text.IndexOf("Baidu", StringComparison.OrdinalIgnoreCase) < 0)
																{
																	if (listItem.SubItems[0].Text.IndexOf("Mail", StringComparison.OrdinalIgnoreCase) < 0)
																	{
																		if (listItem.SubItems[0].Text.IndexOf("Yandex", StringComparison.OrdinalIgnoreCase) < 0)
																		{
																			if (listItem.SubItems[0].Text.IndexOf("Rambler", StringComparison.OrdinalIgnoreCase) >= 0)
																			{
																				List<string> uriList10 = uriList;
																				IEnumerable<ListViewItem> enumerable = this.listBoxKeywords.Items.Cast<ListViewItem>();
																				Func<ListViewItem, bool> func;
																				if ((func = WebLeadExtactor.Class1.<>9__277_17) == null)
																				{
																					func = (WebLeadExtactor.Class1.<>9__277_17 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
																				}
																				uriList10.AddRange(from item in enumerable.Where(func)
																					select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty));
																			}
																		}
																		else
																		{
																			List<string> uriList2 = uriList;
																			IEnumerable<ListViewItem> enumerable2 = this.listBoxKeywords.Items.Cast<ListViewItem>();
																			Func<ListViewItem, bool> func2;
																			if ((func2 = WebLeadExtactor.Class1.<>9__277_15) == null)
																			{
																				func2 = (WebLeadExtactor.Class1.<>9__277_15 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
																			}
																			uriList2.AddRange(from item in enumerable2.Where(func2)
																				select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace(" ", "%20").Replace("%page%", "0")
																					.Replace("\0", string.Empty));
																		}
																	}
																	else
																	{
																		List<string> uriList3 = uriList;
																		IEnumerable<ListViewItem> enumerable3 = this.listBoxKeywords.Items.Cast<ListViewItem>();
																		Func<ListViewItem, bool> func3;
																		if ((func3 = WebLeadExtactor.Class1.<>9__277_13) == null)
																		{
																			func3 = (WebLeadExtactor.Class1.<>9__277_13 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
																		}
																		uriList3.AddRange(from item in enumerable3.Where(func3)
																			select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty));
																	}
																}
																else
																{
																	List<string> uriList4 = uriList;
																	IEnumerable<ListViewItem> enumerable4 = this.listBoxKeywords.Items.Cast<ListViewItem>();
																	Func<ListViewItem, bool> func4;
																	if ((func4 = WebLeadExtactor.Class1.<>9__277_11) == null)
																	{
																		func4 = (WebLeadExtactor.Class1.<>9__277_11 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
																	}
																	uriList4.AddRange(from item in enumerable4.Where(func4)
																		select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty));
																}
															}
															else
															{
																List<string> uriList5 = uriList;
																IEnumerable<ListViewItem> enumerable5 = this.listBoxKeywords.Items.Cast<ListViewItem>();
																Func<ListViewItem, bool> func5;
																if ((func5 = WebLeadExtactor.Class1.<>9__277_9) == null)
																{
																	func5 = (WebLeadExtactor.Class1.<>9__277_9 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
																}
																uriList5.AddRange(from item in enumerable5.Where(func5)
																	select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty));
															}
														}
														else
														{
															List<string> uriList6 = uriList;
															IEnumerable<ListViewItem> enumerable6 = this.listBoxKeywords.Items.Cast<ListViewItem>();
															Func<ListViewItem, bool> func6;
															if ((func6 = WebLeadExtactor.Class1.<>9__277_7) == null)
															{
																func6 = (WebLeadExtactor.Class1.<>9__277_7 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
															}
															uriList6.AddRange(from item in enumerable6.Where(func6)
																select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("%linksnum%", "100")
																	.Replace("\0", string.Empty));
														}
													}
													else
													{
														List<string> uriList7 = uriList;
														IEnumerable<ListViewItem> enumerable7 = this.listBoxKeywords.Items.Cast<ListViewItem>();
														Func<ListViewItem, bool> func7;
														if ((func7 = WebLeadExtactor.Class1.<>9__277_5) == null)
														{
															func7 = (WebLeadExtactor.Class1.<>9__277_5 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
														}
														uriList7.AddRange(from item in enumerable7.Where(func7)
															select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, true))).Replace("%page%", "0").Replace("%linksnum%", "100")
																.Replace("\0", string.Empty));
													}
												}
												else
												{
													List<string> uriList8 = uriList;
													IEnumerable<ListViewItem> enumerable8 = this.listBoxKeywords.Items.Cast<ListViewItem>();
													Func<ListViewItem, bool> func8;
													if ((func8 = WebLeadExtactor.Class1.<>9__277_3) == null)
													{
														func8 = (WebLeadExtactor.Class1.<>9__277_3 = (ListViewItem item) => item.SubItems[0].Text.Trim().Length > 0);
													}
													uriList8.AddRange(from item in enumerable8.Where(func8)
														select listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.method_88(item, false))).Replace("%page%", "1").Replace("\0", string.Empty));
												}
											}
										}
										Regex regex = new Regex("[^a-zA-Z0-9 -:=]");
										for (int i = 0; i < this.listBoxKeywords.Items.Count; i++)
										{
											if (this.list_14 == null)
											{
												this.list_14 = new List<string>();
											}
											if (this.checkBoxMustMathKeyword.Checked)
											{
												if (this.matchRegionalSettings_0.method_0() && this.listBoxKeywords.Items[i].SubItems[2].Text != null && this.listBoxKeywords.Items[i].SubItems[2].Text.Trim().Length > 0 && !this.list_14.Contains(regex.Replace(this.listBoxKeywords.Items[i].SubItems[2].Text.Replace("\"", ""), "").Trim()))
												{
													this.list_14.Add(regex.Replace(this.listBoxKeywords.Items[i].SubItems[2].Text.Replace("\"", ""), "").Trim());
												}
												if (this.matchRegionalSettings_0.method_1() && this.listBoxKeywords.Items[i].SubItems[3].Text != null && this.listBoxKeywords.Items[i].SubItems[3].Text.Trim().Length > 0 && !this.list_14.Contains(regex.Replace(this.listBoxKeywords.Items[i].SubItems[3].Text.Replace("\"", ""), "").Trim()))
												{
													this.list_14.Add(regex.Replace(this.listBoxKeywords.Items[i].SubItems[3].Text.Replace("\"", ""), "").Trim());
												}
												if (this.matchRegionalSettings_0.method_2() && this.listBoxKeywords.Items[i].SubItems[4].Text != null && this.listBoxKeywords.Items[i].SubItems[4].Text.Trim().Length > 0 && !this.list_14.Contains(regex.Replace(this.listBoxKeywords.Items[i].SubItems[4].Text.Replace("\"", ""), "").Trim()))
												{
													this.list_14.Add(regex.Replace(this.listBoxKeywords.Items[i].SubItems[4].Text.Replace("\"", ""), "").Trim());
												}
												if (this.matchRegionalSettings_0.method_3() && this.listBoxKeywords.Items[i].SubItems[5].Text != null && this.listBoxKeywords.Items[i].SubItems[5].Text.Trim().Length > 0 && !this.list_14.Contains(regex.Replace(this.listBoxKeywords.Items[i].SubItems[5].Text.Replace("\"", ""), "").Trim()))
												{
													this.list_14.Add(regex.Replace(this.listBoxKeywords.Items[i].SubItems[5].Text.Replace("\"", ""), "").Trim());
												}
											}
											if (this.listBoxKeywords.Items[i].SubItems[0].Text != "")
											{
												string text2 = this.method_88(this.listBoxKeywords.Items[i], true);
												if (!list.Contains(text2))
												{
													text += text2;
													list.Add(text2);
												}
											}
										}
										if (this.checkBoxMustMathKeyword.Checked)
										{
											string text3 = this.matchRegionalSettings_0.method_8().Trim();
											if (text3 != "")
											{
												string text4 = Regex.Replace(text3.ToLower(), "\\t|\\n|\\r", "\r");
												string[] array = text4.Split(new char[] { '\r' });
												IEnumerable<string> enumerable9 = array;
												Func<string, string> func9;
												if ((func9 = WebLeadExtactor.Class1.<>9__277_19) == null)
												{
													func9 = (WebLeadExtactor.Class1.<>9__277_19 = (string uri) => uri.Trim());
												}
												IEnumerable<string> enumerable10 = enumerable9.Select(func9);
												Func<string, bool> func10;
												if ((func10 = WebLeadExtactor.Class1.<>9__277_20) == null)
												{
													func10 = (WebLeadExtactor.Class1.<>9__277_20 = (string str) => str.Length > 0);
												}
												this.list_13 = enumerable10.Where(func10).ToList<string>();
											}
										}
										if (this.list_14 != null && this.list_14.Count <= 0)
										{
											this.list_14 = null;
										}
										if (this.list_13 != null && this.list_13.Count <= 0)
										{
											this.list_13 = null;
										}
										isSearchEngineEmailCrawling = true;
										break;
									}
									case 1:
									{
										List<string> uriList9 = uriList;
										IEnumerable<ListViewItem> enumerable11 = this.listURL.Items.Cast<ListViewItem>();
										Func<ListViewItem, string> func11;
										if ((func11 = WebLeadExtactor.Class1.<>9__277_2) == null)
										{
											func11 = (WebLeadExtactor.Class1.<>9__277_2 = (ListViewItem item) => item.SubItems[0].Text);
										}
										uriList9.AddRange(enumerable11.Select(func11));
										break;
									}
									}
									this.list_5.Clear();
									this.list_6.Clear();
									if (!WebLeadExtactor.bool_15)
									{
										if (!this.settings_1_0.bool_8)
										{
											goto IL_01C1;
										}
									}
									bool flag2;
									if (this.settings_1_0.String_5.Trim().Length == 0 && this.settings_1_0.String_6.Trim().Length == 0)
									{
										flag2 = this.settings_1_0.String_7.Trim().Length == 0;
										goto IL_01C2;
									}
									IL_01C1:
									flag2 = false;
									IL_01C2:
									if (flag2)
									{
										MessageBox.Show("Please select the country for which you want to extract the phone numbers. To get best results country code and area codes are must", "Configurations", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
										this.settings_1_0.method_10(1);
										this.settings_1_0.ShowDialog();
										if (this.settings_1_0.String_5.Trim().Length == 0 && this.settings_1_0.String_6.Trim().Length == 0 && this.settings_1_0.String_7.Trim().Length == 0)
										{
											MessageBox.Show("You have not added country codes, area codes and software cannot extract without codes", "Configurations", MessageBoxButtons.OK, MessageBoxIcon.Hand);
											return;
										}
									}
									this.int_6 = ((!this.settings_1_0.bool_33 || !this.settings_1_0.bool_32) ? ((!this.settings_1_0.bool_33) ? this.settings_1_0.int_3 : this.settings_1_0.int_2) : Math.Min(this.settings_1_0.int_2, this.settings_1_0.int_3));
									this.int_7 = ((!this.settings_1_0.bool_33 || !this.settings_1_0.bool_32) ? ((!this.settings_1_0.bool_33) ? this.settings_1_0.int_5 : this.settings_1_0.int_4) : Math.Max(this.settings_1_0.int_4, this.settings_1_0.int_5));
									this.int_8 = this.settings_1_0.int_1;
									if (this.WebEmailOptions.SelectedIndex == 2 || uriList.Count != 0)
									{
										this.string_10 = "^\\D*(?:\\d\\D*){" + this.int_6.ToString() + ",}$";
										if (!this.panelProgress.Visible)
										{
											this.method_20(true);
										}
										if (this.settings_1_0.String_4 != null)
										{
											string text5 = Regex.Replace(this.settings_1_0.String_4, "\\t|\\n|\\r", " ");
											string[] array2 = text5.Split(new char[] { ' ' });
											this.list_1 = new List<string>();
											IEnumerable<string> enumerable12 = array2;
											Func<string, string> func12;
											if ((func12 = WebLeadExtactor.Class1.<>9__277_21) == null)
											{
												goto IL_189B;
											}
											IL_184A:
											IEnumerable<string> enumerable13 = enumerable12.Select(func12);
											Func<string, bool> func13;
											if ((func13 = WebLeadExtactor.Class1.<>9__277_22) == null)
											{
												func13 = (WebLeadExtactor.Class1.<>9__277_22 = (string str) => str.Length > 0);
											}
											using (IEnumerator<string> enumerator2 = enumerable13.Where(func13).GetEnumerator())
											{
												while (enumerator2.MoveNext())
												{
													string text6 = enumerator2.Current;
													this.list_1.Add(text6.ToLower());
												}
												goto IL_0299;
											}
											IL_189B:
											func12 = (WebLeadExtactor.Class1.<>9__277_21 = (string em) => em.Trim());
											goto IL_184A;
										}
										IL_0299:
										string text7 = Regex.Replace(this.settings_1_0.String_11, "\\t|\\n|\\r", "\r");
										string[] array3 = text7.Split(new char[] { '\r' });
										if (this.list_3 != null && this.list_3.Any<string>())
										{
											this.list_3.Clear();
										}
										IEnumerable<string> enumerable14 = array3;
										Func<string, bool> func14;
										if ((func14 = WebLeadExtactor.Class1.<>9__277_23) == null)
										{
											func14 = (WebLeadExtactor.Class1.<>9__277_23 = (string reg) => reg != "");
										}
										foreach (string text8 in enumerable14.Where(func14))
										{
											this.list_3.Add(text8);
										}
										if (this.list_10 != null && this.list_10.Any<string>())
										{
											this.list_10.Clear();
										}
										string text9 = Regex.Replace(this.settings_1_0.String_5, "\\t| |\\n|\\r", "\r");
										string[] array4 = text9.Split(new char[] { '\r' });
										IEnumerable<string> enumerable15 = array4;
										Func<string, bool> func15;
										if ((func15 = WebLeadExtactor.Class1.<>9__277_24) == null)
										{
											func15 = (WebLeadExtactor.Class1.<>9__277_24 = (string cond) => cond != "");
										}
										foreach (string text10 in enumerable15.Where(func15))
										{
											this.list_10.Add(text10.Trim());
										}
										if (this.list_11 != null && this.list_11.Any<string>())
										{
											this.list_11.Clear();
										}
										text9 = Regex.Replace(this.settings_1_0.String_6, "\\t| |\\n|\\r", "\r");
										array4 = text9.Split(new char[] { '\r' });
										IEnumerable<string> enumerable16 = array4;
										Func<string, bool> func16;
										if ((func16 = WebLeadExtactor.Class1.<>9__277_25) == null)
										{
											func16 = (WebLeadExtactor.Class1.<>9__277_25 = (string cond) => cond != "");
										}
										foreach (string text11 in enumerable16.Where(func16))
										{
											this.list_11.Add(text11.Trim());
										}
										if (this.list_12 != null && this.list_12.Any<string>())
										{
											this.list_12.Clear();
										}
										text9 = Regex.Replace(this.settings_1_0.String_7, "\\t| |\\n|\\r", "\r");
										array4 = text9.Split(new char[] { '\r' });
										IEnumerable<string> enumerable17 = array4;
										Func<string, bool> func17;
										if ((func17 = WebLeadExtactor.Class1.<>9__277_26) == null)
										{
											func17 = (WebLeadExtactor.Class1.<>9__277_26 = (string cond) => cond != "");
										}
										foreach (string text12 in enumerable17.Where(func17))
										{
											this.list_12.Add(text12.Trim());
										}
										foreach (string text13 in this.list_12)
										{
											if (text13.StartsWith("0"))
											{
												this.bool_4 = true;
												break;
											}
										}
										foreach (string text14 in this.list_11)
										{
											if (text14.StartsWith("0"))
											{
												this.bool_5 = true;
												break;
											}
										}
										if (!WebLeadExtactor.bool_15 && this.settings_1_0.String_8 != null)
										{
											string text15 = Regex.Replace(this.settings_1_0.String_8, "\\t|\\n|\\r| ", "\r");
											string[] array5 = text15.Split(new char[] { '\r' });
											this.list_2 = new List<string>();
											IEnumerable<string> enumerable18 = array5;
											Func<string, string> func18;
											if ((func18 = WebLeadExtactor.Class1.<>9__277_27) == null)
											{
												goto IL_1A66;
											}
											IL_1A15:
											IEnumerable<string> enumerable19 = enumerable18.Select(func18);
											Func<string, bool> func19;
											if ((func19 = WebLeadExtactor.Class1.<>9__277_28) == null)
											{
												func19 = (WebLeadExtactor.Class1.<>9__277_28 = (string str) => str.Length > 0);
											}
											using (IEnumerator<string> enumerator9 = enumerable19.Where(func19).GetEnumerator())
											{
												while (enumerator9.MoveNext())
												{
													string text16 = enumerator9.Current;
													this.list_2.Add(text16.ToLower());
												}
												goto IL_0572;
											}
											IL_1A66:
											func18 = (WebLeadExtactor.Class1.<>9__277_27 = (string em) => em.Trim());
											goto IL_1A15;
										}
										IL_0572:
										if (this.list_17 != null && this.list_17.Any<string>())
										{
											this.list_17.Clear();
										}
										if (this.settings_1_0.String_9 != null)
										{
											string text17 = Regex.Replace(this.settings_1_0.String_9.ToLower(), "\\t|\\n|\\r", "\r");
											string[] array6 = text17.Split(new char[] { '\r' });
											IEnumerable<string> enumerable20 = array6;
											Func<string, string> func20;
											if ((func20 = WebLeadExtactor.Class1.<>9__277_29) == null)
											{
												func20 = (WebLeadExtactor.Class1.<>9__277_29 = (string uri) => uri.Trim().ToLower());
											}
											IEnumerable<string> enumerable21 = enumerable20.Select(func20);
											Func<string, bool> func21;
											if ((func21 = WebLeadExtactor.Class1.<>9__277_30) == null)
											{
												func21 = (WebLeadExtactor.Class1.<>9__277_30 = (string str) => str.Length > 0);
											}
											this.list_17 = enumerable21.Where(func21).ToList<string>();
										}
										if (!WebLeadExtactor.bool_15)
										{
											if (this.list_18 != null && this.list_18.Any<string>())
											{
												this.list_18.Clear();
											}
											if (this.settings_1_0.String_10 != null)
											{
												string text18 = Regex.Replace(this.settings_1_0.String_10.ToLower(), "\\t|\\n|\\r", "\r");
												string[] array7 = text18.Split(new char[] { '\r' });
												IEnumerable<string> enumerable22 = array7;
												Func<string, string> func22;
												if ((func22 = WebLeadExtactor.Class1.<>9__277_31) == null)
												{
													func22 = (WebLeadExtactor.Class1.<>9__277_31 = (string uri) => uri.Trim().ToLower());
												}
												IEnumerable<string> enumerable23 = enumerable22.Select(func22);
												Func<string, bool> func23;
												if ((func23 = WebLeadExtactor.Class1.<>9__277_32) == null)
												{
													func23 = (WebLeadExtactor.Class1.<>9__277_32 = (string str) => str.Length > 0);
												}
												this.list_18 = enumerable23.Where(func23).ToList<string>();
											}
										}
										if (!string.IsNullOrEmpty(this.settings_1_0.string_25))
										{
											string[] array8 = this.settings_1_0.string_25.Split(new char[] { '!' });
											foreach (string text19 in array8)
											{
												if (text19.Trim().Length > 1 && !this.list_17.Contains(text19.Trim().ToLower()))
												{
													this.list_17.Add(text19.Trim().ToLower());
												}
											}
										}
										this.list_4.Clear();
										this.list_4.Add("(?<=Fax\\s*[No]{0,2}[Number]{0,6}\\s*[" + this.settings_1_0.string_15 + "]*\\s*)([0-9\\.\\-_:,]{4,20})");
										WebLeadExtactor.int_1 = 0;
										if (this.settings_1_0.bool_24)
										{
											try
											{
												File.WriteAllText(WebLeadExtactor.smethod_19("log.txt"), string.Empty);
												goto IL_0601;
											}
											catch (Exception)
											{
												goto IL_0601;
											}
											goto IL_1CC6;
										}
										IL_0601:
										if (this.settings_1_0.string_24 != null)
										{
											goto IL_1CC6;
										}
										IL_0614:
										string text20 = Regex.Replace(this.settings_1_0.String_14, "\\t| |\\n|\\r", "\r");
										string[] array10 = text20.Split(new char[] { '\r' });
										this.list_7.Clear();
										this.list_8.Clear();
										IEnumerable<string> enumerable24 = array10;
										Func<string, bool> func24;
										if ((func24 = WebLeadExtactor.Class1.<>9__277_35) == null)
										{
											func24 = (WebLeadExtactor.Class1.<>9__277_35 = (string line) => line.Trim().Length > 1);
										}
										foreach (string text21 in enumerable24.Where(func24))
										{
											string text22 = "";
											string text23 = "";
											bool flag3 = false;
											for (int k = 0; k < text21.Length; k++)
											{
												if (flag3 || text21[k] != '=' || k <= 0 || text21[k - 1] == '\\')
												{
													if (flag3)
													{
														text23 += text21[k].ToString();
													}
													else
													{
														text22 += text21[k].ToString();
													}
												}
												else
												{
													flag3 = true;
												}
											}
											this.list_7.Add(text22.Replace("\\=", "="));
											this.list_8.Add(text23.Replace("\\=", "="));
										}
										if (this.settings_1_0.String_13 != null)
										{
											this.list_9.Clear();
											string text24 = Regex.Replace(this.settings_1_0.String_13.ToLower(), "\\t|\\n|\\r", "\r");
											string[] array11 = text24.Split(new char[] { '\r' });
											IEnumerable<string> enumerable25 = array11;
											Func<string, string> func25;
											if ((func25 = WebLeadExtactor.Class1.<>9__277_36) == null)
											{
												func25 = (WebLeadExtactor.Class1.<>9__277_36 = (string uri) => uri.Trim());
											}
											IEnumerable<string> enumerable26 = enumerable25.Select(func25);
											Func<string, bool> func26;
											if ((func26 = WebLeadExtactor.Class1.<>9__277_37) == null)
											{
												func26 = (WebLeadExtactor.Class1.<>9__277_37 = (string str) => str.Length > 0);
											}
											this.list_9 = enumerable26.Where(func26).ToList<string>();
										}
										if (!WebLeadExtactor.bool_15)
										{
											if (this.list_19 != null && this.list_19.Any<string>())
											{
												this.list_19.Clear();
											}
											if (this.list_20 != null && this.list_20.Any<string>())
											{
												this.list_20.Clear();
											}
											if (this.settings_1_0.string_22 != null)
											{
												string text25 = Regex.Replace(this.settings_1_0.string_22.ToLower(), "\\t|\\n|\\r", "\r");
												string[] array12 = text25.Split(new char[] { '\r' });
												IEnumerable<string> enumerable27 = array12;
												Func<string, string> func27;
												if ((func27 = WebLeadExtactor.Class1.<>9__277_38) == null)
												{
													func27 = (WebLeadExtactor.Class1.<>9__277_38 = (string uri) => uri);
												}
												IEnumerable<string> enumerable28 = enumerable27.Select(func27);
												Func<string, bool> func28;
												if ((func28 = WebLeadExtactor.Class1.<>9__277_39) == null)
												{
													func28 = (WebLeadExtactor.Class1.<>9__277_39 = (string str) => str.Length > 0);
												}
												List<string> list2 = enumerable28.Where(func28).ToList<string>();
												this.list_19 = ((!list2.Any<string>()) ? null : list2);
											}
											if (this.settings_1_0.string_23 != null)
											{
												string text26 = Regex.Replace(this.settings_1_0.string_23.ToLower(), "\\t|\\n|\\r", "\r");
												string[] array13 = text26.Split(new char[] { '\r' });
												IEnumerable<string> enumerable29 = array13;
												Func<string, string> func29;
												if ((func29 = WebLeadExtactor.Class1.<>9__277_40) == null)
												{
													func29 = (WebLeadExtactor.Class1.<>9__277_40 = (string uri) => uri);
												}
												IEnumerable<string> enumerable30 = enumerable29.Select(func29);
												Func<string, bool> func30;
												if ((func30 = WebLeadExtactor.Class1.<>9__277_41) == null)
												{
													func30 = (WebLeadExtactor.Class1.<>9__277_41 = (string str) => str.Length > 0);
												}
												List<string> list3 = enumerable30.Where(func30).ToList<string>();
												this.list_20 = ((!list3.Any<string>()) ? null : list3);
											}
										}
										this.txtParsingURL.Invoke(new MethodInvoker(delegate
										{
											this.method_27("Loading configurations settings and previous history. Please wait...");
										}));
										this.method_102();
										this.bool_1 = true;
										if (this.WebEmailOptions.SelectedIndex != 2)
										{
											this.bool_14 = false;
											this.bool_13 = true;
											this.method_104();
											if (this.int_11 != 0)
											{
												this.method_103();
												this.method_99();
											}
											else
											{
												this.method_92();
												this.method_103();
												this.method_99();
											}
											this.method_103();
											this.method_99();
											int tab = this.WebEmailOptions.SelectedIndex;
											if (!this.settings_1_0.bool_39)
											{
												if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
												{
													flag = true;
												}
											}
											else if (this.int_10 != tab)
											{
												if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
												{
													flag = true;
												}
											}
											else
											{
												switch (this.WebEmailOptions.SelectedIndex)
												{
												case 0:
													if (!(this.string_5 != text))
													{
														if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
														{
															flag = true;
														}
													}
													else if (this.long_0 <= 0L)
													{
														if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
														{
															flag = true;
														}
													}
													else
													{
														if (MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
														{
															flag = true;
														}
														this.string_5 = text;
													}
													break;
												case 1:
												case 3:
													switch (this.int_4)
													{
													case 1:
														if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
														{
															flag = true;
														}
														break;
													case 2:
														if (this.long_0 > 0L && MessageBox.Show("In the last search there were " + this.long_0.ToString() + " pages in the queque to crawl. Would you like to keep this list of pages instead of recrawling links again?", "Extractor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
														{
															flag = true;
														}
														break;
													}
													break;
												}
											}
											if (!flag)
											{
												try
												{
													this.streamWriter_0 = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("ErrorURLs.txt"), FileMode.Create), Encoding.UTF8);
													this.streamWriter_0.Close();
													this.streamWriter_0 = null;
													goto IL_0854;
												}
												catch (Exception)
												{
													goto IL_0854;
												}
												goto IL_2405;
											}
											IL_0854:
											if (this.settings_1_0.method_0())
											{
												goto IL_2405;
											}
											if (this.settings_1_0.bool_14)
											{
												this.method_2(false);
												if (this.list_0.Count > 0)
												{
													this.list_0[0].method_1(this.settings_1_0);
												}
											}
											IL_0874:
											this.iwebCrawler_0 = this.method_16(isSearchEngineEmailCrawling, flag);
											if (isSearchEngineEmailCrawling)
											{
												this.iwebCrawler_0.SetKeywordsList(list);
											}
											this.thread_0 = new Thread(delegate
											{
												this.DoWork(uriList, isSearchEngineEmailCrawling, this.iwebCrawler_0, tab);
											});
											this.thread_0.IsBackground = true;
											this.method_29();
											if (isSearchEngineEmailCrawling && this.settings_1_0.bool_16)
											{
												this.iwebCrawler_0.IsSearchEngineURLQEmpty(true, true);
												new Thread(delegate
												{
													this.iwebCrawler_0.SearchEngineURLThread();
												})
												{
													IsBackground = true
												}.Start();
											}
											this.thread_0.Start();
											WebLeadExtactor.bool_17 = false;
											WebLeadExtactor.int_21 = -1;
											this.iwebCrawler_0.SetCaptchaAppreared(false);
											this.int_10 = this.WebEmailOptions.SelectedIndex;
											if (this.settings_1_0.bool_10)
											{
												new Thread(new ThreadStart(this.method_114))
												{
													IsBackground = true
												}.Start();
											}
											if (this.method_91(this.cmbNumProcesses.SelectedItem.ToString()))
											{
												Convert.ToInt32(this.cmbNumProcesses.SelectedItem);
											}
											if (!isSearchEngineEmailCrawling)
											{
												if (this.method_91(this.cmbNumProcesses.SelectedItem.ToString()))
												{
													Convert.ToInt32(this.cmbNumProcesses.SelectedItem);
												}
											}
											int num = Convert.ToInt32(this.cmbParserThreads.SelectedItem);
											if (num < Convert.ToInt32(this.cmbNumProcesses.SelectedItem) / 5)
											{
												num = Convert.ToInt32(this.cmbNumProcesses.SelectedItem) / 5;
												this.cmbParserThreads.SelectedIndex = this.cmbParserThreads.Items.IndexOf(num.ToString());
											}
											for (int l = 0; l < num; l++)
											{
												new Thread(new ThreadStart(this.method_53))
												{
													IsBackground = true
												}.Start();
											}
											if (!isSearchEngineEmailCrawling)
											{
												this.iwebCrawler_0.IsSearchEngineURLQEmpty(true, true);
												goto IL_207F;
											}
											goto IL_207F;
											IL_2405:
											this.method_2(false);
											this.cmbNumProcesses.SelectedIndex = this.settings_1_0.int_11 - 1;
											if (this.list_0.Count > 0)
											{
												this.list_0[0].method_1(this.settings_1_0);
												goto IL_0874;
											}
											goto IL_0874;
										}
										else
										{
											if (this.int_11 == 0)
											{
												goto IL_2124;
											}
											this.method_103();
											this.method_99();
										}
										IL_2043:
										this.bool_14 = true;
										this.bool_13 = false;
										this.thread_0 = new Thread(new ThreadStart(this.method_124));
										this.thread_0.IsBackground = true;
										this.thread_0.Start();
										IL_207F:
										this.method_67(3);
										this.thread_1 = new Thread(new ThreadStart(this.method_13));
										this.thread_1.IsBackground = true;
										this.thread_1.Start();
										new Thread(new ThreadStart(this.method_98))
										{
											IsBackground = true
										}.Start();
										using (IEnumerator enumerator11 = this.WebEmailOptions.Controls.GetEnumerator())
										{
											while (enumerator11.MoveNext())
											{
												object obj = enumerator11.Current;
												Control control = (Control)obj;
												control.Enabled = false;
											}
											goto IL_259F;
										}
										goto IL_2124;
										IL_259F:
										this.method_96(false);
										return;
										IL_2124:
										this.method_92();
										this.method_103();
										this.method_99();
										goto IL_2043;
										IL_1CC6:
										if (this.list_15 == null)
										{
											this.list_15 = new List<string>();
										}
										string text27 = Regex.Replace(this.settings_1_0.string_24.ToLower(), "\\t|\\n|\\r", "\r");
										string[] array14 = text27.Split(new char[] { '\r' });
										IEnumerable<string> enumerable31 = array14;
										Func<string, string> func31;
										if ((func31 = WebLeadExtactor.Class1.<>9__277_33) == null)
										{
											func31 = (WebLeadExtactor.Class1.<>9__277_33 = (string uri) => uri.Trim());
										}
										IEnumerable<string> enumerable32 = enumerable31.Select(func31);
										Func<string, bool> func32;
										if ((func32 = WebLeadExtactor.Class1.<>9__277_34) == null)
										{
											func32 = (WebLeadExtactor.Class1.<>9__277_34 = (string str) => str.Length > 0);
										}
										List<string> list4 = enumerable32.Where(func32).ToList<string>();
										if (!list4.Any<string>())
										{
											this.list_15 = null;
											goto IL_0614;
										}
										this.list_15.AddRange(list4);
										goto IL_0614;
									}
									else
									{
										MessageBox.Show("URL List is empty.");
									}
								}
								else
								{
									this.method_90();
								}
							}
							else
							{
								this.settings_1_0.ShowDialog();
							}
						}
						else
						{
							MessageBox.Show("Internet connection is not available. Please check your internet connection.", "Internet Failure", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
					}
					else if (!(this.string_2 != ""))
					{
						MessageBox.Show(base.Parent, "Your registration for this computer has been canceled due to transfer of license to new computer or refunding amount or any reason. Your software copy will not work properly." + Environment.NewLine + "Please contact support@ahmadsoftware.com with your purchase information.", "Subscription Validation");
					}
					else
					{
						MessageBox.Show(base.Parent, this.string_2, "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			else
			{
				this.method_87();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception: " + ex.Message + Environment.NewLine + ex.StackTrace);
		}
	}

	private bool method_91(string string_12)
	{
		bool flag;
		try
		{
			long num = 0L;
			flag = long.TryParse(string_12, out num);
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	private bool method_92()
	{
		bool flag;
		try
		{
			string text = WebLeadExtactor.smethod_20("GridData.csv").Replace("GridData.csv", "");
			if (File.Exists(text + "GridData.csv"))
			{
				DateTime lastWriteTime = File.GetLastWriteTime(text + "GridData.csv");
				if (!Directory.Exists(text + "History"))
				{
					Directory.CreateDirectory(text + "History");
				}
				File.Move(text + "GridData.csv", string.Concat(new string[]
				{
					text,
					"History/GridData[",
					lastWriteTime.Year.ToString().PadLeft(4, '0'),
					lastWriteTime.Month.ToString().PadLeft(2, '0'),
					lastWriteTime.Day.ToString().PadLeft(2, '0'),
					lastWriteTime.Hour.ToString().PadLeft(2, '0'),
					lastWriteTime.Minute.ToString().PadLeft(2, '0'),
					lastWriteTime.Second.ToString().PadLeft(2, '0'),
					"].csv"
				}));
				this.method_93();
			}
			flag = true;
		}
		catch (Exception)
		{
			flag = false;
		}
		return flag;
	}

	private void method_93()
	{
		try
		{
			string text = WebLeadExtactor.smethod_20("GridData.csv").Replace("GridData.csv", "");
			if (Directory.Exists(text + "History"))
			{
				FileInfo[] files = new DirectoryInfo(text + "History").GetFiles("GridData*");
				IEnumerable<FileInfo> enumerable = files;
				Func<FileInfo, bool> func;
				if ((func = WebLeadExtactor.Class1.<>9__280_0) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__280_0 = (FileInfo file) => DateTime.UtcNow - file.LastWriteTimeUtc > TimeSpan.FromDays(10.0));
				}
				foreach (FileInfo fileInfo in enumerable.Where(func))
				{
					File.Delete(fileInfo.FullName);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("The process failed: {0}", ex.ToString());
		}
	}

	private bool method_94(int int_35)
	{
		try
		{
			if (!this.saveOptions_0.bool_15)
			{
				if (int_35 == 0 && this.saveOptions_0.bool_5)
				{
					goto IL_006B;
				}
				if (int_35 == 1)
				{
					if (this.saveOptions_0.bool_6)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 2)
				{
					if (this.saveOptions_0.bool_8)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 3)
				{
					if (this.saveOptions_0.bool_7)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 4)
				{
					if (this.saveOptions_0.bool_10)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 5)
				{
					if (this.saveOptions_0.bool_12)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 6)
				{
					if (this.saveOptions_0.bool_11)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 7)
				{
					if (this.saveOptions_0.bool_13)
					{
						goto IL_006B;
					}
				}
				if (int_35 == 8)
				{
					if (this.saveOptions_0.bool_9)
					{
						goto IL_006B;
					}
				}
				bool flag = int_35 == 9 && this.saveOptions_0.bool_14;
				IL_0058:
				return flag;
				IL_006B:
				flag = true;
				goto IL_0058;
			}
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A52:" + ex.StackTrace + "  " + ex.Source);
		}
		return true;
	}

	public List<string> method_95(int CurrentRowId)
	{
		List<string> list = new List<string>();
		List<string> list2;
		if (this.contactGridView.Rows[CurrentRowId].Cells[1].Value != null)
		{
			if (this.method_94(Convert.ToInt32(this.contactGridView.Rows[CurrentRowId].Cells[4].Value)))
			{
				if (this.saveOptions_0.bool_2)
				{
					list.Add(this.int_30.ToString());
					this.int_30++;
				}
				if (this.saveOptions_0.bool_0)
				{
					list.Add(Regex.Replace((this.contactGridView.Rows[CurrentRowId].Cells[1].Value == null) ? "" : this.contactGridView.Rows[CurrentRowId].Cells[1].Value.ToString(), "\\p{C}+", string.Empty));
				}
				if (this.saveOptions_0.bool_3)
				{
					list.Add(Regex.Replace((this.contactGridView.Rows[CurrentRowId].Cells[2].Value == null) ? "" : this.contactGridView.Rows[CurrentRowId].Cells[2].Value.ToString(), "\\p{C}+", string.Empty));
				}
				if (this.saveOptions_0.bool_1)
				{
					list.Add(Regex.Replace((this.contactGridView.Rows[CurrentRowId].Cells[3].Value == null) ? "" : this.contactGridView.Rows[CurrentRowId].Cells[3].Value.ToString(), "\\p{C}+", string.Empty));
				}
				if (CurrentRowId % 10 == 0)
				{
					this.labelStopping.Text = "Saving data. Please Wait..." + Environment.NewLine + "Saved Rows:" + CurrentRowId.ToString();
				}
				list2 = list;
			}
			else
			{
				list2 = list;
			}
		}
		else
		{
			list2 = list;
		}
		return list2;
	}

	private void toolStripButtonSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.bool_19 || !this.method_79(0))
			{
				if (this.contactGridView.RowCount >= 2)
				{
					if (!this.bool_19)
					{
						if (this.bool_19 || this.crawler_0.CheckGridVals() == this.int_33)
						{
							if (this.toolStripButtonActivate.Visible)
							{
								this.toolStripButtonActivate.Visible = false;
								this.string_1 = this.crawler_0.xAllDone;
								this.string_4 = this.crawler_0.GetWorkerProc();
								this.int_32 = this.int_33;
								this.toolStripSeparatorActivate.Visible = false;
								this.contactGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
								if (!this.backgroundWorker_0.IsBusy)
								{
									this.backgroundWorker_0.RunWorkerAsync();
								}
							}
							if (this.saveOptions_0.ShowDialog() == DialogResult.OK)
							{
								if (this.saveOptions_0.bool_0 || this.saveOptions_0.bool_1 || this.saveOptions_0.bool_2)
								{
									SaveFileDialog saveFileDialog = new SaveFileDialog
									{
										Filter = "Save as Excel file(.xlsx)|*.xlsx|Save as csv file(.csv)|*.csv|Save as text file(.txt)|*.txt",
										FilterIndex = this.int_9,
										RestoreDirectory = true
									};
									if (saveFileDialog.ShowDialog() == DialogResult.OK)
									{
										if (saveFileDialog.FilterIndex != this.int_9)
										{
											this.int_9 = saveFileDialog.FilterIndex;
											this.crawler_0.WriteConfig("SaveIndex", "filterIndex", this.int_9.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
										}
										int num = 0;
										if (saveFileDialog.FileName.ToLower().Trim().EndsWith(".xlsx"))
										{
											try
											{
												this.labelStopping.Invoke(new MethodInvoker(delegate
												{
													this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
													this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
													this.labelStopping.Text = "Saving data. Please Wait...";
													this.labelStopping.Visible = true;
													this.labelStopping.BringToFront();
												}));
												this.int_30 = 1;
												List<string> list = new List<string>();
												if (this.saveOptions_0.bool_2)
												{
													list.Add("Sr#");
												}
												if (this.saveOptions_0.bool_0)
												{
													list.Add(this.contactGridView.Columns[1].HeaderText);
												}
												if (this.saveOptions_0.bool_3)
												{
													list.Add(this.contactGridView.Columns[2].HeaderText);
												}
												if (this.saveOptions_0.bool_1)
												{
													list.Add(this.contactGridView.Columns[3].HeaderText);
												}
												ExcelExport excelExport = new ExcelExport();
												string text = excelExport.CreateExcelDoc(saveFileDialog.FileName, list, this.contactGridView.Rows.Count, this);
												this.labelStopping.Invoke(new MethodInvoker(delegate
												{
													this.labelStopping.Visible = false;
													this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
												}));
												if (text != "")
												{
													MessageBox.Show(text);
												}
												goto IL_0831;
											}
											catch (Exception ex)
											{
												this.labelStopping.Invoke(new MethodInvoker(delegate
												{
													this.labelStopping.Visible = false;
													this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
												}));
												MessageBox.Show(ex.Message);
												goto IL_0831;
											}
											goto IL_0B3C;
										}
										if (!this.saveOptions_0.bool_4)
										{
											goto IL_0B3C;
										}
										StreamWriter streamWriter = new StreamWriter(File.Open(saveFileDialog.FileName.Trim(), FileMode.Create), Encoding.UTF8);
										IL_0114:
										using (StreamWriter streamWriter2 = streamWriter)
										{
											int count = this.contactGridView.Rows.Count;
											StringBuilder stringBuilder = new StringBuilder();
											int num2 = 0;
											if (!saveFileDialog.FileName.ToLower().EndsWith(".txt"))
											{
												if (this.saveOptions_0.bool_2)
												{
													stringBuilder.Append("Sr#");
													stringBuilder.Append((!this.saveOptions_0.bool_0) ? ((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : ",") : ",") : ",");
												}
												if (this.saveOptions_0.bool_0)
												{
													stringBuilder.Append("Contacts");
													stringBuilder.Append((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : ",") : ",");
												}
												if (this.saveOptions_0.bool_3)
												{
													stringBuilder.Append("Page Title");
													stringBuilder.Append((!this.saveOptions_0.bool_1) ? "" : ",");
												}
												if (this.saveOptions_0.bool_1)
												{
													stringBuilder.Append("Websites");
												}
												stringBuilder.AppendLine("");
												for (int i = 0; i < count; i++)
												{
													if (this.contactGridView.Rows[i].Cells[1].Value != null && (!this.contactGridView.Rows[i].Cells[1].Value.Equals("") || !this.contactGridView.Rows[i].Cells[3].Value.Equals("")))
													{
														if (this.method_94(Convert.ToInt32(this.contactGridView.Rows[i].Cells[4].Value)))
														{
															if (this.saveOptions_0.bool_2)
															{
																stringBuilder.Append(num++.ToString());
																stringBuilder.Append((!this.saveOptions_0.bool_0) ? ((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : ",") : ",") : ",");
															}
															if (this.saveOptions_0.bool_0)
															{
																stringBuilder.Append(this.contactGridView.Rows[i].Cells[1].Value);
																stringBuilder.Append((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : ",") : ",");
															}
															if (this.saveOptions_0.bool_3)
															{
																stringBuilder.Append(this.contactGridView.Rows[i].Cells[2].Value);
																stringBuilder.Append((!this.saveOptions_0.bool_1) ? "" : ",");
															}
															if (this.saveOptions_0.bool_1)
															{
																stringBuilder.Append(this.contactGridView.Rows[i].Cells[3].Value);
															}
															stringBuilder.AppendLine("");
															num2++;
															if (num2 > 100)
															{
																streamWriter2.Write(stringBuilder);
																stringBuilder.Clear();
																num2 = 0;
															}
														}
													}
												}
												streamWriter2.Write(stringBuilder);
												stringBuilder.Clear();
												streamWriter2.Close();
												MessageBox.Show("Save Processs Completed.");
											}
											else
											{
												stringBuilder.Clear();
												for (int j = 0; j < count; j++)
												{
													if (this.contactGridView.Rows[j].Cells[1].Value != null && (!this.contactGridView.Rows[j].Cells[1].Value.Equals("") || !this.contactGridView.Rows[j].Cells[3].Value.Equals("")))
													{
														if (this.method_94(Convert.ToInt32(this.contactGridView.Rows[j].Cells[4].Value)))
														{
															if (this.saveOptions_0.bool_2)
															{
																stringBuilder.Append(num++.ToString());
																stringBuilder.Append((!this.saveOptions_0.bool_0) ? ((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : "\t\t") : "\t\t") : "\t\t");
															}
															if (this.saveOptions_0.bool_0)
															{
																stringBuilder.Append(this.contactGridView.Rows[j].Cells[1].Value.ToString().PadRight(50, ' '));
																stringBuilder.Append((!this.saveOptions_0.bool_3) ? ((!this.saveOptions_0.bool_1) ? "" : "\t\t") : "\t\t");
															}
															if (this.saveOptions_0.bool_3)
															{
																stringBuilder.Append(this.contactGridView.Rows[j].Cells[2].Value.ToString().PadRight(100, ' '));
																stringBuilder.Append((!this.saveOptions_0.bool_1) ? "" : "\t\t");
															}
															if (this.saveOptions_0.bool_1)
															{
																stringBuilder.Append(this.contactGridView.Rows[j].Cells[3].Value);
															}
															stringBuilder.AppendLine("");
															num2++;
															if (num2 > 100)
															{
																streamWriter2.Write(stringBuilder);
																stringBuilder.Clear();
																num2 = 0;
															}
														}
													}
												}
												streamWriter2.Write(stringBuilder);
												stringBuilder.Clear();
												streamWriter2.Close();
												MessageBox.Show("Save Processs Completed.");
											}
										}
										IL_0831:
										return;
										IL_0B3C:
										streamWriter = new StreamWriter(File.Open(saveFileDialog.FileName.Trim(), FileMode.Create));
										goto IL_0114;
									}
								}
							}
						}
						else
						{
							MessageBox.Show(base.Parent, "You have to subscribe to save the data in excel/CSV file.", "Need Subscription", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
					else
					{
						MessageBox.Show(base.Parent, "You license has been expired. Please renew your license", "Subscription Validation Issue", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				else
				{
					MessageBox.Show("contact list is empty.");
				}
			}
			else if (!(this.string_2 != ""))
			{
				MessageBox.Show(base.Parent, "Your registration for this computer has been canceled due to transfer of license to new computer or refunding amount or any reason. Your software copy will not work properly." + Environment.NewLine + "Please contact support@ahmadsoftware.com with your purchase information.", "Subscription Validation");
			}
			else
			{
				MessageBox.Show(base.Parent, this.string_2, "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.ToString(), "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void method_96(bool bool_24 = true)
	{
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				this.toolStripButtonSearch.Image = ((!bool_24) ? Resources.stop : Resources.search);
				this.toolStripButtonSearch.Text = ((!bool_24) ? "Stop Search" : "Search Now");
				this.WebEmailOptions.Enabled = (this.panelOpenOptions.Enabled = bool_24);
			}));
			this.toolStripToolbar.Invoke(new MethodInvoker(delegate
			{
				this.toolStripButtonSettings.Enabled = bool_24;
				this.toolStripButtonAbout.Enabled = bool_24;
				this.toolStripButtonSave.Enabled = bool_24;
				this.toolStripButtonActivate.Enabled = bool_24;
				this.toolStripButtonClear.Enabled = bool_24;
				this.toolStripButtonDomainValidation.Enabled = bool_24;
				this.toolStripButtonFilter.Enabled = bool_24;
				this.toolStripButtonHelp.Enabled = bool_24;
				this.toolStripButtonQuit.Enabled = bool_24;
				this.loadLastSearchResultsToolStripMenuItem.Enabled = bool_24;
				this.saveTheSearchURLsListInFileToolStripMenuItem.Enabled = bool_24;
				this.openLogFileToolStripMenuItem.Enabled = bool_24;
				this.showAutosaveDirectoriesLIstToolStripMenuItem.Enabled = bool_24;
				this.toolStripMenuItemErrorFile.Enabled = bool_24;
				this.exitToolStripMenuItem.Enabled = bool_24;
				this.settingsToolStripMenuItem.Enabled = bool_24;
				this.stopSearchToolStripMenuItem.Enabled = !bool_24;
				this.toolStripButtonClearCrawlHistory.Enabled = bool_24;
			}));
		}
		catch (Exception ex)
		{
			MessageBox.Show("A53:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void toolStripButtonClear_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Are you sure to clear the Contacts list?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			this.contactGridView.Rows.Clear();
			this.concurrentDictionary_0 = new ConcurrentDictionary<string, object>();
			this.concurrentDictionary_1 = new ConcurrentDictionary<string, Tuple<int, int>>();
			this.int_2 = 0;
		}
	}

	private void toolStripButtonQuit_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	private void toolStripButtonHelp_Click(object sender, EventArgs e)
	{
		try
		{
			Help.ShowHelp(this, "Help.chm");
		}
		catch (Exception)
		{
			MessageBox.Show("Help.chm", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void toolStripButtonFilter_Click(object sender, EventArgs e)
	{
		PhoneFilters phoneFilters = new PhoneFilters();
		if (phoneFilters.ShowDialog() == DialogResult.OK)
		{
			List<string> list = phoneFilters.method_0();
			List<string> list2 = phoneFilters.method_1();
			if (list != null)
			{
				int num = this.contactGridView.Rows.Count;
				int j;
				int n;
				for (n = 0; n < num; n = j + 1)
				{
					bool flag = false;
					if (phoneFilters.bool_0 && this.contactGridView.Rows[n].Cells[1].Value != null)
					{
						switch (phoneFilters.int_0)
						{
						case 0:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[1].Value.ToString().ToLower().StartsWith(f)))
							{
								flag = true;
							}
							break;
						case 1:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[1].Value.ToString().ToLower().EndsWith(f)))
							{
								flag = true;
							}
							break;
						case 2:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[1].Value.ToString().ToLower().Contains(f)))
							{
								flag = true;
							}
							break;
						}
					}
					if (!flag && phoneFilters.bool_1 && this.contactGridView.Rows[n].Cells[2].Value != null)
					{
						switch (phoneFilters.int_0)
						{
						case 0:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[2].Value.ToString().ToLower().StartsWith(f)))
							{
								flag = true;
							}
							break;
						case 1:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[2].Value.ToString().ToLower().EndsWith(f)))
							{
								flag = true;
							}
							break;
						case 2:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[2].Value.ToString().ToLower().Contains(f)))
							{
								flag = true;
							}
							break;
						}
					}
					if (!flag && phoneFilters.bool_2 && this.contactGridView.Rows[n].Cells[3].Value != null)
					{
						switch (phoneFilters.int_0)
						{
						case 0:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[3].Value.ToString().ToLower().StartsWith(f)))
							{
								flag = true;
							}
							break;
						case 1:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[3].Value.ToString().ToLower().EndsWith(f)))
							{
								flag = true;
							}
							break;
						case 2:
							if (list.Any((string f) => this.contactGridView.Rows[n].Cells[3].Value.ToString().ToLower().Contains(f)))
							{
								flag = true;
							}
							break;
						}
					}
					if (flag)
					{
						this.contactGridView.Rows.RemoveAt(n);
						num--;
						n--;
					}
					j = n;
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				int num = this.contactGridView.Rows.Count;
				for (int i = 0; i < num; i++)
				{
					WebLeadExtactor.Class48 class2 = new WebLeadExtactor.Class48();
					if (this.contactGridView.Rows[i].Cells[1].Value != null)
					{
						class2.contact = this.contactGridView.Rows[i].Cells[1].Value.ToString();
						switch (phoneFilters.int_1)
						{
						case 0:
							if (!list2.Any((string f) => class2.contact.ToLower().StartsWith(f)))
							{
								goto IL_012D;
							}
							break;
						case 1:
							if (!list2.Any((string f) => class2.contact.ToLower().EndsWith(f)))
							{
								goto IL_012D;
							}
							break;
						case 2:
							if (!list2.Any((string f) => class2.contact.ToLower().Contains(f)))
							{
								goto IL_012D;
							}
							break;
						}
						WebLeadExtactor.Class48 class3 = class2;
						IEnumerable<string> enumerable = list2;
						string contact = class2.contact;
						Func<string, string, string> func;
						if ((func = WebLeadExtactor.Class1.<>9__289_9) == null)
						{
							func = (WebLeadExtactor.Class1.<>9__289_9 = (string current, string c) => current.Replace(c, string.Empty));
						}
						class3.contact = enumerable.Aggregate(contact, func);
						this.contactGridView[1, i].Value = class2.contact;
					}
					IL_012D:;
				}
			}
		}
	}

	private void toolStripButtonActivate_Click(object sender, EventArgs e)
	{
		bool flag = false;
		if (this.crawler_0.Activate() != this.int_33)
		{
			flag = true;
			this.method_97();
		}
		if (this.crawler_0.Activate() == this.int_33)
		{
			if (flag || !(this.toolStripButtonActivate.Text == "Registered"))
			{
				this.method_116(true, false, "");
			}
			else
			{
				this.crawler_0.EnhanceRegisteration((short)this.int_31);
				if (this.crawler_0.Activate() == this.int_33)
				{
					this.method_116(true, false, "");
					this.bool_18 = true;
				}
				this.method_97();
			}
		}
	}

	private void method_97()
	{
		try
		{
			Encryption encryption = new Encryption(this.crawler_0.GetWorkerProc(), (!WebLeadExtactor.bool_15) ? "3.1.81" : "3.1.81", WebLeadExtactor.bool_15);
			if (this.int_31 <= 0)
			{
				encryption.method_1();
			}
			else
			{
				encryption.method_0("Your current license is expiring in " + this.int_31.ToString() + " days");
			}
			base.DialogResult = encryption.ShowDialog();
			if (base.DialogResult == DialogResult.OK)
			{
				this.method_81(0, encryption.string_0);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A54:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void toolStripButtonAbout_Click(object sender, EventArgs e)
	{
		About about = new About(WebLeadExtactor.bool_15, "3.1.81");
		about.ShowDialog();
	}

	private void toolStripButtonClearCrawlHistory_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Would you like to clear the history of crawled pages?" + Environment.NewLine + Environment.NewLine + "Note:- If you clear crawled pages history then already crawled pages will again be crawled on your new search.", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			try
			{
				if (File.Exists(WebLeadExtactor.smethod_20("CuteWebExtractor.adb")))
				{
					File.Delete(WebLeadExtactor.smethod_20("CuteWebExtractor.adb"));
				}
				if (this.settings_1_0.bool_14)
				{
					WebLeadExtactor.smethod_23("LoginInfo", "chacheClear", "True", WebLeadExtactor.smethod_19("settings.ini"));
					if (MessageBox.Show("To clear the browser history you have to restart the software." + Environment.NewLine + Environment.NewLine + "Are you sure to restart the software?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
					{
						base.Close();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}

	private void listBoxSearchEngine_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		try
		{
			e.Item.BackColor = ((!e.Item.Checked) ? Color.Azure : Color.PowderBlue);
			this.crawler_0.WriteConfig(e.Item.SubItems[0].Text, "checked", (!e.Item.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("se.ini"));
		}
		catch (Exception ex)
		{
			MessageBox.Show("A55:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void listBoxSearchEngine_MouseClick(object sender, MouseEventArgs e)
	{
		try
		{
			if (this.listBoxSearchEngine.SelectedItems.Count > 0)
			{
				this.listBoxSearchEngine.SelectedItems[0].Checked = !this.listBoxSearchEngine.SelectedItems[0].Checked;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A56:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void contactGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		try
		{
			e.Graphics.DrawString((e.RowIndex + 1).ToString(CultureInfo.InvariantCulture), e.InheritedRowStyle.Font, this.solidBrush_0, (float)(e.RowBounds.Location.X + 10), (float)(e.RowBounds.Location.Y + 4));
		}
		catch (Exception)
		{
		}
	}

	private void openLogFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (this.int_32 == this.int_33)
			{
				if (File.Exists(WebLeadExtactor.smethod_20("CuteWebExtractor.adb")))
				{
					using (SQLiteConnection sqliteConnection = new SQLiteConnection("Data Source=" + WebLeadExtactor.smethod_20("CuteWebExtractor.adb") + ";Version=3;"))
					{
						sqliteConnection.Open();
						if (sqliteConnection.State != ConnectionState.Open)
						{
							if (sqliteConnection.State > ConnectionState.Closed && sqliteConnection != null)
							{
								sqliteConnection.Close();
							}
							if (sqliteConnection != null)
							{
								sqliteConnection.Dispose();
							}
							GC.Collect();
							GC.WaitForPendingFinalizers();
							return;
						}
						string text = "where status = 2";
						using (SQLiteCommand sqliteCommand = new SQLiteCommand("select Uri from tblLinks " + text, sqliteConnection))
						{
							if (this.bool_19 || !this.method_79(0))
							{
								new StringBuilder();
								StreamWriter streamWriter = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("LinksProcessed.dat"), FileMode.Create), Encoding.UTF8);
								this.labelStopping.Invoke(new MethodInvoker(delegate
								{
									this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
									this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
									this.labelStopping.Text = "saving URLs. Please Wait...";
									this.labelStopping.Visible = true;
									this.labelStopping.BringToFront();
								}));
								SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
								while (sqliteDataReader.Read())
								{
									streamWriter.Write(sqliteDataReader["Uri"].ToString());
									streamWriter.Write("\r\n");
								}
								sqliteDataReader.Close();
								sqliteDataReader.Dispose();
								streamWriter.Close();
								this.labelStopping.Invoke(new MethodInvoker(delegate
								{
									this.labelStopping.Visible = false;
									this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
								}));
								sqliteCommand.Dispose();
								sqliteConnection.Dispose();
								GC.Collect();
								GC.WaitForPendingFinalizers();
							}
							else
							{
								if (!(this.string_2 != ""))
								{
									MessageBox.Show(base.Parent, "Your license is not being validated. Please check your internet connection and try again." + Environment.NewLine + "If the issue still persist then contact at aslogger@ahmadsoftware.com", "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
									return;
								}
								MessageBox.Show(base.Parent, this.string_2, "Subscription Validation Issue", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								return;
							}
						}
					}
					if (!File.Exists(WebLeadExtactor.smethod_20("LinksProcessed.dat")))
					{
						MessageBox.Show("File not found at path:" + WebLeadExtactor.smethod_20("LinksProcessed.dat"));
					}
					else
					{
						Process.Start("notepad.exe", WebLeadExtactor.smethod_20("LinksProcessed.dat"));
					}
				}
			}
			else
			{
				MessageBox.Show("We cannot show the links in free version. Please register full version", "Alert Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void loadLastSearchResultsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (!(AutoSavePath.string_0 == "") || this.method_59())
		{
			new Thread(new ThreadStart(this.method_101))
			{
				IsBackground = true
			}.Start();
			this.method_105();
		}
	}

	private void method_98()
	{
		try
		{
			if (this.int_32 == this.int_33)
			{
				if (this.settings_1_0.bool_31 && this.settings_1_0.bool_30)
				{
					int num = 0;
					bool flag = this.settings_1_0.IsRandomUserAgentString();
					while (this.method_71(false))
					{
						if (this.contactGridView.RowCount - 1 >= this.int_11 + this.settings_1_0.int_18)
						{
							this.method_99();
						}
						if (flag)
						{
							num += 1000;
							if (flag && num > 30000)
							{
								num = 0;
								this.settings_1_0.GetRandomUserAgentString();
								if (!string.IsNullOrEmpty(this.settings_1_0.string_16))
								{
									IWebCrawler webCrawler = this.iwebCrawler_0;
									if (webCrawler != null)
									{
										webCrawler.SetUserAgentString(this.settings_1_0.string_16);
									}
								}
							}
						}
						Thread.Sleep(1000);
						if (this.method_79(0))
						{
							break;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A57:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_99()
	{
		try
		{
			if (this.int_32 == this.int_33)
			{
				if (this.settings_1_0.bool_31 && this.settings_1_0.bool_30)
				{
					if (!this.bool_7)
					{
						this.bool_7 = true;
						if (this.streamWriter_1 == null)
						{
							this.streamWriter_1 = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("GridData.csv"), FileMode.Append), Encoding.UTF8);
						}
						if (this.streamWriter_1 != null)
						{
							StringBuilder stringBuilder = new StringBuilder();
							int num = 0;
							for (int i = this.int_11; i < this.contactGridView.Rows.Count - 1; i++)
							{
								if (this.contactGridView.Rows[i].Cells[0].Value != null)
								{
									stringBuilder.Append(this.contactGridView.Rows[i].Cells[1].Value.ToString().Replace(',', ';').Replace(Environment.NewLine, ""));
									stringBuilder.Append(",");
									stringBuilder.Append(this.contactGridView.Rows[i].Cells[2].Value.ToString().Replace(',', ';').Replace(Environment.NewLine, ""));
									stringBuilder.Append(",");
									stringBuilder.Append(this.contactGridView.Rows[i].Cells[3].Value.ToString().Replace(',', ';').Replace(Environment.NewLine, ""));
									stringBuilder.Append(",");
									stringBuilder.Append(this.contactGridView.Rows[i].Cells[4].Value.ToString().Replace(',', ';').Replace(Environment.NewLine, ""));
									stringBuilder.AppendLine("");
									num++;
									if (num > this.settings_1_0.int_18)
									{
										this.streamWriter_1.Write(stringBuilder);
										stringBuilder.Clear();
										num = 0;
									}
								}
							}
							this.streamWriter_1.Write(stringBuilder);
							this.streamWriter_1.Close();
							this.streamWriter_1 = null;
							stringBuilder.Clear();
							this.int_11 = this.contactGridView.Rows.Count - 1;
							using (StreamWriter streamWriter = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("stats.dat"), FileMode.Create), Encoding.UTF8))
							{
								stringBuilder = new StringBuilder();
								stringBuilder.Append(string.Concat(new string[]
								{
									this.lblURLQouque.Text,
									";",
									this.labelFetched.Text,
									";",
									this.lblURLParsed.Text,
									";",
									this.lblFetchedEmails.Text,
									";",
									this.lblDomainCount.Text
								}));
								streamWriter.Write(stringBuilder);
								stringBuilder.Clear();
								streamWriter.Close();
							}
							this.bool_7 = false;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			this.bool_7 = false;
			MessageBox.Show(ex.Message);
		}
	}

	private void method_100(int int_35, string string_12, string string_13, string string_14)
	{
		try
		{
			switch (int_35)
			{
			case 0:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 1:
				if (!this.concurrentDictionary_0.TryAdd(Regex.Replace(string_12, "[^0-9]", ""), null))
				{
					return;
				}
				break;
			case 2:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 3:
				if (!this.concurrentDictionary_0.TryAdd(Regex.Replace(string_12, "[^0-9]", ""), null))
				{
					return;
				}
				break;
			case 4:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 5:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 6:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 7:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 8:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			case 9:
				if (!this.concurrentDictionary_0.TryAdd(string_12.ToLower(), null))
				{
					return;
				}
				break;
			}
			this.contactGridView.Invoke(new MethodInvoker(delegate
			{
				this.int_2 = this.contactGridView.RowCount - 1;
				this.contactGridView.Rows.Insert(this.int_2, Array.Empty<object>());
				this.contactGridView[0, this.int_2].Value = this.imageList_0.Images[int_35];
				this.contactGridView[1, this.int_2].Value = string_12;
				this.contactGridView[2, this.int_2].Value = string_13;
				this.contactGridView[3, this.int_2].Value = string_14;
				this.contactGridView[4, this.int_2].Value = int_35;
				if (string_14 != "")
				{
					this.method_49(string_14, 1, false);
				}
			}));
		}
		catch (Exception)
		{
		}
	}

	private void method_101()
	{
		try
		{
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
				this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
				this.labelStopping.Text = "Loading auto save data. Please Wait...";
				this.labelStopping.Visible = true;
				this.labelStopping.BringToFront();
			}));
			string text = WebLeadExtactor.smethod_20("GridData.csv");
			if (File.Exists(text))
			{
				IEnumerable<string> enumerable = File.ReadLines(text);
				Func<string, string[]> func;
				if ((func = WebLeadExtactor.Class1.<>9__302_4) == null)
				{
					func = (WebLeadExtactor.Class1.<>9__302_4 = (string line) => line.Split(new char[] { ',' }));
				}
				IEnumerable<string[]> enumerable2 = enumerable.Select(func);
				Func<string[], bool> func2;
				if ((func2 = WebLeadExtactor.Class1.<>9__302_5) == null)
				{
					func2 = (WebLeadExtactor.Class1.<>9__302_5 = (string[] rec) => rec.Length > 3);
				}
				foreach (string[] array in enumerable2.Where(func2))
				{
					this.method_100(Convert.ToInt32(array[3]), array[0], array[1], array[2]);
				}
				text = WebLeadExtactor.smethod_20("stats.dat");
				if (File.Exists(text))
				{
					IEnumerable<string> enumerable3 = File.ReadLines(text);
					Func<string, bool> func3;
					if ((func3 = WebLeadExtactor.Class1.<>9__302_6) == null)
					{
						goto IL_01D2;
					}
					IL_0109:
					using (IEnumerator<string> enumerator2 = enumerable3.Where(func3).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string text2 = enumerator2.Current;
							try
							{
								string[] param = text2.Split(new char[] { ';' });
								this.lblURLQouque.Invoke(new MethodInvoker(delegate
								{
									this.lblURLQouque.Text = param[0];
								}));
								this.lblURLParsed.Invoke(new MethodInvoker(delegate
								{
									this.lblURLParsed.Text = param[2];
								}));
								this.lblFetchedEmails.Invoke(new MethodInvoker(delegate
								{
									this.lblFetchedEmails.Text = param[3];
								}));
								this.lblDomainCount.Invoke(new MethodInvoker(delegate
								{
									this.lblDomainCount.Text = param[4];
								}));
								break;
							}
							catch (Exception)
							{
							}
							Application.DoEvents();
						}
						goto IL_00A3;
					}
					IL_01D2:
					func3 = (WebLeadExtactor.Class1.<>9__302_6 = (string link) => link.Trim().Length > 0);
					goto IL_0109;
				}
				IL_00A3:
				this.lblFetchedEmails.Invoke(new MethodInvoker(delegate
				{
					this.lblFetchedEmails.Text = (this.contactGridView.Rows.Count - 1).ToString();
				}));
			}
			this.lblDomainCount.Invoke(new MethodInvoker(delegate
			{
				this.lblDomainCount.Text = this.concurrentDictionary_1.Count.ToString();
			}));
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = false;
				this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
			}));
			this.method_102();
		}
		catch (Exception)
		{
			this.labelStopping.Invoke(new MethodInvoker(delegate
			{
				this.labelStopping.Visible = false;
				this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
			}));
		}
	}

	private void method_102()
	{
		try
		{
			if (File.Exists(WebLeadExtactor.smethod_20("CuteWebExtractor.adb")))
			{
				using (SQLiteConnection sqliteConnection = new SQLiteConnection("Data Source=" + WebLeadExtactor.smethod_20("CuteWebExtractor.adb") + ";Version=3;"))
				{
					sqliteConnection.Open();
					if (sqliteConnection.State == ConnectionState.Open)
					{
						using (SQLiteCommand sqliteCommand = new SQLiteCommand("select count(*) from tblLinks where status = 2", sqliteConnection))
						{
							SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
							if (sqliteDataReader.Read() && this.method_91(sqliteDataReader[0].ToString()))
							{
								this.long_1 = (long)Convert.ToInt32(sqliteDataReader[0].ToString());
							}
							if (sqliteDataReader != null)
							{
								sqliteDataReader.Close();
							}
							if (sqliteDataReader != null)
							{
								sqliteDataReader.Dispose();
							}
							if (sqliteCommand != null)
							{
								sqliteCommand.Dispose();
							}
						}
						using (SQLiteCommand sqliteCommand2 = new SQLiteCommand("select count(*) from tblLinks where status=0 or status = 1", sqliteConnection))
						{
							using (SQLiteDataReader sqliteDataReader2 = sqliteCommand2.ExecuteReader())
							{
								if (sqliteDataReader2.Read())
								{
									if (this.method_91(sqliteDataReader2[0].ToString()))
									{
										this.long_1 = (this.long_0 = (long)Convert.ToInt32(sqliteDataReader2[0].ToString()));
									}
									this.lblURLQouque.Invoke(new MethodInvoker(delegate
									{
										this.lblURLQouque.Text = this.long_0.ToString() ?? "";
									}));
								}
								if (sqliteDataReader2 != null)
								{
									sqliteDataReader2.Close();
								}
								if (sqliteDataReader2 != null)
								{
									sqliteDataReader2.Dispose();
								}
								if (sqliteCommand2 != null)
								{
									sqliteCommand2.Dispose();
								}
							}
							sqliteConnection.Close();
							sqliteConnection.Dispose();
						}
					}
					else
					{
						if (sqliteConnection.State > ConnectionState.Closed && sqliteConnection != null)
						{
							sqliteConnection.Close();
						}
						if (sqliteConnection != null)
						{
							sqliteConnection.Dispose();
						}
						GC.Collect();
						GC.WaitForPendingFinalizers();
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static string smethod_19(string filename)
	{
		try
		{
			string text = ((!WebLeadExtactor.bool_15) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.bool_15) ? text.Substring(0, text.IndexOf('.')) : text);
			string text2 = Path.Combine(new string[] { Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text });
			Directory.CreateDirectory(text2);
			return text2 + "\\" + filename;
		}
		catch (Exception)
		{
		}
		return "";
	}

	private static string smethod_20(string string_12)
	{
		try
		{
			string text = ((!WebLeadExtactor.bool_15) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.bool_15) ? text.Substring(0, text.IndexOf('.')) : text);
			string text2 = Path.Combine(new string[] { Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + AutoSavePath.string_0 });
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			return text2 + "\\" + string_12;
		}
		catch (Exception)
		{
		}
		return "";
	}

	private void method_103()
	{
		try
		{
			if (this.settings_1_0.bool_31)
			{
				if (this.streamWriter_1 != null)
				{
					this.streamWriter_1.Close();
					this.streamWriter_1 = null;
				}
				StreamWriter streamWriter = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("GridData.csv"), FileMode.Create), Encoding.UTF8);
				streamWriter.Close();
				this.int_11 = 0;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_104()
	{
		try
		{
			if (this.settings_1_0.bool_31)
			{
				StreamWriter streamWriter = new StreamWriter(File.Open(WebLeadExtactor.smethod_20("SearchSettings.dat"), FileMode.Create), Encoding.UTF8);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("***#####([Keyword]***#####)");
				stringBuilder.AppendLine("");
				Cursor.Current = Cursors.WaitCursor;
				foreach (object obj in this.listBoxKeywords.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					stringBuilder.Append(listViewItem.SubItems[0].Text);
					stringBuilder.Append("ᕶ" + listViewItem.SubItems[1].Text);
					stringBuilder.Append("ᕶ" + listViewItem.SubItems[2].Text);
					stringBuilder.Append("ᕶ" + listViewItem.SubItems[3].Text);
					stringBuilder.Append("ᕶ" + listViewItem.SubItems[4].Text);
					stringBuilder.Append("ᕶ" + listViewItem.SubItems[5].Text);
					stringBuilder.Append("^!~");
				}
				stringBuilder.AppendLine("");
				streamWriter.Write(stringBuilder);
				stringBuilder.Clear();
				stringBuilder.Append("***#####([WebSitesList]***#####)");
				stringBuilder.AppendLine("");
				foreach (object obj2 in this.listURL.Items)
				{
					ListViewItem listViewItem2 = (ListViewItem)obj2;
					stringBuilder.Append(listViewItem2.SubItems[0].Text);
					stringBuilder.Append("^!~");
				}
				stringBuilder.AppendLine("");
				streamWriter.Write(stringBuilder);
				stringBuilder.Clear();
				streamWriter.Close();
				Cursor.Current = Cursors.Default;
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_105()
	{
		try
		{
			if (this.settings_1_0.bool_31)
			{
				Application.UseWaitCursor = false;
				string text = WebLeadExtactor.smethod_20("SearchSettings.dat");
				if (File.Exists(text))
				{
					IEnumerable<string> enumerable = File.ReadLines(text);
					int num = -1;
					string[] array = new string[] { "^!~" };
					foreach (string text2 in enumerable)
					{
						bool flag = true;
						if (!text2.Contains("***#####([Keyword]***#####)"))
						{
							if (text2.Contains("***#####([WebSitesList]***#####)"))
							{
								flag = false;
								num = 1;
							}
						}
						else
						{
							flag = false;
							num = 0;
						}
						if (flag)
						{
							string[] array2 = text2.Split(array, StringSplitOptions.None);
							if (array2.Any<string>())
							{
								int num2 = num;
								int num3 = num2;
								string[] array3;
								int num4;
								if (num3 == 0)
								{
									array3 = array2;
									num4 = 0;
								}
								else
								{
									if (num3 != 1)
									{
										continue;
									}
									IEnumerable<string> enumerable2 = array2;
									Func<string, bool> func;
									if ((func = WebLeadExtactor.Class1.<>9__308_0) == null)
									{
										func = (WebLeadExtactor.Class1.<>9__308_0 = (string webUri) => webUri.Trim().Length > 3);
									}
									IEnumerable<string> enumerable3 = enumerable2.Where(func);
									Func<string, string> func2;
									if ((func2 = WebLeadExtactor.Class1.<>9__308_1) == null)
									{
										func2 = (WebLeadExtactor.Class1.<>9__308_1 = (string webUri) => (webUri.Contains("https://") || webUri.Contains("http://")) ? webUri : ("http://" + webUri));
									}
									IEnumerable<string> enumerable4 = enumerable3.Select(func2);
									Func<string, bool> func3;
									if ((func3 = WebLeadExtactor.Class1.<>9__308_2) == null)
									{
										func3 = (WebLeadExtactor.Class1.<>9__308_2 = (string completeUrl) => Regex.Match(completeUrl.Trim(), "(http|ftp|https):\\/\\/[\\w\\-_]+(\\.[\\w\\-_]+)+([\\w\\-\\.,@?^=%&amp;:/~\\+#]*[\\w\\-\\@?^=%&amp;/~\\+#])?").Success);
									}
									var enumerable5 = from completeUrl in enumerable4.Where(func3)
										let item = this.listURL.FindItemWithText(completeUrl.Trim())
										where item == null || !this.listURL.Items.Contains(item)
										select <>h__TransparentIdentifier0;
									var func4;
									if ((func4 = WebLeadExtactor.Class1.<>9__308_5) == null)
									{
										func4 = (WebLeadExtactor.Class1.<>9__308_5 = <>h__TransparentIdentifier0 => <>h__TransparentIdentifier0.completeUrl);
									}
									using (IEnumerator<string> enumerator2 = enumerable5.Select(func4).GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											string text3 = enumerator2.Current;
											this.listURL.Items.Add(new ListViewItem(text3.Trim()));
										}
										continue;
									}
									goto IL_027F;
								}
								IL_01A3:
								if (num4 >= array3.Length)
								{
									continue;
								}
								string text4 = array3[num4];
								string[] array4 = text4.Split(new char[] { 'ᙵ' });
								if (array4.Length >= 1)
								{
									goto IL_027F;
								}
								bool flag2 = true;
								IL_00EF:
								if (!flag2)
								{
									ListViewItem listViewItem = new ListViewItem((array4.Length < 1) ? "" : array4[0]);
									listViewItem.SubItems.Add((array4.Length < 2) ? "" : array4[1]);
									listViewItem.SubItems.Add((array4.Length < 3) ? "" : array4[2]);
									listViewItem.SubItems.Add((array4.Length < 4) ? "" : array4[3]);
									listViewItem.SubItems.Add((array4.Length < 5) ? "" : array4[4]);
									listViewItem.SubItems.Add((array4.Length < 6) ? "" : array4[5]);
									if (listViewItem == null || !this.method_12(listViewItem))
									{
										this.listBoxKeywords.Items.Add(listViewItem);
									}
								}
								num4++;
								goto IL_01A3;
								IL_027F:
								flag2 = array4[0].Trim().Length == 0;
								goto IL_00EF;
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_106(object sender, EventArgs e)
	{
		SearchHelp searchHelp = new SearchHelp();
		searchHelp.ShowDialog();
	}

	private void method_107(object sender, EventArgs e)
	{
		try
		{
			Process.Start("http://www.ahmadsoftware.com/contactus.html");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error:" + ex.Message);
		}
	}

	private void btnAdvSearch_Click(object sender, EventArgs e)
	{
		AdvanceSearch advanceSearch = new AdvanceSearch();
		if (advanceSearch.ShowDialog() == DialogResult.OK)
		{
			string text = advanceSearch.method_0();
			if (text.Length > 0)
			{
				string[] array = text.Split(new char[] { '\n' });
				foreach (string text2 in array)
				{
					if (this.int_32 == this.int_33 && this.listBoxKeywords.Items.Count == 50 && MessageBox.Show("You have already added 50 keywords and on adding more keywords software can go out of memory during crawling. Do you still want to add more keyword?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
					{
						break;
					}
					ListViewItem listViewItem = this.listBoxKeywords.FindItemWithText(text2);
					if (listViewItem == null || !this.listBoxKeywords.Items.Contains(listViewItem))
					{
						this.listBoxKeywords.Items.Add(new ListViewItem(text2));
					}
				}
			}
		}
	}

	private void openAutosaveDirectoryToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string text = ((!WebLeadExtactor.bool_15) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.bool_15) ? text.Substring(0, text.IndexOf('.')) : text);
			string text2 = Path.Combine(new string[] { Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + AutoSavePath.string_0 });
			Directory.CreateDirectory(text2);
			Process.Start(text2);
		}
		catch (Exception)
		{
		}
	}

	private void listBoxKeywords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			((ListView)sender).LabelEdit = true;
			if (((ListView)sender).SelectedItems.Count == 1)
			{
				((ListView)sender).SelectedItems[0].BeginEdit();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A58:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private bool method_108()
	{
		bool flag;
		try
		{
			Dns.GetHostEntry("www.google.com");
			flag = true;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	private void toolStripButtonDomainValidation_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(this.toolStripButtonDomainValidation.Text == "Stop"))
			{
				if (this.crawler_0.IsInternetAvailable() != 0 && this.method_108())
				{
					if (MessageBox.Show("Software will validate the existance of domain of each email address and will remove all the email addresses whose domain don't exist. Please note that your inernet connection should not fail during this process otherwise results will be worst. " + Environment.NewLine + Environment.NewLine + "Are you sure to continue the validation process?", "Email Validation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No)
					{
						this.bool_20 = false;
						this.toolStripButtonDomainValidation.Text = "Stop";
						foreach (object obj in this.WebEmailOptions.Controls)
						{
							Control control = (Control)obj;
							control.Enabled = false;
						}
						this.method_96(false);
						this.labelStopping.Invoke(new MethodInvoker(delegate
						{
							this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
							this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
							this.labelStopping.Text = "trying to remove invalid email addresses. Please Wait...";
							this.labelStopping.Visible = true;
							this.labelStopping.BringToFront();
						}));
						this.toolStripButtonDomainValidation.Enabled = true;
						this.bool_1 = true;
						this.thread_0 = new Thread(new ThreadStart(this.method_115));
						this.thread_0.IsBackground = true;
						this.thread_0.Start();
						this.thread_1 = new Thread(new ThreadStart(this.method_13));
						this.thread_1.IsBackground = true;
						this.thread_1.Start();
					}
				}
				else
				{
					MessageBox.Show("Internet connection is not available. Please check your internet connection.", "Internet Failure", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			else
			{
				this.bool_20 = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private int method_109(string string_12)
	{
		try
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(string_12);
			IPAddress[] addressList = hostEntry.AddressList;
			if (0 < addressList.Length)
			{
				return 1;
			}
		}
		catch
		{
		}
		return 0;
	}

	public bool method_110(string domain, ref int threadCount)
	{
		if (!string.IsNullOrEmpty(domain))
		{
			try
			{
				if (this.concurrentDictionary_2.ContainsKey(domain) || this.concurrentDictionary_3.ContainsKey(domain))
				{
					Interlocked.Decrement(ref threadCount);
					return false;
				}
				if (this.method_109(domain) <= 0)
				{
					this.concurrentDictionary_3.TryAdd(domain, false);
					Interlocked.Decrement(ref threadCount);
					return false;
				}
				this.concurrentDictionary_2.TryAdd(domain, true);
				bool flag;
				this.concurrentDictionary_3.TryRemove(domain, out flag);
				Interlocked.Decrement(ref threadCount);
				return true;
			}
			catch (Exception)
			{
				try
				{
					this.concurrentDictionary_3.TryAdd(domain, true);
					Interlocked.Decrement(ref threadCount);
					return false;
				}
				catch (Exception)
				{
					Interlocked.Decrement(ref threadCount);
					return false;
				}
			}
		}
		Interlocked.Decrement(ref threadCount);
		return false;
	}

	public bool method_111(string domain)
	{
		if (!string.IsNullOrEmpty(domain))
		{
			try
			{
				if (this.method_109(domain) <= 0)
				{
					this.concurrentDictionary_3.TryAdd(domain, false);
					return false;
				}
				this.concurrentDictionary_2.TryAdd(domain, true);
				return true;
			}
			catch (Exception)
			{
				try
				{
					this.concurrentDictionary_3.TryAdd(domain, true);
					return false;
				}
				catch (Exception)
				{
					return false;
				}
			}
		}
		return false;
	}

	private bool method_112(string string_12)
	{
		try
		{
			if (!Regex.IsMatch(string_12, "^([a-z0-9]+(-[a-z0-9]+)*\\.)+[a-z]{2,}$", RegexOptions.IgnoreCase))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private bool method_113(string string_12, string string_13)
	{
		bool flag;
		if (string_13 != null)
		{
			try
			{
				Uri uri = new Uri(string_13);
				if (!(uri.Host.ToLower() == string_12))
				{
					goto IL_0006;
				}
				if (!this.concurrentDictionary_2.ContainsKey(string_12))
				{
					this.concurrentDictionary_2.TryAdd(string_12, true);
				}
				flag = true;
			}
			catch
			{
				goto IL_0006;
			}
			return flag;
		}
		IL_0006:
		flag = false;
		return flag;
	}

	private void method_114()
	{
		try
		{
			ulong num = 0UL;
			bool flag = this.method_108();
			while (this.method_71(false) || this.concurrentQueue_0.Count > 0)
			{
				if (this.concurrentQueue_0.Count <= 0)
				{
					Thread.Sleep(1);
				}
				else
				{
					WebLeadExtactor.Class0 @class;
					this.concurrentQueue_0.TryDequeue(out @class);
					if (@class != null)
					{
						string[] array = @class.string_0.ToLower().Trim().Split(new char[] { '@' });
						if (array.Length >= 2)
						{
							array[1] = array[1].ToLower();
							if (!this.concurrentDictionary_2.ContainsKey(array[1]))
							{
								if (this.concurrentDictionary_3.ContainsKey(array[1]))
								{
									continue;
								}
								if (this.method_113(array[1], @class.string_2))
								{
									this.method_35(0, @class.string_0, "", @class.string_1, @class.string_2, false);
									continue;
								}
								ulong num2 = num;
								num = num2 + 1UL;
								if (num2 % 100UL == 0UL)
								{
									flag = this.method_108();
								}
								if (!flag)
								{
									continue;
								}
								try
								{
									if (!this.method_111(array[1]))
									{
										continue;
									}
									this.method_35(0, @class.string_0, "", @class.string_1, @class.string_2, false);
									continue;
								}
								catch
								{
									continue;
								}
							}
							this.method_35(0, @class.string_0, "", @class.string_1, @class.string_2, false);
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_115()
	{
		this.labelStopping.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
		int invalidCount = 0;
		int numCounter = 0;
		try
		{
			base.Invoke(new MethodInvoker(delegate
			{
				bool flag = true;
				int threadCount = 0;
				int num = this.contactGridView.Rows.Count - 1;
				int num2 = num;
				int num3 = Convert.ToInt32(this.cmbNumProcesses.SelectedItem);
				if (num3 < 1)
				{
					num3 = 10;
				}
				bool flag2 = false;
				int i = 0;
				while (i < num)
				{
					if (!this.bool_20)
					{
						int num4 = numCounter;
						numCounter = num4 + 1;
						if (num4 % 100 == 0)
						{
							flag = this.method_108();
						}
						if (this.contactGridView.Rows[i].Cells[1].Value != null && this.contactGridView.Rows[i].Cells[1].Value.ToString().Contains("@"))
						{
							string text = this.contactGridView.Rows[i].Cells[1].Value.ToString();
							string text2 = ((this.contactGridView.Rows[i].Cells[3].Value != null) ? this.contactGridView.Rows[i].Cells[3].Value.ToString() : "");
							if (this.bool_20)
							{
								break;
							}
							if (this.crawler_0.IsInternetAvailable() == 0 || !flag)
							{
								MessageBox.Show(this.Parent, "Internet connection is not available. Please check your internet connection.", "Internet Failure", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								this.bool_20 = true;
								return;
							}
							Application.DoEvents();
							try
							{
								try
								{
									if (flag2)
									{
										this.labelStopping.Text = string.Concat(new string[]
										{
											"Revaldating Validating:",
											text,
											Environment.NewLine,
											"Validated Count:",
											numCounter.ToString(),
											Environment.NewLine,
											"Invalid domains count: ",
											this.concurrentDictionary_3.Count.ToString(),
											Environment.NewLine,
											" Please Wait..."
										});
										string[] array = text.ToLower().Trim().Split(new char[] { '@' });
										if (array.Length < 2)
										{
											goto IL_04AB;
										}
										array[1] = array[1].ToLower();
										if (!this.method_112(array[1]))
										{
											this.concurrentDictionary_3.TryAdd(array[1], true);
											goto IL_04AB;
										}
										if (this.method_113(array[1], text2))
										{
											this.concurrentDictionary_2.TryAdd(array[1], true);
											goto IL_04AB;
										}
										this.method_110(array[1], ref threadCount);
									}
									else
									{
										this.labelStopping.Text = string.Concat(new string[]
										{
											"Validating:",
											text,
											Environment.NewLine,
											"Validated Count:",
											numCounter.ToString(),
											Environment.NewLine,
											"Invalid domains count: ",
											this.concurrentDictionary_3.Count.ToString(),
											Environment.NewLine,
											" Please Wait..."
										});
										string[] arr = text.ToLower().Trim().Split(new char[] { '@' });
										if (arr.Length < 2)
										{
											goto IL_04AB;
										}
										arr[1] = arr[1].ToLower();
										if (!this.method_112(arr[1]))
										{
											this.concurrentDictionary_3.TryAdd(arr[1], true);
											goto IL_04AB;
										}
										if (this.method_113(arr[1], text2))
										{
											this.concurrentDictionary_2.TryAdd(arr[1], true);
											goto IL_04AB;
										}
										Interlocked.Increment(ref threadCount);
										new Thread(delegate
										{
											this.method_110(arr[1], ref threadCount);
										})
										{
											IsBackground = true
										}.Start();
									}
									goto IL_045D;
								}
								catch
								{
									Interlocked.Decrement(ref threadCount);
									goto IL_045D;
								}
								IL_0444:
								bool flag3 = false;
								IL_0445:
								if (flag3)
								{
									Thread.Sleep(1);
									Application.DoEvents();
									if (threadCount != 0)
									{
										goto IL_045D;
									}
								}
								if (!flag2 && i + 1 == num)
								{
									invalidCount = 0;
									numCounter = 0;
									threadCount = 0;
									flag2 = true;
									i = 0;
								}
								goto IL_04AB;
								IL_045D:
								if (!flag2)
								{
									flag3 = threadCount > num3 || i + 1 == num;
									goto IL_0445;
								}
								goto IL_0444;
							}
							catch (Exception)
							{
							}
						}
						else if (!flag2 && i + 1 == num)
						{
							invalidCount = 0;
							numCounter = 0;
							threadCount = 0;
							flag2 = true;
							i = 0;
						}
						IL_04AB:
						i++;
						continue;
					}
					this.method_96(true);
					this.method_71(true);
					return;
				}
				if (this.concurrentDictionary_3.Count > 0)
				{
					for (int j = 0; j < num; j++)
					{
						if (this.contactGridView.Rows[j].Cells[1].Value != null && this.contactGridView.Rows[j].Cells[1].Value.ToString().Contains("@"))
						{
							Application.DoEvents();
							string[] array2 = this.contactGridView.Rows[j].Cells[1].Value.ToString().Trim().Split(new char[] { '@' });
							if (array2.Length > 1)
							{
								array2[1] = array2[1].ToLower().Trim();
								if (this.concurrentDictionary_3.ContainsKey(array2[1]))
								{
									int num4 = invalidCount + 1;
									invalidCount = num4;
									Control control = this.labelStopping;
									string[] array3 = new string[10];
									array3[0] = "Removed:";
									int num5 = 1;
									object value = this.contactGridView.Rows[j].Cells[1].Value;
									array3[num5] = ((value == null) ? null : value.ToString());
									array3[2] = Environment.NewLine;
									array3[3] = "Validated Count:";
									array3[4] = (numCounter + 1).ToString();
									array3[5] = Environment.NewLine;
									array3[6] = "Removed invalid email addresses: ";
									array3[7] = invalidCount.ToString();
									array3[8] = Environment.NewLine;
									array3[9] = " Please Wait...";
									control.Text = string.Concat(array3);
									this.lblFetchedEmails.Text = this.contactGridView.Rows.Count.ToString();
									this.contactGridView.Rows.RemoveAt(j);
									num--;
									j--;
								}
							}
						}
					}
				}
				this.toolStripButtonDomainValidation.Text = "Validate";
				this.lblFetchedEmails.Text = (this.contactGridView.Rows.Count - 1).ToString();
				this.labelStopping.Visible = false;
				this.labelStopping.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
				this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
				foreach (object obj in this.WebEmailOptions.Controls)
				{
					Control control2 = (Control)obj;
					control2.Enabled = true;
				}
				this.lblDomainCount.Text = this.concurrentDictionary_2.Count.ToString();
				this.method_96(true);
				this.method_71(true);
				if (!this.bool_20)
				{
					MessageBox.Show(this.Parent, invalidCount.ToString() + " invalid email addresses are removed out of " + num2.ToString(), "Email Validation Report", MessageBoxButtons.OK);
					return;
				}
			}));
		}
		catch (Exception)
		{
		}
	}

	private void method_116(bool bool_24 = true, bool bool_25 = false, string string_12 = "")
	{
		try
		{
			if (!bool_24)
			{
				this.toolStripButtonActivate.Image = Resources.Registration;
				this.toolStripButtonActivate.Text = "Activate Full Version";
				this.toolStripButtonActivate.ToolTipText = "Activate Full version";
				this.crawler_0.WLV = 1;
				this.int_31 = 0;
				this.int_32 = this.int_29;
				if (!this.contactGridView.InvokeRequired)
				{
					this.contactGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
				}
				else
				{
					this.contactGridView.Invoke(new MethodInvoker(delegate
					{
						this.contactGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
					}));
				}
			}
			else
			{
				this.toolStripButtonActivate.Image = Resources.registered;
				this.toolStripButtonActivate.Text = "Registered";
				this.toolStripButtonActivate.ToolTipText = "Click to purchase more subscription";
				this.string_4 = this.crawler_0.GetWorkerProc();
				this.string_1 = this.crawler_0.xAllDone;
				if (bool_25)
				{
					DateTime dateTime = ((!(string_12 != "")) ? DateTime.ParseExact(DateTime.Now.Year.ToString().PadLeft(4, '0') + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0'), "yyyyMMdd", CultureInfo.InvariantCulture) : DateTime.ParseExact(string_12, "yyyyMMdd", CultureInfo.InvariantCulture));
					DateTime dateTime2 = DateTime.ParseExact(this.string_4.Substring(13, 8), "yyyyMMdd", CultureInfo.InvariantCulture);
					TimeSpan timeSpan = dateTime2 - dateTime;
					if (this.method_91(timeSpan.TotalDays.ToString()))
					{
						this.int_31 = Convert.ToInt32(timeSpan.TotalDays);
					}
					if (this.int_31 < 1)
					{
						this.int_31 = 0;
					}
					if (this.int_31 < 7)
					{
						base.Invoke(new MethodInvoker(delegate
						{
							MessageBox.Show(this, "Your subscription will expire in " + this.int_31.ToString() + " day(s)", "Subscription", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}));
					}
				}
				this.int_32 = this.int_33;
				if (!this.contactGridView.InvokeRequired)
				{
					this.contactGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
				}
				else
				{
					this.contactGridView.Invoke(new MethodInvoker(delegate
					{
						this.contactGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
					}));
				}
				if (!this.backgroundWorker_0.IsBusy)
				{
					this.backgroundWorker_0.RunWorkerAsync();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A59:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private static bool smethod_21(string string_12)
	{
		try
		{
			string[] array = string_12.Split(new char[] { '.' });
			string[] array2 = ((!WebLeadExtactor.bool_15) ? "3.1.81".Split(new char[] { '.' }) : "3.1.81".Split(new char[] { '.' }));
			int num = array.Length;
			if (array.Length < array2.Length)
			{
				num = array2.Length;
			}
			for (int i = 0; i < num; i++)
			{
				if (array.Length > i && array2.Length > i && WebLeadExtactor.webLeadExtactor_0.method_91(array[i].ToString()) && WebLeadExtactor.webLeadExtactor_0.method_91(array2[i].ToString()))
				{
					if (Convert.ToInt32(array[i]) > Convert.ToInt32(array2[i]))
					{
						return true;
					}
					if (Convert.ToInt32(array[i]) < Convert.ToInt32(array2[i]))
					{
						return false;
					}
				}
			}
			if (array.Length > array2.Length)
			{
				return true;
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	private void backgroundWorker_1_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			WebClient webClient = new WebClient
			{
				UseDefaultCredentials = true
			};
			webClient.Headers.Add("user-agent", "ASP.NET WebClient");
			Stream stream = webClient.OpenRead((!WebLeadExtactor.bool_15) ? "http://www.ahmadsoftware.com/version/80.html" : "http://www.ahmadsoftware.com/version/27.html");
			if (stream != null)
			{
				StreamReader streamReader = new StreamReader(stream);
				string text = streamReader.ReadToEnd();
				if (streamReader != null)
				{
					streamReader.Close();
				}
				if (streamReader != null)
				{
					streamReader.Dispose();
				}
				stream.Close();
				stream.Dispose();
				webClient.Dispose();
				string[] arrMsg = text.Split(this.string_8, StringSplitOptions.None);
				if (arrMsg.Length != 0)
				{
					if (arrMsg[0].Length > 0)
					{
						if (!WebLeadExtactor.smethod_21(arrMsg[0]))
						{
							if (arrMsg.Length <= 3 || string.IsNullOrEmpty(arrMsg[3]))
							{
								if (this.bool_21)
								{
									base.Invoke(new Action(delegate
									{
										MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, "Software is up-to-date.", "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										this.bool_21 = false;
									}));
								}
							}
							else
							{
								base.Invoke(new Action(delegate
								{
									string text2 = arrMsg[3].Replace("\\n", "{0}");
									MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, string.Format(text2, Environment.NewLine), "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								}));
							}
						}
						else
						{
							string msg = arrMsg[2].Replace("\\n", "{0}");
							base.Invoke(new Action(delegate
							{
								if (MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, string.Concat(new string[]
								{
									"[ Installed Version: ",
									(!WebLeadExtactor.bool_15) ? "3.1.81" : "3.1.81",
									" ] And [ Latest Version: ",
									arrMsg[0],
									" ]",
									Environment.NewLine,
									Environment.NewLine,
									string.Format(msg, Environment.NewLine)
								}), "Updates Available", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
								{
									if (!string.IsNullOrEmpty(arrMsg[1]))
									{
										this.crawler_0.WriteConfig("Updater", "DownloadPath", arrMsg[1], AppDomain.CurrentDomain.BaseDirectory + "update.ini");
									}
									this.crawler_0.WriteConfig("Updater", "updateNow", "True", AppDomain.CurrentDomain.BaseDirectory + "update.ini");
									if (File.Exists("Update.exe"))
									{
										try
										{
											if (Directory.Exists("Update"))
											{
												Directory.Delete(Application.StartupPath + "\\Update", true);
												Thread.Sleep(200);
											}
											Directory.CreateDirectory("Update");
											File.Copy("Update.exe", "Update/Update.exe");
											File.Copy("Update.ini", "Update/Update.ini");
											File.Copy("uninstall.bat", "Update/uninstall.bat");
											goto IL_00E1;
										}
										catch (Exception ex)
										{
											Exception ex2 = ex;
											Exception exp = ex2;
											this.Invoke(new Action(delegate
											{
												MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, exp.Message, "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
											}));
											goto IL_00E1;
										}
										return;
									}
									IL_00E1:
									Thread.Sleep(100);
									Process.Start(Application.StartupPath + "\\Update\\Update.exe");
									Environment.Exit(1);
								}
							}));
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void checkForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (!this.backgroundWorker_1.IsBusy)
		{
			this.bool_21 = true;
			this.backgroundWorker_1.RunWorkerAsync();
		}
	}

	private void chkAnyDepth_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!this.chkAnyDepth.Visible)
			{
				this.cmbDigLevel.Enabled = true;
			}
			else
			{
				this.cmbDigLevel.Enabled = !this.chkAnyDepth.Checked;
				if (this.chkAnyDepth.Checked)
				{
					this.radioSameSite.Checked = true;
				}
			}
			this.cmbExternalLinkDepth_SelectedIndexChanged(null, null);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A60:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void listViewOutboxErrorMsg_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
	{
		try
		{
			using (StringFormat stringFormat = new StringFormat())
			{
				stringFormat.Alignment = StringAlignment.Center;
				using (Font font = new Font("Microsoft Sans Serif", 9f, FontStyle.Bold))
				{
					e.Graphics.FillRectangle(Brushes.Pink, e.Bounds);
					e.Graphics.DrawString(e.Header.Text, font, Brushes.Black, e.Bounds, stringFormat);
				}
			}
		}
		catch
		{
		}
	}

	private void listViewOutboxErrorMsg_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control && e.KeyCode == Keys.C)
			{
				ListView.SelectedListViewItemCollection selectedItems = ((ListView)sender).SelectedItems;
				string text = selectedItems.Cast<ListViewItem>().Aggregate("", (string current, ListViewItem item) => current + item.SubItems[0].Text + " " + item.SubItems[1].Text);
				Clipboard.SetText(text);
			}
		}
		catch
		{
		}
	}

	private void listViewOutboxErrorMsg_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		try
		{
			ListView.SelectedListViewItemCollection selectedItems = ((ListView)sender).SelectedItems;
			IEnumerable<ListViewItem> enumerable = selectedItems.Cast<ListViewItem>();
			string text = "";
			Func<string, ListViewItem, string> func;
			if ((func = WebLeadExtactor.Class1.<>9__335_0) == null)
			{
				func = (WebLeadExtactor.Class1.<>9__335_0 = (string current, ListViewItem item) => current + item.SubItems[1].Text);
			}
			string text2 = enumerable.Aggregate(text, func);
			if (text2 != "")
			{
				Process.Start(text2);
			}
		}
		catch
		{
		}
	}

	private void btnShowLogWindow_Click(object sender, EventArgs e)
	{
		this.method_67(0);
	}

	private void chkShowErrorOnly_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!this.chkShowErrorOnly.Checked)
			{
				this.crawler_0.WriteConfig("ApplicationSettings", "ShowErrorOnly", "False", WebLeadExtactor.smethod_19("Code.ini"));
			}
			else
			{
				this.crawler_0.WriteConfig("ApplicationSettings", "ShowErrorOnly", "True", WebLeadExtactor.smethod_19("Code.ini"));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	public static string smethod_22(string app, string name, string def, int len, string p)
	{
		try
		{
			return WebLeadExtactor.webLeadExtactor_0.crawler_0.ReadConfig(app, name, def, len, p);
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static void smethod_23(string lpApplicationName, string lpKeyName, string lpKeyVal, string lpFileName)
	{
		try
		{
			WebLeadExtactor.webLeadExtactor_0.crawler_0.WriteConfig(lpApplicationName, lpKeyName, lpKeyVal, lpFileName);
		}
		catch (Exception)
		{
		}
	}

	private void method_117(object sender, EventArgs e)
	{
	}

	private void method_118(object sender, EventArgs e)
	{
		try
		{
			this.panelBrowserContainer.PerformLayout();
		}
		catch
		{
		}
	}

	private void comboBoxCountry_SizeChanged(object sender, EventArgs e)
	{
		try
		{
			this.method_63();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A69:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnKeywordHelp_Click(object sender, EventArgs e)
	{
		try
		{
			SearchHelp searchHelp = new SearchHelp();
			searchHelp.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void cmbExternalLinkDepth_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.bool_22)
			{
				if (this.cmbDigLevel.SelectedIndex > -1)
				{
					this.crawler_0.WriteConfig("ExtractorSettings", "CrawlDepthLevel", this.cmbDigLevel.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
				}
				if (this.cmbExternalLinkDepth.SelectedIndex > -1)
				{
					this.crawler_0.WriteConfig("ExtractorSettings", "ExternalLinkDepth", this.cmbExternalLinkDepth.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
				}
				this.crawler_0.WriteConfig("ExtractorSettings", "AnyDepth", (!this.chkAnyDepth.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("Code.ini"));
				if (this.cmbNumProcesses.SelectedIndex > -1)
				{
					this.crawler_0.WriteConfig("ExtractorSettings", "NumberOfThreads", this.cmbNumProcesses.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
				}
				if (this.cmbParserThreads.SelectedIndex > -1)
				{
					this.crawler_0.WriteConfig("ExtractorSettings", "ParserThreads", this.cmbParserThreads.SelectedItem.ToString(), WebLeadExtactor.smethod_19("Code.ini"));
				}
			}
		}
		catch
		{
		}
	}

	private void radioSameSite_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.bool_22)
			{
				if (!this.radioSameSite.Checked)
				{
					if (!this.radioLinkedSites.Checked)
					{
						if (this.radioSamePage.Checked)
						{
							this.crawler_0.WriteConfig("ExtractorSettings", "domainCrawlType", "SamePage", WebLeadExtactor.smethod_19("Code.ini"));
						}
					}
					else
					{
						this.crawler_0.WriteConfig("ExtractorSettings", "domainCrawlType", "LinkedSites", WebLeadExtactor.smethod_19("Code.ini"));
					}
				}
				else
				{
					this.crawler_0.WriteConfig("ExtractorSettings", "domainCrawlType", "SameSite", WebLeadExtactor.smethod_19("Code.ini"));
				}
				this.cmbExternalLinkDepth.Enabled = this.radioLinkedSites.Checked;
				this.chkAnyDepth.Visible = !this.radioSamePage.Checked;
			}
		}
		catch
		{
		}
	}

	private Point method_119(Control control_0)
	{
		Point location = control_0.Location;
		Control control = control_0.Parent;
		Form form = control_0.FindForm();
		Rectangle rectangle = form.RectangleToScreen(form.ClientRectangle);
		int num = rectangle.Top - form.Top;
		int num2 = rectangle.Left - form.Left;
		location.Offset(num2, num);
		while (!(control is Form))
		{
			location.Offset(control.Location.X, control.Location.Y);
			control = control.Parent;
		}
		return location;
	}

	private void chkCrawlPageFilters_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.bool_22)
			{
				this.cmbExternalLinkDepth.Enabled = !this.chkCrawlDomainFoundOnSearchEngineOnly.Checked && !this.chkScanSearchEngineOnly.Checked;
				this.crawler_0.WriteConfig("ExtractorSettings", "CrawSEDomains", (!this.chkCrawlDomainFoundOnSearchEngineOnly.Checked) ? "0" : "1", WebLeadExtactor.smethod_19("code.ini"));
				this.crawler_0.WriteConfig("ExtractorSettings", "MustMathKeyword", (!this.checkBoxMustMathKeyword.Checked) ? "0" : "1", WebLeadExtactor.smethod_19("code.ini"));
				this.crawler_0.WriteConfig("ExtractorSettings", "ScanSearchEngineOnly", (!this.chkScanSearchEngineOnly.Checked) ? "0" : "1", WebLeadExtactor.smethod_19("code.ini"));
				this.crawler_0.WriteConfig("ExtractorSettings", "CrawlPageFilters", (!this.chkCrawlPageFilters.Checked) ? "0" : "1", WebLeadExtactor.smethod_19("code.ini"));
				if (!(((CheckBox)sender).Name == "checkBoxMustMathKeyword") || !this.checkBoxMustMathKeyword.Checked)
				{
					if (!(((CheckBox)sender).Name == "chkCrawlPageFilters") || !this.chkCrawlPageFilters.Checked)
					{
						this.matchRegionalSettings_0.Visible = false;
						this.matchCrawlSettings_0.Visible = false;
					}
					else
					{
						this.method_119(this.chkCrawlPageFilters);
						this.matchCrawlSettings_0.Left = base.Width - this.matchCrawlSettings_0.Width - 100;
						this.matchCrawlSettings_0.Top = 50;
						this.matchCrawlSettings_0.Visible = true;
						this.matchCrawlSettings_0.BringToFront();
						this.matchCrawlSettings_0.Focus();
					}
				}
				else
				{
					this.method_119(this.checkBoxMustMathKeyword);
					this.matchRegionalSettings_0.Left = base.Width - this.matchRegionalSettings_0.Width - 100;
					this.matchRegionalSettings_0.Top = 50;
					this.matchRegionalSettings_0.Visible = true;
					this.matchRegionalSettings_0.BringToFront();
					this.matchRegionalSettings_0.Focus();
				}
			}
		}
		catch
		{
		}
	}

	private void btnVideoHowToUSe_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start((!WebLeadExtactor.bool_15) ? "https://youtu.be/QwQQgy-tNkY" : "https://youtu.be/oyMTG-1_HLI");
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void btnLogFullWindow_Click(object sender, EventArgs e)
	{
		try
		{
			this.bool_23 = !this.bool_23;
			if (!this.bool_23)
			{
				this.btnLogFullWindow.BackgroundImage = Resources.fullScreenArrowLeft;
				Point point = this.panelBottom.Location;
				point.X = base.ClientRectangle.Width;
				point.Y = this.panelInformation.Height;
				this.panelGrid.Visible = true;
				this.panelInformation.Width = this.panelInformation.Parent.Width - this.panelGrid.Width;
				point = this.panelInformation.Location;
				point.Y = this.panelGrid.Location.Y;
				point.X = this.panelGrid.Width - 1;
				this.panelInformation.Location = point;
				this.listViewOutboxErrorMsg.Width = this.panelInformation.Width - this.btnLogFullWindow.Width - 4;
				point = this.listViewOutboxErrorMsg.Location;
				point.X = this.panelInformation.Location.X;
				this.listViewOutboxErrorMsg.Location = point;
				this.panelOtherSoftware.Width = this.panelInformation.Width;
				point = this.panelInformation.Location;
				point.X = this.panelInformation.Location.X;
				point.Y = this.panelOtherSoftware.Location.Y;
				this.panelOtherSoftware.Location = point;
				this.panelStatistics.Width = this.panelInformation.Width;
				point = this.panelInformation.Location;
				point.X = this.panelInformation.Location.X;
				point.Y = this.panelStatistics.Location.Y;
				this.panelStatistics.Location = point;
				this.method_63();
				this.method_66();
			}
			else
			{
				this.btnLogFullWindow.BackgroundImage = Resources.fullScreenArrow;
				Point point2 = this.panelBottom.Location;
				point2.X = base.ClientRectangle.Width;
				point2.Y = this.panelInformation.Height;
				this.panelGrid.Visible = false;
				this.panelInformation.Width = this.panelInformation.Parent.Width;
				point2 = this.panelInformation.Location;
				point2.Y = this.panelGrid.Location.Y;
				point2.X = this.panelGrid.Location.X;
				this.panelInformation.Location = point2;
				this.listViewOutboxErrorMsg.Width = this.panelInformation.Width - this.btnLogFullWindow.Width - 4;
				point2 = this.listViewOutboxErrorMsg.Location;
				point2.X = this.panelInformation.Location.X;
				this.listViewOutboxErrorMsg.Location = point2;
				this.panelOtherSoftware.Width = this.panelInformation.Width - this.btnLogFullWindow.Width;
				point2 = this.panelInformation.Location;
				point2.X = this.panelInformation.Location.X;
				point2.Y = this.panelOtherSoftware.Location.Y;
				this.panelOtherSoftware.Location = point2;
				this.panelStatistics.Width = this.panelInformation.Width - this.btnLogFullWindow.Width;
				point2 = this.panelInformation.Location;
				point2.X = this.panelInformation.Location.X;
				point2.Y = this.panelStatistics.Location.Y;
				this.panelStatistics.Location = point2;
				this.method_66();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A70:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void labelAnysiteScraper_Click(object sender, EventArgs e)
	{
		Process.Start("https://www.ahmadsoftware.com/119/anysite-scraper.html");
	}

	private void labelUnitedLeadScraper_Click(object sender, EventArgs e)
	{
		Process.Start("https://www.ahmadsoftware.com/123/united-lead-scraper.html");
	}

	private void showAutosaveDirectoriesLIstToolStripMenuItem_Click(object sender, EventArgs e)
	{
		AutoSavePath autoSavePath = new AutoSavePath(WebLeadExtactor.int_19, true);
		autoSavePath.ShowDialog();
	}

	private void toolStripMenuItemErrorFile_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(AutoSavePath.string_0 == "") || this.method_59())
			{
				if (!File.Exists(WebLeadExtactor.smethod_20("ErrorURLs.txt")))
				{
					MessageBox.Show("File not found at path:" + WebLeadExtactor.smethod_20("ErrorURLs.txt"));
				}
				else
				{
					Process.Start("notepad.exe", WebLeadExtactor.smethod_20("ErrorURLs.txt"));
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	private void saveTheSearchURLsListInFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		DBURLListSaveDlg dburllistSaveDlg = new DBURLListSaveDlg();
		if (dburllistSaveDlg.ShowDialog() == DialogResult.OK)
		{
			try
			{
				if (File.Exists(WebLeadExtactor.smethod_20("CuteWebExtractor.adb")))
				{
					using (SQLiteConnection sqliteConnection = new SQLiteConnection("Data Source=" + WebLeadExtactor.smethod_20("CuteWebExtractor.adb") + ";Version=3;"))
					{
						sqliteConnection.Open();
						if (sqliteConnection.State == ConnectionState.Open)
						{
							string text = "";
							if (dburllistSaveDlg.int_0 != 2)
							{
								if (dburllistSaveDlg.int_0 == 3)
								{
									text = "where status = 2";
								}
							}
							else
							{
								text = "where status=0 or status = 1";
							}
							using (SQLiteCommand sqliteCommand = new SQLiteCommand("select Uri from tblLinks " + text, sqliteConnection))
							{
								if (this.bool_19 || !this.method_79(0))
								{
									if (this.bool_19)
									{
										MessageBox.Show(base.Parent, "You license has been expired. Please renew your license", "Subscription Validation Issue", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
										return;
									}
									if (!this.bool_19 && this.crawler_0.CheckGridVals() != this.int_33)
									{
										MessageBox.Show(base.Parent, "You have to subscribe to save the data in excel/CSV file.", "Need Subscription", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										return;
									}
									if (this.toolStripButtonActivate.Text != "Registered")
									{
										this.method_116(true, false, "");
									}
									string text2 = this.crawler_0.ReadConfig("ApplicationSettings", "filterIndex", "2", 10000, WebLeadExtactor.smethod_19("settings.ini"));
									int num = ((!this.method_91(text2)) ? 2 : Convert.ToInt32(text2));
									SaveFileDialog saveFileDialog = new SaveFileDialog
									{
										Filter = "Save as Excel file(Save as csv file(.csv)|*.csv|Text files (*.txt)|*.txt",
										FilterIndex = num,
										RestoreDirectory = true
									};
									if (saveFileDialog.ShowDialog() != DialogResult.OK)
									{
										return;
									}
									if (saveFileDialog.FilterIndex != num)
									{
										num = saveFileDialog.FilterIndex;
										this.crawler_0.WriteConfig("ApplicationSettings", "filterIndex", num.ToString(), WebLeadExtactor.smethod_19("settings.ini"));
									}
									StringBuilder stringBuilder = new StringBuilder();
									if (!saveFileDialog.FileName.ToLower().Contains(".txt"))
									{
										this.labelStopping.Invoke(new MethodInvoker(delegate
										{
											this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
											this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
											this.labelStopping.Text = "saving data. Please Wait...";
											this.labelStopping.Visible = true;
											this.labelStopping.BringToFront();
										}));
										StreamWriter streamWriter = new StreamWriter(File.Open(saveFileDialog.FileName, FileMode.Create), Encoding.UTF8);
										stringBuilder.Append("URL List");
										stringBuilder.AppendLine("");
										SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
										while (sqliteDataReader.Read())
										{
											stringBuilder.Append(sqliteDataReader["Uri"].ToString());
											stringBuilder.AppendLine("");
										}
										sqliteDataReader.Close();
										sqliteDataReader.Dispose();
										streamWriter.Write(stringBuilder);
										streamWriter.Close();
										this.labelStopping.Invoke(new MethodInvoker(delegate
										{
											this.labelStopping.Visible = false;
											this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
										}));
									}
									else
									{
										StreamWriter streamWriter2 = new StreamWriter(File.Open(saveFileDialog.FileName, FileMode.Create), Encoding.UTF8);
										this.labelStopping.Invoke(new MethodInvoker(delegate
										{
											this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
											this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
											this.labelStopping.Text = "saving URLs. Please Wait...";
											this.labelStopping.Visible = true;
											this.labelStopping.BringToFront();
										}));
										SQLiteDataReader sqliteDataReader2 = sqliteCommand.ExecuteReader();
										while (sqliteDataReader2.Read())
										{
											streamWriter2.Write(sqliteDataReader2["Uri"].ToString());
											streamWriter2.Write("\r\n");
										}
										sqliteDataReader2.Close();
										sqliteDataReader2.Dispose();
										streamWriter2.Close();
										this.labelStopping.Invoke(new MethodInvoker(delegate
										{
											this.labelStopping.Visible = false;
											this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
										}));
									}
									sqliteCommand.Dispose();
								}
								else
								{
									if (!(this.string_2 != ""))
									{
										MessageBox.Show(base.Parent, "Your license is not being validated. Please check your internet connection and try again." + Environment.NewLine + "If the issue still persist then contact at aslogger@ahmadsoftware.com", "Subscription Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
										return;
									}
									MessageBox.Show(base.Parent, this.string_2, "Subscription Validation Issue", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
									return;
								}
							}
							if (sqliteConnection.State > ConnectionState.Closed && sqliteConnection != null)
							{
								sqliteConnection.Close();
							}
							if (sqliteConnection != null)
							{
								sqliteConnection.Dispose();
							}
							GC.Collect();
							GC.WaitForPendingFinalizers();
						}
						else
						{
							if (sqliteConnection.State > ConnectionState.Closed && sqliteConnection != null)
							{
								sqliteConnection.Close();
							}
							if (sqliteConnection != null)
							{
								sqliteConnection.Dispose();
							}
							GC.Collect();
							GC.WaitForPendingFinalizers();
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void method_120(object sender, EventArgs e)
	{
	}

	private void method_121(object sender, EventArgs e)
	{
	}

	private void btnClearLogs_Click(object sender, EventArgs e)
	{
		this.listViewOutboxErrorMsg.Clear();
		this.method_65();
	}

	private void method_122(Control.ControlCollection controlCollection_0)
	{
		try
		{
			foreach (object obj in controlCollection_0)
			{
				Control control = (Control)obj;
				if (control.Controls != null)
				{
					this.method_122(control.Controls);
				}
				if (control != null && (control is TextBox || control is RichTextBox || control is ComboBox))
				{
					control.BringToFront();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A71:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static void smethod_24(Control.ControlCollection ctrls, string fontName, float fontSize)
	{
		try
		{
			foreach (object obj in ctrls)
			{
				Control control = (Control)obj;
				if (control.Controls != null)
				{
					WebLeadExtactor.smethod_24(control.Controls, fontName, fontSize);
				}
				if (control != null)
				{
					control.Font = new Font(fontName, fontSize, control.Font.Style);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A72:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_123(string string_12, float float_0)
	{
		try
		{
			this.fileToolStripMenuItem.Font = new Font(string_12, float_0, this.fileToolStripMenuItem.Font.Style);
			this.toolsToolStripMenuItem.Font = new Font(string_12, float_0, this.toolsToolStripMenuItem.Font.Style);
			this.helpToolStripMenuItem.Font = new Font(string_12, float_0, this.helpToolStripMenuItem.Font.Style);
			this.fontSettingsToolStripFontSettings.Font = new Font(string_12, float_0, this.fontSettingsToolStripFontSettings.Font.Style);
			this.saveToolStripMenuItem.Font = new Font(string_12, float_0, this.saveToolStripMenuItem.Font.Style);
			this.toolStripButtonAbout.Font = new Font(string_12, float_0, this.toolStripButtonAbout.Font.Style);
			this.openAutosaveDirectoryToolStripMenuItem.Font = new Font(string_12, float_0, this.openAutosaveDirectoryToolStripMenuItem.Font.Style);
			this.stopSearchToolStripMenuItem.Font = new Font(string_12, float_0, this.stopSearchToolStripMenuItem.Font.Style);
			this.exitToolStripMenuItem.Font = new Font(string_12, float_0, this.exitToolStripMenuItem.Font.Style);
			this.settingsToolStripMenuItem.Font = new Font(string_12, float_0, this.settingsToolStripMenuItem.Font.Style);
			this.loadLastSearchResultsToolStripMenuItem.Font = new Font(string_12, float_0, this.loadLastSearchResultsToolStripMenuItem.Font.Style);
			this.saveTheSearchURLsListInFileToolStripMenuItem.Font = new Font(string_12, float_0, this.saveTheSearchURLsListInFileToolStripMenuItem.Font.Style);
			this.openLogFileToolStripMenuItem.Font = new Font(string_12, float_0, this.openLogFileToolStripMenuItem.Font.Style);
			this.openAutosaveDirectoryToolStripMenuItem.Font = new Font(string_12, float_0, this.openAutosaveDirectoryToolStripMenuItem.Font.Style);
			this.toolStripMenuItemErrorFile.Font = new Font(string_12, float_0, this.toolStripMenuItemErrorFile.Font.Style);
			this.openLogFileToolStripMenuItem.Font = new Font(string_12, float_0, this.openLogFileToolStripMenuItem.Font.Style);
			this.hTTPUnsafeparsingToolStripMenuItem.Font = new Font(string_12, float_0, this.hTTPUnsafeparsingToolStripMenuItem.Font.Style);
			this.aboutToolStripMenuItem.Font = new Font(string_12, float_0, this.aboutToolStripMenuItem.Font.Style);
			this.helpToolStripMenuItem1.Font = new Font(string_12, float_0, this.helpToolStripMenuItem1.Font.Style);
			this.checkForUpdatesToolStripMenuItem.Font = new Font(string_12, float_0, this.checkForUpdatesToolStripMenuItem.Font.Style);
			this.seeTheSoftwareVideoToolStripMenuItem.Font = new Font(string_12, float_0, this.seeTheSoftwareVideoToolStripMenuItem.Font.Style);
			this.showAutosaveDirectoriesLIstToolStripMenuItem.Font = new Font(string_12, float_0, this.showAutosaveDirectoriesLIstToolStripMenuItem.Font.Style);
		}
		catch (Exception ex)
		{
			MessageBox.Show("A72:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void fontSettingsToolStripFontSettings_Click(object sender, EventArgs e)
	{
		try
		{
			FontDialog fontDialog = new FontDialog();
			string text = this.crawler_0.ReadConfig("FontsForm", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
			if (text != "")
			{
				string text2 = this.crawler_0.ReadConfig("FontsForm", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
				string text3 = this.crawler_0.ReadConfig("FontsForm", "FontStyle", "Normal", 100, WebLeadExtactor.smethod_19("settings.ini"));
				FontStyle fontStyle = ((!text3.Contains("Regular")) ? ((!text3.Contains("Italic")) ? ((!text3.Contains("Bold")) ? ((!text3.Contains("Bold") || !text3.Contains("Italic")) ? FontStyle.Regular : (FontStyle.Bold | FontStyle.Italic)) : FontStyle.Bold) : FontStyle.Italic) : FontStyle.Regular);
				fontDialog.Font = new Font(text, float.Parse(text2, CultureInfo.InvariantCulture.NumberFormat), fontStyle);
			}
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				WebLeadExtactor.smethod_24(base.Controls, fontDialog.Font.Name, fontDialog.Font.Size);
				this.method_123(fontDialog.Font.Name, fontDialog.Font.Size);
				this.crawler_0.WriteConfig("FontsForm", "FontName", fontDialog.Font.Name, WebLeadExtactor.smethod_19("settings.ini"));
				this.crawler_0.WriteConfig("FontsForm", "FontSize", fontDialog.Font.Size.ToString(), WebLeadExtactor.smethod_19("settings.ini"));
				this.crawler_0.WriteConfig("FontsForm", "FontStyle", fontDialog.Font.Style.ToString(), WebLeadExtactor.smethod_19("settings.ini"));
				this.WebLeadExtactor_Resize(null, null);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("A73:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void WebLeadExtactor_MinimumSizeChanged(object sender, EventArgs e)
	{
		try
		{
			this.WebLeadExtactor_Resize(null, null);
		}
		catch
		{
		}
	}

	private void buttonBrowseDirectory_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
			{
				ShowNewFolderButton = true
			};
			DialogResult dialogResult = folderBrowserDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				try
				{
					ListViewItem listViewItem = this.listViewFiles.FindItemWithText(folderBrowserDialog.SelectedPath);
					if (listViewItem == null || !this.listViewFiles.Items.Contains(listViewItem))
					{
						this.listViewFiles.Items.Add(new ListViewItem(folderBrowserDialog.SelectedPath));
					}
				}
				catch (SecurityException ex)
				{
					MessageBox.Show("Security error. Please contact your administrator for details.\\n\\nError message: " + ex.Message + "\\n\\nDetails (send to Support):\\n\\n" + ex.StackTrace);
				}
				catch (Exception ex2)
				{
					MessageBox.Show("Cannot display the image: " + folderBrowserDialog.SelectedPath.Substring(folderBrowserDialog.SelectedPath.LastIndexOf('\\')) + ". You may not have permission to read the file, or it may be corrupt.\\n\\nReported error: " + ex2.Message);
				}
			}
		}
		catch
		{
		}
	}

	private void btnBrowseFiles_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Files (*.html;*.htm;*.txt;*.csv;*.*)|*.HTML;*.HTM;*.TXT;*.CSV;*.*",
			FilterIndex = 2,
			RestoreDirectory = true,
			Multiselect = true,
			Title = "Raw Files having email addresses"
		};
		DialogResult dialogResult = openFileDialog.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			foreach (string text in openFileDialog.FileNames)
			{
				try
				{
					ListViewItem listViewItem = this.listViewFiles.FindItemWithText(text);
					if (listViewItem == null || !this.listViewFiles.Items.Contains(listViewItem))
					{
						this.listViewFiles.Items.Add(new ListViewItem(text));
					}
				}
				catch (SecurityException ex)
				{
					MessageBox.Show("Security error. Please contact your administrator for details.\\n\\nError message: " + ex.Message + "\\n\\nDetails (send to Support):\\n\\n" + ex.StackTrace);
				}
				catch (Exception ex2)
				{
					MessageBox.Show("Cannot display the image: " + text.Substring(text.LastIndexOf('\\')) + ". You may not have permission to read the file, or it may be corrupt.\\n\\nReported error: " + ex2.Message);
				}
			}
		}
	}

	private void btnClearFilesList_Click(object sender, EventArgs e)
	{
		string text = "Are you sure to delete the selected files in the list?";
		if (WebLeadExtactor.bool_15)
		{
			goto IL_008B;
		}
		string text2 = "Top Lead Extractor";
		IL_0011:
		if (MessageBox.Show(text, text2, MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			try
			{
				for (int i = this.listViewFiles.SelectedItems.Count - 1; i >= 0; i--)
				{
					ListViewItem listViewItem = this.listViewFiles.SelectedItems[i];
					this.listViewFiles.Items.Remove(listViewItem);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("A9:" + ex.StackTrace + "  " + ex.Source);
				return;
			}
			goto IL_008B;
		}
		return;
		IL_008B:
		text2 = "Cute Web Phone Extractor Advance";
		goto IL_0011;
	}

	private void method_124()
	{
		if (this.method_71(false))
		{
			string path = "";
			int i = this.listViewFiles.Items.Count - 1;
			while (i >= 0 && !this.bool_13)
			{
				this.listViewFiles.Invoke(new MethodInvoker(delegate
				{
					path = this.listViewFiles.Items[i].SubItems[0].Text;
				}));
				FileAttributes attributes = File.GetAttributes(path);
				if (attributes.HasFlag(FileAttributes.Directory))
				{
					try
					{
						string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
						foreach (string text in files)
						{
							if (this.bool_13)
							{
								break;
							}
							this.method_125(text);
						}
						goto IL_00B6;
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
						goto IL_00B6;
					}
					break;
				}
				this.method_125(path);
				IL_00B6:
				int i2 = i;
				i = i2 - 1;
			}
			WebLeadExtactor.webLeadExtactor_0.method_19();
			this.bool_13 = false;
			this.method_71(true);
		}
	}

	private void method_125(string string_12)
	{
		try
		{
			this.txtParsingURL.Invoke(new MethodInvoker(delegate
			{
				this.txtParsingURL.Text = string_12;
			}));
			if (File.Exists(string_12))
			{
				string text = Path.GetExtension(string_12).ToLower();
				string text2 = text;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num > 1719562636U)
				{
					if (num > 2641099312U)
					{
						if (num > 2947789048U)
						{
							if (num > 3238515961U)
							{
								if (num != 3523986984U)
								{
									if (num != 3534858618U)
									{
										if (num != 3861553530U)
										{
											goto IL_00C2;
										}
										if (!(text2 == ".dat"))
										{
											goto IL_00C2;
										}
									}
									else if (!(text2 == ".xml"))
									{
										goto IL_00C2;
									}
								}
								else if (!(text2 == ".part"))
								{
									goto IL_00C2;
								}
							}
							else if (num != 3203123115U)
							{
								if (num != 3238515961U)
								{
									goto IL_00C2;
								}
								if (!(text2 == ".doc"))
								{
									goto IL_00C2;
								}
								goto IL_0104;
							}
							else if (!(text2 == ".asp"))
							{
								goto IL_00C2;
							}
						}
						else if (num > 2702274340U)
						{
							if (num != 2737653959U)
							{
								if (num != 2947789048U)
								{
									goto IL_00C2;
								}
								if (!(text2 == ".xlm"))
								{
									goto IL_00C2;
								}
								goto IL_0183;
							}
							else if (!(text2 == ".cfm"))
							{
								goto IL_00C2;
							}
						}
						else if (num != 2651941483U)
						{
							if (num != 2702274340U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".css"))
							{
								goto IL_00C2;
							}
						}
						else if (!(text2 == ".csv"))
						{
							goto IL_00C2;
						}
					}
					else if (num > 2052304897U)
					{
						if (num > 2200917246U)
						{
							if (num != 2587096673U)
							{
								if (num != 2641099312U)
								{
									goto IL_00C2;
								}
								if (!(text2 == ".htm"))
								{
									goto IL_00C2;
								}
							}
							else if (!(text2 == ".cer"))
							{
								goto IL_00C2;
							}
						}
						else if (num != 2166136261U)
						{
							if (num != 2200917246U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".cgi"))
							{
								goto IL_00C2;
							}
						}
						else
						{
							if (text2 == null)
							{
								goto IL_00C2;
							}
							if (text2.Length != 0)
							{
								goto IL_00C2;
							}
						}
					}
					else if (num > 1934861564U)
					{
						if (num != 1937671683U)
						{
							if (num != 2052304897U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".docb"))
							{
								goto IL_00C2;
							}
							goto IL_0104;
						}
						else
						{
							if (!(text2 == ".dotm"))
							{
								goto IL_00C2;
							}
							goto IL_0104;
						}
					}
					else if (num != 1740533362U)
					{
						if (num != 1934861564U)
						{
							goto IL_00C2;
						}
						if (!(text2 == ".docm"))
						{
							goto IL_00C2;
						}
						goto IL_0104;
					}
					else if (!(text2 == ".jsp"))
					{
						goto IL_00C2;
					}
				}
				else if (num > 1076868727U)
				{
					if (num > 1539710253U)
					{
						if (num > 1616086803U)
						{
							if (num != 1654980454U)
							{
								if (num != 1680899145U)
								{
									if (num != 1719562636U)
									{
										goto IL_00C2;
									}
									if (!(text2 == ".dotx"))
									{
										goto IL_00C2;
									}
									goto IL_0104;
								}
								else
								{
									if (text2 == ".pdf")
									{
										this.method_127(UtilFunctions.ReadPDF(string_12), string_12, true);
										goto IL_00C2;
									}
									goto IL_00C2;
								}
							}
							else
							{
								if (text2 == ".wpd")
								{
									goto IL_0104;
								}
								goto IL_00C2;
							}
						}
						else if (num != 1613467945U)
						{
							if (num != 1616086803U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".docx"))
							{
								goto IL_00C2;
							}
							goto IL_0104;
						}
						else if (!(text2 == ".aspx"))
						{
							goto IL_00C2;
						}
					}
					else if (num > 1312483075U)
					{
						if (num != 1457164254U)
						{
							if (num != 1539710253U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".log"))
							{
								goto IL_00C2;
							}
						}
						else if (!(text2 == ".py"))
						{
							goto IL_00C2;
						}
					}
					else if (num != 1293625206U)
					{
						if (num != 1312483075U)
						{
							goto IL_00C2;
						}
						if (!(text2 == ".php"))
						{
							goto IL_00C2;
						}
					}
					else if (!(text2 == ".js"))
					{
						goto IL_00C2;
					}
				}
				else if (num > 285406141U)
				{
					if (num > 502676545U)
					{
						if (num != 754654932U)
						{
							if (num != 1076868727U)
							{
								goto IL_00C2;
							}
							if (!(text2 == ".rss"))
							{
								goto IL_00C2;
							}
						}
						else if (!(text2 == ".html"))
						{
							goto IL_00C2;
						}
					}
					else if (num != 469959950U)
					{
						if (num != 502676545U)
						{
							goto IL_00C2;
						}
						if (!(text2 == ".xltx"))
						{
							goto IL_00C2;
						}
						goto IL_0183;
					}
					else
					{
						if (!(text2 == ".xlsx"))
						{
							goto IL_00C2;
						}
						goto IL_0183;
					}
				}
				else if (num > 71852739U)
				{
					if (num != 284567498U)
					{
						if (num != 285406141U)
						{
							goto IL_00C2;
						}
						if (!(text2 == ".xlsm"))
						{
							goto IL_00C2;
						}
						goto IL_0183;
					}
					else
					{
						if (text2 == ".xltm")
						{
							goto IL_0183;
						}
						goto IL_00C2;
					}
				}
				else if (num != 3167014U)
				{
					if (num != 71852739U)
					{
						goto IL_00C2;
					}
					if (!(text2 == ".txt"))
					{
						goto IL_00C2;
					}
				}
				else if (!(text2 == ".xhtml"))
				{
					goto IL_00C2;
				}
				if (!this.radioFetchOnlyEmails.Checked)
				{
					this.method_126(File.ReadAllText(string_12), "");
				}
				else
				{
					FileInfo fileInfo = new FileInfo(string_12);
					if (fileInfo.Length > 0L)
					{
						if (fileInfo.Length / 1048576L >= 5L)
						{
							string text3 = "";
							int num2 = 0;
							foreach (string text4 in File.ReadAllLines(string_12))
							{
								if (num2++ <= 1000)
								{
									text3 = text3 + text4 + Environment.NewLine;
								}
								else
								{
									text3 = text3 + text4 + Environment.NewLine;
									this.method_127(text3, string_12, true);
									text3 = "";
									num2 = 0;
								}
							}
							if (text3.Length > 0)
							{
								this.method_127(text3, string_12, true);
							}
						}
						else
						{
							this.method_127(File.ReadAllText(string_12), string_12, true);
						}
					}
				}
				IL_00C2:
				return;
				IL_0104:
				if (!this.radioFetchOnlyEmails.Checked)
				{
					this.method_126(UtilFunctions.ReadWordProcessing(string_12), "");
					goto IL_00C2;
				}
				this.method_127(UtilFunctions.ReadWordProcessing(string_12), string_12, true);
				goto IL_00C2;
				IL_0183:
				if (!this.radioFetchOnlyEmails.Checked)
				{
					this.method_126(UtilFunctions.ReadExcelFileSAX(string_12), "");
				}
				else
				{
					this.method_127(UtilFunctions.ReadExcelFileSAX(string_12), string_12, true);
				}
			}
		}
		catch
		{
		}
	}

	private void method_126(string string_12, string string_13)
	{
		if (this.method_71(false))
		{
			Regex regex = new Regex("((https?|ftp|file)\\://|www.)[A-Za-z0-9\\.\\-]+(/[A-Za-z0-9\\?\\&\\=;\\+!'\\(\\)\\*\\-\\._~%]*)*", RegexOptions.IgnoreCase);
			MatchCollection matches = regex.Matches(string_12);
			int j;
			int i;
			for (i = 0; i < matches.Count; i = j + 1)
			{
				this.contactGridView.Invoke(new MethodInvoker(delegate
				{
					this.contactGridView.Rows.Insert(this.int_2, Array.Empty<object>());
					this.contactGridView[0, this.int_2].Value = this.imageList_0.Images[0];
					this.contactGridView[1, this.int_2].Value = "";
					this.contactGridView[2, this.int_2].Value = "";
					DataGridView dataGridView = this.contactGridView;
					int num = 3;
					WebLeadExtactor <>4__this = this;
					int num2 = this.int_2;
					<>4__this.int_2 = num2 + 1;
					dataGridView[num, num2].Value = matches[i].Groups[0].Value.ToLower();
					this.contactGridView.FirstDisplayedScrollingRowIndex = this.contactGridView.RowCount - 1;
				}));
				if (!this.method_71(false))
				{
					break;
				}
				j = i;
			}
			this.lblFetchedEmails.Invoke(new MethodInvoker(delegate
			{
				this.lblFetchedEmails.Text = (this.contactGridView.RowCount - 1).ToString() ?? "";
			}));
			this.lblDomainCount.Invoke(new MethodInvoker(delegate
			{
				this.lblDomainCount.Text = this.concurrentDictionary_1.Count.ToString() ?? "";
			}));
		}
	}

	private void btnFilesClearAll_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Are you sure to clear the files list?", WebLeadExtactor.bool_15 ? "Cute Web Phone Extractor Advance" : "Top Lead Extractor", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			for (int i = this.listViewFiles.Items.Count - 1; i >= 0; i--)
			{
				ListViewItem listViewItem = this.listViewFiles.Items[i];
				this.listViewFiles.Items.Remove(listViewItem);
			}
		}
	}

	private void method_127(string string_12, string string_13, bool bool_24 = false)
	{
		WebLeadExtactor.Class62 @class = new WebLeadExtactor.Class62();
		@class.rawContent = string_12;
		@class.<>4__this = this;
		try
		{
			if (@class.rawContent != null)
			{
				if (this.list_19 != null && this.list_19.Any<string>())
				{
					IEnumerable<string> enumerable = this.list_19;
					Func<string, bool> func;
					if ((func = @class.<>9__3) == null)
					{
						goto IL_0132;
					}
					IL_00EF:
					using (IEnumerator<string> enumerator = enumerable.Where(func).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string text = enumerator.Current;
							@class.rawContent = @class.rawContent.Replace(text, ".");
						}
						goto IL_0075;
					}
					IL_0132:
					func = (@class.<>9__3 = (string symb) => @class.rawContent.Contains(symb));
					goto IL_00EF;
				}
				IL_0075:
				if (this.list_20 != null && this.list_20.Any<string>())
				{
					IEnumerable<string> enumerable2 = this.list_20;
					Func<string, bool> func2;
					if ((func2 = @class.<>9__4) == null)
					{
						goto IL_01B3;
					}
					IL_0169:
					using (IEnumerator<string> enumerator2 = enumerable2.Where(func2).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							string text2 = enumerator2.Current;
							@class.rawContent = @class.rawContent.Replace(text2, "@");
						}
						goto IL_0086;
					}
					IL_01B3:
					func2 = (@class.<>9__4 = (string symb) => @class.rawContent.Contains(symb));
					goto IL_0169;
				}
				IL_0086:
				if (this.list_7.Count > 0)
				{
					for (int i = 0; i < this.list_7.Count; i++)
					{
						@class.rawContent = Regex.Replace(@class.rawContent, this.list_7[i], this.list_8[i]);
					}
				}
				if (this.list_9.Count > 0)
				{
					WebLeadExtactor.Class62 class2 = @class;
					IEnumerable<string> enumerable3 = this.list_9;
					string rawContent = @class.rawContent;
					Func<string, string, string> func3;
					if ((func3 = WebLeadExtactor.Class1.<>9__372_0) == null)
					{
						func3 = (WebLeadExtactor.Class1.<>9__372_0 = (string current, string varTxt) => Regex.Replace(current, varTxt, ""));
					}
					class2.rawContent = enumerable3.Aggregate(rawContent, func3);
				}
			}
			if (this.settings_1_0.bool_8 || WebLeadExtactor.bool_15)
			{
				this.method_44(@class.rawContent, "", string_13, true);
			}
			if (!WebLeadExtactor.bool_15 && this.settings_1_0.bool_7)
			{
				this.method_47(@class.rawContent, "", string_13, true);
			}
			if (this.lblFetchedEmails.InvokeRequired)
			{
				this.lblFetchedEmails.Invoke(new MethodInvoker(delegate
				{
					@class.<>4__this.lblFetchedEmails.Text = (@class.<>4__this.contactGridView.RowCount - 1).ToString() ?? "";
				}));
			}
			if (this.lblDomainCount.InvokeRequired)
			{
				this.lblDomainCount.Invoke(new MethodInvoker(delegate
				{
					@class.<>4__this.lblDomainCount.Text = @class.<>4__this.concurrentDictionary_1.Count.ToString() ?? "";
				}));
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool smethod_25()
	{
		return WebLeadExtactor.bool_15;
	}

	public static string smethod_26()
	{
		return (!WebLeadExtactor.bool_15) ? "3.1.81" : "3.1.81";
	}

	public void method_128(IWebBrowser chromiumWebBrowser, IBrowser browser)
	{
	}

	public void txtKeyWordBox_GotFocus(object sender, EventArgs e)
	{
		if (sender.Equals(this.txtKeyWordBox) && this.txtKeyWordBox.Text.Contains("\a Click to enter each keyword per line \a"))
		{
			this.txtKeyWordBox.Text = "";
			this.txtKeyWordBox.ForeColor = SystemColors.WindowText;
			this.txtKeyWordBox.Font = new Font(this.txtKeyWordBox.Font.Name, 10f, FontStyle.Regular);
		}
	}

	public void txtKeyWordBox_LostFocus(object sender, EventArgs e)
	{
		if (sender.Equals(this.txtKeyWordBox) && this.txtKeyWordBox.Text == "")
		{
			this.txtKeyWordBox.Text = this.string_9;
			this.txtKeyWordBox.SelectAll();
			this.txtKeyWordBox.SelectionAlignment = HorizontalAlignment.Center;
			this.txtKeyWordBox.ForeColor = Color.Gray;
			this.txtKeyWordBox.Font = new Font(this.txtKeyWordBox.Font.Name, 13f, FontStyle.Italic);
		}
	}

	public void method_129()
	{
		string text = this.matchRegionalSettings_0.method_8().Trim();
		if (text != "")
		{
			string text2 = Regex.Replace(text.ToLower(), "\\t|\\n|\\r", "\r");
			string[] array = text2.Split(new char[] { '\r' });
			IEnumerable<string> enumerable = array;
			Func<string, string> func;
			if ((func = WebLeadExtactor.Class1.<>9__380_0) == null)
			{
				goto IL_01B3;
			}
			IL_013C:
			IEnumerable<string> enumerable2 = enumerable.Select(func);
			Func<string, bool> func2;
			if ((func2 = WebLeadExtactor.Class1.<>9__380_1) == null)
			{
				func2 = (WebLeadExtactor.Class1.<>9__380_1 = (string str) => str.Length > 0);
			}
			List<string> list = enumerable2.Where(func2).ToList<string>();
			text = "";
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text3 = enumerator.Current;
					text += ((!(text == "")) ? ("!$^&~" + text3) : text3);
				}
				goto IL_0021;
			}
			IL_01B3:
			func = (WebLeadExtactor.Class1.<>9__380_0 = (string uri) => uri.Trim());
			goto IL_013C;
		}
		IL_0021:
		this.crawler_0.WriteConfig("ExtractorSettings", "Keywords", text, WebLeadExtactor.smethod_19("Code.ini"));
		this.crawler_0.WriteConfig("ExtractorSettings", "IsRegion", (!this.matchRegionalSettings_0.method_0()) ? "0" : "1", WebLeadExtactor.smethod_19("Code.ini"));
		this.crawler_0.WriteConfig("ExtractorSettings", "IsCity", (!this.matchRegionalSettings_0.method_1()) ? "0" : "1", WebLeadExtactor.smethod_19("Code.ini"));
		this.crawler_0.WriteConfig("ExtractorSettings", "IsProvice", (!this.matchRegionalSettings_0.method_2()) ? "0" : "1", WebLeadExtactor.smethod_19("Code.ini"));
		this.crawler_0.WriteConfig("ExtractorSettings", "IsCountry", (!this.matchRegionalSettings_0.method_3()) ? "0" : "1", WebLeadExtactor.smethod_19("Code.ini"));
	}

	public void method_130()
	{
		string text = this.matchCrawlSettings_0.method_0().Trim();
		if (text != "")
		{
			string text2 = Regex.Replace(text.ToLower(), "\\t|\\n|\\r", "\r");
			string[] array = text2.Split(new char[] { '\r' });
			IEnumerable<string> enumerable = array;
			Func<string, string> func;
			if ((func = WebLeadExtactor.Class1.<>9__381_0) == null)
			{
				goto IL_00C6;
			}
			IL_0052:
			IEnumerable<string> enumerable2 = enumerable.Select(func);
			Func<string, bool> func2;
			if ((func2 = WebLeadExtactor.Class1.<>9__381_1) == null)
			{
				func2 = (WebLeadExtactor.Class1.<>9__381_1 = (string str) => str.Length > 0);
			}
			List<string> list = enumerable2.Where(func2).ToList<string>();
			text = "";
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text3 = enumerator.Current;
					text += ((!(text == "")) ? ("!$^&~" + text3) : text3);
				}
				goto IL_00FE;
			}
			IL_00C6:
			func = (WebLeadExtactor.Class1.<>9__381_0 = (string uri) => uri.Trim());
			goto IL_0052;
		}
		IL_00FE:
		this.crawler_0.WriteConfig("ExtractorSettings", "CrawlMachKeywords", text, WebLeadExtactor.smethod_19("Code.ini"));
	}

	public void method_131()
	{
		this.checkBoxMustMathKeyword.Checked = false;
	}

	public void method_132()
	{
		this.chkCrawlPageFilters.Checked = false;
	}

	public void method_133(string country)
	{
		this.comboBoxCountry.Text = country;
	}

	private void comboBoxCountry_MouseClick(object sender, MouseEventArgs e)
	{
		Point point = this.method_119(this.comboBoxCountry);
		this.regionalSettings_0.Left = point.X - this.comboBoxCountry.Width / 2;
		this.regionalSettings_0.Top = 20;
		this.regionalSettings_0.ShowDialog();
	}

	public static int smethod_27()
	{
		return WebLeadExtactor.int_19 = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length;
	}

	public bool method_134()
	{
		return WebLeadExtactor.bool_9;
	}

	public void method_135(IWebBrowser chromiumWebBrowser, IBrowser browser, CefTerminationStatus status, int errorCode, string errorMessage)
	{
	}

	public void method_136(int browserNumber)
	{
		try
		{
			if (!(this.toolStripButtonSearch.Text != "Search Now"))
			{
				byte b = this.list_0[browserNumber].IsSearchEngineTab();
				if (b != 1)
				{
					if (b == 2)
					{
						this.WebEmailOptions.SelectedIndex = 1;
					}
				}
				else
				{
					this.WebEmailOptions.SelectedIndex = 0;
				}
			}
		}
		catch
		{
		}
	}

	private string method_137(string string_12)
	{
		try
		{
			int num = 0;
			int num2 = string_12.Length;
			char[] array = string_12.ToCharArray();
			for (int i = 0; i < string_12.Length - 1; i++)
			{
				if (char.IsLetterOrDigit(array[i]))
				{
					num = i;
					break;
				}
			}
			for (int num3 = string_12.Length - 1; num3 >= 0; num3--)
			{
				if (char.IsLetterOrDigit(array[num3]))
				{
					num2 = num3 + 1;
					break;
				}
			}
			return string_12.Substring(num, num2 - num);
		}
		catch (Exception)
		{
		}
		return string_12;
	}

	private void method_138(object object_11)
	{
		try
		{
			Marshal.ReleaseComObject(object_11);
			object_11 = null;
		}
		catch (Exception ex)
		{
			object_11 = null;
			MessageBox.Show("Unable to release the Object " + ex.ToString());
		}
		finally
		{
			GC.Collect();
		}
	}

	[CompilerGenerated]
	private void method_139()
	{
		this.labelStopping.Left = (this.labelStopping.Parent.Width - this.labelStopping.Width) / 2;
		this.labelStopping.Top = (this.labelStopping.Parent.Height - this.labelStopping.Height) / 2;
		this.labelStopping.Visible = true;
		this.labelStopping.BringToFront();
	}

	private const string string_0 = "3.1.81";

	private int int_0 = 0;

	private string string_1 = "";

	private string string_2 = "";

	private const string string_3 = "3.1.81";

	private List<DetailBrowser> list_0;

	private readonly object object_0 = new object();

	private bool bool_0 = false;

	private static WebLeadExtactor webLeadExtactor_0;

	private object object_1 = new object();

	private object object_2 = new object();

	private IWebCrawler iwebCrawler_0 = null;

	private static int int_1;

	private Thread thread_0;

	private Thread thread_1;

	private int int_2;

	private readonly int int_3;

	private List<string> list_1;

	private List<string> list_2;

	private Stopwatch stopwatch_0;

	private bool bool_1;

	private ConcurrentDictionary<string, object> concurrentDictionary_0 = new ConcurrentDictionary<string, object>();

	private ConcurrentDictionary<string, Tuple<int, int>> concurrentDictionary_1 = new ConcurrentDictionary<string, Tuple<int, int>>();

	private MatchRegionalSettings matchRegionalSettings_0 = null;

	private MatchCrawlSettings matchCrawlSettings_0 = null;

	private ConcurrentQueue<WebLeadExtactor.Class0> concurrentQueue_0 = new ConcurrentQueue<WebLeadExtactor.Class0>();

	private object object_3 = new object();

	private bool bool_2;

	private bool bool_3;

	private int int_4;

	private int int_5;

	private int int_6 = 8;

	private int int_7 = 12;

	private List<string> list_3 = new List<string>();

	private List<string> list_4 = new List<string>();

	private readonly List<string> list_5 = new List<string>();

	private readonly List<string> list_6 = new List<string>();

	private List<string> list_7 = new List<string>();

	private List<string> list_8 = new List<string>();

	private object object_4 = new object();

	private object object_5 = new object();

	private object object_6 = new object();

	private Crawler crawler_0 = null;

	private SaveOptions saveOptions_0;

	private List<string> list_9 = new List<string>();

	private long long_0 = 0L;

	private List<string> list_10 = new List<string>();

	private List<string> list_11 = new List<string>();

	private List<string> list_12 = new List<string>();

	private bool bool_4 = false;

	private bool bool_5 = false;

	private int int_8 = 0;

	private bool bool_6 = false;

	private string string_4;

	private object object_7 = new object();

	private List<string> list_13;

	private List<string> list_14;

	private List<string> list_15;

	private List<string> list_16;

	private List<string> list_17;

	private List<string> list_18;

	private object object_8 = new object();

	private int int_9 = 1;

	private string string_5;

	private int int_10 = -1;

	private readonly SolidBrush solidBrush_0;

	private StreamWriter streamWriter_0;

	private StreamWriter streamWriter_1;

	private bool bool_7;

	private int int_11 = 0;

	private static bool bool_8;

	private static bool bool_9 = false;

	private bool bool_10 = true;

	private int int_12;

	private string[] string_6 = new string[3];

	private bool bool_11 = true;

	private int int_13 = 0;

	private int int_14 = 1;

	private int int_15 = 2;

	private int int_16;

	private int int_17;

	private int int_18;

	private List<string> list_19;

	private List<string> list_20;

	private bool bool_12;

	private static int int_19 = 0;

	private bool bool_13 = false;

	private bool bool_14 = false;

	private RegionalSettings regionalSettings_0 = null;

	private Regex regex_0;

	private Regex regex_1;

	private static bool bool_15 = false;

	private List<Button> list_21 = new List<Button>();

	private int int_20 = -1;

	private string string_7 = "";

	private bool bool_16 = false;

	private static bool bool_17 = false;

	private static int int_21 = -1;

	private long long_1 = 0L;

	private object object_9 = new object();

	private static int int_22 = 0;

	private readonly object object_10 = new object();

	private int int_23 = 1;

	private short short_0 = 1;

	private short short_1 = 2;

	private bool bool_18 = false;

	private int int_24 = 1;

	private int int_25 = 0;

	private int int_26 = 8;

	private int int_27 = -1;

	private int int_28 = -1;

	private bool bool_19 = false;

	private string[] string_8 = new string[] { "!~!@!!" };

	private int int_29 = -1;

	private short short_2 = 0;

	private int int_30;

	private bool bool_20;

	private ConcurrentDictionary<string, bool> concurrentDictionary_2 = new ConcurrentDictionary<string, bool>();

	private ConcurrentDictionary<string, bool> concurrentDictionary_3 = new ConcurrentDictionary<string, bool>();

	private int int_31 = 0;

	private bool bool_21 = false;

	private bool bool_22 = false;

	private bool bool_23 = false;

	private string string_9 = Environment.NewLine + Environment.NewLine + "\a Click to enter each keyword per line \a";

	private string string_10 = "^\\D*(?:\\d\\D*){10,}$";

	private int int_32;

	private int int_33;

	private string string_11 = "Web Phone Extractor can extract 500 Phone Numbers per search. Please get registered to activate all the the features.";

	private int int_34 = 500;

	private readonly Settings_1 settings_1_0;

	private class Class0
	{
		public string string_0;

		public string string_1;

		public string string_2;
	}

	private enum Enum0
	{
		NORMALMESSAGE,
		HAPPYMESSAGE,
		WARNING,
		ERRORMESSAGE
	}

	public class GClass0
	{
		public string String_0 { get; set; }

		public object Object_0 { get; set; }

		public virtual string vmethod_0()
		{
			return this.String_0;
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private object object_0;
	}

	[CompilerGenerated]
	[Serializable]
	private sealed class Class1
	{
		internal bool <ReadSearchEngine>b__107_0(string s)
		{
			return s.Trim() != string.Empty;
		}

		internal bool <ReadSearchEngine>b__107_1(string s)
		{
			return s.LastIndexOf('[') == 0;
		}

		internal bool <ReadSearchEngine>b__107_2(string s)
		{
			return s.LastIndexOf(']') > 2;
		}

		internal bool <btnAddURL_Click>b__112_0(string webUri)
		{
			return webUri.Trim().Length > 3;
		}

		internal bool <btnImportURL_Click>b__113_3(string webUri)
		{
			return webUri.Trim().Length > 3;
		}

		internal string <btnSaveURL_Click>b__114_0(ListViewItem listItem)
		{
			return listItem.SubItems[0].Text;
		}

		internal string <DoWork>b__124_3(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWork>b__124_4(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWork>b__124_5(string w)
		{
			return w.Trim();
		}

		internal bool <DoWork>b__124_6(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWork>b__124_7(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWork>b__124_8(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWork>b__124_9(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWork>b__124_10(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWork>b__124_11(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWork>b__124_12(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWork>b__124_13(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWork>b__124_14(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_3(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_4(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_5(string w)
		{
			return w.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_6(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_7(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_8(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_9(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_10(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_11(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_12(string str)
		{
			return str.Length > 0;
		}

		internal string <DoWorkOnBrowser>b__125_13(string uri)
		{
			return uri.Trim();
		}

		internal bool <DoWorkOnBrowser>b__125_14(string str)
		{
			return str.Length > 0;
		}

		internal bool <StripHTML>b__157_0(HtmlNode x)
		{
			return x.Attributes["href"] != null;
		}

		internal int <MatchCodes>b__164_0(string y)
		{
			return y.Length;
		}

		internal bool <MatchCodes>b__164_1(char f)
		{
			return f == '+';
		}

		internal string <InsertWhatsAppToGrid>b__170_0(string current, string varTxt)
		{
			return Regex.Replace(current, varTxt, "");
		}

		internal string <InsertFaxToGrid>b__176_0(string current, string varTxt)
		{
			return Regex.Replace(current, varTxt, "");
		}

		internal string <InsertToGrid>b__177_0(string current, string varTxt)
		{
			return current.Replace(varTxt, string.Empty);
		}

		internal bool <LoadEmailServersList>b__192_0(string s)
		{
			return s.Trim().Length > 0;
		}

		internal string <DeletelistBoxKeywords>b__197_0(string current, ListViewItem item)
		{
			return current + item.SubItems[0].Text;
		}

		internal bool <GetMacAddress>b__226_0(NetworkInterface nic)
		{
			return nic.OperationalStatus == OperationalStatus.Up;
		}

		internal string <StartSearchInBrowser>b__276_1(string uri)
		{
			return uri.Trim();
		}

		internal bool <StartSearchInBrowser>b__276_2(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_3(string em)
		{
			return em.Trim();
		}

		internal bool <StartSearchInBrowser>b__276_4(string str)
		{
			return str.Length > 0;
		}

		internal bool <StartSearchInBrowser>b__276_5(string reg)
		{
			return reg != "";
		}

		internal bool <StartSearchInBrowser>b__276_6(string cond)
		{
			return cond != "";
		}

		internal bool <StartSearchInBrowser>b__276_7(string cond)
		{
			return cond != "";
		}

		internal bool <StartSearchInBrowser>b__276_8(string cond)
		{
			return cond != "";
		}

		internal string <StartSearchInBrowser>b__276_9(string em)
		{
			return em.Trim();
		}

		internal bool <StartSearchInBrowser>b__276_10(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_11(string uri)
		{
			return uri.Trim().ToLower();
		}

		internal bool <StartSearchInBrowser>b__276_12(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_13(string uri)
		{
			return uri.Trim().ToLower();
		}

		internal bool <StartSearchInBrowser>b__276_14(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_15(string uri)
		{
			return uri.Trim();
		}

		internal bool <StartSearchInBrowser>b__276_16(string str)
		{
			return str.Length > 0;
		}

		internal bool <StartSearchInBrowser>b__276_17(string line)
		{
			return line.Trim().Length > 1;
		}

		internal string <StartSearchInBrowser>b__276_18(string uri)
		{
			return uri.Trim();
		}

		internal bool <StartSearchInBrowser>b__276_19(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_20(string uri)
		{
			return uri;
		}

		internal bool <StartSearchInBrowser>b__276_21(string str)
		{
			return str.Length > 0;
		}

		internal string <StartSearchInBrowser>b__276_22(string uri)
		{
			return uri;
		}

		internal bool <StartSearchInBrowser>b__276_23(string str)
		{
			return str.Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_3(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_5(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_7(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_9(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_11(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_13(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_15(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_17(ListViewItem item)
		{
			return item.SubItems[0].Text.Trim().Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_19(string uri)
		{
			return uri.Trim();
		}

		internal bool <toolStripButtonSearch_Click>b__277_20(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_2(ListViewItem item)
		{
			return item.SubItems[0].Text;
		}

		internal string <toolStripButtonSearch_Click>b__277_21(string em)
		{
			return em.Trim();
		}

		internal bool <toolStripButtonSearch_Click>b__277_22(string str)
		{
			return str.Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_23(string reg)
		{
			return reg != "";
		}

		internal bool <toolStripButtonSearch_Click>b__277_24(string cond)
		{
			return cond != "";
		}

		internal bool <toolStripButtonSearch_Click>b__277_25(string cond)
		{
			return cond != "";
		}

		internal bool <toolStripButtonSearch_Click>b__277_26(string cond)
		{
			return cond != "";
		}

		internal string <toolStripButtonSearch_Click>b__277_27(string em)
		{
			return em.Trim();
		}

		internal bool <toolStripButtonSearch_Click>b__277_28(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_29(string uri)
		{
			return uri.Trim().ToLower();
		}

		internal bool <toolStripButtonSearch_Click>b__277_30(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_31(string uri)
		{
			return uri.Trim().ToLower();
		}

		internal bool <toolStripButtonSearch_Click>b__277_32(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_33(string uri)
		{
			return uri.Trim();
		}

		internal bool <toolStripButtonSearch_Click>b__277_34(string str)
		{
			return str.Length > 0;
		}

		internal bool <toolStripButtonSearch_Click>b__277_35(string line)
		{
			return line.Trim().Length > 1;
		}

		internal string <toolStripButtonSearch_Click>b__277_36(string uri)
		{
			return uri.Trim();
		}

		internal bool <toolStripButtonSearch_Click>b__277_37(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_38(string uri)
		{
			return uri;
		}

		internal bool <toolStripButtonSearch_Click>b__277_39(string str)
		{
			return str.Length > 0;
		}

		internal string <toolStripButtonSearch_Click>b__277_40(string uri)
		{
			return uri;
		}

		internal bool <toolStripButtonSearch_Click>b__277_41(string str)
		{
			return str.Length > 0;
		}

		internal bool <RemoveOldFiles>b__280_0(FileInfo file)
		{
			return DateTime.UtcNow - file.LastWriteTimeUtc > TimeSpan.FromDays(10.0);
		}

		internal string <toolStripButtonFilter_Click>b__289_9(string current, string c)
		{
			return current.Replace(c, string.Empty);
		}

		internal string[] <LoadLastSearchAndData>b__302_4(string line)
		{
			return line.Split(new char[] { ',' });
		}

		internal bool <LoadLastSearchAndData>b__302_5(string[] rec)
		{
			return rec.Length > 3;
		}

		internal bool <LoadLastSearchAndData>b__302_6(string link)
		{
			return link.Trim().Length > 0;
		}

		internal bool <LoadSearchSettings>b__308_0(string webUri)
		{
			return webUri.Trim().Length > 3;
		}

		internal string <LoadSearchSettings>b__308_1(string webUri)
		{
			return (webUri.Contains("https://") || webUri.Contains("http://")) ? webUri : ("http://" + webUri);
		}

		internal bool <LoadSearchSettings>b__308_2(string completeUrl)
		{
			return Regex.Match(completeUrl.Trim(), "(http|ftp|https):\\/\\/[\\w\\-_]+(\\.[\\w\\-_]+)+([\\w\\-\\.,@?^=%&amp;:/~\\+#]*[\\w\\-\\@?^=%&amp;/~\\+#])?").Success;
		}

		internal string <LoadSearchSettings>b__308_5(<>f__AnonymousType0<string, ListViewItem> <>h__TransparentIdentifier0)
		{
			return <>h__TransparentIdentifier0.completeUrl;
		}

		internal string <listViewOutboxErrorMsg_KeyDown>b__334_0(string current, ListViewItem item)
		{
			return current + item.SubItems[0].Text + " " + item.SubItems[1].Text;
		}

		internal string <listViewOutboxErrorMsg_MouseDoubleClick>b__335_0(string current, ListViewItem item)
		{
			return current + item.SubItems[1].Text;
		}

		internal string <InsertToGridFromFile>b__372_0(string current, string varTxt)
		{
			return Regex.Replace(current, varTxt, "");
		}

		internal string <SaveEmailMatchSettings>b__380_0(string uri)
		{
			return uri.Trim();
		}

		internal bool <SaveEmailMatchSettings>b__380_1(string str)
		{
			return str.Length > 0;
		}

		internal string <SaveCrawlMatchSettings>b__381_0(string uri)
		{
			return uri.Trim();
		}

		internal bool <SaveCrawlMatchSettings>b__381_1(string str)
		{
			return str.Length > 0;
		}

		public static readonly WebLeadExtactor.Class1 class1_0 = new WebLeadExtactor.Class1();

		public static Func<string, bool> <>9__107_0;

		public static Func<string, bool> <>9__107_1;

		public static Func<string, bool> <>9__107_2;

		public static Func<string, bool> <>9__112_0;

		public static Func<string, bool> <>9__113_3;

		public static Func<ListViewItem, string> <>9__114_0;

		public static Func<string, string> <>9__124_3;

		public static Func<string, bool> <>9__124_4;

		public static Func<string, string> <>9__124_5;

		public static Func<string, bool> <>9__124_6;

		public static Func<string, string> <>9__124_7;

		public static Func<string, bool> <>9__124_8;

		public static Func<string, string> <>9__124_9;

		public static Func<string, bool> <>9__124_10;

		public static Func<string, string> <>9__124_11;

		public static Func<string, bool> <>9__124_12;

		public static Func<string, string> <>9__124_13;

		public static Func<string, bool> <>9__124_14;

		public static Func<string, string> <>9__125_3;

		public static Func<string, bool> <>9__125_4;

		public static Func<string, string> <>9__125_5;

		public static Func<string, bool> <>9__125_6;

		public static Func<string, string> <>9__125_7;

		public static Func<string, bool> <>9__125_8;

		public static Func<string, string> <>9__125_9;

		public static Func<string, bool> <>9__125_10;

		public static Func<string, string> <>9__125_11;

		public static Func<string, bool> <>9__125_12;

		public static Func<string, string> <>9__125_13;

		public static Func<string, bool> <>9__125_14;

		public static Func<HtmlNode, bool> <>9__157_0;

		public static Func<string, int> <>9__164_0;

		public static Func<char, bool> <>9__164_1;

		public static Func<string, string, string> <>9__170_0;

		public static Func<string, string, string> <>9__176_0;

		public static Func<string, string, string> <>9__177_0;

		public static Func<string, bool> <>9__192_0;

		public static Func<string, ListViewItem, string> <>9__197_0;

		public static Func<NetworkInterface, bool> <>9__226_0;

		public static Func<string, string> <>9__276_1;

		public static Func<string, bool> <>9__276_2;

		public static Func<string, string> <>9__276_3;

		public static Func<string, bool> <>9__276_4;

		public static Func<string, bool> <>9__276_5;

		public static Func<string, bool> <>9__276_6;

		public static Func<string, bool> <>9__276_7;

		public static Func<string, bool> <>9__276_8;

		public static Func<string, string> <>9__276_9;

		public static Func<string, bool> <>9__276_10;

		public static Func<string, string> <>9__276_11;

		public static Func<string, bool> <>9__276_12;

		public static Func<string, string> <>9__276_13;

		public static Func<string, bool> <>9__276_14;

		public static Func<string, string> <>9__276_15;

		public static Func<string, bool> <>9__276_16;

		public static Func<string, bool> <>9__276_17;

		public static Func<string, string> <>9__276_18;

		public static Func<string, bool> <>9__276_19;

		public static Func<string, string> <>9__276_20;

		public static Func<string, bool> <>9__276_21;

		public static Func<string, string> <>9__276_22;

		public static Func<string, bool> <>9__276_23;

		public static Func<ListViewItem, bool> <>9__277_3;

		public static Func<ListViewItem, bool> <>9__277_5;

		public static Func<ListViewItem, bool> <>9__277_7;

		public static Func<ListViewItem, bool> <>9__277_9;

		public static Func<ListViewItem, bool> <>9__277_11;

		public static Func<ListViewItem, bool> <>9__277_13;

		public static Func<ListViewItem, bool> <>9__277_15;

		public static Func<ListViewItem, bool> <>9__277_17;

		public static Func<string, string> <>9__277_19;

		public static Func<string, bool> <>9__277_20;

		public static Func<ListViewItem, string> <>9__277_2;

		public static Func<string, string> <>9__277_21;

		public static Func<string, bool> <>9__277_22;

		public static Func<string, bool> <>9__277_23;

		public static Func<string, bool> <>9__277_24;

		public static Func<string, bool> <>9__277_25;

		public static Func<string, bool> <>9__277_26;

		public static Func<string, string> <>9__277_27;

		public static Func<string, bool> <>9__277_28;

		public static Func<string, string> <>9__277_29;

		public static Func<string, bool> <>9__277_30;

		public static Func<string, string> <>9__277_31;

		public static Func<string, bool> <>9__277_32;

		public static Func<string, string> <>9__277_33;

		public static Func<string, bool> <>9__277_34;

		public static Func<string, bool> <>9__277_35;

		public static Func<string, string> <>9__277_36;

		public static Func<string, bool> <>9__277_37;

		public static Func<string, string> <>9__277_38;

		public static Func<string, bool> <>9__277_39;

		public static Func<string, string> <>9__277_40;

		public static Func<string, bool> <>9__277_41;

		public static Func<FileInfo, bool> <>9__280_0;

		public static Func<string, string, string> <>9__289_9;

		public static Func<string, string[]> <>9__302_4;

		public static Func<string[], bool> <>9__302_5;

		public static Func<string, bool> <>9__302_6;

		public static Func<string, bool> <>9__308_0;

		public static Func<string, string> <>9__308_1;

		public static Func<string, bool> <>9__308_2;

		public static Func<<>f__AnonymousType0<string, ListViewItem>, string> <>9__308_5;

		public static Func<string, ListViewItem, string> <>9__334_0;

		public static Func<string, ListViewItem, string> <>9__335_0;

		public static Func<string, string, string> <>9__372_0;

		public static Func<string, string> <>9__380_0;

		public static Func<string, bool> <>9__380_1;

		public static Func<string, string> <>9__381_0;

		public static Func<string, bool> <>9__381_1;
	}

	[CompilerGenerated]
	private sealed class Class2
	{
		internal bool <FWRule>b__0(INetFwRule rule)
		{
			return rule.Name.IndexOf(this.firewallRule.Name) != -1;
		}

		public INetFwRule firewallRule;
	}

	[CompilerGenerated]
	private sealed class Class3
	{
		internal bool <GetNewLinks>b__0(object match)
		{
			return !this.newLinks.Contains(match.ToString());
		}

		public List<string> newLinks;

		public Func<object, bool> <>9__0;
	}

	[CompilerGenerated]
	private sealed class Class4
	{
		internal void <btnImportURL_Click>b__4()
		{
			this.<>4__this.labelStopping.Text = "Wrong URL:" + this.completeUrl;
		}

		public string completeUrl;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class5
	{
		internal void <DoWork>b__1()
		{
			if (this.<>4__this.chkCrawlPageFilters.Checked)
			{
				string text = this.<>4__this.matchCrawlSettings_0.method_0().Trim();
				if (text != "")
				{
					string text2 = Regex.Replace(text.ToLower(), "\\t|\\n|\\r", "\r");
					string[] array = text2.Split(new char[] { '\r' });
					List<string> list = this.filterKeywordsList;
					IEnumerable<string> enumerable = array;
					Func<string, string> func;
					if ((func = WebLeadExtactor.Class1.<>9__124_7) == null)
					{
						func = (WebLeadExtactor.Class1.<>9__124_7 = (string uri) => uri.Trim());
					}
					IEnumerable<string> enumerable2 = enumerable.Select(func);
					Func<string, bool> func2;
					if ((func2 = WebLeadExtactor.Class1.<>9__124_8) == null)
					{
						func2 = (WebLeadExtactor.Class1.<>9__124_8 = (string str) => str.Length > 0);
					}
					list.AddRange(enumerable2.Where(func2).ToList<string>());
				}
			}
		}

		public List<string> filterKeywordsList;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class6
	{
		internal void <DoWorkOnBrowser>b__1()
		{
			if (this.<>4__this.chkCrawlPageFilters.Checked)
			{
				string text = this.<>4__this.matchCrawlSettings_0.method_0().Trim();
				if (text != "")
				{
					string text2 = Regex.Replace(text.ToLower(), "\\t|\\n|\\r", "\r");
					string[] array = text2.Split(new char[] { '\r' });
					List<string> list = this.filterKeywordsList;
					IEnumerable<string> enumerable = array;
					Func<string, string> func;
					if ((func = WebLeadExtactor.Class1.<>9__125_7) == null)
					{
						func = (WebLeadExtactor.Class1.<>9__125_7 = (string uri) => uri.Trim());
					}
					IEnumerable<string> enumerable2 = enumerable.Select(func);
					Func<string, bool> func2;
					if ((func2 = WebLeadExtactor.Class1.<>9__125_8) == null)
					{
						func2 = (WebLeadExtactor.Class1.<>9__125_8 = (string str) => str.Length > 0);
					}
					list.AddRange(enumerable2.Where(func2).ToList<string>());
				}
			}
		}

		public List<string> filterKeywordsList;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class7
	{
		internal void <CompletesearchProcess>b__1()
		{
			this.ctl.Enabled = true;
		}

		public Control ctl;
	}

	[CompilerGenerated]
	private sealed class Class8
	{
		internal void <HardStop>b__0()
		{
			this.<>4__this.method_4(this.browserID);
		}

		internal void <HardStop>b__1()
		{
			this.<>4__this.method_4(this.browserID);
			MessageBox.Show(this.<>4__this, "Please resolve the captcha.");
		}

		public WebLeadExtactor <>4__this;

		public int browserID;
	}

	[CompilerGenerated]
	private sealed class Class9
	{
		internal void <PromptToResolveCaptcha>b__0()
		{
			WebLeadExtactor.int_21 = ((!this.bCaptchaAppearedNow) ? (-1) : this.browserID);
			WebLeadExtactor.bool_17 = this.bCaptchaAppearedNow;
			this.<>4__this.iwebCrawler_0.SetCaptchaAppreared(this.bCaptchaAppearedNow);
			if (this.bCaptchaAppearedNow)
			{
				this.<>4__this.method_4(this.browserID);
			}
		}

		public bool bCaptchaAppearedNow;

		public int browserID;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class10
	{
		internal void <EnableControls>b__0()
		{
			this.ctl.Enabled = true;
		}

		public Control ctl;
	}

	[CompilerGenerated]
	private sealed class Class11
	{
		internal void <ParsingURLMsg>b__0()
		{
			this.<>4__this.txtParsingURL.Text = this.msg;
		}

		public WebLeadExtactor <>4__this;

		public string msg;
	}

	[CompilerGenerated]
	private sealed class Class12
	{
		internal void <AddRowtoGrid>b__0()
		{
			this.<>4__this.int_2 = this.<>4__this.contactGridView.RowCount - 1;
			this.<>4__this.contactGridView.Rows.Insert(this.<>4__this.int_2, Array.Empty<object>());
			this.<>4__this.contactGridView[0, this.<>4__this.int_2].Value = this.<>4__this.imageList_0.Images[this.image];
			this.<>4__this.contactGridView[1, this.<>4__this.int_2].Value = this.contact;
			this.<>4__this.contactGridView[2, this.<>4__this.int_2].Value = this.pageTitle;
			this.<>4__this.contactGridView[3, this.<>4__this.int_2].Value = this.pageUrl;
			this.<>4__this.contactGridView[4, this.<>4__this.int_2].Value = this.image;
			this.retVal = 1;
			if (this.pageUrl != "" && this.<>4__this.method_49(this.pageUrl, 1, true))
			{
				this.retVal = 3;
			}
		}

		public WebLeadExtactor <>4__this;

		public int image;

		public string contact;

		public string pageTitle;

		public string pageUrl;

		public short retVal;
	}

	[CompilerGenerated]
	private sealed class Class13
	{
		internal bool <MatchDate>b__0(string dateRegx)
		{
			return Regex.Match(this.numDate.Trim(), dateRegx).Success;
		}

		public string numDate;
	}

	[CompilerGenerated]
	private sealed class Class14
	{
		public List<Match> mc;
	}

	[CompilerGenerated]
	private sealed class Class15
	{
		internal bool <InsertPhoneToGrid>b__3(string w)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().Contains(w.ToLower());
		}

		public int i;

		public WebLeadExtactor.Class14 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class16
	{
		internal bool <InsertPhoneToGrid>b__2(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		internal bool <InsertPhoneToGrid>b__4(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		public string phone;

		public WebLeadExtactor.Class15 CS$<>8__locals2;

		public Func<string, bool> <>9__2;
	}

	[CompilerGenerated]
	private sealed class Class17
	{
		internal bool <InsertPhoneToGrid>b__1(string w)
		{
			return this.CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.mc[this.j].Groups[0].Value.ToLower().Contains(w.ToLower());
		}

		public int j;

		public WebLeadExtactor.Class16 CS$<>8__locals3;
	}

	[CompilerGenerated]
	private sealed class Class18
	{
		public List<Match> mc;
	}

	[CompilerGenerated]
	private sealed class Class19
	{
		internal bool <InsertWhatsAppToGrid>b__7(string w)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().Contains(w.ToLower());
		}

		public int i;

		public WebLeadExtactor.Class18 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class20
	{
		internal bool <InsertWhatsAppToGrid>b__6(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		internal bool <InsertWhatsAppToGrid>b__8(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		public string phone;

		public Func<string, bool> <>9__6;
	}

	[CompilerGenerated]
	private sealed class Class21
	{
		internal bool <InsertWhatsAppToGrid>b__4(string w)
		{
			return this.splitPhone.ToLower().Contains(w.ToLower());
		}

		public string splitPhone;
	}

	[CompilerGenerated]
	private sealed class Class22
	{
		internal bool <InsertWhatsAppToGrid>b__5(string rgx)
		{
			return Regex.Match(this.splitPhone, rgx).Success;
		}

		public string splitPhone;
	}

	[CompilerGenerated]
	private sealed class Class23
	{
		public MatchCollection mc;
	}

	[CompilerGenerated]
	private sealed class Class24
	{
		internal bool <InsertEmailToGrid>b__0(string filter)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().StartsWith(filter);
		}

		internal bool <InsertEmailToGrid>b__1(string filter)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().EndsWith(filter);
		}

		internal bool <InsertEmailToGrid>b__2(string filter)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().StartsWith(filter);
		}

		internal bool <InsertEmailToGrid>b__3(string filter)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().EndsWith(filter);
		}

		public int i;

		public WebLeadExtactor.Class23 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class25
	{
		internal MatchCollection <InsertFaxToGrid>b__1(string faxReg)
		{
			return Regex.Matches(this.param0, faxReg, RegexOptions.IgnoreCase);
		}

		public string param0;

		public Func<string, MatchCollection> <>9__1;
	}

	[CompilerGenerated]
	private sealed class Class26
	{
		public MatchCollection mc;
	}

	[CompilerGenerated]
	private sealed class Class27
	{
		internal bool <InsertFaxToGrid>b__8(string w)
		{
			return this.CS$<>8__locals1.mc[this.i].Groups[0].Value.ToLower().Contains(w.ToLower());
		}

		public int i;

		public WebLeadExtactor.Class26 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class28
	{
		internal bool <InsertFaxToGrid>b__7(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		internal bool <InsertFaxToGrid>b__9(string rgx)
		{
			return Regex.Match(this.phone, rgx).Success;
		}

		public string phone;

		public Func<string, bool> <>9__7;
	}

	[CompilerGenerated]
	private sealed class Class29
	{
		public MatchCollection more;
	}

	[CompilerGenerated]
	private sealed class Class30
	{
		internal bool <InsertFaxToGrid>b__6(string w)
		{
			return this.CS$<>8__locals2.more[this.j].Groups[0].Value.ToLower().Contains(w.ToLower());
		}

		public int j;

		public WebLeadExtactor.Class29 CS$<>8__locals2;
	}

	[CompilerGenerated]
	private sealed class Class31
	{
		internal bool <InsertFaxToGrid>b__4(string w)
		{
			return this.splitPhone.ToLower().Contains(w.ToLower());
		}

		public string splitPhone;
	}

	[CompilerGenerated]
	private sealed class Class32
	{
		internal bool <InsertFaxToGrid>b__5(string rgx)
		{
			return Regex.Match(this.splitPhone, rgx).Success;
		}

		public string splitPhone;
	}

	[CompilerGenerated]
	private sealed class Class33
	{
		internal bool <InsertToGrid>b__5(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__6(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__7(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__8(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__9(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__12(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__13(string w)
		{
			return Regex.IsMatch(this.rawContent, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__14(string symb)
		{
			return this.rawContent.Contains(symb);
		}

		internal bool <InsertToGrid>b__15(string symb)
		{
			return this.rawContent.Contains(symb);
		}

		internal void <InsertToGrid>b__1()
		{
			this.<>4__this.lblFetchedEmails.Text = (this.<>4__this.contactGridView.RowCount - 1).ToString() ?? "";
		}

		internal void <InsertToGrid>b__2()
		{
			this.<>4__this.lblDomainCount.Text = this.<>4__this.concurrentDictionary_1.Count.ToString() ?? "";
		}

		public string rawContent;

		public WebLeadExtactor <>4__this;

		public Func<string, bool> <>9__14;

		public Func<string, bool> <>9__15;
	}

	[CompilerGenerated]
	private sealed class Class34
	{
		internal bool <InsertToGrid>b__3(string w)
		{
			return Regex.IsMatch(this.title, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__4(string w)
		{
			return Regex.IsMatch(this.title, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__10(string w)
		{
			return Regex.IsMatch(this.title, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		internal bool <InsertToGrid>b__11(string w)
		{
			return Regex.IsMatch(this.title, "\\b" + w + "\\b", RegexOptions.IgnoreCase);
		}

		public string title;
	}

	[CompilerGenerated]
	private sealed class Class35
	{
		internal void <SendPageLoadRequestToBrower>b__0()
		{
			this.<>4__this.txtParsingURL.Text = this.url;
		}

		public WebLeadExtactor <>4__this;

		public string url;

		public MethodInvoker <>9__0;
	}

	[CompilerGenerated]
	private sealed class Class36
	{
		internal void <AddLogToOutboxLogWindow>b__0()
		{
			try
			{
				this.<>4__this.listViewOutboxErrorMsg.BeginUpdate();
				if (this.msgType == WebLeadExtactor.Enum0.ERRORMESSAGE || this.msgType == WebLeadExtactor.Enum0.WARNING)
				{
					this.<>4__this.method_68(this.msg, this.url);
				}
				if (!this.<>4__this.chkShowErrorOnly.Checked || this.msgType != WebLeadExtactor.Enum0.NORMALMESSAGE)
				{
					ListViewItem listViewItem = new ListViewItem
					{
						Text = this.msg
					};
					listViewItem.SubItems.Add(this.url);
					switch (this.msgType)
					{
					case WebLeadExtactor.Enum0.HAPPYMESSAGE:
						listViewItem.ForeColor = Color.DarkGreen;
						break;
					case WebLeadExtactor.Enum0.WARNING:
						listViewItem.ForeColor = Color.BlueViolet;
						break;
					case WebLeadExtactor.Enum0.ERRORMESSAGE:
						listViewItem.ForeColor = Color.Red;
						break;
					}
					this.<>4__this.listViewOutboxErrorMsg.Items.Add(listViewItem);
					if (this.<>4__this.listViewOutboxErrorMsg.Items.Count > 1000)
					{
						this.<>4__this.listViewOutboxErrorMsg.Clear();
						this.<>4__this.method_65();
					}
				}
			}
			finally
			{
				this.<>4__this.listViewOutboxErrorMsg.EndUpdate();
			}
		}

		public WebLeadExtactor <>4__this;

		public WebLeadExtactor.Enum0 msgType;

		public string msg;

		public string url;
	}

	[CompilerGenerated]
	private sealed class Class37
	{
		internal void <TimeElaped>b__0()
		{
			this.<>4__this.lblTimeElapsed.Text = this.elapsedTime;
		}

		public string elapsedTime;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class38
	{
		internal bool <Identifier>b__0(ManagementObject mo)
		{
			return mo[this.wmiMustBeTrue].ToString() == "True";
		}

		internal bool <Identifier>b__1(ManagementObject mo)
		{
			return this.result[0] == "";
		}

		public string wmiMustBeTrue;

		public string[] result;

		public Func<ManagementObject, bool> <>9__0;

		public Func<ManagementObject, bool> <>9__1;
	}

	[CompilerGenerated]
	private sealed class Class39
	{
		internal bool <Identifier>b__0(ManagementBaseObject mo)
		{
			return this.result[0] != null && this.result[0] == "";
		}

		public string[] result;

		public Func<ManagementBaseObject, bool> <>9__0;
	}

	[CompilerGenerated]
	private sealed class Class40
	{
		internal void <ShowErrorMsg>b__0()
		{
			this.<>4__this.int_0 = this.<>4__this.int_0 + 1;
			this.<>4__this.crawler_0.setConnection(this.<>4__this.int_16);
			if (this.<>4__this.int_0 > 2)
			{
				if (this.<>4__this.string_2 == "")
				{
					this.<>4__this.string_2 = "Your license is not validating online. Please check your internet connection and click on \"Activate Full Version\" button and reregister the software otherwise contact support at aslogger@ahmadsoftware.com with purchasing information. Support person will contact you to resolve the issue.";
				}
				this.<>4__this.int_23 = (int)this.<>4__this.short_0;
			}
			if (this.<>4__this.int_0 >= 4)
			{
				if (this.<>4__this.string_2 == "")
				{
					this.<>4__this.string_2 = "Your license is not validating online. Please check your internet connection and click on \"Activate Full Version\" button and reregister the software otherwise contact support at aslogger@ahmadsoftware.com with purchasing information. Support person will contact you to resolve the issue.";
				}
			}
			else if (this.domain != this.<>4__this.int_13)
			{
				if (this.domain != this.<>4__this.int_15)
				{
					if (this.domain == this.<>4__this.int_14)
					{
						this.<>4__this.int_23 = this.<>4__this.method_84(this.<>4__this.int_13);
					}
				}
				else
				{
					this.<>4__this.int_23 = this.<>4__this.method_84(this.<>4__this.int_14);
				}
			}
			else
			{
				this.<>4__this.int_23 = this.<>4__this.method_84(this.<>4__this.int_15);
			}
		}

		public WebLeadExtactor <>4__this;

		public int domain;
	}

	[CompilerGenerated]
	private sealed class Class41
	{
		public List<string> keywordsList;

		public bool isSearchEngineEmailCrawling;

		public int lActiveBrowserID;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class42
	{
		internal void <StartSearchInBrowser>b__24()
		{
			this.CS$<>8__locals1.<>4__this.DoWorkOnBrowser(this.CS$<>8__locals1.keywordsList, this.CS$<>8__locals1.isSearchEngineEmailCrawling, this.CS$<>8__locals1.<>4__this.iwebCrawler_0, this.tab, this.CS$<>8__locals1.lActiveBrowserID);
		}

		public int tab;

		public WebLeadExtactor.Class41 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class43
	{
		public List<string> uriList;

		public bool isSearchEngineEmailCrawling;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class44
	{
		internal string <toolStripButtonSearch_Click>b__4(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, false))).Replace("%page%", "1").Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__6(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("%linksnum%", "100")
				.Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__8(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("%linksnum%", "100")
				.Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__10(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__12(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__14(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__16(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace(" ", "%20").Replace("%page%", "0")
				.Replace("\0", string.Empty);
		}

		internal string <toolStripButtonSearch_Click>b__18(ListViewItem item)
		{
			return this.listItem.SubItems[2].Text.Replace("%search%", HttpUtility.UrlEncode(this.CS$<>8__locals1.<>4__this.method_88(item, true))).Replace("%page%", "0").Replace("\0", string.Empty);
		}

		public ListViewItem listItem;

		public WebLeadExtactor.Class43 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class45
	{
		internal void <toolStripButtonSearch_Click>b__42()
		{
			this.CS$<>8__locals2.<>4__this.DoWork(this.CS$<>8__locals2.uriList, this.CS$<>8__locals2.isSearchEngineEmailCrawling, this.CS$<>8__locals2.<>4__this.iwebCrawler_0, this.tab);
		}

		public int tab;

		public WebLeadExtactor.Class43 CS$<>8__locals2;
	}

	[CompilerGenerated]
	private sealed class Class46
	{
		internal void <EnableToolbar>b__0()
		{
			this.<>4__this.toolStripButtonSearch.Image = ((!this.bEnable) ? Resources.stop : Resources.search);
			this.<>4__this.toolStripButtonSearch.Text = ((!this.bEnable) ? "Stop Search" : "Search Now");
			this.<>4__this.WebEmailOptions.Enabled = (this.<>4__this.panelOpenOptions.Enabled = this.bEnable);
		}

		internal void <EnableToolbar>b__1()
		{
			this.<>4__this.toolStripButtonSettings.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonAbout.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonSave.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonActivate.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonClear.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonDomainValidation.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonFilter.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonHelp.Enabled = this.bEnable;
			this.<>4__this.toolStripButtonQuit.Enabled = this.bEnable;
			this.<>4__this.loadLastSearchResultsToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.saveTheSearchURLsListInFileToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.openLogFileToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.showAutosaveDirectoriesLIstToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.toolStripMenuItemErrorFile.Enabled = this.bEnable;
			this.<>4__this.exitToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.settingsToolStripMenuItem.Enabled = this.bEnable;
			this.<>4__this.stopSearchToolStripMenuItem.Enabled = !this.bEnable;
			this.<>4__this.toolStripButtonClearCrawlHistory.Enabled = this.bEnable;
		}

		public WebLeadExtactor <>4__this;

		public bool bEnable;
	}

	[CompilerGenerated]
	private sealed class Class47
	{
		internal bool <toolStripButtonFilter_Click>b__0(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[1].Value.ToString().ToLower().StartsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__1(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[1].Value.ToString().ToLower().EndsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__2(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[1].Value.ToString().ToLower().Contains(f);
		}

		internal bool <toolStripButtonFilter_Click>b__3(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[2].Value.ToString().ToLower().StartsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__4(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[2].Value.ToString().ToLower().EndsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__5(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[2].Value.ToString().ToLower().Contains(f);
		}

		internal bool <toolStripButtonFilter_Click>b__6(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[3].Value.ToString().ToLower().StartsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__7(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[3].Value.ToString().ToLower().EndsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__8(string f)
		{
			return this.<>4__this.contactGridView.Rows[this.n].Cells[3].Value.ToString().ToLower().Contains(f);
		}

		public int n;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class48
	{
		internal bool <toolStripButtonFilter_Click>b__10(string f)
		{
			return this.contact.ToLower().StartsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__11(string f)
		{
			return this.contact.ToLower().EndsWith(f);
		}

		internal bool <toolStripButtonFilter_Click>b__12(string f)
		{
			return this.contact.ToLower().Contains(f);
		}

		public string contact;
	}

	[CompilerGenerated]
	private sealed class Class49
	{
		internal void <LoadAutoSaveRowtoGrid>b__0()
		{
			this.<>4__this.int_2 = this.<>4__this.contactGridView.RowCount - 1;
			this.<>4__this.contactGridView.Rows.Insert(this.<>4__this.int_2, Array.Empty<object>());
			this.<>4__this.contactGridView[0, this.<>4__this.int_2].Value = this.<>4__this.imageList_0.Images[this.image];
			this.<>4__this.contactGridView[1, this.<>4__this.int_2].Value = this.contact;
			this.<>4__this.contactGridView[2, this.<>4__this.int_2].Value = this.pageTitle;
			this.<>4__this.contactGridView[3, this.<>4__this.int_2].Value = this.pageUrl;
			this.<>4__this.contactGridView[4, this.<>4__this.int_2].Value = this.image;
			if (this.pageUrl != "")
			{
				this.<>4__this.method_49(this.pageUrl, 1, false);
			}
		}

		public WebLeadExtactor <>4__this;

		public int image;

		public string contact;

		public string pageTitle;

		public string pageUrl;
	}

	[CompilerGenerated]
	private sealed class Class50
	{
		internal void <LoadLastSearchAndData>b__7()
		{
			this.<>4__this.lblURLQouque.Text = this.param[0];
		}

		internal void <LoadLastSearchAndData>b__8()
		{
			this.<>4__this.lblURLParsed.Text = this.param[2];
		}

		internal void <LoadLastSearchAndData>b__9()
		{
			this.<>4__this.lblFetchedEmails.Text = this.param[3];
		}

		internal void <LoadLastSearchAndData>b__10()
		{
			this.<>4__this.lblDomainCount.Text = this.param[4];
		}

		public string[] param;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class51
	{
		internal void <ValidateEmailThread>b__0()
		{
			WebLeadExtactor.Class52 @class = new WebLeadExtactor.Class52();
			@class.CS$<>8__locals1 = this;
			bool flag = true;
			@class.threadCount = 0;
			int num = this.<>4__this.contactGridView.Rows.Count - 1;
			int num2 = num;
			int num3 = Convert.ToInt32(this.<>4__this.cmbNumProcesses.SelectedItem);
			if (num3 < 1)
			{
				num3 = 10;
			}
			bool flag2 = false;
			int i = 0;
			while (i < num)
			{
				if (!this.<>4__this.bool_20)
				{
					int num4 = this.numCounter;
					this.numCounter = num4 + 1;
					if (num4 % 100 == 0)
					{
						flag = this.<>4__this.method_108();
					}
					if (this.<>4__this.contactGridView.Rows[i].Cells[1].Value != null && this.<>4__this.contactGridView.Rows[i].Cells[1].Value.ToString().Contains("@"))
					{
						string text = this.<>4__this.contactGridView.Rows[i].Cells[1].Value.ToString();
						string text2 = ((this.<>4__this.contactGridView.Rows[i].Cells[3].Value != null) ? this.<>4__this.contactGridView.Rows[i].Cells[3].Value.ToString() : "");
						if (this.<>4__this.bool_20)
						{
							break;
						}
						if (this.<>4__this.crawler_0.IsInternetAvailable() == 0 || !flag)
						{
							MessageBox.Show(this.<>4__this.Parent, "Internet connection is not available. Please check your internet connection.", "Internet Failure", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.<>4__this.bool_20 = true;
							return;
						}
						Application.DoEvents();
						try
						{
							try
							{
								if (flag2)
								{
									this.<>4__this.labelStopping.Text = string.Concat(new string[]
									{
										"Revaldating Validating:",
										text,
										Environment.NewLine,
										"Validated Count:",
										this.numCounter.ToString(),
										Environment.NewLine,
										"Invalid domains count: ",
										this.<>4__this.concurrentDictionary_3.Count.ToString(),
										Environment.NewLine,
										" Please Wait..."
									});
									string[] array = text.ToLower().Trim().Split(new char[] { '@' });
									if (array.Length < 2)
									{
										goto IL_04AB;
									}
									array[1] = array[1].ToLower();
									if (!this.<>4__this.method_112(array[1]))
									{
										this.<>4__this.concurrentDictionary_3.TryAdd(array[1], true);
										goto IL_04AB;
									}
									if (this.<>4__this.method_113(array[1], text2))
									{
										this.<>4__this.concurrentDictionary_2.TryAdd(array[1], true);
										goto IL_04AB;
									}
									this.<>4__this.method_110(array[1], ref @class.threadCount);
								}
								else
								{
									WebLeadExtactor.Class53 class2 = new WebLeadExtactor.Class53();
									class2.CS$<>8__locals2 = @class;
									this.<>4__this.labelStopping.Text = string.Concat(new string[]
									{
										"Validating:",
										text,
										Environment.NewLine,
										"Validated Count:",
										this.numCounter.ToString(),
										Environment.NewLine,
										"Invalid domains count: ",
										this.<>4__this.concurrentDictionary_3.Count.ToString(),
										Environment.NewLine,
										" Please Wait..."
									});
									class2.arr = text.ToLower().Trim().Split(new char[] { '@' });
									if (class2.arr.Length < 2)
									{
										goto IL_04AB;
									}
									class2.arr[1] = class2.arr[1].ToLower();
									if (!this.<>4__this.method_112(class2.arr[1]))
									{
										this.<>4__this.concurrentDictionary_3.TryAdd(class2.arr[1], true);
										goto IL_04AB;
									}
									if (this.<>4__this.method_113(class2.arr[1], text2))
									{
										this.<>4__this.concurrentDictionary_2.TryAdd(class2.arr[1], true);
										goto IL_04AB;
									}
									Interlocked.Increment(ref class2.CS$<>8__locals2.threadCount);
									new Thread(delegate
									{
										class2.CS$<>8__locals2.CS$<>8__locals1.<>4__this.method_110(class2.arr[1], ref class2.CS$<>8__locals2.threadCount);
									})
									{
										IsBackground = true
									}.Start();
								}
								goto IL_045D;
							}
							catch
							{
								Interlocked.Decrement(ref @class.threadCount);
								goto IL_045D;
							}
							IL_0444:
							bool flag3 = false;
							IL_0445:
							if (flag3)
							{
								Thread.Sleep(1);
								Application.DoEvents();
								if (@class.threadCount != 0)
								{
									goto IL_045D;
								}
							}
							if (!flag2 && i + 1 == num)
							{
								this.invalidCount = 0;
								this.numCounter = 0;
								@class.threadCount = 0;
								flag2 = true;
								i = 0;
							}
							goto IL_04AB;
							IL_045D:
							if (!flag2)
							{
								flag3 = @class.threadCount > num3 || i + 1 == num;
								goto IL_0445;
							}
							goto IL_0444;
						}
						catch (Exception)
						{
						}
					}
					else if (!flag2 && i + 1 == num)
					{
						this.invalidCount = 0;
						this.numCounter = 0;
						@class.threadCount = 0;
						flag2 = true;
						i = 0;
					}
					IL_04AB:
					i++;
					continue;
				}
				this.<>4__this.method_96(true);
				this.<>4__this.method_71(true);
				return;
			}
			if (this.<>4__this.concurrentDictionary_3.Count > 0)
			{
				for (int j = 0; j < num; j++)
				{
					if (this.<>4__this.contactGridView.Rows[j].Cells[1].Value != null && this.<>4__this.contactGridView.Rows[j].Cells[1].Value.ToString().Contains("@"))
					{
						Application.DoEvents();
						string[] array2 = this.<>4__this.contactGridView.Rows[j].Cells[1].Value.ToString().Trim().Split(new char[] { '@' });
						if (array2.Length > 1)
						{
							array2[1] = array2[1].ToLower().Trim();
							if (this.<>4__this.concurrentDictionary_3.ContainsKey(array2[1]))
							{
								int num4 = this.invalidCount + 1;
								this.invalidCount = num4;
								Control labelStopping = this.<>4__this.labelStopping;
								string[] array3 = new string[10];
								array3[0] = "Removed:";
								int num5 = 1;
								object value = this.<>4__this.contactGridView.Rows[j].Cells[1].Value;
								array3[num5] = ((value == null) ? null : value.ToString());
								array3[2] = Environment.NewLine;
								array3[3] = "Validated Count:";
								array3[4] = (this.numCounter + 1).ToString();
								array3[5] = Environment.NewLine;
								array3[6] = "Removed invalid email addresses: ";
								array3[7] = this.invalidCount.ToString();
								array3[8] = Environment.NewLine;
								array3[9] = " Please Wait...";
								labelStopping.Text = string.Concat(array3);
								this.<>4__this.lblFetchedEmails.Text = this.<>4__this.contactGridView.Rows.Count.ToString();
								this.<>4__this.contactGridView.Rows.RemoveAt(j);
								num--;
								j--;
							}
						}
					}
				}
			}
			this.<>4__this.toolStripButtonDomainValidation.Text = "Validate";
			this.<>4__this.lblFetchedEmails.Text = (this.<>4__this.contactGridView.Rows.Count - 1).ToString();
			this.<>4__this.labelStopping.Visible = false;
			this.<>4__this.labelStopping.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
			this.<>4__this.labelStopping.Text = "The crawler is stopping connections. This process will take some time to complete. Please Wait...";
			foreach (object obj in this.<>4__this.WebEmailOptions.Controls)
			{
				Control control = (Control)obj;
				control.Enabled = true;
			}
			this.<>4__this.lblDomainCount.Text = this.<>4__this.concurrentDictionary_2.Count.ToString();
			this.<>4__this.method_96(true);
			this.<>4__this.method_71(true);
			if (!this.<>4__this.bool_20)
			{
				MessageBox.Show(this.<>4__this.Parent, this.invalidCount.ToString() + " invalid email addresses are removed out of " + num2.ToString(), "Email Validation Report", MessageBoxButtons.OK);
				return;
			}
		}

		public WebLeadExtactor <>4__this;

		public int numCounter;

		public int invalidCount;
	}

	[CompilerGenerated]
	private sealed class Class52
	{
		public int threadCount;

		public WebLeadExtactor.Class51 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class53
	{
		internal void <ValidateEmailThread>b__1()
		{
			this.CS$<>8__locals2.CS$<>8__locals1.<>4__this.method_110(this.arr[1], ref this.CS$<>8__locals2.threadCount);
		}

		public string[] arr;

		public WebLeadExtactor.Class52 CS$<>8__locals2;
	}

	[CompilerGenerated]
	private sealed class Class54
	{
		internal void <CheckForUpdates>b__0()
		{
			string text = this.arrMsg[3].Replace("\\n", "{0}");
			MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, string.Format(text, Environment.NewLine), "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		public string[] arrMsg;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class55
	{
		internal void <CheckForUpdates>b__2()
		{
			if (MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, string.Concat(new string[]
			{
				"[ Installed Version: ",
				(!WebLeadExtactor.bool_15) ? "3.1.81" : "3.1.81",
				" ] And [ Latest Version: ",
				this.CS$<>8__locals1.arrMsg[0],
				" ]",
				Environment.NewLine,
				Environment.NewLine,
				string.Format(this.msg, Environment.NewLine)
			}), "Updates Available", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				if (!string.IsNullOrEmpty(this.CS$<>8__locals1.arrMsg[1]))
				{
					this.CS$<>8__locals1.<>4__this.crawler_0.WriteConfig("Updater", "DownloadPath", this.CS$<>8__locals1.arrMsg[1], AppDomain.CurrentDomain.BaseDirectory + "update.ini");
				}
				this.CS$<>8__locals1.<>4__this.crawler_0.WriteConfig("Updater", "updateNow", "True", AppDomain.CurrentDomain.BaseDirectory + "update.ini");
				if (File.Exists("Update.exe"))
				{
					try
					{
						if (Directory.Exists("Update"))
						{
							Directory.Delete(Application.StartupPath + "\\Update", true);
							Thread.Sleep(200);
						}
						Directory.CreateDirectory("Update");
						File.Copy("Update.exe", "Update/Update.exe");
						File.Copy("Update.ini", "Update/Update.ini");
						File.Copy("uninstall.bat", "Update/uninstall.bat");
						goto IL_00E1;
					}
					catch (Exception ex)
					{
						WebLeadExtactor.Class56 @class = new WebLeadExtactor.Class56();
						Exception ex2 = ex;
						@class.exp = ex2;
						this.CS$<>8__locals1.<>4__this.Invoke(new Action(delegate
						{
							MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, @class.exp.Message, "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}));
						goto IL_00E1;
					}
					return;
				}
				IL_00E1:
				Thread.Sleep(100);
				Process.Start(Application.StartupPath + "\\Update\\Update.exe");
				Environment.Exit(1);
			}
		}

		public string msg;

		public WebLeadExtactor.Class54 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class56
	{
		internal void <CheckForUpdates>b__3()
		{
			MessageBox.Show(WebLeadExtactor.webLeadExtactor_0, this.exp.Message, "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		public Exception exp;
	}

	[CompilerGenerated]
	private sealed class Class57
	{
		public string path;

		public WebLeadExtactor <>4__this;
	}

	[CompilerGenerated]
	private sealed class Class58
	{
		internal void <ProcessEmailsInFiles>b__0()
		{
			this.CS$<>8__locals1.path = this.CS$<>8__locals1.<>4__this.listViewFiles.Items[this.i].SubItems[0].Text;
		}

		public int i;

		public WebLeadExtactor.Class57 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class59
	{
		internal void <ExtractDataFromFile>b__0()
		{
			this.<>4__this.txtParsingURL.Text = this.path;
		}

		public WebLeadExtactor <>4__this;

		public string path;
	}

	[CompilerGenerated]
	private sealed class Class60
	{
		internal void <GetWebsiteLinksFromFiles>b__0()
		{
			this.<>4__this.lblFetchedEmails.Text = (this.<>4__this.contactGridView.RowCount - 1).ToString() ?? "";
		}

		internal void <GetWebsiteLinksFromFiles>b__1()
		{
			this.<>4__this.lblDomainCount.Text = this.<>4__this.concurrentDictionary_1.Count.ToString() ?? "";
		}

		public WebLeadExtactor <>4__this;

		public MatchCollection matches;
	}

	[CompilerGenerated]
	private sealed class Class61
	{
		internal void <GetWebsiteLinksFromFiles>b__2()
		{
			this.CS$<>8__locals1.<>4__this.contactGridView.Rows.Insert(this.CS$<>8__locals1.<>4__this.int_2, Array.Empty<object>());
			this.CS$<>8__locals1.<>4__this.contactGridView[0, this.CS$<>8__locals1.<>4__this.int_2].Value = this.CS$<>8__locals1.<>4__this.imageList_0.Images[0];
			this.CS$<>8__locals1.<>4__this.contactGridView[1, this.CS$<>8__locals1.<>4__this.int_2].Value = "";
			this.CS$<>8__locals1.<>4__this.contactGridView[2, this.CS$<>8__locals1.<>4__this.int_2].Value = "";
			DataGridView contactGridView = this.CS$<>8__locals1.<>4__this.contactGridView;
			int num = 3;
			WebLeadExtactor <>4__this = this.CS$<>8__locals1.<>4__this;
			int int_ = this.CS$<>8__locals1.<>4__this.int_2;
			<>4__this.int_2 = int_ + 1;
			contactGridView[num, int_].Value = this.CS$<>8__locals1.matches[this.i].Groups[0].Value.ToLower();
			this.CS$<>8__locals1.<>4__this.contactGridView.FirstDisplayedScrollingRowIndex = this.CS$<>8__locals1.<>4__this.contactGridView.RowCount - 1;
		}

		public int i;

		public WebLeadExtactor.Class60 CS$<>8__locals1;
	}

	[CompilerGenerated]
	private sealed class Class62
	{
		internal bool <InsertToGridFromFile>b__3(string symb)
		{
			return this.rawContent.Contains(symb);
		}

		internal bool <InsertToGridFromFile>b__4(string symb)
		{
			return this.rawContent.Contains(symb);
		}

		internal void <InsertToGridFromFile>b__1()
		{
			this.<>4__this.lblFetchedEmails.Text = (this.<>4__this.contactGridView.RowCount - 1).ToString() ?? "";
		}

		internal void <InsertToGridFromFile>b__2()
		{
			this.<>4__this.lblDomainCount.Text = this.<>4__this.concurrentDictionary_1.Count.ToString() ?? "";
		}

		public string rawContent;

		public WebLeadExtactor <>4__this;

		public Func<string, bool> <>9__3;

		public Func<string, bool> <>9__4;
	}
}
