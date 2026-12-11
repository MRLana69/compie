namespace System.Linq.Expressions.Interpreter;

internal abstract class Instruction
{
	public virtual int ConsumedStack => 0;

	public virtual int ProducedStack => 0;

	public virtual int ConsumedContinuations => 0;

	public virtual int ProducedContinuations => 0;

	public abstract string InstructionName { get; }

	public abstract int Run(InterpretedFrame frame);

	public override string ToString()
	{
		return null;
	}

	protected static void NullCheck(object o)
	{
	}
}
