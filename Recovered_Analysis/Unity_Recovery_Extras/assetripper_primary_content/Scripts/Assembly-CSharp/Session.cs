using System;
using System.Collections.Generic;

public static class Session
{
	public interface ISessionData
	{
	}

	private static readonly Dictionary<Type, ISessionData> _sessionItems;

	public static T GetSessionData<T>() where T : ISessionData, new()
	{
		return default;
	}
}
