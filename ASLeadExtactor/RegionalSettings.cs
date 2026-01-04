using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

public partial class RegionalSettings : Form
{
	public RegionalSettings(WebLeadExtactor parent)
	{
		this.InitializeComponent();
		try
		{
			this.parent = parent;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 1 Message [{0}]", ex.Message);
		}
	}

	private void method_0()
	{
		try
		{
			this.groupBoxRegion.Left = (base.ClientSize.Width - this.groupBoxRegion.Width) / 2;
			this.lblCountry.Left = this.groupBoxRegion.Left + 3;
			this.lblCountry.Top = 20;
			int num = 20 + (this.lblCountry.Height + 5);
			this.cmbCountry.Left = this.groupBoxRegion.Left + 3;
			this.cmbCountry.Top = num;
			num += this.cmbCountry.Height + 10;
			this.lblState.Left = this.groupBoxRegion.Left + 3;
			this.lblState.Top = num;
			num += this.lblState.Height + 5;
			this.cmbState.Left = this.groupBoxRegion.Left + 3;
			this.cmbState.Top = num;
			num += this.cmbState.Height + 10;
			this.chkShowAdvanceQueryFilters.Left = this.groupBoxRegion.Left + 3;
			this.chkShowAdvanceQueryFilters.Top = num;
			this.labelSelectWarning.Left = this.groupBoxRegion.Left + 3;
			this.labelSelectWarning.Top = num;
			num += this.labelSelectWarning.Height + 5;
			this.labelSelectState.Left = this.groupBoxRegion.Left + 3;
			this.labelSelectState.Top = num;
			num += this.labelSelectState.Height + 5;
			this.checkedListBoxCities.Left = this.groupBoxRegion.Left + 3;
			this.checkedListBoxCities.Top = num;
			num += this.checkedListBoxCities.Height + 10;
			this.labelWriteArea.Left = this.groupBoxRegion.Left + 3;
			this.labelWriteArea.Top = num;
			num += this.labelWriteArea.Height + 5;
			this.txtRegion.Left = this.groupBoxRegion.Left + 3;
			this.txtRegion.Top = num;
			num += this.txtRegion.Height + 10;
			this.chkKeywordMustExist.Left = this.groupBoxRegion.Left + 3;
			this.chkKeywordMustExist.Top = num;
			num += this.chkKeywordMustExist.Height + 10;
			this.chkOnlyTopLevelDomainWebsites.Left = this.groupBoxRegion.Left + 3;
			this.chkOnlyTopLevelDomainWebsites.Top = num;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 2 Message [{0}]", ex.Message);
		}
	}

	private void method_1()
	{
		string text = "select * from tblCountry";
		try
		{
			this.cmbCountry.Items.Add(new KeyValuePair<string, int>("Target All Countries", 0));
			if ((this.sqliteConnection_0 == null || this.sqliteConnection_0.State != ConnectionState.Open) && !this.method_4())
			{
				Interlocked.Exchange(ref this.long_0, 2L);
				MessageBox.Show("Faild to connect to the database.");
			}
			else
			{
				using (SQLiteCommand sqliteCommand = new SQLiteCommand(text, this.sqliteConnection_0))
				{
					sqliteCommand.CommandType = CommandType.Text;
					using (SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader())
					{
						while (sqliteDataReader.Read())
						{
							try
							{
								this.cmbCountry.Items.Add(new KeyValuePair<string, int>(sqliteDataReader["name"].ToString(), Convert.ToInt32(sqliteDataReader["countryID"].ToString())));
							}
							catch (Exception ex)
							{
								MessageBox.Show("Country Read Error [{0}]", ex.Message);
							}
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Close();
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Dispose();
						}
					}
					if (sqliteCommand != null)
					{
						sqliteCommand.Dispose();
					}
				}
				this.cmbCountry.DisplayMember = "Key";
				this.cmbCountry.ValueMember = "Value";
				this.cmbCountry.SelectedIndex = 0;
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show("Exception 3 Message [{0}]", ex2.Message);
		}
	}

	private void method_2(int int_0)
	{
		string text = "select * from tblStates where countryID=" + int_0.ToString();
		try
		{
			this.cmbState.DataSource = null;
			Dictionary<string, int> dictionary = new Dictionary<string, int> { { "All States/provices", 0 } };
			if ((this.sqliteConnection_0 == null || this.sqliteConnection_0.State != ConnectionState.Open) && !this.method_4())
			{
				Interlocked.Exchange(ref this.long_0, 2L);
				MessageBox.Show("Faild to connect to the database.");
			}
			else
			{
				using (SQLiteCommand sqliteCommand = new SQLiteCommand(text, this.sqliteConnection_0))
				{
					sqliteCommand.CommandType = CommandType.Text;
					using (SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader())
					{
						while (sqliteDataReader.Read())
						{
							try
							{
								dictionary.Add(sqliteDataReader["name"].ToString(), Convert.ToInt32(sqliteDataReader["stateID"].ToString()));
							}
							catch (Exception ex)
							{
								MessageBox.Show("States/Provinces Read Error [{0}]", ex.Message);
							}
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Close();
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Dispose();
						}
					}
					if (sqliteCommand != null)
					{
						sqliteCommand.Dispose();
					}
				}
				this.cmbState.DataSource = new BindingSource(dictionary, null);
				this.cmbState.DisplayMember = "Key";
				this.cmbState.ValueMember = "Value";
				this.cmbState.SelectedIndex = 0;
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show("Exception 4 Message [{0}]", ex2.Message);
		}
	}

	private void method_3(int int_0)
	{
		string text = "select * from tblCities where stateID=" + int_0.ToString();
		try
		{
			this.checkedListBoxCities.Items.Clear();
			if ((this.sqliteConnection_0 == null || this.sqliteConnection_0.State != ConnectionState.Open) && !this.method_4())
			{
				Interlocked.Exchange(ref this.long_0, 2L);
				MessageBox.Show("Faild to connect to the database.");
			}
			else
			{
				using (SQLiteCommand sqliteCommand = new SQLiteCommand(text, this.sqliteConnection_0))
				{
					sqliteCommand.CommandType = CommandType.Text;
					using (SQLiteDataReader sqliteDataReader = sqliteCommand.ExecuteReader())
					{
						int num = 0;
						while (sqliteDataReader.Read())
						{
							try
							{
								this.checkedListBoxCities.Items.Insert(num++, sqliteDataReader["name"].ToString());
							}
							catch (Exception ex)
							{
								MessageBox.Show("Cities Read Error [{0}]", ex.Message);
							}
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Close();
						}
						if (sqliteDataReader != null)
						{
							sqliteDataReader.Dispose();
						}
					}
					if (sqliteCommand != null)
					{
						sqliteCommand.Dispose();
					}
				}
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show("Exception 5 Message [{0}]", ex2.Message);
		}
	}

	private bool method_4()
	{
		bool flag;
		try
		{
			if (this.sqliteConnection_0 == null || this.sqliteConnection_0.State != ConnectionState.Open)
			{
				this.sqliteConnection_0 = new SQLiteConnection("Data Source=" + WebLeadExtactor.smethod_19("GMap.adb") + ";Version=3;");
				this.sqliteConnection_0.Open();
				if (this.sqliteConnection_0 == null || this.sqliteConnection_0.State != ConnectionState.Open)
				{
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.StackTrace);
			MessageBox.Show(WebLeadExtactor.smethod_19("GMap.adb"));
			flag = false;
		}
		return flag;
	}

	private bool method_5()
	{
		bool flag;
		try
		{
			if (!this.method_4())
			{
				Interlocked.Exchange(ref this.long_0, 2L);
			}
			if (this.sqliteConnection_0 != null && this.sqliteConnection_0.State.HasFlag(ConnectionState.Open))
			{
				SQLiteCommand sqliteCommand = new SQLiteCommand("create table IF NOT EXISTS tblCountry (countryID INTEGER UNIQUE, name varchar(100), Short2Name varchar(10), Short3Name varchar(10))", this.sqliteConnection_0);
				if (sqliteCommand.ExecuteNonQuery() > -1)
				{
					sqliteCommand = new SQLiteCommand("CREATE INDEX IF NOT EXISTS countryID_index ON tblCountry(countryID);", this.sqliteConnection_0);
					sqliteCommand.ExecuteNonQuery();
				}
				if (sqliteCommand != null)
				{
					sqliteCommand.Dispose();
				}
				sqliteCommand = new SQLiteCommand("create table IF NOT EXISTS tblStates (stateID INTEGER UNIQUE, name varchar(100), stateCode varchar(10), lat varchar(20),lon varchar(20), countryID INTEGER)", this.sqliteConnection_0);
				if (sqliteCommand.ExecuteNonQuery() > -1)
				{
					sqliteCommand = new SQLiteCommand("CREATE INDEX IF NOT EXISTS stateID_index ON tblStates(stateID);", this.sqliteConnection_0);
					sqliteCommand.ExecuteNonQuery();
				}
				if (sqliteCommand != null)
				{
					sqliteCommand.Dispose();
				}
				sqliteCommand = new SQLiteCommand("create table IF NOT EXISTS tblCities (cityID INTEGER UNIQUE, name varchar(200), lat varchar(20),lon varchar(20), stateID INTEGER)", this.sqliteConnection_0);
				if (sqliteCommand.ExecuteNonQuery() > -1)
				{
					sqliteCommand = new SQLiteCommand("CREATE INDEX IF NOT EXISTS cityID_index ON tblCities(cityID);", this.sqliteConnection_0);
					sqliteCommand.ExecuteNonQuery();
				}
				if (sqliteCommand != null)
				{
					sqliteCommand.Dispose();
				}
				flag = true;
			}
			else
			{
				Interlocked.Exchange(ref this.long_0, 2L);
				MessageBox.Show("Unable to connect to the database");
				flag = false;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 6 [{0}]", ex.Message);
			flag = false;
		}
		return flag;
	}

	public static string smethod_0(string text)
	{
		return Regex.Replace(text, "[^a-zA-Z0-9 -]", "");
	}

	public bool method_6(string text)
	{
		foreach (char c in text)
		{
			if (!char.IsNumber(c))
			{
				return false;
			}
		}
		return true;
	}

	private void method_7(StringBuilder stringBuilder_0, string string_0)
	{
		try
		{
			StreamWriter streamWriter = new StreamWriter(File.Open(WebLeadExtactor.smethod_19(string_0), FileMode.Create));
			streamWriter.Write(stringBuilder_0);
			streamWriter.Write("\n");
			streamWriter.Dispose();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception6 Message [{0}]", ex.Message);
		}
	}

	private bool method_8()
	{
		try
		{
			if (this.sqliteConnection_0 != null)
			{
				goto IL_01C2;
			}
			bool flag = true;
			IL_000D:
			if (flag && !this.method_4())
			{
				Interlocked.Exchange(ref this.long_0, 2L);
				MessageBox.Show("DB connection Failed.");
				return false;
			}
			using (SQLiteTransaction sqliteTransaction = this.sqliteConnection_0.BeginTransaction())
			{
				using (SQLiteCommand sqliteCommand = this.sqliteConnection_0.CreateCommand())
				{
					if (File.Exists(WebLeadExtactor.smethod_19("country.txt")))
					{
						try
						{
							sqliteCommand.CommandText = File.ReadAllText(WebLeadExtactor.smethod_19("country.txt"));
							sqliteCommand.ExecuteNonQuery();
							File.Delete(WebLeadExtactor.smethod_19("country.txt"));
						}
						catch (Exception ex)
						{
							MessageBox.Show("Country.txt has error, please reinstall the software to recover the file:" + ex.Message);
						}
					}
					else
					{
						MessageBox.Show("Country.txt file not exists, please reinstall the software to recover the file.", "File not found", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					if (File.Exists(WebLeadExtactor.smethod_19("state.txt")))
					{
						try
						{
							sqliteCommand.CommandText = File.ReadAllText(WebLeadExtactor.smethod_19("state.txt"));
							sqliteCommand.ExecuteNonQuery();
							File.Delete(WebLeadExtactor.smethod_19("state.txt"));
						}
						catch (Exception ex2)
						{
							MessageBox.Show("states.txt has error, please reinstall the software to recover the file:" + ex2.Message);
						}
					}
					else
					{
						MessageBox.Show("state.txt file not exists, please reinstall the software to recover the file.", "File not found", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					if (File.Exists(WebLeadExtactor.smethod_19("city.txt")))
					{
						try
						{
							sqliteCommand.CommandText = File.ReadAllText(WebLeadExtactor.smethod_19("city.txt"));
							sqliteCommand.ExecuteNonQuery();
							File.Delete(WebLeadExtactor.smethod_19("city.txt"));
						}
						catch (Exception ex3)
						{
							MessageBox.Show("City.txt has error, please reinstall the software to recover the file:" + ex3.Message);
						}
					}
					else
					{
						MessageBox.Show("city.txt file not exists, please reinstall the software to recover the file.", "File not found", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					if (sqliteCommand != null)
					{
						sqliteCommand.Dispose();
					}
					if (sqliteTransaction != null)
					{
						sqliteTransaction.Commit();
					}
					if (sqliteTransaction != null)
					{
						sqliteTransaction.Dispose();
					}
					return true;
				}
			}
			IL_01C2:
			flag = this.sqliteConnection_0.State != ConnectionState.Open;
			goto IL_000D;
		}
		catch (Exception ex4)
		{
			MessageBox.Show("Insert 8 Error [{0}]", ex4.Message);
		}
		return true;
	}

	public bool method_9()
	{
		try
		{
			if (this.sqliteConnection_0 != null && this.sqliteConnection_0.State > ConnectionState.Closed)
			{
				SQLiteConnection sqliteConnection = this.sqliteConnection_0;
				if (sqliteConnection != null)
				{
					sqliteConnection.Close();
				}
			}
			SQLiteConnection sqliteConnection2 = this.sqliteConnection_0;
			if (sqliteConnection2 != null)
			{
				sqliteConnection2.Dispose();
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
			this.sqliteConnection_0 = null;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 9 Message [{0}]", ex.Message);
		}
		return true;
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		try
		{
			this.parent.method_133(this.cmbCountry.Text);
			base.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 10 Message [{0}]", ex.Message);
		}
	}

	private void method_10(object sender, EventArgs e)
	{
		try
		{
			this.bool_0 = false;
			base.Visible = false;
			this.method_9();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 11 Message [{0}]", ex.Message);
		}
	}

	public void method_11()
	{
		try
		{
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Error 12: " + ex.Message);
		}
	}

	public bool method_12()
	{
		return this.bool_0;
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		this.bool_0 = false;
		base.Close();
	}

	private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.cmbCountry.SelectedItem != null)
			{
				KeyValuePair<string, int> keyValuePair = (KeyValuePair<string, int>)this.cmbCountry.SelectedItem;
				if (keyValuePair.Value != 0)
				{
					this.method_2(keyValuePair.Value);
				}
				else if (this.cmbState.Items.Count > 0)
				{
					this.cmbState.DataSource = null;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 14 Message [{0}]", ex.Message);
		}
	}

	private void cmbState_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (this.cmbState.SelectedItem != null)
			{
				KeyValuePair<string, int> keyValuePair = (KeyValuePair<string, int>)this.cmbState.SelectedItem;
				if (keyValuePair.Value != 0)
				{
					this.method_3(keyValuePair.Value);
				}
				else
				{
					this.checkedListBoxCities.Items.Clear();
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception Message 13 [{0}]", ex.Message);
		}
	}

	public string method_13()
	{
		try
		{
			KeyValuePair<string, int> keyValuePair = new KeyValuePair<string, int>("", 0);
			if (this.cmbCountry.Items.Count > 0)
			{
				keyValuePair = (KeyValuePair<string, int>)this.cmbCountry.SelectedItem;
				return (keyValuePair.Value == 0) ? "" : ((!this.chkKeywordMustExist.Checked) ? keyValuePair.Key.Trim() : ("\"" + keyValuePair.Key.Trim() + "\""));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception Message 16 [{0}]", ex.Message);
		}
		return "";
	}

	public string method_14()
	{
		try
		{
			KeyValuePair<string, int> keyValuePair = new KeyValuePair<string, int>("", 0);
			if (this.cmbState.Items.Count > 0)
			{
				keyValuePair = (KeyValuePair<string, int>)this.cmbState.SelectedItem;
				return (keyValuePair.Value == 0) ? "" : ((!this.chkKeywordMustExist.Checked) ? keyValuePair.Key.Trim() : ("\"" + keyValuePair.Key.Trim() + "\""));
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 17 Message [{0}]", ex.Message);
		}
		return "";
	}

	public List<string> method_15()
	{
		try
		{
			if (this.checkedListBoxCities.CheckedItems.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (object obj in this.checkedListBoxCities.CheckedItems)
				{
					if (!string.IsNullOrEmpty(obj.ToString()))
					{
						list.Add((!this.chkKeywordMustExist.Checked) ? obj.ToString().Trim() : ("\"" + obj.ToString().Trim() + "\""));
					}
				}
				return list;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 18 Message [{0}]", ex.Message);
		}
		return null;
	}

	public string method_16()
	{
		string text;
		try
		{
			text = ((!(this.txtRegion.Text.Trim() != "")) ? "" : ((!this.chkKeywordMustExist.Checked) ? this.txtRegion.Text.Trim() : ("\"" + this.txtRegion.Text.Trim() + "\"")));
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 19 Message [{0}]", ex.Message);
			text = "";
		}
		return text;
	}

	public bool method_17()
	{
		return this.chkOnlyTopLevelDomainWebsites.Checked;
	}

	public bool method_18()
	{
		return this.chkKeywordMustExist.Checked;
	}

	private void method_19(object sender, EventArgs e)
	{
		this.groupBoxRegion.Width = base.Width - 20;
	}

	private void method_20(object sender, ItemCheckEventArgs e)
	{
		try
		{
			int count = this.checkedListBoxCities.CheckedItems.Count;
			if (e.NewValue == CheckState.Checked && count >= 3)
			{
				MessageBox.Show(this, "You can only select up to 3 items. " + Environment.NewLine + Environment.NewLine + "Google shows Captcha very soon if same keyword query goes again and again with different city names.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				e.NewValue = CheckState.Unchecked;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Exception 20 Message [{0}]", ex.Message);
		}
	}

	private void RegionalSettings_Load(object sender, EventArgs e)
	{
		try
		{
			if (this.cmbCountry.Items.Count <= 2)
			{
				if (File.Exists(WebLeadExtactor.smethod_19("GMap.adb")))
				{
					this.method_4();
				}
				else
				{
					SQLiteConnection.CreateFile(WebLeadExtactor.smethod_19("GMap.adb"));
					this.method_5();
					this.method_8();
				}
				this.method_1();
			}
		}
		catch
		{
		}
	}

	private bool bool_0 = false;

	private SQLiteConnection sqliteConnection_0 = null;

	private long long_0 = 0L;

	private WebLeadExtactor parent;
}
