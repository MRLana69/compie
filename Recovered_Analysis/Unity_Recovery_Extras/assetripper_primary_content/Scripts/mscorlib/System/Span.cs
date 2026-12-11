using System.Runtime.CompilerServices;

namespace System;

[Obsolete]
public readonly ref struct Span<T>(T[] array)
{
	private readonly Pinnable<T> _pinnable = null;

	private readonly IntPtr _byteOffset = (IntPtr)0;

	private readonly int _length = 0;

	public int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T get_Item(int index)
	{
		throw null;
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

	public static implicit operator Span<T>(T[] array)
	{
		return default;
	}
}
