namespace System.Reflection;

[Serializable]
internal class MonoAssembly : RuntimeAssembly
{
	public override Type GetType(string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public override Module GetModule(string name)
	{
		return null;
	}

	public override Module[] GetModules(bool getResourceModules)
	{
		return null;
	}
}
