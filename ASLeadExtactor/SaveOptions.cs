using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public partial class SaveOptions : Form
{
	[DllImport("kernel32.dll")]
	private static extern int GetPrivateProfileString([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName, [MarshalAs(UnmanagedType.LPStr)] string lpKeyName, [MarshalAs(UnmanagedType.LPStr)] string lpDefault, byte[] lpReturnedString, int nSize, [MarshalAs(UnmanagedType.LPStr)] string lpFileName);

	[DllImport("kernel32.dll")]
	private static extern int WritePrivateProfileString([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName, [MarshalAs(UnmanagedType.LPStr)] string lpKeyName, [MarshalAs(UnmanagedType.LPStr)] string lpString, [MarshalAs(UnmanagedType.LPStr)] string lpFileName);

	public SaveOptions()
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
		this.bool_0 = true;
		this.bool_1 = true;
		this.bool_3 = true;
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
		this.chkWhatsapp.Checked = true;
		byte[] array = new byte[10];
		string text3 = WebLeadExtactor.smethod_19("settings.ini");
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "Savecontact", "True", array, 10, text3);
		IEnumerable<byte> enumerable = array;
		Func<byte, bool> func;
		if ((func = SaveOptions.Class158.func_0) == null)
		{
			func = (SaveOptions.Class158.func_0 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_0));
		}
		IEnumerable<byte> enumerable2 = enumerable.TakeWhile(func);
		string empty = string.Empty;
		Func<string, byte, string> func2;
		if ((func2 = SaveOptions.Class158.func_1) == null)
		{
			func2 = (SaveOptions.Class158.func_1 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_1));
		}
		string text4 = enumerable2.Aggregate(empty, func2);
		this.checkBoxSaveContact.Checked = text4.Contains("True");
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveTitle", "False", array, 10, text3);
		IEnumerable<byte> enumerable3 = array;
		Func<byte, bool> func3;
		if ((func3 = SaveOptions.Class158.func_2) == null)
		{
			func3 = (SaveOptions.Class158.func_2 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_2));
		}
		IEnumerable<byte> enumerable4 = enumerable3.TakeWhile(func3);
		string empty2 = string.Empty;
		Func<string, byte, string> func4;
		if ((func4 = SaveOptions.Class158.func_3) == null)
		{
			func4 = (SaveOptions.Class158.func_3 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_3));
		}
		text4 = enumerable4.Aggregate(empty2, func4);
		this.checkBoxPageTitle.Checked = text4.Contains("True");
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveWebsite", "False", array, 10, text3);
		IEnumerable<byte> enumerable5 = array;
		Func<byte, bool> func5;
		if ((func5 = SaveOptions.Class158.func_4) == null)
		{
			func5 = (SaveOptions.Class158.func_4 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_4));
		}
		IEnumerable<byte> enumerable6 = enumerable5.TakeWhile(func5);
		string empty3 = string.Empty;
		Func<string, byte, string> func6;
		if ((func6 = SaveOptions.Class158.func_5) == null)
		{
			func6 = (SaveOptions.Class158.func_5 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_5));
		}
		text4 = enumerable6.Aggregate(empty3, func6);
		this.checkBoxSaveWebsiteURL.Checked = text4.Contains("True");
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveSerial", "False", array, 10, text3);
		IEnumerable<byte> enumerable7 = array;
		Func<byte, bool> func7;
		if ((func7 = SaveOptions.Class158.func_6) == null)
		{
			func7 = (SaveOptions.Class158.func_6 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_6));
		}
		IEnumerable<byte> enumerable8 = enumerable7.TakeWhile(func7);
		string empty4 = string.Empty;
		Func<string, byte, string> func8;
		if ((func8 = SaveOptions.Class158.func_7) == null)
		{
			func8 = (SaveOptions.Class158.func_7 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_7));
		}
		text4 = enumerable8.Aggregate(empty4, func8);
		this.checkBoxSaveSr.Checked = text4.Contains("True");
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveUnicode", "False", array, 10, text3);
		IEnumerable<byte> enumerable9 = array;
		Func<byte, bool> func9;
		if ((func9 = SaveOptions.Class158.func_8) == null)
		{
			func9 = (SaveOptions.Class158.func_8 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_8));
		}
		IEnumerable<byte> enumerable10 = enumerable9.TakeWhile(func9);
		string empty5 = string.Empty;
		Func<string, byte, string> func10;
		if ((func10 = SaveOptions.Class158.func_9) == null)
		{
			func10 = (SaveOptions.Class158.func_9 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_9));
		}
		text4 = enumerable10.Aggregate(empty5, func10);
		this.checkBoxUnicode.Checked = text4.Contains("True");
		array = new byte[10];
		if (!WebLeadExtactor.smethod_25())
		{
			SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveEmail", "False", array, 10, text3);
			IEnumerable<byte> enumerable11 = array;
			Func<byte, bool> func11;
			if ((func11 = SaveOptions.Class158.func_10) == null)
			{
				func11 = (SaveOptions.Class158.func_10 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_10));
			}
			IEnumerable<byte> enumerable12 = enumerable11.TakeWhile(func11);
			string empty6 = string.Empty;
			Func<string, byte, string> func12;
			if ((func12 = SaveOptions.Class158.func_11) == null)
			{
				func12 = (SaveOptions.Class158.func_11 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_11));
			}
			text4 = enumerable12.Aggregate(empty6, func12);
			this.chkEmail.Checked = text4.Contains("True");
		}
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SavePhone", "False", array, 10, text3);
		IEnumerable<byte> enumerable13 = array;
		Func<byte, bool> func13;
		if ((func13 = SaveOptions.Class158.func_12) == null)
		{
			func13 = (SaveOptions.Class158.func_12 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_12));
		}
		IEnumerable<byte> enumerable14 = enumerable13.TakeWhile(func13);
		string empty7 = string.Empty;
		Func<string, byte, string> func14;
		if ((func14 = SaveOptions.Class158.func_13) == null)
		{
			func14 = (SaveOptions.Class158.func_13 = new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_13));
		}
		text4 = enumerable14.Aggregate(empty7, func14);
		this.chkPhone.Checked = text4.Contains("True");
		array = new byte[10];
		SaveOptions.GetPrivateProfileString("ApplicationSettings", "SaveWhatsapp", "False", array, 10, text3);
		IEnumerable<byte> enumerable15 = array;
		Func<byte, bool> func15;
		if ((func15 = SaveOptions.Class158.func_14) == null)
		{
			func15 = (SaveOptions.Class158.func_14 = new Func<byte, bool>(SaveOptions.Class158.class158_0.method_14));
		}
		text4 = enumerable15.TakeWhile(func15).Aggregate(string.Empty, new Func<string, byte, string>(SaveOptions.Class158.class158_0.method_15));
		this.chkWhatsapp.Checked = text4.Contains("True");
	}

	private void buttonSaveEmails_KeyDown(object sender, EventArgs e)
	{
		if (!this.checkBoxSaveContact.Checked && !this.checkBoxSaveSr.Checked && !this.checkBoxSaveWebsiteURL.Checked)
		{
			MessageBox.Show("Please select atleast one option.");
		}
		else
		{
			this.bool_0 = this.checkBoxSaveContact.Checked;
			this.bool_1 = this.checkBoxSaveWebsiteURL.Checked;
			this.bool_2 = this.checkBoxSaveSr.Checked;
			this.bool_3 = this.checkBoxPageTitle.Checked;
			this.bool_5 = this.chkEmail.Checked;
			this.bool_6 = this.chkPhone.Checked;
			this.bool_14 = this.chkWhatsapp.Checked;
			string text = WebLeadExtactor.smethod_19("settings.ini");
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "Savecontact", (!this.checkBoxSaveContact.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveTitle", (!this.checkBoxPageTitle.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveWebsite", (!this.checkBoxSaveWebsiteURL.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveSerial", (!this.checkBoxSaveSr.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveUnicode", (!this.checkBoxUnicode.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveEmail", (!this.chkEmail.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SavePhone", (!this.chkPhone.Checked) ? "False" : "True", text);
			SaveOptions.WritePrivateProfileString("ApplicationSettings", "SaveWhatsapp", (!this.chkWhatsapp.Checked) ? "False" : "True", text);
			if (!this.chkEmail.Checked || !this.chkWhatsapp.Checked || !this.chkPhone.Checked)
			{
				this.bool_15 = false;
			}
			else
			{
				this.bool_15 = true;
			}
			this.bool_4 = this.checkBoxUnicode.Checked;
		}
		base.Close();
	}

	private void buttonCancelEmailOptions_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	public bool bool_0 = true;

	public bool bool_1 = true;

	public bool bool_2 = false;

	public bool bool_3 = true;

	public bool bool_4 = false;

	public bool bool_5 = true;

	public bool bool_6 = true;

	public bool bool_7 = true;

	public bool bool_8 = true;

	public bool bool_9 = true;

	public bool bool_10 = true;

	public bool bool_11 = true;

	public bool bool_12 = true;

	public bool bool_13 = true;

	public bool bool_14 = true;

	public bool bool_15 = true;

	[CompilerGenerated]
	[Serializable]
	private sealed class Class158
	{
		internal bool method_0(byte b)
		{
			return b > 0;
		}

		internal string method_1(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_2(byte b)
		{
			return b > 0;
		}

		internal string method_3(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_4(byte b)
		{
			return b > 0;
		}

		internal string method_5(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_6(byte b)
		{
			return b > 0;
		}

		internal string method_7(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_8(byte b)
		{
			return b > 0;
		}

		internal string method_9(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_10(byte b)
		{
			return b > 0;
		}

		internal string method_11(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_12(byte b)
		{
			return b > 0;
		}

		internal string method_13(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		internal bool method_14(byte b)
		{
			return b > 0;
		}

		internal string method_15(string current, byte b)
		{
			char c = (char)b;
			return current + c.ToString();
		}

		public static readonly SaveOptions.Class158 class158_0 = new SaveOptions.Class158();

		public static Func<byte, bool> func_0;

		public static Func<string, byte, string> func_1;

		public static Func<byte, bool> func_2;

		public static Func<string, byte, string> func_3;

		public static Func<byte, bool> func_4;

		public static Func<string, byte, string> func_5;

		public static Func<byte, bool> func_6;

		public static Func<string, byte, string> func_7;

		public static Func<byte, bool> func_8;

		public static Func<string, byte, string> func_9;

		public static Func<byte, bool> func_10;

		public static Func<string, byte, string> func_11;

		public static Func<byte, bool> func_12;

		public static Func<string, byte, string> func_13;

		public static Func<byte, bool> func_14;

		public static Func<string, byte, string> func_15;
	}
}
