using System.Text;

namespace System.Net.Mail;

public class MailAddress
{
	private string address;

	private string displayName;

	private string host;

	private string user;

	private string to_string;

	public string Address => null;

	public string DisplayName => null;

	public MailAddress(string address)
	{
	}

	public MailAddress(string address, string displayName)
	{
	}

	[System.MonoTODO]
	public MailAddress(string address, string displayName, Encoding displayNameEncoding)
	{
	}

	private void ParseAddress(string address)
	{
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	private static FormatException CreateFormatException()
	{
		return null;
	}
}
