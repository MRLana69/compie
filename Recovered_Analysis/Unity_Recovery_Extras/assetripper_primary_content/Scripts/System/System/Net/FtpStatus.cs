namespace System.Net;

internal class FtpStatus
{
	private readonly FtpStatusCode statusCode;

	private readonly string statusDescription;

	public FtpStatusCode StatusCode => FtpStatusCode.Undefined;

	public string StatusDescription => null;

	public FtpStatus(FtpStatusCode statusCode, string statusDescription)
	{
	}
}
