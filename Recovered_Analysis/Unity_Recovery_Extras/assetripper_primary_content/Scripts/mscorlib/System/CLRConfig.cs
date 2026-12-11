using System.Runtime.CompilerServices;

namespace System;

[FriendAccessAllowed]
internal class CLRConfig
{
	internal static bool CheckThrowUnobservedTaskExceptions()
	{
		return false;
	}
}
