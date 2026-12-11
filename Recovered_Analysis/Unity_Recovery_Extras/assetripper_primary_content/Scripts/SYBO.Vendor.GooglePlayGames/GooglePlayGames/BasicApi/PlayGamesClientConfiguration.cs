using System.Collections.Generic;

namespace GooglePlayGames.BasicApi;

public struct PlayGamesClientConfiguration
{
	public class Builder
	{
		private bool mEnableSaveGames;

		private List<string> mScopes;

		private bool mHidePopups;

		private bool mRequestAuthCode;

		private bool mForceRefresh;

		private bool mRequestEmail;

		private bool mRequestIdToken;

		private string mAccountName;

		public Builder RequestServerAuthCode(bool forceRefresh)
		{
			return null;
		}

		public PlayGamesClientConfiguration Build()
		{
			return default;
		}

		internal bool HasEnableSaveGames()
		{
			return false;
		}

		internal bool IsRequestingAuthCode()
		{
			return false;
		}

		internal bool IsHidingPopups()
		{
			return false;
		}

		internal bool IsForcingRefresh()
		{
			return false;
		}

		internal bool IsRequestingEmail()
		{
			return false;
		}

		internal bool IsRequestingIdToken()
		{
			return false;
		}

		internal string GetAccountName()
		{
			return null;
		}

		internal string[] getScopes()
		{
			return null;
		}
	}

	public static readonly PlayGamesClientConfiguration DefaultConfiguration;

	private readonly bool mEnableSavedGames = false;

	private readonly string[] mScopes = null;

	private readonly bool mRequestAuthCode = false;

	private readonly bool mForceRefresh = false;

	private readonly bool mHidePopups = false;

	private readonly bool mRequestEmail = false;

	private readonly bool mRequestIdToken = false;

	private readonly string mAccountName = null;

	public bool EnableSavedGames => false;

	public bool IsHidingPopups => false;

	public bool IsRequestingAuthCode => false;

	public bool IsForcingRefresh => false;

	public bool IsRequestingEmail => false;

	public bool IsRequestingIdToken => false;

	public string AccountName => null;

	public string[] Scopes => null;

	private PlayGamesClientConfiguration(Builder builder)
	{
	}

	public static bool operator ==(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2)
	{
		return false;
	}

	public static bool operator !=(PlayGamesClientConfiguration c1, PlayGamesClientConfiguration c2)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
