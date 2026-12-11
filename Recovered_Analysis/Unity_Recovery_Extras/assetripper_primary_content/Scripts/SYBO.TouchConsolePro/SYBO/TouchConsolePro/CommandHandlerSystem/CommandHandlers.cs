using System;
using System.Reflection;

namespace SYBO.TouchConsolePro.CommandHandlerSystem;

public static class CommandHandlers
{
	public static void RegisterCommandHandlers(Type type)
	{
	}

	public static void RegisterCommandHandlers(object obj)
	{
	}

	public static void RegisterCommandHandler(MethodInfo methodInfo, object obj, string commandName = null, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler(PropertyInfo propertyInfo, object obj, string commandName = null, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler(MethodInfo getMethodInfo, MethodInfo setMethodInfo, object obj, string commandName, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler(MethodInfo methodInfo, string commandName = null, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler(PropertyInfo propertyInfo, string commandName = null, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler(MethodInfo getMethodInfo, MethodInfo setMethodInfo, string commandName, string description = null, bool strongReference = false)
	{
	}

	public static void RegisterCommandHandler<T>(Func<T> getDelegate, Action<T> setDelegate, string commandName, string description = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler(Action action, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler(Delegate del, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1>(Action<T1> action, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2>(Action<T1, T2> action, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2, T3>(Action<T1, T2, T3> action, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action, string commandName = null, string description = null, Type[] types = null, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler(Delegate del, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler(Action action, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1>(Action<T1> action, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2>(Action<T1, T2> action, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2, T3>(Action<T1, T2, T3> action, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}

	public static void RegisterCommandHandler<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action, string commandName, string description, ParamInfo[] paramInfos, bool strongReference = true)
	{
	}
}
