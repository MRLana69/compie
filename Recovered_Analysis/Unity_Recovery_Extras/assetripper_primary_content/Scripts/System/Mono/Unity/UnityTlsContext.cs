using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono.Unity;

internal class UnityTlsContext : MobileTlsContext
{
	private unsafe UnityTls.unitytls_tlsctx* tlsContext;

	private unsafe UnityTls.unitytls_x509list* requestedClientCertChain;

	private unsafe UnityTls.unitytls_key* requestedClientKey;

	private UnityTls.unitytls_tlsctx_read_callback readCallback;

	private UnityTls.unitytls_tlsctx_write_callback writeCallback;

	private UnityTls.unitytls_tlsctx_certificate_callback certificateCallback;

	private UnityTls.unitytls_tlsctx_x509verify_callback verifyCallback;

	private X509Certificate localClientCertificate;

	private X509Certificate remoteCertificate;

	private MonoTlsConnectionInfo connectioninfo;

	private bool isAuthenticated;

	private bool hasContext;

	private bool closedGraceful;

	private byte[] writeBuffer;

	private byte[] readBuffer;

	private GCHandle handle;

	private Exception lastException;

	public override bool IsAuthenticated => false;

	internal override X509Certificate LocalClientCertificate => null;

	public UnityTlsContext(MobileAuthenticatedStream parent, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert)
		: base(null, serverMode: false, null, SslProtocols.None, null, null, askForClientCert: false)
	{
	}

	private unsafe static void ExtractNativeKeyAndChainFromManagedCertificate(X509Certificate cert, UnityTls.unitytls_errorstate* errorState, out UnityTls.unitytls_x509list* nativeCertChain, out UnityTls.unitytls_key* nativeKey)
	{
		System.Runtime.CompilerServices.Unsafe.As<UnityTls.unitytls_x509list*, @null>(ref nativeCertChain) = null;
		System.Runtime.CompilerServices.Unsafe.As<UnityTls.unitytls_key*, @null>(ref nativeKey) = null;
	}

	public override (int, bool) Read(byte[] buffer, int offset, int count)
	{
		return default;
	}

	public override (int, bool) Write(byte[] buffer, int offset, int count)
	{
		return default;
	}

	public override void Shutdown()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void StartHandshake()
	{
	}

	public override bool ProcessHandshake()
	{
		return false;
	}

	public override void FinishHandshake()
	{
	}

	private unsafe static IntPtr WriteCallback(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
	{
		return (IntPtr)0;
	}

	private unsafe IntPtr WriteCallback(byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
	{
		return (IntPtr)0;
	}

	private unsafe static IntPtr ReadCallback(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
	{
		return (IntPtr)0;
	}

	private unsafe IntPtr ReadCallback(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
	{
		return (IntPtr)0;
	}

	private unsafe static UnityTls.unitytls_x509verify_result VerifyCallback(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState)
	{
		return UnityTls.unitytls_x509verify_result.UNITYTLS_X509VERIFY_SUCCESS;
	}

	private unsafe UnityTls.unitytls_x509verify_result VerifyCallback(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState)
	{
		return UnityTls.unitytls_x509verify_result.UNITYTLS_X509VERIFY_SUCCESS;
	}

	private unsafe static void CertificateCallback(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState)
	{
	}

	private unsafe void CertificateCallback(UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState)
	{
	}
}
