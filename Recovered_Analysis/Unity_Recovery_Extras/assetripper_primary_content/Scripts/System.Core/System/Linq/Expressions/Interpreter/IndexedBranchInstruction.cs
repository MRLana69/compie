namespace System.Linq.Expressions.Interpreter;

internal abstract class IndexedBranchInstruction : Instruction
{
	internal readonly int _labelIndex;

	public IndexedBranchInstruction(int labelIndex)
	{
	}

	public RuntimeLabel GetLabel(InterpretedFrame frame)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
