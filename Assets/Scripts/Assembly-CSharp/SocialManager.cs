using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.GameCenter;
using Kiloo.Plugins.Facebook;
using UnityEngine;

public class SocialManager : MonoBehaviour
{
	public enum SocialPictureSize
	{
		Normal = 0,
		Large = 1
	}

	public enum FacebookState
	{
		None = 0,
		Error = 1,
		LoggingIn = 2,
		LoggedIn = 3,
		Opening = 4
	}

	private enum FacebookPermissionCheckState
	{
		Waiting = 0,
		Ok = 1,
		Missing = 2,
		LoggedOut = 3,
		Error = 4
	}

	private class FacebookPermissionCheck
	{
		public FacebookPermissionCheckState state;
	}

	public enum WWWRequestResult
	{
		Success = 0,
		Error = 1
	}

	public delegate void WWWComplete(WWWRequestResult result, string output, object cookie);

	private const byte VERSION = 2;

	private const string UNREGISTER_DEVICE_URL = "/unregisterdevice.php?android";

	private const string REGISTER_DEVICE_URL = "/register2.php?android";

	private const string REPORT_SCORE_URL = "/report2.php?android";

	private const string CONSOLIDATE_FRIENDS_URL = "/friends2.php?android";

	private const string UPDATE_FRIEND_SCORES_URL = "/scores2.php?android";

	private const string POKE_URL = "/poke.php?android";

	private const string BRAG_URL = "/brag.php?android";

	private const string ANNOUNCE_URL = "/announce.php?android";

	private const float FACEBOOK_LOGIN_TIMEOUT = 10f;

	public const string NOTIFICATION_SOUND_NAME = "cpush.wav";

	private const string FACEBOOK_APPID = "254616967963463";

	public const string SECRET = "resxrctrv7tgv7gb8h9h9u0909kllfmolkjnhghgjjkhjghg";

	private const string ONLINESETTINGS_CONSOLIDATE_MIN_SECONDS_KEY = "social_consolidate_min_seconds";

	private const int CONSOLIDATE_MIN_SECONDS_DEFAULT = 3600;

	public const float USER_DATA_REFRESH_ON_AUTHENTICATE_AGE = 600f;

	public const float FRIEND_DATA_REFRESH_ON_RESUME_AGE = 3600f;

	private float _lastConsolidateFriendCompleteTime;

	private List<string> _latestPreConsolidationFacebookIds;

	private List<string> _latestSuccesfullyConsolidatedFacebookIds;

	private const string ONLINESETTINGS_REPORT_GAMES_COUNT_KEY = "social_report_games_count";

	private const int REPORT_GAMES_COUNT_DEFAULT = 5;

	private const string ONLINESETTINGS_REPORT_MIN_SECONDS_KEY = "social_report_min_seconds";

	private const int REPOST_MIN_SECONDS_DEFAULT = 1200;

	private const string LAST_REGISTER_TIMESTAMPTICKS_PLAYERPREFSKEY = "socmanlastregtime";

	private const string LAST_REGISTER_DATA_PLAYERPREFSKEY = "socmanlastregdata";

	private const string ONLINESETTINGS_REGISTER_MIN_SECONDS_KEY = "social_register_min_seconds";

	private const int REGISTER_MIN_SECONDS_DEFAULT = 3600;

	private const string ONLINESETTINGS_FACEBOOK_FETCH_MAX_USERS_KEY = "social_facebook_fetch_max_users";

	private const int FACEBOOK_FETCH_MAX_USERS_DEFAULT = 5000;

	private const string ONLINESETTINGS_FACEBOOK_KEEP_MAX_USERS_KEY = "social_facebook_keep_max_users";

	private const int FACEBOOK_KEEP_MAX_USERS_DEFAULT = 200;

	private string _tempRegisterUserData;

	private bool _appHasFocus;

	private const string ONLINESETTINGS_FRIENDSCORES_MIN_SECONDS_KEY = "social_friendscores_min_seconds";

	private const int FRIENDSCORES_MIN_SECONDS_DEFAULT = 120;

	private static SocialManager _instance;

	private int _userid;

	private string _lastFacebookLoginLocation;

	private bool _registerUserCompleted;

	private FacebookProfile _fbProfile;

	private GameCenterProfile _gcProfile;

	private Action _localUserUpdatedHandler;

	private List<Friend> _friends;

	private IDictionary<string, FacebookProfile> _fbProfiles;

	private bool _fbReady;

	private DateTime _lastFriendScoreUpdateTimestamp;

	private bool _didAddAuthenticationHandlerToGameCenter;

	private Action _onFacebookStateChanged;

	private FacebookState _fbState;

	private bool _didAddChangeHandlerToFacebookSession;

	private readonly string[] requiredPermissions;

	private int _downloadFacebookPicturesContext;

	public const int FACEBOOK_CONSOLIDATED = 1;

	public const int GAMECENTER_CONSOLIDATED = 2;

	private int _consolidationState;

	private bool _consolidatedFriendsCompleted;

	private static bool _applicationIsQuiting;

	private IDictionary<string, GameCenterPlugin.Achievement> _achievements;

	private int _initAchievementsContext;

	private bool _pausePhotoDownloading;

	[CompilerGenerated]
	private static Action<FacebookProfile> m_facebookPictureDownloadedHandler;

	[CompilerGenerated]
	private Action<bool> m_onRegisterUserCompleted;

	[CompilerGenerated]
	private Action<bool> m_friendsConsolidatedHandler;

	[CompilerGenerated]
	private static Action m_friendsChangedHandler;

	public int localUserId => 0;

	public bool isRunningFacebookLogin { get; private set; }

	public bool isRegisterUserCompleted => false;

	public FacebookProfile facebookProfile => null;

	public GameCenterProfile gamecenterProfile => null;

	public Texture2D localUserImage => null;

	public string localUserRealName => null;

	public string localDisplayName => null;

	public bool HasFacebookProfile => false;

	public static SocialManager instance => null;

	public bool gamecenterIsLoggedIn => false;

	public bool gamecenterIsLoggedOut => false;

	public FacebookState facebookState
	{
		get
		{
			return FacebookState.None;
		}
		private set
		{
		}
	}

	public bool facebookIsLoggedIn => false;

	public static bool facebookDialogsSupported => false;

	public int consolidationState => 0;

	public bool consolidatedFriendsCompleted => false;

	public bool requestInvolvingDevicetokenInProgress { get; private set; }

	public bool canUnregisterDevice { get; private set; }

	public bool pausePhotoDownloading
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static event Action<FacebookProfile> facebookPictureDownloadedHandler
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<bool> onRegisterUserCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<bool> friendsConsolidatedHandler
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action friendsChangedHandler
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void AddGameCenterSmallSizePictureDownloadedHandler(Action<GameCenterProfile> handler)
	{
	}

	public void RemoveGameCenterSmallSizePictureDownloadedHandler(Action<GameCenterProfile> handler)
	{
	}

	private void FriendConsolidationDidFinish(bool success)
	{
	}

	private void FriendsDidChange()
	{
	}

	public void AddLocalUserUpdatedHandler(Action handler)
	{
	}

	public void RemoveLocalUserUpdatedHandler(Action handler)
	{
	}

	public Friend FindFriend(int userid)
	{
		return null;
	}

	public Friend[] FriendsSortedByScore()
	{
		return null;
	}

	public Friend[] FriendsSortedByCash()
	{
		return null;
	}

	public void DownloadLargePictureForUser(Friend friend, Action<Friend, Texture2D> handler)
	{
	}

	public static void Init()
	{
	}

	private void ClearGameCenter()
	{
	}

	private void OnGameCenterAuthentication(bool hasLoginView, int errorCode, string error)
	{
	}

	public void InitGameCenter()
	{
	}

	private void OnGameCenterPhotoDownloaded(GameCenterProfile gcProfile)
	{
	}

	private void OnFacebookPhotoDownloaded(FacebookProfile fbProfile)
	{
	}

	public void AddFacebookStateChangedHandler(Action handler)
	{
	}

	public void RemoveFacebookStateChangedHandler(Action handler)
	{
	}

	public bool FacebookLogin(Action<bool> onComplete)
	{
		return false;
	}

	private void HandleLoggingIntoFacebookComplete(bool success, Action<bool> onComplete)
	{
	}

	public void FacebookLogout()
	{
	}

	public static bool IsOAuthException(FacebookError error, object obj)
	{
		return false;
	}

	private void OnFacebookSessionStatusChanged(FacebookSession.State status, FacebookError error)
	{
	}

	public bool HasFacebookAccessToken()
	{
		return false;
	}

	private FacebookSession CreateFacebookSessionIfNeeded()
	{
		return null;
	}

	private Coroutine FacebookCheckPermissionsAsync(FacebookPermissionCheck check)
	{
		return null;
	}

	private IEnumerator FacebookCheckPermissionsCoroutine(FacebookPermissionCheck check)
	{
		return null;
	}

	private void ResetTimeLeft(out float lastRealTime, out float timeLeft)
	{
		lastRealTime = default;
		timeLeft = default;
	}

	private void UpdateTimeLeft(ref float lastRealTime, ref float timeLeft)
	{
	}

	private IEnumerator FacebookLoginCoroutine(Action<bool> onComplete)
	{
		return null;
	}

	private bool HasUnconsolidatedFacebookFriends()
	{
		return false;
	}

	public void RecommendAppFacebook()
	{
	}

	public void BragFacebook(List<Friend> friends)
	{
	}

	private IEnumerator DownloadPictureForProfile(FacebookProfile profile, SocialPictureSize pictureSize, Action<FacebookProfile, Texture2D> handler)
	{
		return null;
	}

	private void OnDownloadedFacebookPicture(FacebookProfile profile, Texture2D picture)
	{
	}

	private IEnumerator DownloadFacebookPictures(IDictionary<string, FacebookProfile> fbProfiles)
	{
		return null;
	}

	public void Invalidate()
	{
	}

	private bool ShouldRegisterUser()
	{
		return false;
	}

	private bool ShouldConsolidateFriends()
	{
		return false;
	}

	public void CollectFriendReward(Friend friend)
	{
	}

	public int CashIn(Friend friend, int max)
	{
		return 0;
	}

	public int CashInAll(int maxPerFriend)
	{
		return 0;
	}

	private static string GetSaveDataPath()
	{
		return null;
	}

	private void OnRemoteNotificationsEnabled(string deviceToken, string oldDeviceToken)
	{
	}

	[UsedImplicitly]
	private void Awake()
	{
	}

	private void AttemptRelogin()
	{
	}

	[UsedImplicitly]
	private void OnApplicationFocus(bool focus)
	{
	}

	[UsedImplicitly]
	private void OnApplicationPause(bool pause)
	{
	}

	[UsedImplicitly]
	private void OnApplicationQuit()
	{
	}

	private void InitAchievements()
	{
	}

	public void ReportAchievement(string achievementId, float percentCompleted)
	{
	}

	private static string GetRandomIdentifier()
	{
		return null;
	}

	public static string GetChecksum(string data)
	{
		return null;
	}

	private static string GetChecksum(params string[] data)
	{
		return null;
	}

	public static IEnumerator WWWRequestCoroutine(WWWComplete onWWWComplete, string relativeUrl, object cookie, params string[] postItems)
	{
		return null;
	}

	private void FireAndForgetUnregisterDevice(string token)
	{
	}

	private void UnregisterDevice(Action<bool> completionHandler)
	{
	}

	private void WWWUnregisterDeviceCompleted(WWWRequestResult result, string output, object cookie)
	{
	}

	private void RegisterUser(Action<bool> registerUserCompleted)
	{
	}

	private int GetCurrentRank()
	{
		return 0;
	}

	private void FetchRegisterUserParams(out string fbid, out string gcid, out string deviceToken, out string bundleVersion, out string highestScore, out string registerUserData, out string timezone, out string locale)
	{
		fbid = null;
		gcid = null;
		deviceToken = null;
		bundleVersion = null;
		highestScore = null;
		registerUserData = null;
		timezone = null;
		locale = null;
	}

	private void WWWRegisterUserCompleted(WWWRequestResult result, string output, object cookie)
	{
	}

	private string GetFBListAsStringAndSaveAsPreConsolidated()
	{
		return null;
	}

	private void ConsolidateFriends(Action<bool> consolidateFriendsCompleted)
	{
	}

	private void WWWConsolidateFriendsCompleted(WWWRequestResult result, string output, object cookie)
	{
	}

	public void ReportScore(int newScore, bool isNewHighscore)
	{
	}

	private void WWWReportScoreCompleted(WWWRequestResult result, string output, object cookie)
	{
	}

	private TimeSpan GetForceReportScoreTimeSpan()
	{
		return default;
	}

	public void UpdateFriendScores(Action<bool> updateFriendsScoresCompleted)
	{
	}

	private void WWWUpdateFriendScoresCompleted(WWWRequestResult result, string output, object cookie)
	{
	}

	public string GetNameForRelation(Friend friend)
	{
		return null;
	}

	public void Poke(Friend friend)
	{
	}

	public void SetPokeFirstTime(Friend friend)
	{
	}

	public void BragNotify(int oldScore, List<Friend> friends)
	{
	}

	public void AnnounceToFriends(int relationsMask)
	{
	}

	private static string GetDeviceTypeString()
	{
		return null;
	}

	public void UpdateRemoteNotificationControl(bool newValue)
	{
	}

	public bool AreFacebookFriendsConsolidated()
	{
		return false;
	}

	public static void LogError(string msg, UnityEngine.Object context = null)
	{
	}

	public static void LogWarning(string msg, UnityEngine.Object context = null)
	{
	}

	public static void Log(string msg, UnityEngine.Object context = null)
	{
	}
}
