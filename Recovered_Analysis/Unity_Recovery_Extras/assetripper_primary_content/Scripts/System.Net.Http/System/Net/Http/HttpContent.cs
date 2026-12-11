using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace System.Net.Http;

public abstract class HttpContent : IDisposable
{
	private sealed class FixedMemoryStream : MemoryStream
	{
		private readonly long maxSize;

		public FixedMemoryStream(long maxSize)
		{
		}

		private void CheckOverflow(int count)
		{
		}

		public override void WriteByte(byte value)
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}
	}

	private FixedMemoryStream buffer;

	private Stream stream;

	private bool disposed;

	private HttpContentHeaders headers;

	public HttpContentHeaders Headers => null;

	internal long? LoadedBufferLength => null;

	public Task CopyToAsync(Stream stream)
	{
		return null;
	}

	public Task CopyToAsync(Stream stream, TransportContext context)
	{
		return null;
	}

	protected virtual Task<Stream> CreateContentReadStreamAsync()
	{
		return null;
	}

	private static FixedMemoryStream CreateFixedMemoryStream(long maxBufferSize)
	{
		return null;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public Task LoadIntoBufferAsync()
	{
		return null;
	}

	public Task LoadIntoBufferAsync(long maxBufferSize)
	{
		return null;
	}

	public Task<Stream> ReadAsStreamAsync()
	{
		return null;
	}

	public Task<byte[]> ReadAsByteArrayAsync()
	{
		return null;
	}

	public Task<string> ReadAsStringAsync()
	{
		return null;
	}

	private static Encoding GetEncodingFromBuffer(byte[] buffer, int length, ref int preambleLength)
	{
		return null;
	}

	private static int StartsWith(byte[] array, int length, byte[] value)
	{
		return 0;
	}

	protected internal abstract Task SerializeToStreamAsync(Stream stream, TransportContext context);

	protected internal abstract bool TryComputeLength(out long length);
}
