namespace System.Net;

[Serializable]
internal sealed class EmptyWebProxy : IWebProxy
{
	[NonSerialized]
	private ICredentials m_credentials;

	public ICredentials Credentials => null;

	public Uri GetProxy(Uri uri)
	{
		return null;
	}

	public bool IsBypassed(Uri uri)
	{
		return false;
	}
}
