using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Abot.Poco;
using ASLeadExtactor;
using ASLeadExtactor.Properties;
using CefSharp;
using CefSharp.WinForms;

public class DetailBrowser : UserControl
{
	public DetailBrowser(WebLeadExtactor p, int browserNumber, bool useProxy, int requestTimeOut, Settings_1 setting)
	{
		this.InitializeComponent();
		if (DetailBrowser.list_0.Count == 0)
		{
			string[] array = new string[] { "ask.com", "google.", "bing.", "baidu.", "yandex.", "yahoo.", "rambler.", "mail.ru" };
			DetailBrowser.list_0.AddRange(array);
		}
		this.method_24();
		this.p = p;
		this.browserNumber = browserNumber;
		this.useProxy = useProxy;
		this.int_0 = requestTimeOut * 1000;
		this._setting = setting;
		DetailBrowser.int_1 = this._setting.int_12 * 1000;
	}

	public void method_0(bool useProxy, int requestTimeOut)
	{
		this.useProxy = useProxy;
		this.int_0 = requestTimeOut * 1000;
		DetailBrowser.int_1 = this._setting.int_12 * 1000;
	}

	public void method_1(Settings_1 setting)
	{
		try
		{
			if (this.browserNumber == 0)
			{
				setting.method_31();
			}
		}
		catch
		{
		}
	}

	private void method_2(object sender, FrameLoadEndEventArgs e)
	{
		try
		{
			if (!(this.method_12("", false) == "about:blank"))
			{
				if (this.crawledPage_0 != null)
				{
					if (!e.Frame.IsMain || e.HttpStatusCode != 200 || !this.detailPageBrowser.Address.Contains("bing.com/ck/a"))
					{
						if (e.HttpStatusCode > 399 && e.HttpStatusCode < 600 && !this.bool_2 && !this.method_16(false, false))
						{
							this.crawledPage_0.Content.Text = "";
							this.crawledPage_0.DownloadContentCompleted = new DateTime?(DateTime.Now);
							int httpStatusCode = e.HttpStatusCode;
							int num = httpStatusCode;
							switch (num)
							{
							case 400:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.BadRequest;
								break;
							case 401:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.Unauthorized;
								break;
							case 402:
							case 406:
							case 407:
							case 408:
							case 409:
								break;
							case 403:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.Forbidden;
								break;
							case 404:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.NotFound;
								break;
							case 405:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.NotAcceptable;
								break;
							case 410:
								this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.BadRequest;
								break;
							default:
								switch (num)
								{
								case 500:
									this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.InternalServerError;
									break;
								case 502:
									this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.BadGateway;
									break;
								case 503:
									this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.ServiceUnavailable;
									break;
								case 504:
									this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.RequestTimeout;
									break;
								}
								break;
							}
							this.crawledPage_0.HttpWebResponse.ContentType = "text/html";
							this.crawledPage_0.pageLoadCompleted = true;
							this.method_10(true, true);
							this.method_48(true);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	[DebuggerStepThrough]
	private Task<bool> method_3(bool bool_8 = false)
	{
		DetailBrowser.Class91 @class = new DetailBrowser.Class91();
		@class.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
		@class.<>4__this = this;
		@class.calledByWaitingThread = bool_8;
		@class.<>1__state = -1;
		@class.<>t__builder.Start<DetailBrowser.Class91>(ref @class);
		return @class.<>t__builder.Task;
	}

	[DebuggerStepThrough]
	private void method_4(object sender, LoadingStateChangedEventArgs e)
	{
		DetailBrowser.Class93 @class = new DetailBrowser.Class93();
		@class.<>t__builder = AsyncVoidMethodBuilder.Create();
		@class.<>4__this = this;
		@class.sender = sender;
		@class.args = e;
		@class.<>1__state = -1;
		@class.<>t__builder.Start<DetailBrowser.Class93>(ref @class);
	}

	private bool method_5(string string_5, string string_6)
	{
		try
		{
			Regex regex = new Regex(string_6.Replace("*", "+[a-zA-Z]+"));
			if (regex.IsMatch(string_5))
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

	public void method_6()
	{
		string text = this.method_56("body");
		string text2 = WebUtility.HtmlDecode(text);
		if (!string.IsNullOrEmpty(text2) && text2.Length > 200)
		{
			this.p.method_18(text2, this.detailPageBrowser.Address, 0L);
		}
	}

	private void method_7()
	{
		try
		{
			string text = this.method_56("body");
			string text2 = WebUtility.HtmlDecode(text);
			if (!string.IsNullOrEmpty(text2) && text2.Length > 200)
			{
				this.p.method_18(text2, this.detailPageBrowser.Address, this.crawledPage_0.RowIndex);
			}
		}
		catch
		{
		}
	}

	private bool method_8()
	{
		try
		{
			if (this._setting.GetCaptchaOption() == 2)
			{
				return false;
			}
			if (this.string_3 != "" && this._setting.method_33(this.detailPageBrowser.Address, this.string_3))
			{
				this.method_9(true, true);
				if (this._setting.GetCaptchaOption() != 0)
				{
					this.p.PromptToResolveCaptcha(this.browserNumber, true);
				}
				else
				{
					this.p.method_23(this.browserNumber, true);
				}
				return true;
			}
			if (this.method_9(false, false) && this._setting.GetCaptchaOption() == 1)
			{
				this.p.PromptToResolveCaptcha(this.browserNumber, false);
			}
			this.method_9(true, false);
		}
		catch
		{
		}
		return false;
	}

	private bool method_9(bool bool_8 = false, bool bool_9 = false)
	{
		try
		{
			object obj = this.object_6;
			lock (obj)
			{
				if (!bool_8)
				{
					return this.bool_1;
				}
				this.bool_1 = bool_9;
			}
		}
		catch
		{
		}
		return false;
	}

	private bool method_10(bool bool_8 = false, bool bool_9 = false)
	{
		object obj = this.object_0;
		bool loadCompleted;
		lock (obj)
		{
			if (bool_8)
			{
				this._loadCompleted = bool_9;
			}
			loadCompleted = this._loadCompleted;
		}
		return loadCompleted;
	}

	private byte method_11(bool bool_8 = false, byte byte_2 = 0)
	{
		try
		{
			object obj = this.object_1;
			lock (obj)
			{
				if (bool_8)
				{
					this.byte_0 = byte_2;
				}
				return this.byte_0;
			}
		}
		catch
		{
		}
		return this.byte_0;
	}

	public string method_12(string val = "", bool WriteVal = false)
	{
		DetailBrowser.Class74 @class = new DetailBrowser.Class74();
		@class.detailBrowser_0 = this;
		@class.string_0 = val;
		object obj = this.object_7;
		lock (obj)
		{
			if (WriteVal)
			{
				this.smethod_0(new Action(@class.method_0));
			}
		}
		return this.urlTextBox.Text;
	}

	private byte method_13(bool bool_8 = false, byte byte_2 = 0)
	{
		try
		{
			object obj = this.object_2;
			lock (obj)
			{
				if (bool_8)
				{
					this.byte_1 = byte_2;
				}
				return this.byte_1;
			}
		}
		catch
		{
		}
		return this.byte_1;
	}

	private bool method_14(bool bool_8 = false, bool bool_9 = false)
	{
		object obj = this.object_3;
		bool flag2;
		lock (obj)
		{
			if (bool_8)
			{
				this.bool_0 = bool_9;
			}
			flag2 = this.bool_0;
		}
		return flag2;
	}

	public bool method_15(bool bWriteRead = false, bool setVal = false)
	{
		object obj = this.object_4;
		bool flag2;
		lock (obj)
		{
			if (bWriteRead)
			{
				this.bool_3 = setVal;
			}
			flag2 = this.bool_3;
		}
		return flag2;
	}

	public bool method_16(bool bWriteRead = false, bool setVal = false)
	{
		object obj = this.object_5;
		bool flag2;
		lock (obj)
		{
			if (bWriteRead)
			{
				if (this.crawledPage_0 != null)
				{
					this.crawledPage_0.isDownloadItem = setVal;
				}
				this.bool_6 = setVal;
			}
			flag2 = this.bool_6;
		}
		return flag2;
	}

	private void method_17(string string_5, CrawledPage crawledPage_1)
	{
		try
		{
			int num = 0;
			while ((long)num < this._setting.long_3)
			{
				Thread.Sleep(1);
				Application.DoEvents();
				num++;
			}
			this.method_20(string_5, crawledPage_1);
		}
		catch
		{
		}
	}

	private void method_18(int int_2)
	{
		try
		{
			for (int i = 0; i < int_2; i++)
			{
				Thread.Sleep(1);
				Application.DoEvents();
			}
		}
		catch
		{
		}
	}

	private bool method_19(string string_5)
	{
		try
		{
			Uri uri = new Uri(string_5);
			Uri uri2 = new Uri(this.string_4.ToString());
			if (uri.Host.Contains(uri2.Host) || uri2.Host.Contains(uri.Host))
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

	private void method_20(string string_5, CrawledPage crawledPage_1)
	{
		DetailBrowser.Class75 @class = new DetailBrowser.Class75();
		@class.detailBrowser_0 = this;
		@class.crawledPage_0 = crawledPage_1;
		@class.string_0 = string_5;
		try
		{
			base.Invoke(new MethodInvoker(@class.method_0));
		}
		catch
		{
		}
	}

	public void method_21(string url, CrawledPage pg)
	{
		DetailBrowser.Class76 @class = new DetailBrowser.Class76();
		@class.detailBrowser_0 = this;
		@class.string_0 = url;
		@class.crawledPage_0 = pg;
		try
		{
			if (this.method_14(false, false))
			{
				this.method_14(true, false);
				for (int i = 0; i < 10; i++)
				{
					Thread.Sleep(1);
					Application.DoEvents();
				}
			}
			if (@class.crawledPage_0 == null || this._setting.long_3 <= 0L || !(this.string_4 != "") || !this.method_19(@class.string_0))
			{
				this.method_20(@class.string_0, @class.crawledPage_0);
			}
			else
			{
				new Thread(new ThreadStart(@class.method_0))
				{
					IsBackground = true
				}.Start();
			}
		}
		catch
		{
		}
	}

	public void method_22()
	{
		try
		{
			this.string_4 = "";
			this.method_10(true, true);
			this.method_15(true, true);
			this.string_3 = "";
			this.method_9(true, false);
			this.bool_2 = false;
			this.method_11(true, 0);
			this.method_13(true, 0);
		}
		catch
		{
		}
	}

	private void method_23()
	{
		try
		{
			int num = 0;
			this.method_14(true, true);
			while (!this.p.method_134() && !this.method_10(false, false))
			{
				Thread.Sleep(10);
				if (!this._setting.bool_15 && !this._setting.bool_18)
				{
					goto IL_00B8;
				}
				if (this.method_11(false, 0) != 1)
				{
					goto IL_00B8;
				}
				bool flag = true;
				IL_0041:
				if (flag)
				{
					continue;
				}
				num += 10;
				if ((this.crawledPage_0 != null && this.crawledPage_0.bpageTimeOutTriggered) || !this.method_14(false, false) || this.method_16(false, false) || num > this.int_0)
				{
					break;
				}
				continue;
				IL_00B8:
				flag = this._setting.int_15 > 0 && this.method_13(false, 0) == 1;
				goto IL_0041;
			}
			if (!this.method_14(false, false) || this.method_10(false, false) || this.crawledPage_0 == null || this.crawledPage_0.pageLoadCompleted || this.method_16(false, false))
			{
				if (this.httpStatusCode_0 == HttpStatusCode.ServiceUnavailable && this.crawledPage_0 != null && !this.crawledPage_0.pageLoadCompleted)
				{
					this.crawledPage_0.HttpWebResponse.StatusCode = this.httpStatusCode_0;
					this.crawledPage_0.pageLoadCompleted = true;
				}
			}
			else
			{
				this.method_3(true);
				if (this.crawledPage_0.Content.Text.Length == 0)
				{
					this.method_18(100);
					this.string_3 = this.method_39();
					this.crawledPage_0.Content.Text = this.string_3;
				}
				this.crawledPage_0.HttpWebResponse.ContentType = "text/html";
				this.crawledPage_0.HttpWebResponse.StatusCode = ((!(this.string_3 == "")) ? HttpStatusCode.OK : this.httpStatusCode_0);
				this.crawledPage_0.pageLoadCompleted = true;
			}
			this.method_10(true, true);
			this.method_15(true, true);
			this.method_14(true, false);
		}
		catch
		{
		}
	}

	private void method_24()
	{
		this.toolStripContainerSearcher.Dock = DockStyle.Fill;
		try
		{
			this.detailPageBrowser = new ChromiumWebBrowser("", null)
			{
				Dock = DockStyle.Fill
			};
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		this.toolStripContainerSearcher.ContentPanel.Controls.Add(this.detailPageBrowser);
		Path.GetTempPath();
		this.detailPageBrowser.LoadingStateChanged += this.method_4;
		this.detailPageBrowser.ConsoleMessage += this.method_44;
		this.detailPageBrowser.StatusMessage += this.method_45;
		this.detailPageBrowser.FrameLoadEnd += this.method_2;
		this.detailPageBrowser.AddressChanged += this.method_49;
		this.detailPageBrowser.RequestHandler = new MyRequestHandler(this);
		this.detailPageBrowser.LoadError += this.method_47;
		string text = string.Format("Chromium: {0}, {1}, {2}, {3}", new object[]
		{
			Cef.ChromiumVersion,
			Cef.CefVersion,
			Cef.CefSharpVersion,
			(!Environment.Is64BitProcess) ? "x86" : "x64"
		});
		this.method_50(text);
	}

	private void method_25(string string_5, string string_6, bool bool_8)
	{
		try
		{
			if (this.crawledPage_0 != null)
			{
				if (this.crawledPage_0 == null || !bool_8 || !File.Exists(string_5))
				{
					if (this.crawledPage_0 != null)
					{
						this.crawledPage_0.Content.Text = "";
						this.crawledPage_0.DownloadContentCompleted = new DateTime?(DateTime.Now);
						this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.ResetContent;
						this.crawledPage_0.HttpWebResponse.ContentType = "text/html";
					}
				}
				else
				{
					if (!(string_6 == "application/pdf"))
					{
						if (!(string_6 == "application/vnd.openxmlformats-officedocument.wordprocessingml.document"))
						{
							if (!(string_6 == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
							{
								this.crawledPage_0.Content.Text = "";
							}
							else
							{
								this.crawledPage_0.Content.Text = UtilFunctions.ReadExcelFileSAX(string_5);
							}
						}
						else
						{
							this.crawledPage_0.Content.Text = UtilFunctions.ReadWordProcessing(string_5);
						}
					}
					else
					{
						this.crawledPage_0.Content.Text = UtilFunctions.ReadPDF(string_5);
					}
					this.crawledPage_0.DownloadContentCompleted = new DateTime?(DateTime.Now);
					this.crawledPage_0.HttpWebResponse.StatusCode = HttpStatusCode.OK;
					this.crawledPage_0.HttpWebResponse.ContentType = "text/html";
				}
				try
				{
					if (File.Exists(string_5))
					{
						File.Delete(string_5);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (this.crawledPage_0 != null)
			{
				this.crawledPage_0.isDownloadItem = false;
				this.crawledPage_0.pageLoadCompleted = true;
			}
			this.method_10(true, true);
			this.method_15(true, true);
		}
	}

	public void method_26(bool use)
	{
		this.useProxy = use;
	}

	public string method_27()
	{
		return this.string_1;
	}

	public string method_28()
	{
		return this.string_2;
	}

	private void method_29()
	{
		try
		{
			if (this._setting.bool_23 && this._setting.string_17.Length > 5)
			{
				Random random = new Random();
				string[] array = this._setting.string_17.Split(new char[] { '\r' });
				string[] array2 = this._setting.string_18.Split(new char[] { '\r' });
				string[] array3 = this._setting.string_19.Split(new char[] { '\r' });
				string[] array4 = this._setting.string_20.Split(new char[] { '\r' });
				int num = random.Next(0, array.Count<string>() - 1);
				this.string_0 = "http://" + array[num] + ":" + array2[num];
				this.string_1 = array3[num];
				this.string_2 = array4[num];
			}
		}
		catch (Exception)
		{
		}
	}

	public void method_30()
	{
		try
		{
			if (!this.useProxy)
			{
				Cef.UIThreadTaskFactory.StartNew(delegate
				{
					IRequestContext requestContext = this.detailPageBrowser.GetBrowser().GetHost().RequestContext;
					string text;
					requestContext.SetPreference("proxy", new Dictionary<string, object>
					{
						{ "mode", "direct" },
						{ "server", ":" }
					}, ref text);
				});
			}
			else
			{
				Cef.UIThreadTaskFactory.StartNew(delegate
				{
					IRequestContext requestContext2 = this.detailPageBrowser.GetBrowser().GetHost().RequestContext;
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary["mode"] = "fixed_servers";
					dictionary["server"] = this.string_0;
					string text2;
					requestContext2.SetPreference("proxy", dictionary, ref text2);
				});
			}
		}
		catch
		{
		}
	}

	public void method_31()
	{
		try
		{
			if (!this.method_9(false, false))
			{
				WebBrowserExtensions.LoadHtml(this.detailPageBrowser, "<html><body></body></html>", "about:blank");
				Thread.Sleep(100);
			}
		}
		catch
		{
		}
	}

	public bool method_32(bool val = false, bool WriteVal = false)
	{
		object obj = this.object_8;
		bool flag2;
		lock (obj)
		{
			if (WriteVal)
			{
				this.bool_7 = val;
			}
			flag2 = this.bool_7;
		}
		return flag2;
	}

	public void method_33()
	{
		try
		{
			new Thread(delegate
			{
				this.method_31();
			})
			{
				IsBackground = true
			}.Start();
			int i = 0;
			while (i < 1000)
			{
				Application.DoEvents();
				Thread.Sleep(10);
				i += 10;
				if (this.method_32(false, false))
				{
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void method_34()
	{
		try
		{
			if (this.crawledPage_0 != null && DetailBrowser.list_0.Any((string se) => this.crawledPage_0.Uri.Host.ToLower().Contains(se)))
			{
				object obj = this.object_9;
				lock (obj)
				{
					this.bool_5 = true;
					goto IL_000C;
				}
				goto IL_005D;
			}
			IL_000C:
			if (this.bool_5)
			{
				goto IL_005D;
			}
			IL_0014:
			bool flag2 = !this.bool_5 && this._setting.bool_18;
			IL_001D:
			if (flag2)
			{
				object obj2 = this.object_10;
				lock (obj2)
				{
					this.bool_4 = true;
				}
			}
			return;
			IL_005D:
			if (this._setting.bool_15)
			{
				flag2 = true;
				goto IL_001D;
			}
			goto IL_0014;
		}
		catch
		{
		}
	}

	public void method_35()
	{
		this.method_52();
		this.urlTextBox.PerformClick();
	}

	private void goButton_Click(object sender, EventArgs e)
	{
		if (!(this.method_12("", false) == ""))
		{
			if (!(this.goButton.Text == "Stop"))
			{
				if (this.goButton.Text == "Go")
				{
					this.bool_2 = true;
					bool flag = true;
					try
					{
						new Uri(this.method_12("", false));
					}
					catch (Exception)
					{
						flag = false;
					}
					this.IsSearchEngineTab();
					if (!flag)
					{
						this.method_21("https://www.google.com/search?q=" + this.method_12("", false), null);
					}
					else
					{
						this.method_21(this.method_12("", false), null);
					}
					this.p.method_136(this.browserNumber);
				}
			}
			else
			{
				WebBrowserExtensions.Stop(this.detailPageBrowser);
				this.smethod_0(delegate
				{
					this.goButton.Image = Resources.nav_plain_green;
				});
				this.smethod_0(delegate
				{
					this.goButton.Text = "Go";
				});
			}
		}
		else
		{
			MessageBox.Show("Url TextBox Is Empty !!!!!!");
		}
	}

	public byte IsSearchEngineTab()
	{
		try
		{
			DetailBrowser.Class77 @class = new DetailBrowser.Class77();
			string text = this.method_12("", false);
			if (text == "" || text == "about:blank")
			{
				return 0;
			}
			@class.uri_0 = new Uri(text);
			if (DetailBrowser.list_0.Any(new Func<string, bool>(@class.method_0)) && !@class.uri_0.AbsoluteUri.Contains("https://www.bing.com/maps") && !@class.uri_0.AbsoluteUri.Contains("https://www.google.com/maps/"))
			{
				return 1;
			}
		}
		catch
		{
		}
		return 2;
	}

	private void backButton_Click(object sender, EventArgs e)
	{
		WebBrowserExtensions.Back(this.detailPageBrowser);
	}

	private void method_36(object sender, EventArgs e)
	{
		WebBrowserExtensions.Forward(this.detailPageBrowser);
	}

	public string method_37()
	{
		return this.method_12("", false);
	}

	[DebuggerStepThrough]
	public Task<string> method_38()
	{
		DetailBrowser.Class92 @class = new DetailBrowser.Class92();
		@class.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
		@class.<>4__this = this;
		@class.<>1__state = -1;
		@class.<>t__builder.Start<DetailBrowser.Class92>(ref @class);
		return @class.<>t__builder.Task;
	}

	public string method_39()
	{
		DetailBrowser.Class78 @class = new DetailBrowser.Class78();
		@class.detailBrowser_0 = this;
		WebBrowserExtensions.GetMainFrame(this.detailPageBrowser);
		@class.bool_0 = false;
		this.method_38().ContinueWith(new Action<Task<string>>(@class.method_0));
		this.method_42(ref @class.bool_0);
		return this.string_3;
	}

	private bool DocumentExists
	{
		get
		{
			DetailBrowser.Class80 @class = new DetailBrowser.Class80();
			@class.detailBrowser_0 = this;
			IFrame focusedFrame = WebBrowserExtensions.GetFocusedFrame(this.detailPageBrowser);
			@class.bool_0 = false;
			@class.bool_1 = false;
			focusedFrame.smethod_5().ContinueWith(new Action<Task<bool>>(@class.method_0));
			this.method_42(ref @class.bool_1);
			return @class.bool_0;
		}
	}

	[DebuggerStepThrough]
	public Task<string> method_40()
	{
		DetailBrowser.Class94 @class = new DetailBrowser.Class94();
		@class.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
		@class.<>4__this = this;
		@class.<>1__state = -1;
		@class.<>t__builder.Start<DetailBrowser.Class94>(ref @class);
		return @class.<>t__builder.Task;
	}

	private string method_41()
	{
		DetailBrowser.Class82 @class = new DetailBrowser.Class82();
		@class.detailBrowser_0 = this;
		WebBrowserExtensions.GetFocusedFrame(this.detailPageBrowser);
		@class.bool_0 = false;
		@class.string_0 = "";
		this.method_40().ContinueWith(new Action<Task<string>>(@class.method_0));
		this.method_42(ref @class.bool_0);
		return @class.string_0;
	}

	private void method_42(ref bool bool_8)
	{
		int num = 0;
		while (!bool_8 && num++ < 2000)
		{
			Thread.Sleep(100);
			Application.DoEvents();
			num += 100;
		}
	}

	private void urlTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			try
			{
				this.bool_2 = true;
				bool flag = true;
				try
				{
					new Uri(this.method_12("", false));
				}
				catch
				{
					flag = false;
				}
				if (!flag)
				{
					this.method_21("https://www.google.com/search?q=" + this.method_12("", false), null);
				}
				else
				{
					this.method_21(this.method_12("", false), null);
				}
				this.p.method_136(this.browserNumber);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Page Load error");
			}
		}
	}

	public void method_43()
	{
		try
		{
			if (this.detailPageBrowser != null)
			{
				this.detailPageBrowser.Dispose();
			}
			base.Dispose();
		}
		catch (Exception)
		{
		}
	}

	private void method_44(object sender, ConsoleMessageEventArgs e)
	{
		this.method_50(string.Format("Line: {0}, Source: {1}, Message: {2}", e.Line, e.Source, e.Message));
	}

	private void method_45(object sender, StatusMessageEventArgs e)
	{
		DetailBrowser.Class84 @class = new DetailBrowser.Class84();
		@class.detailBrowser_0 = this;
		@class.statusMessageEventArgs_0 = e;
		this.smethod_0(new Action(@class.method_0));
	}

	private void method_46(object sender, TitleChangedEventArgs e)
	{
		DetailBrowser.Class85 @class = new DetailBrowser.Class85();
		@class.detailBrowser_0 = this;
		@class.titleChangedEventArgs_0 = e;
		this.smethod_0(new Action(@class.method_0));
	}

	private void method_47(object sender, LoadErrorEventArgs e)
	{
		try
		{
			if (this.method_19(e.FailedUrl))
			{
				if (e.ErrorCode != -130 && (this.method_16(false, false) || this.bool_2))
				{
					if (this.crawledPage_0 != null && !this.bool_2)
					{
						this.method_14(true, false);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void method_48(bool bool_8)
	{
		DetailBrowser.Class87 @class = new DetailBrowser.Class87();
		@class.detailBrowser_0 = this;
		@class.bool_0 = bool_8;
		this.smethod_0(new Action(@class.method_0));
		this.smethod_0(new Action(@class.method_1));
		this.method_52();
	}

	private void method_49(object sender, AddressChangedEventArgs e)
	{
		DetailBrowser.Class88 @class = new DetailBrowser.Class88();
		@class.detailBrowser_0 = this;
		@class.addressChangedEventArgs_0 = e;
		this.smethod_0(new Action(@class.method_0));
	}

	public void method_50(string output)
	{
		DetailBrowser.Class89 @class = new DetailBrowser.Class89();
		@class.detailBrowser_0 = this;
		@class.string_0 = output;
		this.smethod_0(new Action(@class.method_0));
	}

	private void method_51(object sender, LayoutEventArgs e)
	{
		this.method_52();
	}

	private void method_52()
	{
		DetailBrowser.Class90 @class = new DetailBrowser.Class90();
		@class.detailBrowser_0 = this;
		@class.int_0 = this.toolStripMainBrowser.Width;
		foreach (object obj in this.toolStripMainBrowser.Items)
		{
			ToolStripItem toolStripItem = (ToolStripItem)obj;
			if (toolStripItem != this.urlTextBox)
			{
				@class.int_0 -= toolStripItem.Width - toolStripItem.Margin.Horizontal;
			}
		}
		this.smethod_0(new Action(@class.method_0));
	}

	private void method_53(object sender, EventArgs e)
	{
		this.method_21(this.method_12("", false), null);
	}

	private void method_54(object sender, EventArgs e)
	{
		WebBrowserExtensions.Back(this.detailPageBrowser);
	}

	private void method_55(object sender, EventArgs e)
	{
		WebBrowserExtensions.Forward(this.detailPageBrowser);
	}

	private string method_56(string string_5)
	{
		DetailBrowser.Class65 @class = new DetailBrowser.Class65();
		@class.detailBrowser_0 = this;
		IFrame focusedFrame = WebBrowserExtensions.GetFocusedFrame(this.detailPageBrowser);
		@class.string_0 = "";
		@class.bool_0 = false;
		try
		{
			focusedFrame.smethod_13(string_5).ContinueWith(new Action<Task<string>>(@class.method_0));
			this.method_42(ref @class.bool_0);
		}
		catch
		{
		}
		return @class.string_0;
	}

	private string method_57(string string_5)
	{
		DetailBrowser.Class67 @class = new DetailBrowser.Class67();
		@class.detailBrowser_0 = this;
		IFrame focusedFrame = WebBrowserExtensions.GetFocusedFrame(this.detailPageBrowser);
		@class.string_0 = "";
		@class.bool_0 = false;
		try
		{
			focusedFrame.smethod_14(string_5).ContinueWith(new Action<Task<string>>(@class.method_0));
			this.method_42(ref @class.bool_0);
		}
		catch
		{
		}
		return @class.string_0;
	}

	private void method_58()
	{
		try
		{
			int num = 0;
			int int_ = this._setting.int_15;
			while (!this.p.method_134() && num < int_)
			{
				Thread.Sleep(10);
				Application.DoEvents();
				num += 10;
			}
			this.method_13(true, 2);
			if (!this.bool_4 || this.method_11(false, 0) != 1)
			{
				this.method_3(false);
			}
			else
			{
				this.method_62();
			}
		}
		catch
		{
		}
	}

	private int method_59()
	{
		DetailBrowser.Class69 @class = new DetailBrowser.Class69();
		@class.detailBrowser_0 = this;
		IFrame mainFrame = WebBrowserExtensions.GetMainFrame(this.detailPageBrowser);
		@class.int_0 = 0;
		@class.bool_0 = false;
		try
		{
			mainFrame.smethod_40().ContinueWith(new Action<Task<int>>(@class.method_0));
			this.method_42(ref @class.bool_0);
		}
		catch
		{
		}
		return @class.int_0;
	}

	private void method_60(object sender, PaintEventArgs e)
	{
		base.OnPaintBackground(e);
	}

	private void DetailBrowser_Resize(object sender, EventArgs e)
	{
		this.method_52();
		base.PerformLayout();
	}

	private int method_61()
	{
		DetailBrowser.Class71 @class = new DetailBrowser.Class71();
		@class.detailBrowser_0 = this;
		IFrame mainFrame = WebBrowserExtensions.GetMainFrame(this.detailPageBrowser);
		@class.int_0 = 0;
		@class.bool_0 = false;
		try
		{
			mainFrame.smethod_41().ContinueWith(new Action<Task<int>>(@class.method_0));
			this.method_42(ref @class.bool_0);
		}
		catch
		{
		}
		return @class.int_0;
	}

	private void method_62()
	{
		try
		{
			int num = this.method_59();
			int num2 = this.method_61();
			int num3 = 5000;
			if (num > 0)
			{
				num3 = num;
			}
			int num4 = ((num2 <= 0) ? this._setting.int_13 : (num2 + this._setting.int_13));
			while (num4 < num3 && !this.p.method_134())
			{
				num4 += this._setting.int_13;
				WebBrowserExtensions.GetMainFrame(this.detailPageBrowser).EvaluateScriptAsync("window.scrollTo(0, " + num4.ToString() + ");", "about:blank", 1, null, false);
				int num5 = 0;
				while (num5 < this._setting.int_14 && !this.p.method_134())
				{
					Application.DoEvents();
					Thread.Sleep(10);
					num5 += 10;
				}
				if (!this.bool_5 && num4 > DetailBrowser.int_1)
				{
					break;
				}
				if (num4 >= num3)
				{
					num = this.method_59();
					if (!this.bool_5 && num > DetailBrowser.int_1)
					{
						break;
					}
					if (num > num3)
					{
						num3 = num - 500;
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			this.method_11(true, 2);
			this.method_3(false);
		}
	}

	private void method_63()
	{
		int num = this.method_59();
		int num2 = this.method_61();
		int num3 = 1000;
		if (num > 0)
		{
			num3 = num;
		}
		int num4 = ((num2 <= 0) ? this._setting.int_13 : (num2 + this._setting.int_13));
		while (num4 < num3 && !this.p.method_134())
		{
			num4 += this._setting.int_13;
			WebBrowserExtensions.GetMainFrame(this.detailPageBrowser).EvaluateScriptAsync("window.scrollTo(0, " + num4.ToString() + ");", "about:blank", 1, null, false);
			int num5 = 0;
			while (num5 < this._setting.int_14 && !this.p.method_134())
			{
				Application.DoEvents();
				Thread.Sleep(10);
				num5 += 10;
			}
		}
	}

	private bool method_64(string string_5, string string_6)
	{
		try
		{
			Regex regex = new Regex(string_6.Replace("*", "+[a-zA-Z]+"));
			if (regex.IsMatch(string_5))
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

	public void method_65(IResponse response)
	{
		try
		{
			if (this.crawledPage_0 != null && this.crawledPage_0.HttpWebResponse != null)
			{
				this.crawledPage_0.HttpWebResponse.CharacterSet = response.Charset;
				this.crawledPage_0.HttpWebResponse.StatusCode = (HttpStatusCode)response.StatusCode;
				this.crawledPage_0.HttpWebResponse.ContentType = response.MimeType;
				this.crawledPage_0.HttpWebResponse.ContentEncoding = response.Charset;
			}
		}
		catch
		{
		}
	}

	public bool method_66()
	{
		return this._setting.bool_19;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.toolStripContainerSearcher = new ToolStripContainer();
		this.statusLabel = new Label();
		this.outputLabel = new Label();
		this.toolStripMainBrowser = new ToolStrip();
		this.urlTextBox = new ToolStripTextBox();
		this.backButton = new ToolStripButton();
		this.goButton = new ToolStripButton();
		this.toolStripContainerSearcher.ContentPanel.SuspendLayout();
		this.toolStripContainerSearcher.TopToolStripPanel.SuspendLayout();
		this.toolStripContainerSearcher.SuspendLayout();
		this.toolStripMainBrowser.SuspendLayout();
		base.SuspendLayout();
		this.toolStripContainerSearcher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.toolStripContainerSearcher.BottomToolStripPanel.BackColor = Color.Transparent;
		this.toolStripContainerSearcher.BottomToolStripPanel.Enabled = false;
		this.toolStripContainerSearcher.BottomToolStripPanelVisible = false;
		this.toolStripContainerSearcher.ContentPanel.Controls.Add(this.statusLabel);
		this.toolStripContainerSearcher.ContentPanel.Controls.Add(this.outputLabel);
		this.toolStripContainerSearcher.ContentPanel.Size = new Size(468, 185);
		this.toolStripContainerSearcher.ContentPanel.Resize += this.DetailBrowser_Resize;
		this.toolStripContainerSearcher.ImeMode = ImeMode.NoControl;
		this.toolStripContainerSearcher.LeftToolStripPanelVisible = false;
		this.toolStripContainerSearcher.Location = new Point(20, 12);
		this.toolStripContainerSearcher.Name = "toolStripContainerSearcher";
		this.toolStripContainerSearcher.RightToolStripPanelVisible = false;
		this.toolStripContainerSearcher.Size = new Size(468, 212);
		this.toolStripContainerSearcher.TabIndex = 4;
		this.toolStripContainerSearcher.Text = "toolStripContainer1";
		this.toolStripContainerSearcher.TopToolStripPanel.Controls.Add(this.toolStripMainBrowser);
		this.statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		this.statusLabel.AutoSize = true;
		this.statusLabel.Location = new Point(0, 170);
		this.statusLabel.Name = "statusLabel";
		this.statusLabel.Size = new Size(61, 13);
		this.statusLabel.TabIndex = 1;
		this.statusLabel.Text = "statusLabel";
		this.outputLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		this.outputLabel.AutoSize = true;
		this.outputLabel.Location = new Point(0, 170);
		this.outputLabel.Name = "outputLabel";
		this.outputLabel.Size = new Size(63, 13);
		this.outputLabel.TabIndex = 0;
		this.outputLabel.Text = "outputLabel";
		this.toolStripMainBrowser.Dock = DockStyle.None;
		this.toolStripMainBrowser.GripStyle = ToolStripGripStyle.Hidden;
		this.toolStripMainBrowser.ImageScalingSize = new Size(20, 20);
		this.toolStripMainBrowser.Items.AddRange(new ToolStripItem[] { this.backButton, this.urlTextBox, this.goButton });
		this.toolStripMainBrowser.Location = new Point(0, 0);
		this.toolStripMainBrowser.Name = "toolStripMainBrowser";
		this.toolStripMainBrowser.Padding = new Padding(0);
		this.toolStripMainBrowser.Size = new Size(468, 27);
		this.toolStripMainBrowser.Stretch = true;
		this.toolStripMainBrowser.TabIndex = 0;
		this.urlTextBox.AutoSize = false;
		this.urlTextBox.BackColor = Color.Honeydew;
		this.urlTextBox.BorderStyle = BorderStyle.FixedSingle;
		this.urlTextBox.Font = new Font("Segoe UI", 9f);
		this.urlTextBox.Name = "urlTextBox";
		this.urlTextBox.Size = new Size(100, 23);
		this.urlTextBox.KeyUp += this.urlTextBox_KeyUp;
		this.backButton.Enabled = false;
		this.backButton.Image = Resources.nav_left_green;
		this.backButton.ImageTransparentColor = Color.Magenta;
		this.backButton.Name = "backButton";
		this.backButton.Size = new Size(56, 24);
		this.backButton.Text = "Back";
		this.backButton.Click += this.backButton_Click;
		this.goButton.Image = Resources.nav_plain_green;
		this.goButton.ImageTransparentColor = Color.Magenta;
		this.goButton.Name = "goButton";
		this.goButton.Size = new Size(46, 24);
		this.goButton.Text = "Go";
		this.goButton.Click += this.goButton_Click;
		base.AutoScaleDimensions = new SizeF(96f, 96f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		base.Controls.Add(this.toolStripContainerSearcher);
		base.Name = "DetailBrowser";
		base.Size = new Size(511, 254);
		base.Resize += this.DetailBrowser_Resize;
		this.toolStripContainerSearcher.ContentPanel.ResumeLayout(false);
		this.toolStripContainerSearcher.ContentPanel.PerformLayout();
		this.toolStripContainerSearcher.TopToolStripPanel.ResumeLayout(false);
		this.toolStripContainerSearcher.TopToolStripPanel.PerformLayout();
		this.toolStripContainerSearcher.ResumeLayout(false);
		this.toolStripContainerSearcher.PerformLayout();
		this.toolStripMainBrowser.ResumeLayout(false);
		this.toolStripMainBrowser.PerformLayout();
		base.ResumeLayout(false);
	}

	private WebLeadExtactor p;

	public Settings_1 _setting = null;

	public ChromiumWebBrowser detailPageBrowser;

	public DetailBrowser MainInstance;

	private readonly object object_0 = new object();

	private readonly object object_1 = new object();

	private readonly object object_2 = new object();

	private readonly object object_3 = new object();

	private readonly object object_4 = new object();

	private readonly object object_5 = new object();

	public bool _loadCompleted = false;

	private bool useProxy = false;

	private byte byte_0 = 0;

	private byte byte_1 = 0;

	private bool bool_0 = false;

	private string string_0 = "";

	private string string_1 = "";

	private string string_2 = "";

	private int browserNumber;

	private int int_0 = 1;

	private string string_3 = "";

	private object object_6 = new object();

	private bool bool_1 = false;

	private bool bool_2 = false;

	private bool bool_3 = true;

	private bool bool_4 = false;

	private bool bool_5 = false;

	private bool bool_6 = false;

	private CrawledPage crawledPage_0 = null;

	private static List<string> list_0 = new List<string>();

	private static int int_1 = 10;

	private string string_4 = "";

	private HttpStatusCode httpStatusCode_0 = HttpStatusCode.OK;

	private object object_7 = new object();

	private bool bool_7 = false;

	private object object_8 = new object();

	private object object_9 = new object();

	private object object_10 = new object();

	private IContainer icontainer_0 = null;

	private ToolStripContainer toolStripContainerSearcher;

	private Label statusLabel;

	private Label outputLabel;

	private ToolStrip toolStripMainBrowser;

	private ToolStripButton backButton;

	private ToolStripButton goButton;

	public ToolStripTextBox urlTextBox;

	[CompilerGenerated]
	private sealed class Class65
	{
		internal void method_0(Task<string> task)
		{
			DetailBrowser.Class66 @class = new DetailBrowser.Class66();
			@class.class65_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class66
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				this.class65_0.string_0 = "";
			}
			else
			{
				this.class65_0.string_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class65_0.bool_0 = true;
		}

		public Task<string> task_0;

		public DetailBrowser.Class65 class65_0;
	}

	[CompilerGenerated]
	private sealed class Class67
	{
		internal void method_0(Task<string> task)
		{
			DetailBrowser.Class68 @class = new DetailBrowser.Class68();
			@class.class67_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class68
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				this.class67_0.string_0 = "";
			}
			else
			{
				this.class67_0.string_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class67_0.bool_0 = true;
		}

		public Task<string> task_0;

		public DetailBrowser.Class67 class67_0;
	}

	[CompilerGenerated]
	private sealed class Class69
	{
		internal void method_0(Task<int> task)
		{
			DetailBrowser.Class70 @class = new DetailBrowser.Class70();
			@class.class69_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public int int_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class70
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				this.class69_0.int_0 = 0;
			}
			else
			{
				this.class69_0.int_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class69_0.bool_0 = true;
		}

		public Task<int> task_0;

		public DetailBrowser.Class69 class69_0;
	}

	[CompilerGenerated]
	private sealed class Class71
	{
		internal void method_0(Task<int> task)
		{
			DetailBrowser.Class72 @class = new DetailBrowser.Class72();
			@class.class71_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public int int_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class72
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				this.class71_0.int_0 = 0;
			}
			else
			{
				this.class71_0.int_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class71_0.bool_0 = true;
		}

		public Task<int> task_0;

		public DetailBrowser.Class71 class71_0;
	}

	[CompilerGenerated]
	private sealed class Class73
	{
		internal void method_0()
		{
			this.detailBrowser_0.method_48(!this.loadingStateChangedEventArgs_0.CanReload);
		}

		public DetailBrowser detailBrowser_0;

		public LoadingStateChangedEventArgs loadingStateChangedEventArgs_0;
	}

	[CompilerGenerated]
	private sealed class Class74
	{
		internal void method_0()
		{
			this.detailBrowser_0.urlTextBox.Text = this.string_0;
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;
	}

	[CompilerGenerated]
	private sealed class Class75
	{
		internal void method_0()
		{
			this.detailBrowser_0.method_32(false, true);
			this.detailBrowser_0.method_33();
			this.detailBrowser_0.crawledPage_0 = null;
			this.detailBrowser_0.crawledPage_0 = this.crawledPage_0;
			this.detailBrowser_0.string_4 = this.string_0;
			this.detailBrowser_0.string_3 = "";
			this.detailBrowser_0._loadCompleted = false;
			this.detailBrowser_0.bool_5 = false;
			this.detailBrowser_0.bool_4 = false;
			this.detailBrowser_0.method_16(true, false);
			if (this.crawledPage_0 != null)
			{
				goto IL_01ED;
			}
			IL_0097:
			this.detailBrowser_0.method_11(true, 0);
			this.detailBrowser_0.method_13(true, 0);
			this.detailBrowser_0.method_12(this.string_0, true);
			this.detailBrowser_0.method_34();
			new Thread(new ThreadStart(this.detailBrowser_0.method_23))
			{
				IsBackground = true
			}.Start();
			try
			{
				if (!this.detailBrowser_0.detailPageBrowser.IsBrowserInitialized)
				{
					try
					{
						int i = 0;
						while (i < 3000)
						{
							Thread.Sleep(1);
							Application.DoEvents();
							i++;
							if (this.detailBrowser_0.detailPageBrowser.IsBrowserInitialized)
							{
								break;
							}
						}
						goto IL_010A;
					}
					catch
					{
						goto IL_010A;
					}
					goto IL_015B;
				}
				IL_010A:
				if (!WebBrowserExtensions.GetMainFrame(this.detailBrowser_0.detailPageBrowser).IsValid)
				{
					goto IL_01A8;
				}
				IL_015B:
				this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.OK;
				if (this.detailBrowser_0.useProxy)
				{
					this.detailBrowser_0.method_29();
					this.detailBrowser_0.method_30();
				}
				this.detailBrowser_0.detailPageBrowser.Load(this.string_0);
				IL_01A8:
				return;
			}
			catch (Exception)
			{
				if (this.detailBrowser_0.crawledPage_0 != null)
				{
					this.detailBrowser_0.crawledPage_0.pageLoadCompleted = true;
					this.detailBrowser_0.crawledPage_0.isDownloadItem = true;
				}
				this.detailBrowser_0.method_10(true, true);
				return;
			}
			IL_01ED:
			this.detailBrowser_0.crawledPage_0.DownloadContentStarted = new DateTime?(DateTime.Now);
			this.detailBrowser_0.method_9(true, false);
			this.detailBrowser_0.bool_2 = false;
			goto IL_0097;
		}

		public DetailBrowser detailBrowser_0;

		public CrawledPage crawledPage_0;

		public string string_0;
	}

	[CompilerGenerated]
	private sealed class Class76
	{
		internal void method_0()
		{
			this.detailBrowser_0.method_17(this.string_0, this.crawledPage_0);
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;

		public CrawledPage crawledPage_0;
	}

	[CompilerGenerated]
	private sealed class Class77
	{
		internal bool method_0(string se)
		{
			return this.uri_0.Host.ToLower().Contains(se);
		}

		public Uri uri_0;
	}

	[CompilerGenerated]
	private sealed class Class78
	{
		internal void method_0(Task<string> task)
		{
			DetailBrowser.Class79 @class = new DetailBrowser.Class79();
			@class.class78_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class79
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				if (this.task_0.Result != null && this.task_0.Result != "")
				{
					this.class78_0.detailBrowser_0.string_3 = "";
				}
			}
			else
			{
				this.class78_0.detailBrowser_0.string_3 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class78_0.bool_0 = true;
		}

		public Task<string> task_0;

		public DetailBrowser.Class78 class78_0;
	}

	[CompilerGenerated]
	private sealed class Class80
	{
		internal void method_0(Task<bool> task)
		{
			DetailBrowser.Class81 @class = new DetailBrowser.Class81();
			@class.class80_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public bool bool_0;

		public bool bool_1;
	}

	[CompilerGenerated]
	private sealed class Class81
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				this.class80_0.bool_0 = false;
			}
			else
			{
				this.class80_0.bool_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class80_0.bool_1 = true;
		}

		public Task<bool> task_0;

		public DetailBrowser.Class80 class80_0;
	}

	[CompilerGenerated]
	private sealed class Class82
	{
		internal void method_0(Task<string> task)
		{
			DetailBrowser.Class83 @class = new DetailBrowser.Class83();
			@class.class82_0 = this;
			@class.task_0 = task;
			this.detailBrowser_0.BeginInvoke(new Action(@class.method_0));
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class83
	{
		internal void method_0()
		{
			if (this.task_0.Exception != null)
			{
				if (this.task_0.Result != null && this.task_0.Result != "")
				{
					this.class82_0.string_0 = "";
				}
			}
			else
			{
				this.class82_0.string_0 = this.task_0.Result;
			}
			this.task_0.Dispose();
			this.class82_0.bool_0 = true;
		}

		public Task<string> task_0;

		public DetailBrowser.Class82 class82_0;
	}

	[CompilerGenerated]
	private sealed class Class84
	{
		internal void method_0()
		{
			this.detailBrowser_0.statusLabel.Text = this.statusMessageEventArgs_0.Value;
		}

		public DetailBrowser detailBrowser_0;

		public StatusMessageEventArgs statusMessageEventArgs_0;
	}

	[CompilerGenerated]
	private sealed class Class85
	{
		internal void method_0()
		{
			this.detailBrowser_0.Text = this.titleChangedEventArgs_0.Title;
		}

		public DetailBrowser detailBrowser_0;

		public TitleChangedEventArgs titleChangedEventArgs_0;
	}

	[CompilerGenerated]
	private sealed class Class86
	{
		internal void method_0()
		{
			if (this.loadErrorEventArgs_0.ErrorCode != -7)
			{
				if (this.loadErrorEventArgs_0.ErrorCode != -111)
				{
					if (this.loadErrorEventArgs_0.ErrorCode != -3)
					{
						if (this.loadErrorEventArgs_0.ErrorCode != -324)
						{
							if (this.loadErrorEventArgs_0.ErrorCode != -130)
							{
								if (this.loadErrorEventArgs_0.ErrorCode != -105)
								{
									this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.ServiceUnavailable;
									this.detailBrowser_0.method_14(true, false);
								}
								else
								{
									this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.ServiceUnavailable;
									this.detailBrowser_0.method_14(true, false);
								}
							}
							else
							{
								this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.UseProxy;
								this.detailBrowser_0.method_14(true, false);
							}
						}
						else
						{
							this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.ServiceUnavailable;
							this.detailBrowser_0.method_14(true, false);
						}
					}
					else
					{
						this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.ServiceUnavailable;
						this.detailBrowser_0.method_14(true, false);
					}
				}
				else
				{
					this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.GatewayTimeout;
					this.detailBrowser_0.method_14(true, false);
				}
			}
			else
			{
				this.detailBrowser_0.httpStatusCode_0 = HttpStatusCode.RequestTimeout;
				this.detailBrowser_0.method_14(true, false);
			}
		}

		public LoadErrorEventArgs loadErrorEventArgs_0;

		public DetailBrowser detailBrowser_0;
	}

	[CompilerGenerated]
	private sealed class Class87
	{
		internal void method_0()
		{
			this.detailBrowser_0.goButton.Text = ((!this.bool_0) ? "Go" : "Stop");
		}

		internal void method_1()
		{
			this.detailBrowser_0.goButton.Image = ((!this.bool_0) ? Resources.nav_plain_green : Resources.nav_plain_red);
		}

		public DetailBrowser detailBrowser_0;

		public bool bool_0;
	}

	[CompilerGenerated]
	private sealed class Class88
	{
		internal void method_0()
		{
			this.detailBrowser_0.urlTextBox.Text = this.addressChangedEventArgs_0.Address;
		}

		public DetailBrowser detailBrowser_0;

		public AddressChangedEventArgs addressChangedEventArgs_0;
	}

	[CompilerGenerated]
	private sealed class Class89
	{
		internal void method_0()
		{
			this.detailBrowser_0.outputLabel.Text = this.string_0;
		}

		public DetailBrowser detailBrowser_0;

		public string string_0;
	}

	[CompilerGenerated]
	private sealed class Class90
	{
		internal void method_0()
		{
			this.detailBrowser_0.urlTextBox.Width = Math.Max(0, this.int_0 - this.detailBrowser_0.urlTextBox.Margin.Horizontal - 18);
		}

		public DetailBrowser detailBrowser_0;

		public int int_0;
	}
}
