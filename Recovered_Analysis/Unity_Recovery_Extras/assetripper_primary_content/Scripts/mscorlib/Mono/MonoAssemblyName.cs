using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Mono;

internal struct MonoAssemblyName
{
	[StructLayout((LayoutKind)0, Size = 17)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct _003Cpublic_key_token_003Ee__FixedBuffer
	{
		public byte FixedElementField;
	}

	internal IntPtr name;

	internal IntPtr culture;

	internal IntPtr hash_value;

	internal IntPtr public_key;

	internal _003Cpublic_key_token_003Ee__FixedBuffer public_key_token;

	internal uint hash_alg;

	internal uint hash_len;

	internal uint flags;

	internal ushort major;

	internal ushort minor;

	internal ushort build;

	internal ushort revision;

	internal ushort arch;
}
