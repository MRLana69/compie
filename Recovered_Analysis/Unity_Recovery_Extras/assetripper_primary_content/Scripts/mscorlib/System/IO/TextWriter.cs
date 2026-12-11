using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public abstract class TextWriter : MarshalByRefObject, IDisposable
{
	[Serializable]
	private sealed class NullTextWriter : TextWriter
	{
		public override Encoding Encoding => null;

		internal NullTextWriter()
		{
		}

		public override void Write(char[] buffer, int index, int count)
		{
		}

		public override void Write(string value)
		{
		}

		public override void WriteLine()
		{
		}

		public override void WriteLine(string value)
		{
		}
	}

	[Serializable]
	internal sealed class SyncTextWriter : TextWriter, IDisposable
	{
		private TextWriter _out;

		public override Encoding Encoding => null;

		public override IFormatProvider FormatProvider => null;

		public override string NewLine
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return null;
			}
		}

		internal SyncTextWriter(TextWriter t)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Close()
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		protected override void Dispose(bool disposing)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Flush()
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Write(char value)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Write(char[] buffer)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Write(string value)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine()
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine(char value)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine(char[] buffer, int index, int count)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine(string value)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine(string format, object arg0)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void WriteLine(string format, object arg0, object arg1)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override Task WriteAsync(string value)
		{
			return null;
		}
	}

	public static readonly TextWriter Null;

	[NonSerialized]
	private static Action<object> _WriteCharDelegate;

	[NonSerialized]
	private static Action<object> _WriteStringDelegate;

	[NonSerialized]
	private static Action<object> _WriteCharArrayRangeDelegate;

	[NonSerialized]
	private static Action<object> _WriteLineCharDelegate;

	[NonSerialized]
	private static Action<object> _WriteLineStringDelegate;

	[NonSerialized]
	private static Action<object> _WriteLineCharArrayRangeDelegate;

	[NonSerialized]
	private static Action<object> _FlushDelegate;

	protected char[] CoreNewLine;

	private IFormatProvider InternalFormatProvider;

	private static string InitialNewLine => null;

	public virtual IFormatProvider FormatProvider => null;

	public abstract Encoding Encoding { get; }

	public virtual string NewLine => null;

	protected TextWriter()
	{
	}

	protected TextWriter(IFormatProvider formatProvider)
	{
	}

	public virtual void Close()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}

	public virtual void Flush()
	{
	}

	public static TextWriter Synchronized(TextWriter writer)
	{
		return null;
	}

	public virtual void Write(char value)
	{
	}

	public virtual void Write(char[] buffer)
	{
	}

	public virtual void Write(char[] buffer, int index, int count)
	{
	}

	public virtual void Write(string value)
	{
	}

	public virtual void WriteLine()
	{
	}

	public virtual void WriteLine(char value)
	{
	}

	public virtual void WriteLine(char[] buffer, int index, int count)
	{
	}

	public virtual void WriteLine(string value)
	{
	}

	public virtual void WriteLine(string format, object arg0)
	{
	}

	public virtual void WriteLine(string format, object arg0, object arg1)
	{
	}

	public virtual Task WriteAsync(string value)
	{
		return null;
	}
}
