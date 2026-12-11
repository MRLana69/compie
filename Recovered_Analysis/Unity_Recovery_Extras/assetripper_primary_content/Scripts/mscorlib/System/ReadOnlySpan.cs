using System.Runtime.CompilerServices;

namespace System;

[Obsolete]
public readonly ref struct ReadOnlySpan<T>
{
	private readonly Pinnable<T> _pinnable = null;

	private readonly IntPtr _byteOffset = (IntPtr)0;

	private readonly int _length = 0;

	public int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T get_Item(int index)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlySpan(T[] array)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe ReadOnlySpan(void* pointer, int length)
	{
	}

	[Obsolete]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Obsolete]
	public override int GetHashCode()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T DangerousGetPinnableReference()
	{
		throw null;
	}
}
