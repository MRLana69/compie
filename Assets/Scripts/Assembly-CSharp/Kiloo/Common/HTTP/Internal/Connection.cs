using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Kiloo.Common.HTTP.Internal
{
	[Obsolete]
	internal class Connection : IDisposable
	{
		private static readonly List<Connection> _idleConnections;

		private Stream _stream;

		private bool _idle;

		private DateTime? _expires;

		public string host { get; private set; }

		public int port { get; private set; }

		public bool useSsl { get; private set; }

		public int sendTimeout { get; private set; }

		public int receiveTimeout { get; private set; }

		public bool ignoreCertificateErrors { get; private set; }

		public bool reused => false;

		private Connection(string host, int port, bool useSsl, int sendTimeout, int receiveTimeout, bool ignoreCertificateErrors)
		{
		}

		public Stream GetStream()
		{
			return null;
		}

		public static Connection Open(string host, int port, bool useSsl, int sendTimeout, int receiveTimeout, bool ignoreCertificateErrors = false)
		{
			return null;
		}

		public void KeepAlive(int milliseconds)
		{
		}

		public void Reconnect()
		{
		}

		public static void CloseExpiredIdleConnections()
		{
		}

		public static void CloseIdleConnectionsToHost(string host)
		{
		}

		public static void CloseIdleConnections()
		{
		}

		public void Close()
		{
		}

		public void Dispose()
		{
		}

		private void Connect()
		{
		}

		private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return false;
		}

		private void CheckValidOperation()
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
