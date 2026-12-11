namespace System.Runtime.ConstrainedExecution;

public sealed class ReliabilityContractAttribute : Attribute
{
	private Consistency _consistency;

	private Cer _cer;

	public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
	{
	}
}
