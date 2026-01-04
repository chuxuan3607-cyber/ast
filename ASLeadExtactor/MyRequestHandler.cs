using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using CefSharp;

namespace ASLeadExtactor
{
	internal class MyRequestHandler : IRequestHandler
	{
		public MyRequestHandler(DetailBrowser detailBrowser)
		{
			this.detailBrowser = detailBrowser;
		}

		public IResourceRequestHandler GetResourceRequestHandler(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, bool isNavigation, bool isDownload, string requestInitiator, ref bool disableDefaultHandling)
		{
			try
			{
				return new GClass6(this.detailBrowser, this.detailBrowser.method_66() && MyRequestHandler.list_0.Any((string w) => request.Url.ToLower().Contains(w.ToLower())));
			}
			catch
			{
			}
			return null;
		}

		bool IRequestHandler.OnBeforeBrowse(IWebBrowser iwebBrowser_0, IBrowser ibrowser_0, IFrame iframe_0, IRequest irequest_0, bool bool_0, bool bool_1)
		{
			return false;
		}

		public void OnDocumentAvailableInMainFrame(IWebBrowser chromiumWebBrowser, IBrowser browser)
		{
		}

		public bool OnOpenUrlFromTab(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, string targetUrl, WindowOpenDisposition targetDisposition, bool userGesture)
		{
			return false;
		}

		public bool GetAuthCredentials(IWebBrowser chromiumWebBrowser, IBrowser browser, string originUrl, bool isProxy, string host, int port, string realm, string scheme, IAuthCallback callback)
		{
			bool flag;
			if (!isProxy)
			{
				flag = false;
			}
			else
			{
				callback.Continue(this.detailBrowser.method_27(), this.detailBrowser.method_28());
				flag = true;
			}
			return flag;
		}

		public bool OnCertificateError(IWebBrowser chromiumWebBrowser, IBrowser browser, CefErrorCode errorCode, string requestUrl, ISslInfo sslInfo, IRequestCallback callback)
		{
			try
			{
				callback.Dispose();
			}
			catch
			{
			}
			return false;
		}

		public bool OnSelectClientCertificate(IWebBrowser chromiumWebBrowser, IBrowser browser, bool isProxy, string host, int port, X509Certificate2Collection certificates, ISelectClientCertificateCallback callback)
		{
			try
			{
				callback.Dispose();
			}
			catch
			{
			}
			return false;
		}

		public void OnRenderViewReady(IWebBrowser chromiumWebBrowser, IBrowser browser)
		{
		}

		public void OnRenderProcessTerminated(IWebBrowser chromiumWebBrowser, IBrowser browser, CefTerminationStatus status)
		{
		}

		public CefReturnValue OnBeforeResourceLoad(IWebBrowser browserControl, IBrowser browser, IFrame frame, IRequest request, IRequestCallback callback)
		{
			return 1;
		}

		public void OnPluginCrashed(IWebBrowser browserControl, IBrowser browser, string pluginPath)
		{
		}

		public bool OnQuotaRequest(IWebBrowser browserControl, IBrowser browser, string originUrl, long newSize, IRequestCallback callback)
		{
			return false;
		}

		public void OnResourceRedirect(IWebBrowser browserControl, IBrowser browser, IFrame frame, IRequest request, IResponse response, ref string newUrl)
		{
		}

		public bool CanGetCookies(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request)
		{
			return true;
		}

		public bool CanSetCookie(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, Cookie cookie)
		{
			return true;
		}

		public void OnRenderProcessTerminated(IWebBrowser chromiumWebBrowser, IBrowser browser, CefTerminationStatus status, int errorCode, string errorMessage)
		{
		}

		private static List<string> list_0 = new List<string>
		{
			".jpg", ".png", ".gif", ".webp", ".tiff", ".psd", ".raw", ".bmp", ".heif", ".indd",
			".jpeg", ".svg", ".ai", ".eps", ".ico"
		};

		private DetailBrowser detailBrowser = null;

		[CompilerGenerated]
		private sealed class Class99
		{
			internal bool <GetResourceRequestHandler>b__0(string w)
			{
				return this.request.Url.ToLower().Contains(w.ToLower());
			}

			public IRequest request;
		}
	}
}
