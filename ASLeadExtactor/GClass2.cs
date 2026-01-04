using System;
using System.Windows.Forms;

public static class GClass2
{
	public static void smethod_0(this Control control, Action action)
	{
		if (!control.InvokeRequired)
		{
			action();
		}
		else
		{
			control.BeginInvoke(action);
		}
	}
}
