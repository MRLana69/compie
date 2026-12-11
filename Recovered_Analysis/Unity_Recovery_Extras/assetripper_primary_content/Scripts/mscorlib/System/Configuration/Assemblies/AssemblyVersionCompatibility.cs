namespace System.Configuration.Assemblies;

[Serializable]
public enum AssemblyVersionCompatibility
{
	SameMachine = 1,
	SameProcess = 2,
	SameDomain = 3
}
