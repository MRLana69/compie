using System.Runtime.InteropServices;

namespace System.IO;

internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
{
	private byte[] _array;

	private GCHandle _pinningHandle;

	internal PinnedBufferMemoryStream(byte[] array)
	{
	}

	~PinnedBufferMemoryStream()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
