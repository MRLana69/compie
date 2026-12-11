using System;
using System.Collections.Generic;
using Mono.Security.Interface;

namespace Mono.Net.Security;

internal static class MonoTlsProviderFactory
{
	private static object locker;

	private static bool initialized;

	private static MonoTlsProvider defaultProvider;

	private static Dictionary<string, Tuple<Guid, string>> providerRegistration;

	private static Dictionary<Guid, MonoTlsProvider> providerCache;

	internal static readonly Guid UnityTlsId;

	internal static readonly Guid AppleTlsId;

	internal static readonly Guid BtlsId;

	internal static readonly Guid LegacyId;

	internal static MonoTlsProvider GetProviderInternal()
	{
		return null;
	}

	internal static void InitializeInternal()
	{
	}

	private static MonoTlsProvider LookupProvider(string name, bool throwOnError)
	{
		return null;
	}

	private static void InitializeProviderRegistration()
	{
	}

	private static MonoTlsProvider CreateDefaultProviderImpl()
	{
		return null;
	}

	internal static MonoTlsProvider GetProvider()
	{
		return null;
	}
}
