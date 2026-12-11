using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.Android;

internal class AndroidTokenClient
{
	private class ResultCallbackProxy : AndroidJavaProxy
	{
		private Action<AndroidJavaObject> mCallback;

		public ResultCallbackProxy(Action<AndroidJavaObject> callback)
			: base((string)null)
		{
		}

		public void onResult(AndroidJavaObject tokenResult)
		{
		}
	}

	private bool requestEmail;

	private bool requestAuthCode;

	private bool requestIdToken;

	private List<string> oauthScopes;

	private string webClientId;

	private bool forceRefresh;

	private bool hidePopups;

	private string accountName;

	private AndroidJavaObject account;

	private string email;

	private string authCode;

	private string idToken;

	public void SetRequestAuthCode(bool flag, bool forceRefresh)
	{
	}

	public void SetRequestEmail(bool flag)
	{
	}

	public void SetRequestIdToken(bool flag)
	{
	}

	public void SetWebClientId(string webClientId)
	{
	}

	public void SetHidePopups(bool flag)
	{
	}

	public void SetAccountName(string accountName)
	{
	}

	public void AddOauthScopes(params string[] scopes)
	{
	}

	public void Signout()
	{
	}

	public string GetAuthCode()
	{
		return null;
	}

	public void FetchTokens(bool silent, Action<int> callback)
	{
	}

	private void DoFetchToken(bool silent, Action<int> callback)
	{
	}

	public AndroidJavaObject GetAccount()
	{
		return null;
	}

	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}

	private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
	}
}
