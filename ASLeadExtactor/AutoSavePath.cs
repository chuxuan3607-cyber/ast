using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.CSharp.RuntimeBinder;

public partial class AutoSavePath : Form
{
	public AutoSavePath(int instanceCounter, bool bShowcontrols = true)
	{
		try
		{
			this.InitializeComponent();
			this.listViewAutosaveFolders.Columns.AddRange(new ColumnHeader[]
			{
				new ColumnHeader
				{
					Text = "Auto-save Directories List",
					Width = 550
				}
			});
			this.listViewAutosaveFolders.View = View.Details;
			this.listViewAutosaveFolders.GridLines = true;
			this.listViewAutosaveFolders.FullRowSelect = true;
			this.listViewAutosaveFolders.ListViewItemSorter = null;
			this.listViewAutosaveFolders.MultiSelect = false;
			this.txtNewFolderName.GotFocus += this.txtNewFolderName_GotFocus;
			this.txtNewFolderName.LostFocus += this.txtNewFolderName_LostFocus;
			this.txtNewFolderName.Text = "Write the new folder name for auto-save directory";
			this.txtNewFolderName.ForeColor = SystemColors.GrayText;
			this.txtNewFolderName.Font = new Font(this.Font, FontStyle.Italic);
			this.method_1(bShowcontrols);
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
			this.method_0(instanceCounter);
			this.chkNeverShowAgain.Checked = AutoSavePath.bool_0;
		}
		catch (Exception ex)
		{
			MessageBox.Show("C1:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static void smethod_0()
	{
		try
		{
			string text = WebLeadExtactor.smethod_22("AdvanceSettings", "NeverShowAutoSaveDlg", "False", 100, WebLeadExtactor.smethod_19("code.ini"));
			AutoSavePath.bool_0 = text.Contains("True");
			if (AutoSavePath.bool_0)
			{
				string text2 = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
				text2 = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text2.Substring(0, text2.IndexOf('.')) : text2);
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text2 + "\\DefaultAutoSave");
				AutoSavePath.string_0 = "DefaultAutoSave";
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C2:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void txtNewFolderName_GotFocus(object sender, EventArgs e)
	{
		try
		{
			if (sender.Equals(this.txtNewFolderName) && this.txtNewFolderName.Text == "Write the new folder name for auto-save directory")
			{
				this.txtNewFolderName.Text = "";
				this.txtNewFolderName.ForeColor = SystemColors.WindowText;
				this.txtNewFolderName.Font = new Font(this.Font, FontStyle.Regular);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C3:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public void txtNewFolderName_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (this.txtNewFolderName.Text == "")
			{
				this.txtNewFolderName.Text = "Write the new folder name for auto-save directory";
				this.txtNewFolderName.ForeColor = SystemColors.GrayText;
				this.txtNewFolderName.Font = new Font(this.Font, FontStyle.Italic);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C4:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static void smethod_1(int instanceCounter)
	{
		try
		{
			string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
			if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text))
			{
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text);
			}
			else
			{
				string[] directories = Directory.GetDirectories(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text, "*", SearchOption.TopDirectoryOnly);
				foreach (string text2 in directories)
				{
					if (!(text2.Substring(text2.LastIndexOf('\\') + 1) == "rsf") && instanceCounter == 1 && directories.Count<string>() == 1)
					{
						AutoSavePath.string_0 = text2.Substring(text2.LastIndexOf('\\') + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C5:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_0(int int_0)
	{
		try
		{
			string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
			if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text))
			{
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text);
			}
			else
			{
				string[] directories = Directory.GetDirectories(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text, "*", SearchOption.TopDirectoryOnly);
				foreach (string text2 in directories)
				{
					if (!(text2.Substring(text2.LastIndexOf('\\') + 1) == "rsf"))
					{
						ListViewItem listViewItem = this.listViewAutosaveFolders.Items.Add(text2.Substring(text2.LastIndexOf('\\') + 1));
						if (int_0 != 1 || directories.Count<string>() != 1)
						{
							if (AutoSavePath.string_0 == text2.Substring(text2.LastIndexOf('\\') + 1))
							{
								this.listViewAutosaveFolders.Items[listViewItem.Index].Selected = true;
							}
						}
						else
						{
							this.listViewAutosaveFolders.Items[listViewItem.Index].Selected = true;
							AutoSavePath.string_0 = text2.Substring(text2.LastIndexOf('\\') + 1);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C6:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static int smethod_2()
	{
		try
		{
			string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
			text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
			if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text))
			{
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\DefaultAutoSave");
				AutoSavePath.string_0 = "DefaultAutoSave";
				return 0;
			}
			string[] directories = Directory.GetDirectories(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text, "*", SearchOption.TopDirectoryOnly);
			if (directories.Length > 1)
			{
				return directories.Length;
			}
			if (directories.Length != 1)
			{
				if (directories.Length == 0)
				{
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\DefaultAutoSave");
					AutoSavePath.string_0 = "DefaultAutoSave";
					return directories.Length;
				}
			}
			else
			{
				foreach (string text2 in directories)
				{
					if (!(text2.Substring(text2.LastIndexOf('\\') + 1) == "rsf"))
					{
						AutoSavePath.string_0 = text2.Substring(text2.LastIndexOf('\\') + 1);
						return 1;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C7:" + ex.StackTrace + "  " + ex.Source);
		}
		return 0;
	}

	private void btnAddNewdirecory_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(this.txtNewFolderName.Text.Trim().ToLower() == "rsf"))
			{
				string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
				text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
				if (!(this.txtNewFolderName.Text.Trim() != "") || !(this.txtNewFolderName.Text.Trim() != "Write the new folder name for auto-save directory"))
				{
					MessageBox.Show("Please add auto-save directory name.");
					this.txtNewFolderName.Focus();
				}
				else
				{
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + this.txtNewFolderName.Text.Trim());
					ListViewItem listViewItem = this.listViewAutosaveFolders.FindItemWithText(this.txtNewFolderName.Text.Trim());
					if (listViewItem != null)
					{
						this.listViewAutosaveFolders.Items[listViewItem.Index].Selected = true;
					}
					else
					{
						ListViewItem listViewItem2 = this.listViewAutosaveFolders.Items.Add(this.txtNewFolderName.Text);
						this.listViewAutosaveFolders.Items[listViewItem2.Index].Selected = true;
					}
					AutoSavePath.string_0 = this.txtNewFolderName.Text;
					this.txtNewFolderName.Text = "";
					this.txtNewFolderName_LostFocus(null, null);
				}
			}
			else
			{
				MessageBox.Show("You can not keep \"rsf\" folder name.");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C8:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void method_1(bool bool_1)
	{
		try
		{
			Control control = this.btnDelAutoSaveDir;
			Control control2 = this.txtNewFolderName;
			this.btnAddNewdirecory.Visible = bool_1;
			control2.Visible = bool_1;
			control.Visible = bool_1;
		}
		catch (Exception ex)
		{
			MessageBox.Show("C9:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void txtNewFolderName_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C10:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(AutoSavePath.string_0 == ""))
			{
				string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
				text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
				if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + AutoSavePath.string_0.Trim()))
				{
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + AutoSavePath.string_0.Trim());
				}
				base.DialogResult = DialogResult.OK;
			}
			else
			{
				MessageBox.Show("Please select the auto-save directory from the list.");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C11:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
	}

	private void listViewAutosaveFolders_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.listViewAutosaveFolders.Items.Count > 0 && this.listViewAutosaveFolders.SelectedItems.Count > 0)
			{
				if (AutoSavePath.Class64.callSite_0 == null)
				{
					AutoSavePath.Class64.callSite_0 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(AutoSavePath)));
				}
				AutoSavePath.string_0 = AutoSavePath.Class64.callSite_0.Target(AutoSavePath.Class64.callSite_0, this.listViewAutosaveFolders.SelectedItems[0].Text);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C12:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void btnDelAutoSaveDir_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show("All the backup data will also be deleted in this directory. Are you sure to delete this direcory?", "Delete AutoSave Directory", MessageBoxButtons.YesNo) != DialogResult.No)
			{
				if (this.listViewAutosaveFolders.Items.Count > 0 && this.listViewAutosaveFolders.SelectedItems.Count > 0)
				{
					string text = ((!WebLeadExtactor.smethod_25()) ? AppDomain.CurrentDomain.FriendlyName : "ASPhoneExtactorAdv");
					text = "\\AST\\" + ((!WebLeadExtactor.smethod_25()) ? text.Substring(0, text.IndexOf('.')) : text);
					if (Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + this.listViewAutosaveFolders.SelectedItems[0].Text))
					{
						Directory.Delete(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + text + "\\" + this.listViewAutosaveFolders.SelectedItems[0].Text, true);
						if (AutoSavePath.string_0 == this.listViewAutosaveFolders.SelectedItems[0].Text)
						{
							AutoSavePath.string_0 = "";
						}
						this.listViewAutosaveFolders.Invoke(new MethodInvoker(delegate
						{
							foreach (object obj in this.listViewAutosaveFolders.SelectedItems)
							{
								ListViewItem listViewItem = (ListViewItem)obj;
								listViewItem.Remove();
							}
							this.listViewAutosaveFolders.Refresh();
						}));
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("C13:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	private void chkNeverShowAgain_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			AutoSavePath.bool_0 = this.chkNeverShowAgain.Checked;
			WebLeadExtactor.smethod_23("AdvanceSettings", "NeverShowAutoSaveDlg", (!this.chkNeverShowAgain.Checked) ? "False" : "True", WebLeadExtactor.smethod_19("code.ini"));
		}
		catch (Exception ex)
		{
			MessageBox.Show("C14:" + ex.StackTrace + "  " + ex.Source);
		}
	}

	public static string string_0 = "";

	public static bool bool_0 = false;

	[CompilerGenerated]
	private static class Class64
	{
		public static CallSite<Func<CallSite, object, string>> callSite_0;
	}
}
