using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public partial class PrereqDownloader : Form
{
	public PrereqDownloader(string url, string path)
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
		this.url = url;
		this.path = path;
	}

	public bool method_0()
	{
		try
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			if (this.bool_0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.path) || string.IsNullOrEmpty(this.url))
			{
				base.Invoke(new Action(PrereqDownloader.Class149.class149_0.method_0));
				return false;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(this.path));
			this.downloadProgressBar.Invoke(new MethodInvoker(delegate
			{
				this.downloadProgressBar.Maximum = 100;
				this.downloadProgressBar.Step = 1;
				this.downloadProgressBar.Value = 0;
			}));
			if (File.Exists(this.path))
			{
				File.Delete(this.path);
			}
			PrereqDownloader.Class150 @class = new PrereqDownloader.Class150();
			@class.prereqDownloader_0 = this;
			@class.webClient_0 = new WebClient();
			try
			{
				PrereqDownloader.Class151 class2 = new PrereqDownloader.Class151();
				class2.class150_0 = @class;
				class2.uri_0 = new Uri(this.url);
				class2.class150_0.webClient_0.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs e)
				{
					PrereqDownloader.Class153 class5 = new PrereqDownloader.Class153();
					class5.prereqDownloader_0 = this;
					class5.downloadProgressChangedEventArgs_0 = e;
					try
					{
						if (!this.bool_0)
						{
							this.downloadProgressBar.Invoke(new MethodInvoker(class5.method_0));
						}
					}
					catch (Exception ex4)
					{
						PrereqDownloader.Class154 class6 = new PrereqDownloader.Class154();
						Exception ex5 = ex4;
						class6.exception_0 = ex5;
						base.Invoke(new Action(class6.method_0));
					}
				};
				class2.class150_0.webClient_0.DownloadFileCompleted += class2.method_0;
				class2.class150_0.webClient_0.DownloadFileAsync(class2.uri_0, this.path);
			}
			catch (Exception ex)
			{
				PrereqDownloader.Class155 class3 = new PrereqDownloader.Class155();
				Exception ex2 = ex;
				class3.exception_0 = ex2;
				base.Invoke(new Action(class3.method_0));
				base.Close();
			}
			finally
			{
				if (@class.webClient_0 != null)
				{
					((IDisposable)@class.webClient_0).Dispose();
				}
			}
		}
		catch (Exception ex3)
		{
			PrereqDownloader.Class156 class4 = new PrereqDownloader.Class156();
			Exception ex2 = ex3;
			class4.exception_0 = ex2;
			base.Invoke(new Action(class4.method_0));
			base.Close();
		}
		return false;
	}

	public bool method_1(string sMsiPath)
	{
		bool flag;
		try
		{
			this.labelProgress.Invoke(new MethodInvoker(delegate
			{
				this.labelProgress.Text = "Installation is in progress. Please wait ...";
			}));
			Process process = new Process
			{
				StartInfo = 
				{
					FileName = sMsiPath,
					Arguments = string.Format("/VERYSILENT /SUPPRESSMSGBOXES /NORESTART", Array.Empty<object>())
				}
			};
			process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			process.Start();
			process.WaitForExit();
			this.labelProgress.Invoke(new MethodInvoker(delegate
			{
				this.labelProgress.Text = "Prerequisites are installed successfully!";
			}));
			flag = true;
		}
		catch
		{
			this.labelProgress.Invoke(new MethodInvoker(delegate
			{
				this.labelProgress.Text = "There was a problem installing the Prerequisites!";
			}));
			flag = false;
		}
		return flag;
	}

	private void PrereqDownloader_Shown(object sender, EventArgs e)
	{
		this.method_0();
	}

	private void btnShowDownload_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start(this.path.Replace(Path.GetFileName(this.path), ""));
		}
		catch (Exception ex)
		{
			PrereqDownloader.Class157 @class = new PrereqDownloader.Class157();
			Exception ex2 = ex;
			@class.exception_0 = ex2;
			base.Invoke(new Action(@class.method_0));
		}
	}

	private void PrereqDownloader_FormClosed(object sender, FormClosedEventArgs e)
	{
		this.bool_0 = true;
		base.Close();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		this.bool_0 = true;
		base.Close();
	}

	private void button2_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/download.php?id=98");
		}
		catch
		{
		}
	}

	private void ContactSupport_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://www.ahmadsoftware.com/contactus.html");
		}
		catch
		{
		}
	}

	private string url;

	private string path;

	private bool bool_0 = false;

	[CompilerGenerated]
	[Serializable]
	private sealed class Class149
	{
		internal void method_0()
		{
			MessageBox.Show("Input parameters are incorrect. Send contact to support at aslogger@ahmadsoftware.com");
		}

		public static readonly PrereqDownloader.Class149 class149_0 = new PrereqDownloader.Class149();

		public static Action action_0;
	}

	[CompilerGenerated]
	private sealed class Class150
	{
		public WebClient webClient_0;

		public PrereqDownloader prereqDownloader_0;
	}

	[CompilerGenerated]
	private sealed class Class151
	{
		internal void method_0(object sender, AsyncCompletedEventArgs e)
		{
			PrereqDownloader.Class152 @class = new PrereqDownloader.Class152();
			@class.asyncCompletedEventArgs_0 = e;
			if (!this.class150_0.prereqDownloader_0.bool_0)
			{
				if (@class.asyncCompletedEventArgs_0.Error != null || @class.asyncCompletedEventArgs_0.Cancelled)
				{
					if (!this.uri_0.AbsoluteUri.Contains("ahmadsoftware.com"))
					{
						this.class150_0.prereqDownloader_0.Invoke(new Action(@class.method_0));
						this.class150_0.prereqDownloader_0.Close();
					}
					else
					{
						this.uri_0 = new Uri("http://www.asextractor.com/linkedinchrome/ASTPrerequisites.exe");
						this.class150_0.webClient_0.DownloadFileAsync(this.uri_0, this.class150_0.prereqDownloader_0.path);
					}
				}
				else
				{
					this.class150_0.prereqDownloader_0.labelProgress.Invoke(new MethodInvoker(delegate
					{
						this.class150_0.prereqDownloader_0.labelProgress.Text = "Download completed and now installing....";
					}));
					if (this.class150_0.prereqDownloader_0.method_1(this.class150_0.prereqDownloader_0.path))
					{
						try
						{
							this.class150_0.webClient_0.CancelAsync();
							if (File.Exists(this.class150_0.prereqDownloader_0.path))
							{
								File.Delete(this.class150_0.prereqDownloader_0.path);
							}
							this.class150_0.prereqDownloader_0.DialogResult = DialogResult.OK;
							this.class150_0.prereqDownloader_0.Close();
							return;
						}
						catch
						{
							return;
						}
					}
					this.class150_0.prereqDownloader_0.labelProgress.Invoke(new MethodInvoker(delegate
					{
						this.class150_0.prereqDownloader_0.labelProgress.Text = "Installation failed. Please contact support";
					}));
				}
			}
		}

		public Uri uri_0;

		public PrereqDownloader.Class150 class150_0;
	}

	[CompilerGenerated]
	private sealed class Class152
	{
		internal void method_0()
		{
			string text = "Downloader is not able to download the prerequisites. Error:";
			Exception error = this.asyncCompletedEventArgs_0.Error;
			MessageBox.Show(text + ((error == null) ? null : error.ToString()), "Download Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public AsyncCompletedEventArgs asyncCompletedEventArgs_0;
	}

	[CompilerGenerated]
	private sealed class Class153
	{
		internal void method_0()
		{
			this.prereqDownloader_0.downloadProgressBar.Value = this.downloadProgressChangedEventArgs_0.ProgressPercentage;
			using (Graphics graphics = this.prereqDownloader_0.downloadProgressBar.CreateGraphics())
			{
				graphics.DrawString(this.downloadProgressChangedEventArgs_0.ProgressPercentage.ToString() + "%", SystemFonts.DefaultFont, Brushes.Blue, new PointF((float)(this.prereqDownloader_0.downloadProgressBar.Width / 2) - graphics.MeasureString(this.downloadProgressChangedEventArgs_0.ProgressPercentage.ToString() + "%", SystemFonts.DefaultFont).Width / 2f, (float)(this.prereqDownloader_0.downloadProgressBar.Height / 2) - graphics.MeasureString(this.downloadProgressChangedEventArgs_0.ProgressPercentage.ToString() + "%", SystemFonts.DefaultFont).Height / 2f));
			}
		}

		public DownloadProgressChangedEventArgs downloadProgressChangedEventArgs_0;

		public PrereqDownloader prereqDownloader_0;
	}

	[CompilerGenerated]
	private sealed class Class154
	{
		internal void method_0()
		{
			MessageBox.Show("Error:" + this.exception_0.Message, "Download Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public Exception exception_0;
	}

	[CompilerGenerated]
	private sealed class Class155
	{
		internal void method_0()
		{
			MessageBox.Show("Downloader is not able to download the prerequisites. Error:" + this.exception_0.Message, "Download Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public Exception exception_0;
	}

	[CompilerGenerated]
	private sealed class Class156
	{
		internal void method_0()
		{
			MessageBox.Show("Downloader is not able to download the prerequisites. Error:" + this.exception_0.Message, "Download Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public Exception exception_0;
	}

	[CompilerGenerated]
	private sealed class Class157
	{
		internal void method_0()
		{
			MessageBox.Show("Error:" + this.exception_0.Message, "Download Error Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public Exception exception_0;
	}
}
