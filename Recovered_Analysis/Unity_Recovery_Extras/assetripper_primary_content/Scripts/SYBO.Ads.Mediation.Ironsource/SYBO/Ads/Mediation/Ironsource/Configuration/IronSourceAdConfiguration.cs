using System;
using System.Collections.Generic;
using SYBO.Ads.Configuration;
using SYBO.Ads.Data;
using UnityEngine;

namespace SYBO.Ads.Mediation.Ironsource.Configuration;

public class IronSourceAdConfiguration : AdConfiguration
{
	[Serializable]
	public class RewardedAdRequestConfiguration
	{
		private const int DefaultRewardedAdRequestTimeout = 20;

		private const int DefaultAvailabilityCheckFrequency = 3;

		[SerializeField]
		private int _requestTimeout;

		[SerializeField]
		private int _availabilityCheckFrequency;

		public int RequestTimeout => 0;

		public int AvailabilityCheckFrequency => 0;
	}

	[Serializable]
	public class InterstitialRequestConfiguration
	{
		private const int DefaultInterstitialRequestTimeout = 20;

		private const int DefaultInterstitialRequestRetryDelay = 20;

		private const int DefaultAvailabilityCheckFrequency = 3;

		[SerializeField]
		private int _requestTimeout;

		[SerializeField]
		private int _requestRestartDelay;

		[SerializeField]
		private int _availabilityCheckFrequency;

		public int RequestTimeout => 0;

		public int RequestRestartDelay => 0;

		public int AvailabilityCheckFrequency => 0;
	}

	[SerializeField]
	private bool _debug;

	[SerializeField]
	private bool _validateOnInitialize;

	[SerializeField]
	private bool _rewardedVideo;

	[SerializeField]
	private bool _interstitials;

	[SerializeField]
	private bool _offerwall;

	[SerializeField]
	private bool _banner;

	[SerializeField]
	private RewardedAdRequestConfiguration _rewardedAdRequestConfig;

	[SerializeField]
	private InterstitialRequestConfiguration _interstitialRequestConfig;

	[SerializeField]
	protected int _adultAppAgeThreshold;

	[SerializeField]
	private bool _shouldTrackNetworkState;

	[SerializeField]
	private string _adultIOSAppKey;

	[SerializeField]
	private string _childIOSAppKey;

	[SerializeField]
	private string _adultAndroidAppKey;

	[SerializeField]
	private string _childAndroidAppKey;

	[SerializeField]
	private string _adultAmazonAppKey;

	[SerializeField]
	private string _childAmazonAppKey;

	[SerializeField]
	private List<UserDataSet> _userDataSets;

	private string[] _adUnits;

	public string[] AdUnits => null;

	public bool Debug => false;

	public bool ValidateOnInitialize => false;

	public RewardedAdRequestConfiguration RewardedAdRequestConfig => null;

	public InterstitialRequestConfiguration InterstitialRequestConfig => null;

	public bool ShouldTrackNetworkState => false;

	private string GetIOSAppId(int age, bool forceChild)
	{
		return null;
	}

	private string GetAndroidGooglePlayStoreAppId(int age, bool forceChild)
	{
		return null;
	}

	private string GetAndroidAmazonStoreAppId(int age, bool forceChild)
	{
		return null;
	}

	public string GetAppId(int age, bool forceChild = false)
	{
		return null;
	}

	public bool IsChildDirected(int age)
	{
		return false;
	}

	public bool HasUserDataSetWithName(string name)
	{
		return false;
	}

	public UserDataSet UserDataSetWithName(string name)
	{
		return null;
	}
}
