using System;
using System.Collections.Specialized;
using CefSharp;
using CefSharp.Handler;

public class GClass6 : ResourceRequestHandler
{
	public GClass6(DetailBrowser instanace, bool blockImageURL)
	{
		this.instanace = instanace;
		this.blockImageURL = blockImageURL;
	}

	protected override CefReturnValue OnBeforeResourceLoad(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IRequestCallback callback)
	{
		try
		{
			if (!this.blockImageURL)
			{
				try
				{
					NameValueCollection headers = request.Headers;
					headers["User-Agent"] = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36 Edg/140.0.0.0";
					if (string.IsNullOrEmpty(headers["Accept"]))
					{
						headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8";
					}
					headers["Accept-Language"] = "en-US,en;q=0.9";
					if (request.Url.Contains("www.google.") || request.Url.Contains("www.bing."))
					{
						headers["Upgrade-Insecure-Requests"] = "1";
					}
					headers["Sec-CH-UA"] = "\"Chromium\";v=\"140\", \"Microsoft Edge\";v=\"140\", \"Not;A=Brand\";v=\"99\"";
					headers["Sec-CH-UA-Mobile"] = "?0";
					headers["Sec-CH-UA-Platform"] = "\"Windows\"";
					headers["Sec-Fetch-Dest"] = "document";
					headers["Sec-Fetch-Mode"] = "navigate";
					headers["Sec-Fetch-Site"] = "none";
					headers["Sec-Fetch-User"] = "?1";
					request.Headers = headers;
				}
				catch
				{
				}
				return 1;
			}
			return 0;
		}
		catch
		{
		}
		return 1;
	}

	protected override bool OnProtocolExecution(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request)
	{
		return false;
	}

	protected override bool OnResourceResponse(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IResponse response)
	{
		if (this.instanace != null && (response.MimeType == "application/pdf" || response.MimeType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || response.MimeType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
		{
			this.instanace.method_16(true, true);
		}
		return false;
	}

	protected override IResponseFilter GetResourceResponseFilter(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IResponse response)
	{
		return null;
	}

	protected override void OnResourceLoadComplete(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IResponse response, UrlRequestStatus status, long receivedContentLength)
	{
	}

	protected override void Dispose()
	{
		base.Dispose();
	}

	private DetailBrowser instanace = null;

	private bool blockImageURL = false;
}
