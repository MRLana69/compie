namespace System.Reflection;

internal struct MonoEventInfo
{
	public Type declaring_type;

	public Type reflected_type;

	public string name;

	public MethodInfo add_method;

	public MethodInfo remove_method;

	public MethodInfo raise_method;

	public EventAttributes attrs;

	public MethodInfo[] other_methods;

	private static void get_event_info(MonoEvent ev, out MonoEventInfo info)
	{
		info = default;
	}

	internal static MonoEventInfo GetEventInfo(MonoEvent ev)
	{
		return default;
	}
}
