using System;
using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class DefaultAuthServiceBuilder
{
	public Log Logger;

	public TimeSpan RefreshIdentityMargin;

	public bool WithStorageCacheEnabled;

	protected IBackendBuilder _backendBuilder;

	protected IStorageBuilder _storageBuilder;

	protected IStorageBuilder _storageBuilderForMigration;

	public static DefaultAuthService Build(Log logger, Action<DefaultAuthServiceBuilder> withServiceBuilder)
	{
		return null;
	}

	public HttpBackendBuilder WithHttpBackend(string endpoint, string version, Action<HttpBackendBuilder> withBuilder = null)
	{
		return null;
	}

	public HttpBackendBuilder WithHttpBackend(Uri endpoint, string version, Action<HttpBackendBuilder> withBuilder = null)
	{
		return null;
	}

	public PersistentStorageBuilder WithPersistentStorage(Action<PersistentStorageBuilder> withBuilder = null)
	{
		return null;
	}

	public StaticStorageBuilder<T> WithMigrationFromStorage<T>(T migrateFromStorage, Action<StaticStorageBuilder<T>> withBuilder = null) where T : IAuthStorage
	{
		return null;
	}

	public DefaultAuthService Build()
	{
		return null;
	}
}
