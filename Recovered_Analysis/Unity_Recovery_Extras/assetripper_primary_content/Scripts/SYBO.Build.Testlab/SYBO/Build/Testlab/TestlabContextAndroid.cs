using System.IO;
using System.Runtime.InteropServices;
using SYBO.Core.Logging;

namespace SYBO.Build.Testlab;

public class TestlabContextAndroid : ITestlabContext
{
	private class LibcStream : Stream
	{
		private readonly int _fd;

		public override bool CanRead => false;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length => 0L;

		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public LibcStream(int fd)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override void Flush()
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}
	}

	private static class LibcWrapper
	{
		[PreserveSig]
		public static extern int dup(int fd);

		[PreserveSig]
		public static extern int fsync(int fd);

		[PreserveSig]
		public static extern int write(int fd, byte[] buf, int count);
	}

	private readonly int _scenario;

	private readonly int _descriptor;

	public int Scenario => 0;

	public Stream Results => null;

	public static TestlabContextAndroid Create(Log log)
	{
		return null;
	}

	public TestlabContextAndroid(int scenario, int descriptor)
	{
	}

	public void Done()
	{
	}
}
