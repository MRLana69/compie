using System;

namespace Mono.Security.Protocol.Ntlm;

[Obsolete]
public class ChallengeResponse : IDisposable
{
	private static byte[] magic;

	private static byte[] nullEncMagic;

	private bool _disposed;

	private byte[] _challenge;

	private byte[] _lmpwd;

	private byte[] _ntpwd;

	public string Password
	{
		set
		{
		}
	}

	public byte[] Challenge
	{
		set
		{
		}
	}

	public byte[] LM => null;

	public byte[] NT => null;

	public ChallengeResponse()
	{
	}

	public ChallengeResponse(string password, byte[] challenge)
	{
	}

	~ChallengeResponse()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	private byte[] GetResponse(byte[] pwd)
	{
		return null;
	}

	private byte[] PrepareDESKey(byte[] key56bits, int position)
	{
		return null;
	}

	private byte[] PasswordToKey(string password, int position)
	{
		return null;
	}
}
