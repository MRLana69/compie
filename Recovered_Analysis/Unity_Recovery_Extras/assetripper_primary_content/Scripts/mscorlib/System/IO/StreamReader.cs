using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public class StreamReader : TextReader
{
	private class NullStreamReader : StreamReader
	{
		public override Stream BaseStream => null;

		public override Encoding CurrentEncoding => null;

		internal NullStreamReader()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override int Peek()
		{
			return 0;
		}

		public override int Read()
		{
			return 0;
		}

		public override int Read(char[] buffer, int index, int count)
		{
			return 0;
		}

		public override string ReadLine()
		{
			return null;
		}

		public override string ReadToEnd()
		{
			return null;
		}

		internal override int ReadBuffer()
		{
			return 0;
		}
	}

	public new static readonly StreamReader Null;

	private Stream stream;

	private Encoding encoding;

	private Decoder decoder;

	private byte[] byteBuffer;

	private char[] charBuffer;

	private byte[] _preamble;

	private int charPos;

	private int charLen;

	private int byteLen;

	private int bytePos;

	private int _maxCharsPerBuffer;

	private bool _detectEncoding;

	private bool _checkPreamble;

	private bool _isBlocked;

	private bool _closable;

	[NonSerialized]
	private Task _asyncReadTask;

	internal static int DefaultBufferSize => 0;

	public virtual Encoding CurrentEncoding => null;

	public virtual Stream BaseStream => null;

	internal bool LeaveOpen => false;

	public bool EndOfStream => false;

	private int CharLen_Prop
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int CharPos_Prop
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int ByteLen_Prop
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int BytePos_Prop
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private bool CheckPreamble_Prop => false;

	private Decoder Decoder_Prop => null;

	private bool DetectEncoding_Prop => false;

	private char[] CharBuffer_Prop => null;

	private byte[] ByteBuffer_Prop => null;

	private bool IsBlocked_Prop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private Stream Stream_Prop => null;

	private int MaxCharsPerBuffer_Prop => 0;

	private void CheckAsyncTaskInProgress()
	{
	}

	internal StreamReader()
	{
	}

	public StreamReader(Stream stream)
	{
	}

	public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(Stream stream, Encoding encoding)
	{
	}

	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
	{
	}

	public StreamReader(string path)
	{
	}

	public StreamReader(string path, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(string path, Encoding encoding)
	{
	}

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
	{
	}

	internal StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool checkHost)
	{
	}

	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
	{
	}

	internal void Init(Stream stream)
	{
	}

	public override void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override int Peek()
	{
		return 0;
	}

	internal bool DataAvailable()
	{
		return false;
	}

	public override int Read()
	{
		return 0;
	}

	public override int Read([In][Out] char[] buffer, int index, int count)
	{
		return 0;
	}

	public override string ReadToEnd()
	{
		return null;
	}

	private void CompressBuffer(int n)
	{
	}

	private void DetectEncoding()
	{
	}

	private bool IsPreamble()
	{
		return false;
	}

	internal virtual int ReadBuffer()
	{
		return 0;
	}

	private int ReadBuffer(char[] userBuffer, int userOffset, int desiredChars, out bool readToUserBuffer)
	{
		readToUserBuffer = default;
		return 0;
	}

	public override string ReadLine()
	{
		return null;
	}

	public override Task<string> ReadToEndAsync()
	{
		return null;
	}

	private Task<string> ReadToEndAsyncInternal()
	{
		return null;
	}

	internal override Task<int> ReadAsyncInternal(char[] buffer, int index, int count)
	{
		return null;
	}

	private Task<int> ReadBufferAsync()
	{
		return null;
	}
}
