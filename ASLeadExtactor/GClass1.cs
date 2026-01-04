using System;
using System.Collections;
using System.Text;
using Microsoft.Win32;

public class GClass1
{
	public string method_0()
	{
		try
		{
			RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, (!Environment.Is64BitOperatingSystem) ? RegistryView.Registry32 : RegistryView.Registry64);
			RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			object obj = ((registryKey2 == null) ? null : registryKey2.GetValue("DigitalProductId"));
			byte[] array;
			if (obj != null)
			{
				array = (byte[])obj;
			}
			else
			{
				array = Encoding.ASCII.GetBytes("HardwareIdNotFound");
			}
			RegistryKey registryKey3 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			object obj2 = ((registryKey3 == null) ? null : registryKey3.GetValue("InstallDate"));
			if (obj2 == null)
			{
				obj2 = 5656;
			}
			RegistryKey registryKey4 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			object obj3 = ((registryKey4 == null) ? null : registryKey4.GetValue("InstallTime"));
			if (obj3 == null)
			{
				obj3 = 6754;
			}
			registryKey.Close();
			bool flag = (Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor >= 2) || Environment.OSVersion.Version.Major > 6;
			return obj3.ToString() + ((obj2 == null) ? null : obj2.ToString()) + this.method_1(array, (!flag) ? GEnum0.UpToWindows7 : GEnum0.Windows8AndUp);
		}
		catch
		{
		}
		return "";
	}

	public string method_1(byte[] digitalProductId, GEnum0 digitalProductIdVersion)
	{
		try
		{
			return (digitalProductIdVersion == GEnum0.Windows8AndUp) ? this.method_2(digitalProductId) : GClass1.smethod_0(digitalProductId);
		}
		catch
		{
		}
		return "";
	}

	private static string smethod_0(byte[] byte_0)
	{
		try
		{
			char[] array = new char[]
			{
				'B', 'C', 'D', 'F', 'G', 'H', 'J', 'K', 'M', 'P',
				'Q', 'R', 'T', 'V', 'W', 'X', 'Y', '2', '3', '4',
				'6', '7', '8', '9'
			};
			char[] array2 = new char[29];
			ArrayList arrayList = new ArrayList();
			for (int i = 52; i <= 67; i++)
			{
				arrayList.Add(byte_0[i]);
			}
			for (int num = 28; num >= 0; num--)
			{
				if ((num + 1) % 6 != 0)
				{
					int num2 = 0;
					for (int j = 14; j >= 0; j--)
					{
						int num3 = (num2 << 8) | (int)((byte)arrayList[j]);
						arrayList[j] = (byte)(num3 / 24);
						num2 = num3 % 24;
						array2[num] = array[num2];
					}
				}
			}
			return new string(array2);
		}
		catch
		{
		}
		return "";
	}

	private string method_2(byte[] byte_0)
	{
		try
		{
			string text = string.Empty;
			byte_0[66] = (byte_0[66] & 247) | 0;
			int num = 0;
			for (int num2 = 24; num2 >= 0; num2--)
			{
				int num3 = 0;
				for (int i = 14; i >= 0; i--)
				{
					num3 *= 256;
					num3 = (int)byte_0[i + 52] + num3;
					byte_0[i + 52] = (byte)(num3 / 24);
					num3 %= 24;
					num = num3;
				}
				text = "BCDFGHJKMPQRTVWXY2346789"[num3].ToString() + text;
			}
			string text2 = text.Substring(1, num);
			string text3 = text.Substring(num + 1, text.Length - (num + 1));
			text = text2 + "N" + text3;
			for (int j = 5; j < text.Length; j += 6)
			{
			}
			return text;
		}
		catch
		{
		}
		return "";
	}
}
