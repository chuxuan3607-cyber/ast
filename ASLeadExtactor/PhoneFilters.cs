using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public partial class PhoneFilters : Form
{
	public PhoneFilters()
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
		this.txtEmailFilter.Text = this.string_0;
		this.cmbBoxFilterDontShowMatchSide.Items.Add("Left Side of Contact");
		this.cmbBoxFilterDontShowMatchSide.Items.Add("Right Side of Contact");
		this.cmbBoxFilterDontShowMatchSide.Items.Add("Any location of Contact");
		this.cmbBoxFilterDontShowMatchSide.SelectedIndex = this.int_0;
		this.comboBoxFilterRemoveCharMatchSide.Items.Add("Left Side of Contact");
		this.comboBoxFilterRemoveCharMatchSide.Items.Add("Right Side of Contact");
		this.comboBoxFilterRemoveCharMatchSide.Items.Add("Any Side of Contact");
		this.comboBoxFilterRemoveCharMatchSide.SelectedIndex = this.int_1;
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		this.bool_0 = this.chkEmail.Checked;
		this.bool_1 = this.chkPageTitle.Checked;
		this.bool_2 = this.chkWebsite.Checked;
		if (string.IsNullOrEmpty(this.txtEmailFilter.Text.Trim()) || (this.bool_0 || this.bool_1) || this.bool_2)
		{
			this.string_0 = this.txtEmailFilter.Text;
			this.int_0 = this.cmbBoxFilterDontShowMatchSide.SelectedIndex;
			this.int_1 = this.comboBoxFilterRemoveCharMatchSide.SelectedIndex;
			base.Close();
		}
		else
		{
			MessageBox.Show("Please select atleast one column to apply filters.");
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	public List<string> method_0()
	{
		List<string> list;
		if (this.txtEmailFilter == null || this.txtEmailFilter.Text.Length <= 0)
		{
			list = null;
		}
		else
		{
			string text = Regex.Replace(this.txtEmailFilter.Text.ToLower(), "\\t|\\n|\\r", "\n");
			string[] array = text.Split(new char[] { '\n' });
			IEnumerable<string> enumerable = array;
			Func<string, string> func;
			if ((func = PhoneFilters.Class148.func_0) == null)
			{
				func = (PhoneFilters.Class148.func_0 = new Func<string, string>(PhoneFilters.Class148.class148_0.method_0));
			}
			IEnumerable<string> enumerable2 = enumerable.Select(func);
			Func<string, bool> func2;
			if ((func2 = PhoneFilters.Class148.func_1) == null)
			{
				func2 = (PhoneFilters.Class148.func_1 = new Func<string, bool>(PhoneFilters.Class148.class148_0.method_1));
			}
			list = enumerable2.Where(func2).ToList<string>();
		}
		return list;
	}

	public List<string> method_1()
	{
		List<string> list;
		if (this.txtBoxFilterChars == null || this.txtBoxFilterChars.Text.Length <= 0)
		{
			list = null;
		}
		else
		{
			string text = Regex.Replace(this.txtBoxFilterChars.Text.ToLower(), "\\t|\\n|\\r", "\r");
			string[] array = text.Split(new char[] { '\r' });
			IEnumerable<string> enumerable = array;
			Func<string, string> func;
			if ((func = PhoneFilters.Class148.func_2) == null)
			{
				func = (PhoneFilters.Class148.func_2 = new Func<string, string>(PhoneFilters.Class148.class148_0.method_2));
			}
			IEnumerable<string> enumerable2 = enumerable.Select(func);
			Func<string, bool> func2;
			if ((func2 = PhoneFilters.Class148.func_3) == null)
			{
				func2 = (PhoneFilters.Class148.func_3 = new Func<string, bool>(PhoneFilters.Class148.class148_0.method_3));
			}
			list = enumerable2.Where(func2).ToList<string>();
		}
		return list;
	}

	private string string_0;

	public int int_0 = 2;

	public int int_1 = 2;

	public bool bool_0 = false;

	public bool bool_1 = false;

	public bool bool_2 = false;

	[CompilerGenerated]
	[Serializable]
	private sealed class Class148
	{
		internal string method_0(string em)
		{
			return em.Trim();
		}

		internal bool method_1(string str)
		{
			return str.Length > 0;
		}

		internal string method_2(string em)
		{
			return em;
		}

		internal bool method_3(string str)
		{
			return str.Length > 0;
		}

		public static readonly PhoneFilters.Class148 class148_0 = new PhoneFilters.Class148();

		public static Func<string, string> func_0;

		public static Func<string, bool> func_1;

		public static Func<string, string> func_2;

		public static Func<string, bool> func_3;
	}
}
