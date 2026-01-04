using System;
using CefSharp;

public class GClass5 : IStringVisitor, IDisposable
{
	public GClass5(DetailBrowser ptr)
	{
		this.ptr = ptr;
	}

	public GClass5()
	{
	}

	public void Dispose()
	{
	}

	public void Visit(string str)
	{
		if (this.ptr != null && !string.IsNullOrEmpty(str))
		{
		}
	}

	private DetailBrowser ptr = null;
}
