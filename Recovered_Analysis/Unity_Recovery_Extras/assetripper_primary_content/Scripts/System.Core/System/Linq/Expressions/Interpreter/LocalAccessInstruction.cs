namespace System.Linq.Expressions.Interpreter;

internal abstract class LocalAccessInstruction : Instruction
{
	internal readonly int _index;

	protected LocalAccessInstruction(int index)
	{
	}
}
