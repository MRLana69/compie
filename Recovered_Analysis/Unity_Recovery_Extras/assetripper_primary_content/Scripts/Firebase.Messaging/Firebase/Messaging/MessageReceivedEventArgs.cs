using System;

namespace Firebase.Messaging;

public sealed class MessageReceivedEventArgs : EventArgs
{
	public FirebaseMessage Message { set; }

	public MessageReceivedEventArgs(FirebaseMessage msg)
	{
	}
}
