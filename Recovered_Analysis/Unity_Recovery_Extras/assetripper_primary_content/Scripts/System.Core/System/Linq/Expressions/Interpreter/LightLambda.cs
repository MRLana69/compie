using System.Dynamic.Utils;
using System.Runtime.CompilerServices;

namespace System.Linq.Expressions.Interpreter;

internal class LightLambda
{
	private readonly IStrongBox[] _closure;

	private readonly Interpreter _interpreter;

	private static readonly CacheDict<Type, Func<LightLambda, Delegate>> _runCache;

	private readonly LightDelegateCreator _delegateCreator;

	internal void RunVoid0()
	{
	}

	internal LightLambda(LightDelegateCreator delegateCreator, IStrongBox[] closure)
	{
	}

	private static Func<LightLambda, Delegate> GetRunDelegateCtor(Type delegateType)
	{
		return null;
	}

	private static Func<LightLambda, Delegate> MakeRunDelegateCtor(Type delegateType)
	{
		return null;
	}

	private Delegate CreateCustomDelegate(Type delegateType)
	{
		return null;
	}

	internal Delegate MakeDelegate(Type delegateType)
	{
		return null;
	}

	private InterpretedFrame MakeFrame()
	{
		return null;
	}

	internal void RunVoidRef2<T0, T1>(ref T0 arg0, ref T1 arg1)
	{
	}

	public object Run(params object[] arguments)
	{
		return null;
	}

	public object RunVoid(params object[] arguments)
	{
		return null;
	}
}
