using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Kiloo.Common.Ads;
using UI.Generic.Layout;
using UI.KScrollView;
using UI.Popups.SecretPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class SecretPopup : UIPopup
	{
		private struct PageContent
		{
			public string key;

			public Func<string> value;

			public SecretCellType infoType;

			public string key2;

			public Func<string> value2;

			public PageContent(string key, Func<string> value, SecretCellType infoType = SecretCellType.Info, string key2 = null, Func<string> value2 = null)
			{
				this.key = null;
				this.value = null;
				this.infoType = SecretCellType.Info;
				this.key2 = null;
				this.value2 = null;
			}
		}

		private enum TabNumber
		{
			Tab1 = 0,
			Tab2 = 1,
			Tab3 = 2,
			Tab4 = 3
		}

		private enum FileLogType
		{
			Data = 0,
			Cache = 1
		}

		private class SecretListAdapter : ListAdapter<SecretCell>
		{
			private GameObject _secretPrefab;

			private GameObject _secretSubtitlePrefab;

			private GameObject _secretEndList;

			private GameObject _secretInfoDoublePrefab;

			private const int SECRET_INFO_PREFAB = 0;

			private const int SECRET_SUBTITLE_PREFAB = 1;

			private const int SECRET_ENDLIST_PREFAB = 2;

			private const int SECRET_INFO_DOUBLE_PREFAB = 3;

			public SecretListAdapter(List<SecretCell> contentList, GameObject newSecretPrefab, GameObject newInfoDoublePrefab, GameObject newSecretSubtitlePrefab, GameObject newSecretEndList)
				: base((List<SecretCell>)null)
			{
			}

			public void SetNewDataList(List<SecretCell> leaderboardListT)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass)
			{
				return null;
			}
		}

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private GameObject _copyButton;

		[SerializeField]
		private UILabel _copyButtonLabel;

		[SerializeField]
		private Layout _copyButtonLayout;

		[SerializeField]
		private GameObject _copiedTextGO;

		[SerializeField]
		private UILabel _copiedTextLabel;

		[SerializeField]
		private GameObject _secretCellPrefab;

		[SerializeField]
		private GameObject _secretCellSubtitlePrefab;

		[SerializeField]
		private GameObject _secretCellEndList;

		[SerializeField]
		private GameObject _secretCellInfoDouble;

		private List<SecretCell> _contentList;

		private SecretListAdapter _adapter;

		[SerializeField]
		private ScrollView _scrollView;

		private StringBuilder _infoToBeCopiedToClipboard;

		private int _lastTab1Index;

		private int _lastTab2Index;

		private int _lastTab3Index;

		private int _lastTab4Index;

		private TabNumber _lastTabOpen;

		private string _advertisingIdentifier;

		private const string ANDROID_BASED_BUNDLE_IDENTIFIER = "com.kiloo.subwaysurf";

		private const string IOS_BUNDLE_IDENTIFIER = "com.kiloo.subwaysurfers";

		private Dictionary<TabNumber, List<PageContent>> _contentDict;

		private bool _listHasBeenDisplayedOnce;

		private const string ONLINESETTINGS_ANALYTICS_SAMPLE_SIZE_KEY = "kiloo_analytics_sample";

		private const float DEFAULT_ANALYTICS_SAMPLE_SIZE = 0f;

		private List<FileInfo> _files;

		private StringBuilder fileInfoStringBuilder;

		private long _sectionSize;

		private long _totalSize;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private bool IsAndroidDevice()
		{
			return false;
		}

		private bool IsiOSDevice()
		{
			return false;
		}

		private void CacheStateChangedForLocation(string waterfallID)
		{
		}

		private void CacheStateChangedForLocation(AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void CacheStateChangedForLocation(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		private void PopulateContentDictionary()
		{
		}

		private void SetListContent(TabNumber tab)
		{
		}

		public void DisplayList1()
		{
		}

		public void DisplayList2()
		{
		}

		public void DisplayList3()
		{
		}

		public void DisplayList4()
		{
		}

		private void SetEndOfList()
		{
		}

		private void InsertInfo(string label, string value)
		{
		}

		private void InsertDoubleInfo(string label1, string value1, string label2, string value2)
		{
		}

		private void ResetList()
		{
		}

		private void SaveIndex()
		{
		}

		private void ScrollToLastIndex(int index)
		{
		}

		private IEnumerator ShowTextCopied()
		{
			return null;
		}

		private string GetBundleIdentifier()
		{
			return null;
		}

		private string GetVersion()
		{
			return null;
		}

		private string GetPreviouslyInstalledVersion()
		{
			return null;
		}

		private string GetFirstInstalledVersion()
		{
			return null;
		}

		private string GetInitialInstallDate()
		{
			return null;
		}

		private string GetUsedDeviceMemory()
		{
			return null;
		}

		private string GetApplicationMemoryLimit()
		{
			return null;
		}

		private string GetApplicationMemoryUsage()
		{
			return null;
		}

		private string GetPeakMemoryUsage()
		{
			return null;
		}

		private string GetDebugMode()
		{
			return null;
		}

		private string GetScreenDPI()
		{
			return null;
		}

		private string GetBatteryLevel()
		{
			return null;
		}

		private string GetBatteryTemperature()
		{
			return null;
		}

		private string GetTotalDiskSpace()
		{
			return null;
		}

		private string GetUsedDiskSpace()
		{
			return null;
		}

		private string GetUsedSDCardSpace()
		{
			return null;
		}

		private string GetTotalSDCardSpace()
		{
			return null;
		}

		private string GetOnlineSettings()
		{
			return null;
		}

		private string GetOnlineSettingsPlatform()
		{
			return null;
		}

		private string GetKilooAnalyticsSample()
		{
			return null;
		}

		private string GetKilooAnalyticsInfo()
		{
			return null;
		}

		private string GetAnalyticsSamplingKey()
		{
			return null;
		}

		private string GetTimezone()
		{
			return null;
		}

		private string CheckForInAppLegacyPurchase()
		{
			return null;
		}

		private string CheckForInAppConsumablePurchase()
		{
			return null;
		}

		private string CheckForInAppNonconsumablePurchase()
		{
			return null;
		}

		private string CheckForInAppRestoredPurchase()
		{
			return null;
		}

		private string GetFacebookID()
		{
			return null;
		}

		private void LoadAdvertisingInfoAsync()
		{
		}

		private void SetAdvertisingInfo(string text)
		{
		}

		private string GetAdvertisingID()
		{
			return null;
		}

		private string GetGameCenterID()
		{
			return null;
		}

		private string CheckForRootedDevice()
		{
			return null;
		}

		private string TruncateProviderTier(string providerTier)
		{
			return null;
		}

		private string GetAdCacheSlotStatus(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		private string CheckForJailbrokenDevice()
		{
			return null;
		}

		private string GetSyboAnalyticsHashedDeviceId()
		{
			return null;
		}

		private string GetSyboAnalyticsSamplingThreshold()
		{
			return null;
		}

		private string GetSyboAnalyticsEnabled()
		{
			return null;
		}

		private string GetRestrictionActive()
		{
			return null;
		}

		private string GetKilooLoggerID()
		{
			return null;
		}

		private string GetKilooTag()
		{
			return null;
		}

		private string GetOldKilooTags()
		{
			return null;
		}

		private string GetOnlineSaveStatus()
		{
			return null;
		}

		private string GetUserBirthday()
		{
			return null;
		}

		private string GetApplicationInstaller()
		{
			return null;
		}

		private string GetAmountOfOwnedHoverboards()
		{
			return null;
		}

		private string GetAmountOfOwnedCharacters()
		{
			return null;
		}

		private string GetABTestStatus()
		{
			return null;
		}

		private string GetMigratedPlayerInfo()
		{
			return null;
		}

		private string GetMigratedPlayerPrefsVersion()
		{
			return null;
		}

		public void CopyToClipboard()
		{
		}

		public void CopyAppFileInformationToClipboard()
		{
		}

		private void AppendSection(string sectionName, string path, FileLogType fileSectionType)
		{
		}

		private static string BytesToMegabytes(double len)
		{
			return null;
		}

		private void WalkDirectoryTree(DirectoryInfo directoryInfo, FileLogType fileSectionType)
		{
		}
	}
}
