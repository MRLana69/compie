using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using SYBO.Components.Crypt;

namespace SYBO.Components.Analytics
{
	public class PersistentAnalyticsEventLog
	{
		public const string LogFilePrefix = "Sybo_Analytics";

		private const int DefaultQueueSize = 16;

		private const byte LogBegin = 91;

		private const byte LogSeperator = 44;

		private const byte LogEnd = 93;

		private const string WriteFilename = "Sybo_Analytics_Buffer.log";

		private const string ChunkFilenameFormat = "Sybo_Analytics_Chunk_{0}.log";

		private string _writeFilePath;

		private string _chunkPathFormat;

		private int _chunkSizeThresholdBytes;

		private int _maxChunkCount;

		private long _storageLimitBytes;

		private MD5 _md5;

		private Queue<byte[]> _events;

		private EncryptedCTRStream _writeStream;

		private AutoResetEvent _workerThreadEvent;

		private int _chunkCount;

		private bool _full;

		private Thread _workerThread;

		private bool _workerThreadRunning;

		private bool _consumeChunk;

		private bool _isWorking;

		private AsyncRes _getChunkAsyncRes;

		private long _chunkSizes;

		public string LogWriteFilePath => null;

		public bool HasData { get; private set; }

		public bool IsWorking => false;

		private bool HasWorkerThread => false;

		public PersistentAnalyticsEventLog(string storagePath, int chunkSizeThresholdKB, int storageLimitKB)
		{
		}

		public void Wipe()
		{
		}

		public void Append(string eventData)
		{
		}

		public void Shutdown()
		{
		}

		public void Replace(string current, string replacement)
		{
		}

		public void ConsumeChunk()
		{
		}

		public AsyncRes GetNextChunkForServerAsync()
		{
			return null;
		}

		public string GetMD5Hash(byte[] data)
		{
			return null;
		}

		private void WorkerThreadLoop(object ignored)
		{
		}

		private void UpdateChunkSizes()
		{
		}

		private string GetChunkFilename(int chunkIdx)
		{
			return null;
		}

		private bool GetWriteStream(bool openForAppend)
		{
			return false;
		}

		private Stream GetChunkReader()
		{
			return null;
		}

		private void CloseWriteStream()
		{
		}

		private void WakeWorkerThread()
		{
		}

		private void StartWorkerThreadIfNeeded()
		{
		}

		private byte[] ReadChunk()
		{
			return null;
		}
	}
}
