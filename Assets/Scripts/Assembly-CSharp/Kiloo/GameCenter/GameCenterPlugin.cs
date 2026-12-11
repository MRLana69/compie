using System;
using System.Collections;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.GameCenter
{
	public class GameCenterPlugin : MonoBehaviour
	{
		public struct Player
		{
			public string playerID;

			public string alias;

			public string displayName;

			public bool isFriend;
		}

		public struct LocalPlayer
		{
			public string playerID;

			public string alias;

			public string displayName;

			public bool underage;

			public bool authenticated;
		}

		public struct Score
		{
			public string playerID;

			public int rank;

			public long value;

			public string formattedValue;

			public DateTime date;

			public ulong context;
		}

		public class Leaderboard
		{
			public string category;

			public int rangeBegin;

			public int rangeCount;

			public LeaderboardPlayerScope playerScope;

			public LeaderboardTimeScope timeScope;

			public Score localPlayerScore;

			public Score[] scores;

			public string groupIdentifier;

			public uint maxRange;

			public string title;
		}

		public class Achievement
		{
			public string identifier;

			public float percentComplete;

			public DateTime lastReportedDate;

			public bool complete => false;
		}

		public class AchievementDescription
		{
			public string identifier;

			public string title;

			public string unachievedDescription;

			public string achievedDescription;

			public int maximumPoints;

			public bool replayable;

			public bool hidden;

			public string groupIdentifier;
		}

		public enum PhotoSize
		{
			Small = 0,
			Normal = 1
		}

		public enum ShowViewState
		{
			Default = -1,
			LeaderBoards = 0,
			Achievements = 1,
			Challenges = 2
		}

		public enum LeaderboardTimeScope
		{
			Today = 0,
			Week = 1,
			AllTime = 2
		}

		public enum LeaderboardPlayerScope
		{
			Global = 0,
			FriendsOnly = 1
		}

		public delegate void AuthenticateHandler(bool hasLoginView, int errorCode, string error);

		public delegate void GenerateIdentityVerificationSignatureCompletionHandler(string publicKeyUrl, byte[] signature, byte[] salt, ulong timestamp, string error);

		public delegate void LoadFriendsCompletionHandler(string[] friends, string error);

		public delegate void LoadPlayersCompletionHandler(Player[] players, string error);

		public delegate void LoadPhotoCompletionHandler(string playerID, Texture2D photo, string error);

		private delegate void InternalLoadPhotoCompletionHandler(int imgWidth, int imgHeight, string error);

		public delegate void ViewDismissedHandler(ShowViewState viewState, string leaderboardCategory, LeaderboardTimeScope leaderboardTimeScope);

		public delegate void RequestCompleteHandler(string error);

		public delegate void LoadLeaderboardCompletionHandler(Leaderboard leaderboard, string error);

		public delegate void LoadAchievementsCompletionHandler(Achievement[] achievements, string error);

		public delegate void LoadAchievementDescriptionsCompletionHandler(AchievementDescription[] achievements, string error);

		[UsedImplicitly]
		private class GenerateIdentityVerificationSignatureResult
		{
			public int context;

			public string publicKeyUrl;

			public string signature;

			public string salt;

			public ulong timestamp;

			public string error;
		}

		private const char SEPARATION_CHAR = '|';

		private const string ESCAPED_SEPARATION_CHAR = "&#124;";

		private bool _hasLoginView;

		private bool _initialAuthenticationComplete;

		private ViewDismissedHandler _viewDismissedHandler;

		private static GameCenterPlugin _instance;

		[CompilerGenerated]
		private static AuthenticateHandler m_authenticationEvent;

		public static bool isSupported => false;

		public static bool hasLoginView => false;

		public static bool initialAuthenticationComplete => false;

		public static event AuthenticateHandler authenticationEvent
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

		private static void _GameCenterInit(string gameObject)
		{
		}

		private static void _GameCenterShowLoginView()
		{
		}

		private static void _GameCenterGetLocalPlayer(ref LocalPlayer localPlayer)
		{
		}

		private static void _GameCenterGenerateIdentityVerificationSignature(int handlerContext)
		{
		}

		private static void _GameCenterLoadFriends(int handlerContext)
		{
		}

		private static void _GameCenterLoadPlayers(string playerIDs, int handlerContext)
		{
		}

		private static void _GameCenterLoadPhoto(string playerID, int size, int handlerContext)
		{
		}

		private static bool _GameCenterArePhotosSupported()
		{
			return false;
		}

		private static bool _GameCenterGetPhotoPixels(int context, int width, int height, IntPtr pixels)
		{
			return false;
		}

		private static void _GameCenterShowView(int viewState, string leaderboardCategory, int leaderboardTimeScope)
		{
		}

		private static void _GameCenterReportScore(string category, long scoreValue, ulong scoreContext, int handlerContext)
		{
		}

		private static void _GameCenterLoadLeaderboard(string category, int playerScope, int timeScope, int rangeBegin, int rangeCount, int handlerContext)
		{
		}

		private static void _GameCenterLoadLeaderboardForIDs(string category, string playerIDs, int timeScope, int handlerContext)
		{
		}

		private static void _GameCenterReportAchievement(string achievementID, float percentComplete, int showsCompletionBanner, int handlerContext)
		{
		}

		private static void _GameCenterReportAchievements(string interleavedAchievements, int showsCompletionBanner, int handlerContext)
		{
		}

		private static void _GameCenterLoadAchievements(int handlerContext)
		{
		}

		private static void _GameCenterLoadAchievementDescriptions(int handlerContext)
		{
		}

		private static void _GameCenterResetAchievements(int handlerContext)
		{
		}

		public static void Init()
		{
		}

		public static void ShowLoginView()
		{
		}

		public static LocalPlayer GetLocalPlayer()
		{
			return default;
		}

		public static void GetLocalPlayer(ref LocalPlayer player)
		{
		}

		public static void GenerateIdentityVerificationSignature([CanBeNull] GenerateIdentityVerificationSignatureCompletionHandler completionHandler)
		{
		}

		public static Coroutine GenerateIdentityVerificationSignature([NotNull] GameCenterGenerateIdentityVerificationSignatureRequest request)
		{
			return null;
		}

		private static IEnumerator GenerateIdentityVerificationSignatureCoroutine([NotNull] GameCenterGenerateIdentityVerificationSignatureRequest request)
		{
			return null;
		}

		public static void LoadFriends([CanBeNull] LoadFriendsCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadFriends([NotNull] GameCenterLoadFriendsRequest request)
		{
			return null;
		}

		private static IEnumerator LoadFriendsCoroutine([NotNull] GameCenterLoadFriendsRequest request)
		{
			return null;
		}

		public static void LoadPlayers([NotNull] string[] playerIDs, [CanBeNull] LoadPlayersCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadPlayers([NotNull] GameCenterLoadPlayersRequest request)
		{
			return null;
		}

		private static IEnumerator LoadPlayersCoroutine([NotNull] GameCenterLoadPlayersRequest request)
		{
			return null;
		}

		public static bool ArePhotosSupported()
		{
			return false;
		}

		public static void LoadPhoto([NotNull] string playerID, PhotoSize size, int textureWidth, int textureHeight, [CanBeNull] LoadPhotoCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadPhoto([NotNull] GameCenterLoadPhotoRequest request)
		{
			return null;
		}

		private static IEnumerator LoadPhotoCoroutine([NotNull] GameCenterLoadPhotoRequest request)
		{
			return null;
		}

		public static void ShowView(ShowViewState viewState, [CanBeNull] string leaderboardCategory = null, LeaderboardTimeScope leaderboardTimeScope = LeaderboardTimeScope.AllTime, [CanBeNull] ViewDismissedHandler viewDismissedHandler = null)
		{
		}

		public static void ReportScore(string category, long scoreValue, ulong scoreContext, [CanBeNull] RequestCompleteHandler completionHandler)
		{
		}

		public static Coroutine ReportScore([NotNull] GameCenterReportScoreRequest request)
		{
			return null;
		}

		public static void LoadLeaderboard([CanBeNull] string category, LeaderboardPlayerScope playerScope, LeaderboardTimeScope timeScope, int rangeBegin, int rangeCount, [CanBeNull] LoadLeaderboardCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadLeaderboard([NotNull] GameCenterLoadLeaderboardRequest request)
		{
			return null;
		}

		private static IEnumerator LoadLeaderboardCoroutine([NotNull] GameCenterLoadLeaderboardRequest request)
		{
			return null;
		}

		public static void LoadLeaderboardForIDs([CanBeNull] string category, [NotNull] string[] playerIDs, LeaderboardTimeScope timeScope, [CanBeNull] LoadLeaderboardCompletionHandler completionHandler)
		{
		}

		public static void ReportAchievement([NotNull] string identifier, float percentComplete, bool showsCompletionBanner, [CanBeNull] RequestCompleteHandler completionHandler)
		{
		}

		public static void ReportAchievement([NotNull] Achievement achievement, bool showsCompletionBanner, [CanBeNull] RequestCompleteHandler completionHandler)
		{
		}

		public static void ReportAchievements([NotNull] Achievement[] achievements, bool showsCompletionBanner, [CanBeNull] RequestCompleteHandler completionHandler)
		{
		}

		public static Coroutine ReportAchievements([NotNull] GameCenterReportAchievementsRequest request)
		{
			return null;
		}

		public static void LoadAchievements([CanBeNull] LoadAchievementsCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadAchievements(GameCenterLoadAchievementsRequest request)
		{
			return null;
		}

		private static IEnumerator LoadAchievementsCoroutine([NotNull] GameCenterLoadAchievementsRequest request)
		{
			return null;
		}

		public static void LoadAchievementDescriptions([CanBeNull] LoadAchievementDescriptionsCompletionHandler completionHandler)
		{
		}

		public static Coroutine LoadAchievementDescriptions([NotNull] GameCenterLoadAchievementDescriptionsRequest request)
		{
			return null;
		}

		private static IEnumerator LoadAchievementDescriptionsCoroutine([NotNull] GameCenterLoadAchievementDescriptionsRequest request)
		{
			return null;
		}

		public static void ResetAchievements([CanBeNull] RequestCompleteHandler completionHandler)
		{
		}

		public static Coroutine ResetAchievements([NotNull] GameCenterRequest request)
		{
			return null;
		}

		private static IEnumerator RequestCoroutine([NotNull] GameCenterRequest request, [NotNull] Action<RequestCompleteHandler> requestFunction)
		{
			return null;
		}

		[UsedImplicitly]
		private void OnGameCenterAuthenticationEvent(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterGenerateIdentityVerificationSignatureComplete(string json)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadFriendsComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadPlayersComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadPhotoComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterRequestComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadLeaderboardComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadAchievementsComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterLoadAchievementDescriptionsComplete(string param)
		{
		}

		[UsedImplicitly]
		private void OnGameCenterViewDismissed(string param)
		{
		}

		private static string UnescapeResultString(string s)
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
