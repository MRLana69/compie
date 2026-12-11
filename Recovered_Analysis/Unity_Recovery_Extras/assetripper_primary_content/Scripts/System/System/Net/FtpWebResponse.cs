using System.IO;

namespace System.Net;

public class FtpWebResponse : WebResponse
{
	private Stream stream;

	private Uri uri;

	private FtpStatusCode statusCode;

	private DateTime lastModified;

	private string bannerMessage;

	private string welcomeMessage;

	private string exitMessage;

	private string statusDescription;

	private string method;

	private bool disposed;

	private FtpWebRequest request;

	internal long contentLength;

	public override WebHeaderCollection Headers => null;

	public override Uri ResponseUri => null;

	internal DateTime LastModified
	{
		set
		{
		}
	}

	internal string BannerMessage
	{
		set
		{
		}
	}

	internal string WelcomeMessage
	{
		set
		{
		}
	}

	internal FtpStatusCode StatusCode
	{
		set
		{
		}
	}

	internal Stream Stream
	{
		set
		{
		}
	}

	internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, bool keepAlive)
	{
	}

	internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, FtpStatusCode statusCode, string statusDescription)
	{
	}

	internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, FtpStatus status)
	{
	}

	public override void Close()
	{
	}

	public override Stream GetResponseStream()
	{
		return null;
	}

	internal void UpdateStatus(FtpStatus status)
	{
	}

	private void CheckDisposed()
	{
	}

	internal bool IsFinal()
	{
		return false;
	}
}
