namespace System.Diagnostics;

public sealed class DebuggableAttribute : Attribute
{
	[Flags]
	public enum DebuggingModes
	{
		None = 0,
		Default = 1,
		DisableOptimizations = 0x100,
		IgnoreSymbolStoreSequencePoints = 2,
		EnableEditAndContinue = 4
	}

	private DebuggingModes m_debuggingModes;

	public DebuggableAttribute(DebuggingModes modes)
	{
	}
}
