using System;

namespace Firebase;

public sealed class FirebaseException : Exception
{
	private int ErrorCode { set; }

	public FirebaseException(int errorCode, string message)
	{
	}
}
