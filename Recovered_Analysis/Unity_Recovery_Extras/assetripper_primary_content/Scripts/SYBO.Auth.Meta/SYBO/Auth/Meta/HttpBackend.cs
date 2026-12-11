using System;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.HTTP;

namespace SYBO.Auth.Meta;

public class HttpBackend : IAuthBackend
{
	[Serializable]
	[DataContract]
	public class RefreshRequest
	{
		[DataMember]
		public string RefreshToken;

		[DataMember]
		public string FBAccessToken;
	}

	[Serializable]
	[DataContract]
	public class StateResponse
	{
		[DataMember]
		public string IdentityToken;

		[DataMember]
		public int IdentityTokenTTL;

		[DataMember]
		public string RefreshToken;

		[DataMember]
		public UserResponse User;
	}

	[Serializable]
	[DataContract]
	public class UserResponse
	{
		[DataMember]
		public string ID;

		[DataMember]
		public string Name;

		[DataMember]
		public string ProfilePictureUrl;

		[DataMember]
		public LinkResponse[] Links;
	}

	[Serializable]
	[DataContract]
	public class LinkResponse
	{
		[DataMember]
		public string Type;

		[DataMember]
		public string ID;
	}

	private readonly Log _log;

	private readonly IAuthClock _clock;

	private readonly IHttpRequester _requester;

	private readonly Uri _baseURI;

	private readonly string _version;

	public HttpBackend(Log log, IAuthClock clock, IHttpRequester requester, Uri baseURI, string version)
	{
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Register(CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, string fbAccessToken, CancellationToken ct)
	{
		return null;
	}

	public Task<AuthUser> WhoAmI(AuthIdentityToken identityToken, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Login(AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthIdentityToken)> Connect(AuthIdentityToken identityToken, AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthIdentityToken)> Disconnect(AuthIdentityToken identityToken, AuthProvider provider, CancellationToken ct)
	{
		return null;
	}

	private static Exception MakeDefaultException(HttpRequestMessage request, HttpResponseMessage response)
	{
		return null;
	}

	private static AuthUser ExtractUser(StateResponse response)
	{
		return default;
	}

	private static AuthIdentityToken ExtractIdentityToken(StateResponse response, DateTime nowUTC)
	{
		return default;
	}

	private static AuthRefreshToken ExtractRefreshToken(StateResponse response)
	{
		return default;
	}
}
