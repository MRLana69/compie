using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading;

namespace System.Net.Sockets;

public class Socket : IDisposable
{
	private struct WSABUF
	{
		public int len;

		public IntPtr buf;
	}

	private static object s_InternalSyncObject;

	internal static bool s_SupportsIPv4;

	internal static bool s_SupportsIPv6;

	internal static bool s_OSSupportsIPv6;

	internal static bool s_Initialized;

	private static bool s_LoggingEnabled;

	private bool is_closed;

	private bool is_listening;

	private bool useOverlappedIO;

	private int linger_timeout;

	private AddressFamily addressFamily;

	private SocketType socketType;

	private ProtocolType protocolType;

	internal SafeSocketHandle m_Handle;

	internal EndPoint seed_endpoint;

	internal SemaphoreSlim ReadSem;

	internal SemaphoreSlim WriteSem;

	internal bool is_blocking;

	internal bool is_bound;

	internal bool is_connected;

	private int m_IntCleanedUp;

	internal bool connect_in_progress;

	internal readonly int ID;

	private static AsyncCallback AcceptAsyncCallback;

	private static IOAsyncCallback BeginAcceptCallback;

	private static IOAsyncCallback BeginAcceptReceiveCallback;

	private static AsyncCallback ConnectAsyncCallback;

	private static IOAsyncCallback BeginConnectCallback;

	private static AsyncCallback DisconnectAsyncCallback;

	private static IOAsyncCallback BeginDisconnectCallback;

	private static AsyncCallback ReceiveAsyncCallback;

	private static IOAsyncCallback BeginReceiveCallback;

	private static IOAsyncCallback BeginReceiveGenericCallback;

	private static AsyncCallback ReceiveFromAsyncCallback;

	private static IOAsyncCallback BeginReceiveFromCallback;

	private static AsyncCallback SendAsyncCallback;

	private static IOAsyncCallback BeginSendGenericCallback;

	private static AsyncCallback SendToAsyncCallback;

	[Obsolete]
	public static bool SupportsIPv4 => false;

	public static bool OSSupportsIPv4 => false;

	[Obsolete]
	public static bool SupportsIPv6 => false;

	public static bool OSSupportsIPv6 => false;

	public IntPtr Handle => (IntPtr)0;

	public AddressFamily AddressFamily => AddressFamily.Unspecified;

	public SocketType SocketType => (SocketType)0;

	public ProtocolType ProtocolType => ProtocolType.IP;

	public bool DontFragment
	{
		set
		{
		}
	}

	public bool DualMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private bool IsDualMode => false;

	private static object InternalSyncObject => null;

	internal bool CleanedUp => false;

	public EndPoint LocalEndPoint => null;

	public bool Blocking
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Connected => false;

	public bool NoDelay
	{
		set
		{
		}
	}

	internal static int FamilyHint => 0;

	public Socket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
	{
	}

	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
	{
		return 0;
	}

	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags)
	{
		return 0;
	}

	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags)
	{
		return 0;
	}

	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
	{
		return 0;
	}

	public int IOControl(IOControlCode ioControlCode, byte[] optionInValue, byte[] optionOutValue)
	{
		return 0;
	}

	public void SetIPProtectionLevel(IPProtectionLevel level)
	{
	}

	public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state)
	{
		return null;
	}

	public int EndSend(IAsyncResult asyncResult)
	{
		return 0;
	}

	public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state)
	{
		return null;
	}

	public int EndReceive(IAsyncResult asyncResult)
	{
		return 0;
	}

	internal static void InitializeSockets()
	{
	}

	public void Dispose()
	{
	}

	~Socket()
	{
	}

	internal void InternalShutdown(SocketShutdown how)
	{
	}

	internal void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue, bool silent)
	{
	}

	internal Socket(AddressFamily family, SocketType type, ProtocolType proto, SafeSocketHandle safe_handle)
	{
	}

	private void SocketDefaults()
	{
	}

	private IntPtr Socket_internal(AddressFamily family, SocketType type, ProtocolType proto, out int error)
	{
		error = default;
		return (IntPtr)0;
	}

	private static SocketAddress LocalEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error)
	{
		error = default;
		return null;
	}

	private static SocketAddress LocalEndPoint_internal(IntPtr socket, int family, out int error)
	{
		error = default;
		return null;
	}

	private static void Blocking_internal(SafeSocketHandle safeHandle, bool block, out int error)
	{
		error = default;
	}

	internal static void Blocking_internal(IntPtr socket, bool block, out int error)
	{
		error = default;
	}

	public bool Poll(int microSeconds, SelectMode mode)
	{
		return false;
	}

	private static bool Poll_internal(SafeSocketHandle safeHandle, SelectMode mode, int timeout, out int error)
	{
		error = default;
		return false;
	}

	private static bool Poll_internal(IntPtr socket, SelectMode mode, int timeout, out int error)
	{
		error = default;
		return false;
	}

	public Socket Accept()
	{
		return null;
	}

	internal void Accept(Socket acceptSocket)
	{
	}

	public Socket EndAccept(IAsyncResult asyncResult)
	{
		return null;
	}

	public Socket EndAccept(out byte[] buffer, out int bytesTransferred, IAsyncResult asyncResult)
	{
		buffer = null;
		bytesTransferred = default;
		return null;
	}

	private static SafeSocketHandle Accept_internal(SafeSocketHandle safeHandle, out int error, bool blocking)
	{
		error = default;
		return null;
	}

	private static IntPtr Accept_internal(IntPtr sock, out int error, bool blocking)
	{
		error = default;
		return (IntPtr)0;
	}

	public void Bind(EndPoint localEP)
	{
	}

	private static void Bind_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error)
	{
		error = default;
	}

	private static void Bind_internal(IntPtr sock, SocketAddress sa, out int error)
	{
		error = default;
	}

	public void Listen(int backlog)
	{
	}

	private static void Listen_internal(SafeSocketHandle safeHandle, int backlog, out int error)
	{
		error = default;
	}

	private static void Listen_internal(IntPtr sock, int backlog, out int error)
	{
		error = default;
	}

	public void Connect(EndPoint remoteEP)
	{
	}

	public IAsyncResult BeginConnect(EndPoint remoteEP, AsyncCallback callback, object state)
	{
		return null;
	}

	private static void BeginMConnect(SocketAsyncResult sockares)
	{
	}

	private static void BeginSConnect(SocketAsyncResult sockares)
	{
	}

	public void EndConnect(IAsyncResult asyncResult)
	{
	}

	private static void Connect_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error, bool blocking)
	{
		error = default;
	}

	private static void Connect_internal(IntPtr sock, SocketAddress sa, out int error, bool blocking)
	{
		error = default;
	}

	public void Disconnect(bool reuseSocket)
	{
	}

	public void EndDisconnect(IAsyncResult asyncResult)
	{
	}

	private static void Disconnect_internal(SafeSocketHandle safeHandle, bool reuse, out int error)
	{
		error = default;
	}

	private static void Disconnect_internal(IntPtr sock, bool reuse, out int error)
	{
		error = default;
	}

	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state)
	{
		errorCode = default;
		return null;
	}

	public int EndReceive(IAsyncResult asyncResult, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	private unsafe static int Receive_internal(SafeSocketHandle safeHandle, WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Receive_internal(IntPtr sock, WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Receive_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Receive_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	internal int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	public int EndReceiveFrom(IAsyncResult asyncResult, ref EndPoint endPoint)
	{
		return 0;
	}

	private unsafe static int ReceiveFrom_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int ReceiveFrom_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state)
	{
		errorCode = default;
		return null;
	}

	private static void BeginSendCallback(SocketAsyncResult sockares, int sent_so_far)
	{
	}

	public int EndSend(IAsyncResult asyncResult, out SocketError errorCode)
	{
		errorCode = default;
		return 0;
	}

	private unsafe static int Send_internal(SafeSocketHandle safeHandle, WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Send_internal(IntPtr sock, WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Send_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	private unsafe static int Send_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
	{
		error = default;
		return 0;
	}

	public int EndSendTo(IAsyncResult asyncResult)
	{
		return 0;
	}

	public object GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName)
	{
		return null;
	}

	private static void GetSocketOption_obj_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error)
	{
		obj_val = null;
		error = default;
	}

	private static void GetSocketOption_obj_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error)
	{
		obj_val = null;
		error = default;
	}

	public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue)
	{
	}

	private static void SetSocketOption_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error)
	{
		error = default;
	}

	private static void SetSocketOption_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error)
	{
		error = default;
	}

	public int IOControl(int ioControlCode, byte[] optionInValue, byte[] optionOutValue)
	{
		return 0;
	}

	private static int IOControl_internal(SafeSocketHandle safeHandle, int ioctl_code, byte[] input, byte[] output, out int error)
	{
		error = default;
		return 0;
	}

	private static int IOControl_internal(IntPtr sock, int ioctl_code, byte[] input, byte[] output, out int error)
	{
		error = default;
		return 0;
	}

	public void Close()
	{
	}

	public void Close(int timeout)
	{
	}

	internal static void Close_internal(IntPtr socket, out int error)
	{
		error = default;
	}

	private static void Shutdown_internal(SafeSocketHandle safeHandle, SocketShutdown how, out int error)
	{
		error = default;
	}

	internal static void Shutdown_internal(IntPtr socket, SocketShutdown how, out int error)
	{
		error = default;
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private void Linger(IntPtr handle)
	{
	}

	private void ThrowIfDisposedAndClosed()
	{
	}

	private void ThrowIfBufferNull(byte[] buffer)
	{
	}

	private void ThrowIfBufferOutOfRange(byte[] buffer, int offset, int size)
	{
	}

	private void ThrowIfUdp()
	{
	}

	private SocketAsyncResult ValidateEndIAsyncResult(IAsyncResult ares, string methodName, string argName)
	{
		return null;
	}

	private void QueueIOSelectorJob(SemaphoreSlim sem, IntPtr handle, IOSelectorJob job)
	{
	}

	private IPEndPoint RemapIPEndPoint(IPEndPoint input)
	{
		return null;
	}

	internal static void cancel_blocking_socket_operation(Thread thread)
	{
	}

	private static bool IsProtocolSupported_internal(NetworkInterfaceComponent networkInterface)
	{
		return false;
	}

	private static bool IsProtocolSupported(NetworkInterfaceComponent networkInterface)
	{
		return false;
	}
}
