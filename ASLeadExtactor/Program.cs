using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;
using JCS;

namespace ASLeadExtactor
{
	internal static class Program
	{
		[DllImport("kernel32.dll")]
		private static extern int GetPrivateProfileString([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName, [MarshalAs(UnmanagedType.LPStr)] string lpKeyName, [MarshalAs(UnmanagedType.LPStr)] string lpDefault, byte[] lpReturnedString, int nSize, [MarshalAs(UnmanagedType.LPStr)] string lpFileName);

		[DllImport("kernel32.dll")]
		private static extern int WritePrivateProfileString([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName, [MarshalAs(UnmanagedType.LPStr)] string lpKeyName, [MarshalAs(UnmanagedType.LPStr)] string lpString, [MarshalAs(UnmanagedType.LPStr)] string lpFileName);

		[DllImport("shlwapi.dll", EntryPoint = "#437", SetLastError = true)]
		private static extern bool shlwapi_437(int os);

		[STAThread]
		private static void Main()
		{
			try
			{
				string text = (Process.GetCurrentProcess().MainModule.FileName.EndsWith("ASLeadExtactor.exe") ? "ASLeadExtactor" : "ASPhoneExtactorAdv");
				Program.smethod_0(text);
				if (Program.int_1 == 0)
				{
					CefSharpSettings.SubprocessExitIfParentProcessClosed = true;
					string text2 = string.Empty;
					try
					{
						byte[] array = new byte[1000];
						Program.GetPrivateProfileString("BrowserSettings", "UserAgentString", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36 Edg/140.0.0.0", array, 1000, WebLeadExtactor.smethod_19("settings.ini"));
						string text3 = array.TakeWhile((byte b) => b > 0).Aggregate(string.Empty, delegate(string current, byte b)
						{
							char c = (char)b;
							return current + c.ToString();
						});
						if (string.IsNullOrEmpty(text3))
						{
							text3 = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36 Edg/140.0.0.0";
						}
						text2 = text3.Trim();
					}
					catch
					{
					}
					CefSettings cefSettings = new CefSettings();
					cefSettings.UserAgent = text2;
					string text4 = "AST\\Prerequisites\\Ver.";
					string text5 = Program.int_0.ToString();
					if (Environment.Is64BitProcess)
					{
						goto IL_0253;
					}
					string text6 = "";
					IL_010E:
					cefSettings.CachePath = Path.Combine(Program.smethod_4(text4 + text5 + text6), "Cache\\" + text + WebLeadExtactor.smethod_27().ToString());
					CefSettings cefSettings2 = cefSettings;
					try
					{
						cefSettings2.CefCommandLineArgs.Add("disable-features", "IsolateOrigins,site-per-process");
						cefSettings2.CefCommandLineArgs.Add("enable-experimental-web-platform-features", "1");
						cefSettings2.CefCommandLineArgs.Add("enable-blink-features", "IdleDetection");
						cefSettings2.CefCommandLineArgs.Add("use-gl", "angle");
						cefSettings2.CefCommandLineArgs.Add("enable-gpu", "1");
						cefSettings2.CefCommandLineArgs.Add("disable-gpu-compositing", "0");
						cefSettings2.CefCommandLineArgs.Add("no-sandbox", "1");
						cefSettings2.CefCommandLineArgs.Add("enable-webrtc-hide-local-ips-with-mdns", "1");
						cefSettings2.Locale = "en-US";
						cefSettings2.CefCommandLineArgs.Add("disable-pdf-extension", "1");
						cefSettings2.CefCommandLineArgs.Add("disable-media-stream", "1");
						Cef.Initialize(cefSettings2, true, null);
						goto IL_025D;
					}
					catch (Exception ex)
					{
						MessageBox.Show("BrowserInit: " + ex.StackTrace + ex.Source);
						goto IL_025D;
					}
					IL_0253:
					text6 = "x64";
					goto IL_010E;
				}
				IL_025D:
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new WebLeadExtactor());
			}
			catch (Exception ex2)
			{
				MessageBox.Show("program: " + ex2.StackTrace + ex2.Source);
			}
		}

		private static void smethod_0(string string_0)
		{
			try
			{
				byte[] array = new byte[20];
				Program.GetPrivateProfileString("LoginInfo", "chacheClear", "", array, 20000, WebLeadExtactor.smethod_19("settings.ini"));
				IEnumerable<byte> enumerable = array;
				Func<byte, bool> func;
				if ((func = Program.Class159.<>9__4_0) == null)
				{
					func = (Program.Class159.<>9__4_0 = (byte b) => b > 0);
				}
				IEnumerable<byte> enumerable2 = enumerable.TakeWhile(func);
				string empty = string.Empty;
				Func<string, byte, string> func2;
				if ((func2 = Program.Class159.<>9__4_1) == null)
				{
					func2 = (Program.Class159.<>9__4_1 = delegate(string current, byte b)
					{
						char c = (char)b;
						return current + c.ToString();
					});
				}
				string text = enumerable2.Aggregate(empty, func2);
				if (!string.IsNullOrEmpty(text) && text.Contains("True"))
				{
					string text2 = Path.Combine(Program.smethod_4("AST\\Prerequisites\\Ver." + Program.int_0.ToString() + ((!Environment.Is64BitProcess) ? "" : "x64")), "Cache\\" + string_0 + WebLeadExtactor.smethod_27().ToString());
					if (Directory.Exists(text2))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text2);
						foreach (FileInfo fileInfo in directoryInfo.GetFiles())
						{
							try
							{
								fileInfo.Delete();
							}
							catch
							{
							}
						}
						foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
						{
							try
							{
								directoryInfo2.Delete(true);
							}
							catch
							{
							}
						}
						Program.WritePrivateProfileString("LoginInfo", "chacheClear", "False", WebLeadExtactor.smethod_19("settings.ini"));
						File.Delete("debug.log");
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static Program()
		{
			try
			{
				Program.smethod_1();
				Program.int_1 = Program.smethod_2();
				if (Program.int_1 != 0)
				{
					Program.smethod_5(Program.int_1);
				}
				AppDomain.CurrentDomain.AssemblyResolve += Program.smethod_3;
			}
			catch (Exception ex)
			{
				MessageBox.Show("p: " + ex.StackTrace);
			}
		}

		private static void smethod_1()
		{
			byte[] array = new byte[20];
			Program.GetPrivateProfileString("BrowserSettings", "DefaultBrowser", "97", array, 2000, WebLeadExtactor.smethod_19("settings.ini"));
			IEnumerable<byte> enumerable = array;
			Func<byte, bool> func;
			if ((func = Program.Class159.<>9__8_0) == null)
			{
				func = (Program.Class159.<>9__8_0 = (byte b) => b > 0);
			}
			IEnumerable<byte> enumerable2 = enumerable.TakeWhile(func);
			string empty = string.Empty;
			Func<string, byte, string> func2;
			if ((func2 = Program.Class159.<>9__8_1) == null)
			{
				func2 = (Program.Class159.<>9__8_1 = delegate(string current, byte b)
				{
					char c = (char)b;
					return current + c.ToString();
				});
			}
			string text = enumerable2.Aggregate(empty, func2);
			int num = Convert.ToInt32(text);
			Program.GetPrivateProfileString("BrowserSettings", "PreferredBrowser", "120", array, 2000, WebLeadExtactor.smethod_19("settings.ini"));
			IEnumerable<byte> enumerable3 = array;
			Func<byte, bool> func3;
			if ((func3 = Program.Class159.<>9__8_2) == null)
			{
				func3 = (Program.Class159.<>9__8_2 = (byte b) => b > 0);
			}
			IEnumerable<byte> enumerable4 = enumerable3.TakeWhile(func3);
			string empty2 = string.Empty;
			Func<string, byte, string> func4;
			if ((func4 = Program.Class159.<>9__8_3) == null)
			{
				func4 = (Program.Class159.<>9__8_3 = delegate(string current, byte b)
				{
					char c2 = (char)b;
					return current + c2.ToString();
				});
			}
			text = enumerable4.Aggregate(empty2, func4);
			int num2 = Convert.ToInt32(text);
			Program.int_0 = num2;
			string edition = OSVersionInfo.Edition;
			if (OSVersionInfo.MajorVersion != 10 || OSVersionInfo.MinorVersion != 0 || OSVersionInfo.BuildVersion < 22000 || !OSVersionInfo.IsWorkStartion)
			{
				if (OSVersionInfo.MajorVersion != 10 || OSVersionInfo.MinorVersion != 0 || OSVersionInfo.BuildVersion < 20348 || !OSVersionInfo.IsServer)
				{
					if (OSVersionInfo.MajorVersion != 10 || OSVersionInfo.MinorVersion != 0 || !OSVersionInfo.IsWorkStartion)
					{
						if (OSVersionInfo.MajorVersion != 10 || OSVersionInfo.MinorVersion != 0 || OSVersionInfo.BuildVersion < 17763 || !OSVersionInfo.IsServer)
						{
							if (OSVersionInfo.MajorVersion != 10 || OSVersionInfo.MinorVersion != 0 || !OSVersionInfo.IsServer)
							{
								if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 3 || !OSVersionInfo.IsServer)
								{
									if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 3 || !OSVersionInfo.IsWorkStartion)
									{
										if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 2 || !OSVersionInfo.IsWorkStartion)
										{
											if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 2 || !OSVersionInfo.IsServer)
											{
												if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 1 || !OSVersionInfo.IsWorkStartion)
												{
													if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 1 || !OSVersionInfo.IsServer)
													{
														if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 0 || !OSVersionInfo.IsServer)
														{
															if (OSVersionInfo.MajorVersion != 6 || OSVersionInfo.MinorVersion != 0 || !OSVersionInfo.IsWorkStartion)
															{
																Program.int_0 = num2;
															}
															else
															{
																Program.int_0 = num;
															}
														}
														else
														{
															Program.int_0 = num;
														}
													}
													else
													{
														Program.int_0 = num;
													}
												}
												else
												{
													Program.int_0 = num;
												}
											}
											else
											{
												Program.int_0 = num;
											}
										}
										else
										{
											Program.int_0 = num;
										}
									}
									else
									{
										Program.int_0 = num;
									}
								}
								else
								{
									Program.int_0 = num;
								}
							}
							else
							{
								Program.int_0 = num2;
							}
						}
						else
						{
							Program.int_0 = num2;
						}
					}
					else
					{
						Program.int_0 = num2;
					}
				}
				else
				{
					Program.int_0 = num2;
				}
			}
			else
			{
				Program.int_0 = num2;
			}
		}

		private static int smethod_2()
		{
			int num;
			try
			{
				string text = ((!Environment.Is64BitProcess) ? Program.smethod_4("AST\\Prerequisites\\Ver." + Program.int_0.ToString()) : Program.smethod_4("AST\\Prerequisites\\Ver." + Program.int_0.ToString() + "x64"));
				if (Directory.Exists(text) && File.Exists(text + "HtmlAgilityPack.dll") && File.Exists(text + "DocumentFormat.OpenXml.dll") && File.Exists(text + "CefSharp.BrowserSubprocess.Core.dll") && File.Exists(text + "CefSharp.Core.dll") && File.Exists(text + "CefSharp.dll") && File.Exists(text + "CefSharp.WinForms.dll"))
				{
					byte[] array = new byte[20];
					Program.GetPrivateProfileString("ver", "Version", "", array, 20000, text + "version");
					IEnumerable<byte> enumerable = array;
					Func<byte, bool> func;
					if ((func = Program.Class159.<>9__9_0) == null)
					{
						func = (Program.Class159.<>9__9_0 = (byte b) => b > 0);
					}
					IEnumerable<byte> enumerable2 = enumerable.TakeWhile(func);
					string empty = string.Empty;
					Func<string, byte, string> func2;
					if ((func2 = Program.Class159.<>9__9_1) == null)
					{
						func2 = (Program.Class159.<>9__9_1 = delegate(string current, byte b)
						{
							char c = (char)b;
							return current + c.ToString();
						});
					}
					string text2 = enumerable2.Aggregate(empty, func2);
					if (!(text2 != "") || Convert.ToInt32(text2) >= Program.int_0)
					{
						num = 0;
					}
					else
					{
						num = 2;
					}
				}
				else
				{
					num = 1;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("p: " + ex.StackTrace);
				num = 0;
			}
			return num;
		}

		private static Assembly smethod_3(object object_0, ResolveEventArgs resolveEventArgs_0)
		{
			Assembly assembly;
			try
			{
				if (resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("HtmlAgilityPack".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("Newtonsoft.Json".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("DocumentFormat.OpenXml".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("CefSharp.BrowserSubprocess.Core".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("CefSharp.Core".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("CefSharp".ToLower()) || resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")).ToLower().Contains("CefSharp.WinForms".ToLower()))
				{
					string text = Program.smethod_4("AST\\Prerequisites\\Ver." + Program.int_0.ToString() + ((!Environment.Is64BitProcess) ? "" : "x64"));
					string text2 = "";
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					AssemblyName[] referencedAssemblies = executingAssembly.GetReferencedAssemblies();
					foreach (AssemblyName assemblyName in referencedAssemblies)
					{
						if (assemblyName.FullName.Substring(0, assemblyName.FullName.IndexOf(",")) == resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")))
						{
							if (text2.EndsWith("\\"))
							{
								text2 += "\\";
							}
							text2 = text2 + resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")) + ".dll";
							IL_025A:
							if (text2 == "")
							{
								text2 = text2 + resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")) + ".dll";
							}
							return Assembly.LoadFrom(text + text2);
						}
					}
					goto IL_025A;
				}
				assembly = null;
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Concat(new string[]
				{
					"Assembly not found: ",
					resolveEventArgs_0.Name.Substring(0, resolveEventArgs_0.Name.IndexOf(",")),
					Environment.NewLine,
					"Exception: ",
					ex.Message
				}));
				assembly = null;
			}
			return assembly;
		}

		private static string smethod_4(string string_0)
		{
			try
			{
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), string_0);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				return text + "\\";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Btemp: " + ex.StackTrace);
			}
			return "";
		}

		private static void smethod_5(int int_2)
		{
			try
			{
				if (int_2 == 1 && MessageBox.Show("Software prequisites are not installed. Please install the prerequisites.Would you like to install the prerequisites?", "Prerequisits Installer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					Process.GetCurrentProcess().Kill();
				}
				if (int_2 != 2 || MessageBox.Show("Software needs latest version of prequisites which are not installed. Please install the latest prerequisites.Would you like to install the prerequisites?", "Prerequisits Installer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
				{
					ServicePointManager.Expect100Continue = true;
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
					string text = Program.smethod_4("AST\\Prerequisites\\Ver." + Program.int_0.ToString());
					if (Directory.Exists(text))
					{
						PrereqDownloader prereqDownloader = new PrereqDownloader("https://www.ahmadsoftware.com/linkedinchrome/ASTPrerequisites" + Program.int_0.ToString() + ((!Environment.Is64BitProcess) ? "" : "x64") + ".exe", text + "ASTPrerequisites.exe");
						if (prereqDownloader.ShowDialog() == DialogResult.OK)
						{
							MessageBox.Show("Prerequisites are installed. Now software will restart.", "Prerequisits Installer", MessageBoxButtons.OK);
							Process.Start(Path.Combine(Application.StartupPath, Process.GetCurrentProcess().ProcessName + ".exe"));
							Process.GetCurrentProcess().Kill();
						}
						else
						{
							MessageBox.Show("Failed to install Software prequisites. Please contact support.", "Prerequisits Installer", MessageBoxButtons.OK);
							Process.GetCurrentProcess().Kill();
						}
					}
					else
					{
						MessageBox.Show("Unable to create installation directory: " + text);
					}
				}
				else
				{
					Process.GetCurrentProcess().Kill();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("PR: " + ex.StackTrace);
			}
		}

		private static int int_0 = 97;

		private static int int_1 = -1;

		[CompilerGenerated]
		[Serializable]
		private sealed class Class159
		{
			internal bool <Main>b__3_0(byte b)
			{
				return b > 0;
			}

			internal string <Main>b__3_1(string current, byte b)
			{
				char c = (char)b;
				return current + c.ToString();
			}

			internal bool <DeleteHistory>b__4_0(byte b)
			{
				return b > 0;
			}

			internal string <DeleteHistory>b__4_1(string current, byte b)
			{
				char c = (char)b;
				return current + c.ToString();
			}

			internal bool <SetPreferredBrowser>b__8_0(byte b)
			{
				return b > 0;
			}

			internal string <SetPreferredBrowser>b__8_1(string current, byte b)
			{
				char c = (char)b;
				return current + c.ToString();
			}

			internal bool <SetPreferredBrowser>b__8_2(byte b)
			{
				return b > 0;
			}

			internal string <SetPreferredBrowser>b__8_3(string current, byte b)
			{
				char c = (char)b;
				return current + c.ToString();
			}

			internal bool <CheckPrerequisites>b__9_0(byte b)
			{
				return b > 0;
			}

			internal string <CheckPrerequisites>b__9_1(string current, byte b)
			{
				char c = (char)b;
				return current + c.ToString();
			}

			public static readonly Program.Class159 <>9 = new Program.Class159();

			public static Func<byte, bool> <>9__3_0;

			public static Func<string, byte, string> <>9__3_1;

			public static Func<byte, bool> <>9__4_0;

			public static Func<string, byte, string> <>9__4_1;

			public static Func<byte, bool> <>9__8_0;

			public static Func<string, byte, string> <>9__8_1;

			public static Func<byte, bool> <>9__8_2;

			public static Func<string, byte, string> <>9__8_3;

			public static Func<byte, bool> <>9__9_0;

			public static Func<string, byte, string> <>9__9_1;
		}
	}
}
