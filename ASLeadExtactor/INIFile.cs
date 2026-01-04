using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ASLeadExtactor
{
	internal class INIFile
	{
		internal string FileName
		{
			get
			{
				return this.string_0;
			}
		}

		public INIFile(string FileName)
		{
			this.method_0(FileName, false, false);
		}

		public INIFile(string FileName, bool Lazy, bool AutoFlush)
		{
			this.method_0(FileName, Lazy, AutoFlush);
		}

		private void method_0(string string_1, bool bool_3, bool bool_4)
		{
			this.string_0 = string_1;
			this.bool_0 = bool_3;
			this.bool_1 = bool_4;
			if (!this.bool_0)
			{
				this.Refresh();
			}
		}

		private string method_1(string string_1)
		{
			string text;
			if (string_1.StartsWith("["))
			{
				if (string_1.EndsWith("]"))
				{
					if (string_1.Length >= 3)
					{
						text = string_1.Substring(1, string_1.Length - 2);
					}
					else
					{
						text = null;
					}
				}
				else
				{
					text = null;
				}
			}
			else
			{
				text = null;
			}
			return text;
		}

		private bool method_2(string string_1, ref string string_2, ref string string_3)
		{
			int num;
			bool flag;
			if ((num = string_1.IndexOf('=')) > 0)
			{
				int num2 = string_1.Length - num - 1;
				string_2 = string_1.Substring(0, num).Trim();
				if (string_2.Length > 0)
				{
					string_3 = ((num2 <= 0) ? "" : string_1.Substring(num + 1, num2).Trim());
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		internal void Refresh()
		{
			object obj = this.object_0;
			lock (obj)
			{
				StreamReader streamReader = null;
				try
				{
					this.dictionary_0.Clear();
					this.dictionary_1.Clear();
					try
					{
						streamReader = new StreamReader(this.string_0);
					}
					catch (FileNotFoundException)
					{
						return;
					}
					Dictionary<string, string> dictionary = null;
					string text = null;
					string text2 = null;
					string text3;
					while ((text3 = streamReader.ReadLine()) != null)
					{
						text3 = text3.Trim();
						string text4 = this.method_1(text3);
						if (text4 == null)
						{
							if (dictionary != null && this.method_2(text3, ref text, ref text2) && !dictionary.ContainsKey(text))
							{
								dictionary.Add(text, text2);
							}
						}
						else if (!this.dictionary_0.ContainsKey(text4))
						{
							dictionary = new Dictionary<string, string>();
							this.dictionary_0.Add(text4, dictionary);
						}
						else
						{
							dictionary = null;
						}
					}
				}
				finally
				{
					if (streamReader != null)
					{
						streamReader.Close();
					}
					streamReader = null;
				}
			}
		}

		internal void Flush()
		{
			object obj = this.object_0;
			lock (obj)
			{
				this.method_3();
			}
		}

		private void method_3()
		{
			if (this.bool_2)
			{
				this.bool_2 = false;
				bool flag = File.Exists(this.string_0);
				string text = Path.ChangeExtension(this.string_0, "$n$");
				StreamWriter streamWriter = null;
				streamWriter = new StreamWriter(text);
				try
				{
					Dictionary<string, string> dictionary = null;
					if (flag)
					{
						goto IL_0109;
					}
					IL_0043:
					using (Dictionary<string, Dictionary<string, string>>.Enumerator enumerator = this.dictionary_1.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, Dictionary<string, string>> keyValuePair = enumerator.Current;
							dictionary = keyValuePair.Value;
							if (dictionary.Count > 0)
							{
								streamWriter.WriteLine();
								streamWriter.Write('[');
								streamWriter.Write(keyValuePair.Key);
								streamWriter.WriteLine(']');
								foreach (KeyValuePair<string, string> keyValuePair2 in dictionary)
								{
									streamWriter.Write(keyValuePair2.Key);
									streamWriter.Write('=');
									streamWriter.WriteLine(keyValuePair2.Value);
								}
								dictionary.Clear();
							}
						}
						goto IL_0281;
					}
					IL_0109:
					StreamReader streamReader = null;
					try
					{
						streamReader = new StreamReader(this.string_0);
						string text2 = null;
						string text3 = null;
						bool flag2 = true;
						while (flag2)
						{
							string text4 = streamReader.ReadLine();
							bool flag3;
							string text5;
							if (!(flag2 = text4 != null))
							{
								flag3 = false;
								text5 = null;
							}
							else
							{
								flag3 = true;
								text4 = text4.Trim();
								text5 = this.method_1(text4);
							}
							if (text5 == null && flag2)
							{
								if (dictionary != null && this.method_2(text4, ref text2, ref text3) && dictionary.TryGetValue(text2, out text3))
								{
									flag3 = false;
									dictionary.Remove(text2);
									streamWriter.Write(text2);
									streamWriter.Write('=');
									streamWriter.WriteLine(text3);
								}
							}
							else
							{
								if (dictionary != null && dictionary.Count > 0)
								{
									foreach (string text6 in dictionary.Keys)
									{
										if (dictionary.TryGetValue(text6, out text3))
										{
											streamWriter.Write(text6);
											streamWriter.Write('=');
											streamWriter.WriteLine(text3);
										}
									}
									streamWriter.WriteLine();
									dictionary.Clear();
								}
								if (flag2 && !this.dictionary_1.TryGetValue(text5, out dictionary))
								{
									dictionary = null;
								}
							}
							if (flag3)
							{
								streamWriter.WriteLine(text4);
							}
						}
						streamReader.Close();
						streamReader = null;
						goto IL_0043;
					}
					finally
					{
						if (streamReader != null)
						{
							streamReader.Close();
						}
						streamReader = null;
					}
					IL_0281:
					this.dictionary_1.Clear();
					streamWriter.Close();
					streamWriter = null;
					File.Copy(text, this.string_0, true);
					File.Delete(text);
				}
				finally
				{
					if (streamWriter != null)
					{
						streamWriter.Close();
					}
					streamWriter = null;
				}
			}
		}

		internal string GetValue(string SectionName, string Key, string DefaultValue)
		{
			if (this.bool_0)
			{
				goto IL_0051;
			}
			IL_0008:
			object obj = this.object_0;
			lock (obj)
			{
				Dictionary<string, string> dictionary;
				if (!this.dictionary_0.TryGetValue(SectionName, out dictionary))
				{
					return DefaultValue;
				}
				string text;
				if (dictionary.TryGetValue(Key, out text))
				{
					return text;
				}
				return DefaultValue;
			}
			IL_0051:
			this.bool_0 = false;
			this.Refresh();
			goto IL_0008;
		}

		internal void SetValue(string SectionName, string Key, string Value)
		{
			if (this.bool_0)
			{
				goto IL_00C5;
			}
			IL_000B:
			object obj = this.object_0;
			lock (obj)
			{
				this.bool_2 = true;
				Dictionary<string, string> dictionary;
				if (!this.dictionary_0.TryGetValue(SectionName, out dictionary))
				{
					dictionary = new Dictionary<string, string>();
					this.dictionary_0.Add(SectionName, dictionary);
				}
				if (dictionary.ContainsKey(Key))
				{
					dictionary.Remove(Key);
				}
				dictionary.Add(Key, Value);
				if (!this.dictionary_1.TryGetValue(SectionName, out dictionary))
				{
					dictionary = new Dictionary<string, string>();
					this.dictionary_1.Add(SectionName, dictionary);
				}
				if (dictionary.ContainsKey(Key))
				{
					dictionary.Remove(Key);
				}
				dictionary.Add(Key, Value);
				if (this.bool_1)
				{
					this.method_3();
				}
				return;
			}
			IL_00C5:
			this.bool_0 = false;
			this.Refresh();
			goto IL_000B;
		}

		private string method_4(byte[] byte_0)
		{
			string text2;
			if (byte_0 != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (byte b in byte_0)
				{
					string text = Convert.ToString(b, 16);
					int length = text.Length;
					if (length <= 2)
					{
						if (length < 2)
						{
							stringBuilder.Append("0");
						}
						stringBuilder.Append(text);
					}
					else
					{
						stringBuilder.Append(text.Substring(length - 2, 2));
					}
				}
				text2 = stringBuilder.ToString();
			}
			else
			{
				text2 = null;
			}
			return text2;
		}

		private byte[] method_5(string string_1)
		{
			byte[] array2;
			if (string_1 != null)
			{
				int num = string_1.Length;
				if (num >= 2)
				{
					num /= 2;
					byte[] array = new byte[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = Convert.ToByte(string_1.Substring(i * 2, 2), 16);
					}
					array2 = array;
				}
				else
				{
					array2 = new byte[0];
				}
			}
			else
			{
				array2 = null;
			}
			return array2;
		}

		internal bool GetValue(string SectionName, string Key, bool DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, DefaultValue.ToString(CultureInfo.InvariantCulture));
			int num;
			bool flag;
			if (!int.TryParse(value, out num))
			{
				flag = DefaultValue;
			}
			else
			{
				flag = num != 0;
			}
			return flag;
		}

		internal int GetValue(string SectionName, string Key, int DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, DefaultValue.ToString(CultureInfo.InvariantCulture));
			int num;
			int num2;
			if (!int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
			{
				num2 = DefaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}

		internal long GetValue(string SectionName, string Key, long DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, DefaultValue.ToString(CultureInfo.InvariantCulture));
			long num;
			long num2;
			if (!long.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
			{
				num2 = DefaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}

		internal double GetValue(string SectionName, string Key, double DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, DefaultValue.ToString(CultureInfo.InvariantCulture));
			double num;
			double num2;
			if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
			{
				num2 = DefaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}

		internal byte[] GetValue(string SectionName, string Key, byte[] DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, this.method_4(DefaultValue));
			byte[] array;
			try
			{
				array = this.method_5(value);
			}
			catch (FormatException)
			{
				array = DefaultValue;
			}
			return array;
		}

		internal DateTime GetValue(string SectionName, string Key, DateTime DefaultValue)
		{
			string value = this.GetValue(SectionName, Key, DefaultValue.ToString(CultureInfo.InvariantCulture));
			DateTime dateTime;
			DateTime dateTime2;
			if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AssumeLocal, out dateTime))
			{
				dateTime2 = DefaultValue;
			}
			else
			{
				dateTime2 = dateTime;
			}
			return dateTime2;
		}

		internal void SetValue(string SectionName, string Key, bool Value)
		{
			this.SetValue(SectionName, Key, (!Value) ? "0" : "1");
		}

		internal void SetValue(string SectionName, string Key, int Value)
		{
			this.SetValue(SectionName, Key, Value.ToString(CultureInfo.InvariantCulture));
		}

		internal void SetValue(string SectionName, string Key, long Value)
		{
			this.SetValue(SectionName, Key, Value.ToString(CultureInfo.InvariantCulture));
		}

		internal void SetValue(string SectionName, string Key, double Value)
		{
			this.SetValue(SectionName, Key, Value.ToString(CultureInfo.InvariantCulture));
		}

		internal void SetValue(string SectionName, string Key, byte[] Value)
		{
			this.SetValue(SectionName, Key, this.method_4(Value));
		}

		internal void SetValue(string SectionName, string Key, DateTime Value)
		{
			this.SetValue(SectionName, Key, Value.ToString(CultureInfo.InvariantCulture));
		}

		private object object_0 = new object();

		private string string_0 = null;

		private bool bool_0 = false;

		private bool bool_1 = false;

		private Dictionary<string, Dictionary<string, string>> dictionary_0 = new Dictionary<string, Dictionary<string, string>>();

		private Dictionary<string, Dictionary<string, string>> dictionary_1 = new Dictionary<string, Dictionary<string, string>>();

		private bool bool_2 = false;
	}
}
