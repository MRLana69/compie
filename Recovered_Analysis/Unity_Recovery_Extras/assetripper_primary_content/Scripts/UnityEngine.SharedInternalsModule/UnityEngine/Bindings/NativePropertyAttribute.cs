namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal class NativePropertyAttribute : NativeMethodAttribute
{
	public TargetType TargetType { set; }

	public NativePropertyAttribute()
	{
	}

	public NativePropertyAttribute(string name)
	{
	}

	public NativePropertyAttribute(string name, bool isFree, TargetType targetType)
	{
	}
}
