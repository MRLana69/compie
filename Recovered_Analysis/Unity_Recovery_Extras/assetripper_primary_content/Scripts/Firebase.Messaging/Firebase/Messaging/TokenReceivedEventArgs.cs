using System;

namespace Firebase.Messaging;

public sealed class TokenReceivedEventArgs : EventArgs
{
	public string Token { get; set; }

	public TokenReceivedEventArgs(string token)
	{
	}
}
