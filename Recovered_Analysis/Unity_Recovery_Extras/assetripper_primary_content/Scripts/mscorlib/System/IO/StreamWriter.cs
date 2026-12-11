using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public class StreamWriter : TextWriter
{
	public new static readonly StreamWriter Null;

	private Stream stream;

	private Encoding encoding;

	private Encoder encoder;

	private byte[] byteBuffer;

	private char[] charBuffer;

	private int charPos;

	private int charLen;

	private bool autoFlush;

	private bool haveWrittenPreamble;

	private bool closable;

	[NonSerialized]
	private Task _asyncWriteTask;

	private static Encoding _UTF8NoBOM;

	internal static Encoding UTF8NoBOM
	{
		[FriendAccessAllowed]
		get
		{
			return null;
		}
	}

	public virtual bool AutoFlush
	{
		set
		{
		}
	}

	public virtual Stream BaseStream => null;

	internal bool LeaveOpen => false;

	public override Encoding Encoding => null;

	private int CharPos_Prop
	{
		set
		{
		}
	}

	private bool HaveWrittenPreamble_Prop
	{
		set
		{
		}
	}

	private void CheckAsyncTaskInProgress()
	{
	}

	internal StreamWriter()
	{
	}

	public StreamWriter(Stream stream)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen)
	{
	}

	public StreamWriter(string path)
	{
	}

	public StreamWriter(string path, bool append)
	{
	}

	public StreamWriter(string path, bool append, Encoding encoding)
	{
	}

	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize)
	{
	}

	internal StreamWriter(string path, bool append, Encoding encoding, int bufferSize, bool checkHost)
	{
	}

	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen)
	{
	}

	private static Stream CreateFile(string path, bool append, bool checkHost)
	{
		return null;
	}

	public override void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	private void Flush(bool flushStream, bool flushEncoder)
	{
	}

	public override void Write(char value)
	{
	}

	public override void Write(char[] buffer)
	{
	}

	public override void Write(char[] buffer, int index, int count)
	{
	}

	public override void Write(string value)
	{
	}

	public override Task WriteAsync(string value)
	{
		return null;
	}

	private static Task WriteAsyncInternal(StreamWriter _this, string value, char[] charBuffer, int charPos, int charLen, char[] coreNewLine, bool autoFlush, bool appendNewLine)
	{
		return null;
	}

	private Task FlushAsyncInternal(bool flushStream, bool flushEncoder, char[] sCharBuffer, int sCharPos)
	{
		return null;
	}

	private static Task FlushAsyncInternal(StreamWriter _this, bool flushStream, bool flushEncoder, char[] charBuffer, int charPos, bool haveWrittenPreamble, Encoding encoding, Encoder encoder, byte[] byteBuffer, Stream stream)
	{
		return null;
	}
}
