namespace System;

internal static class SpanHelpers
{
	public static class PerTypeValues<T>
	{
		public static readonly bool IsReferenceOrContainsReferences;

		public static readonly T[] EmptyArray;

		public static readonly IntPtr ArrayAdjustment;

		private static IntPtr MeasureArrayAdjustment()
		{
			return (IntPtr)0;
		}
	}

	public static bool IsReferenceOrContainsReferences<T>()
	{
		return false;
	}

	private static bool IsReferenceOrContainsReferencesCore(Type type)
	{
		return false;
	}
}
