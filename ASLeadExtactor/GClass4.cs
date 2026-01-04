using System;
using System.IO;
using CefSharp;

public class GClass4 : IResponseFilter, IDisposable
{
	bool IResponseFilter.InitFilter()
	{
		this.memoryStream_0 = new MemoryStream();
		return true;
	}

	FilterStatus IResponseFilter.Filter(Stream stream_0, out long long_0, Stream stream_1, out long long_1)
	{
		FilterStatus filterStatus;
		if (stream_0 != null)
		{
			long_1 = Math.Min(stream_0.Length, stream_1.Length);
			long_0 = long_1;
			byte[] array = new byte[long_1];
			stream_0.Read(array, 0, (int)long_1);
			stream_1.Write(array, 0, (int)long_1);
			this.memoryStream_0.Write(array, 0, (int)long_1);
			if (long_1 >= stream_0.Length)
			{
				filterStatus = 1;
			}
			else
			{
				filterStatus = 0;
			}
		}
		else
		{
			long_0 = 0L;
			long_1 = 0L;
			filterStatus = 1;
		}
		return filterStatus;
	}

	void IDisposable.Dispose()
	{
		this.memoryStream_0.Dispose();
		this.memoryStream_0 = null;
	}

	public byte[] Data
	{
		get
		{
			return this.memoryStream_0.ToArray();
		}
	}

	private MemoryStream memoryStream_0;
}
