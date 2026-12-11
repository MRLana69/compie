using SYBO.Common;

namespace SYBO.Subway.State
{
	[EasyScriptableObject]
	public class LegacyEventLibrary : ScriptableObjectSystem
	{
		public EventChannel Initialized;

		public EventChannel GameCountdownStarted;

		public EventChannel PlayerStartedRun;

		public EventChannel GameStartedRun;

		public EventChannel PlayerStartedRevive;

		public EventChannel PlayerStartedReviveAd;

		public EventChannel GameReviveAdWatchSuccess;

		public EventChannel GameReviveAdWatchFailure;

		public EventChannel CharacterDied;

		public EventChannel PlayerRevived;

		public EventChannel GameUnpaused;

		public EventChannel PlayerPausedRun;

		public EventChannel PlayerUnpausedRun;

		public EventChannel GamedEndedRun;

		public EventChannel PlayerQuitRun;

		public EventChannel StartBeingMoved;

		public EventChannel EndBeingMoved;

		public EventChannel PlayerGetCurrencyPause;

		public EventChannel PlayerGetCurrencyUnpause;

		public EventChannel HoverboardEnabled;

		public EventChannel RunStatePlayEntered;

		public EventChannel BackHandling;

		public EventChannel StopAllGameAudio;

		public EventChannel PlayBagOpenAudioEvent;

		public EventChannel PlayNewHighScoreEvent;

		public EventChannel PlayUnlockTierEvent;

		public EventChannel PlayPlingAudioEvent;

		public EventChannel PlayGuiTapAudioEvent;

		public EventChannel SeasonTokenPickedUp;

		public EventChannel PopMultiplier;

		public EventChannelFloat PlayCoinsCountup;

		public EventChannel StopCoinsCountup;

		public EventChannelFloat PlayKeysCountup;

		public EventChannel StopKeysCountup;

		public EventChannel MainMenuFullyShown;

		public EventChannel SkipMissionEvent;

		public EventChannel BoostersOpenWindow;

		public BoxOpenedEventChannel BoxOpenedEvent;

		public EventChannel OnRewardMultiplier;

		public EventChannelUserWarning UserWarning;

		public EventChannelString GenericDropdownShow;

		public EventChannel DoubleCoinsEnabled;

		public EventChannel DoubleJumpEnabled;

		public EventChannel RandomBoardEnabled;

		public EventChannel PlusTenScoreMultiplierEnabled;

		public EventChannel Score2XPickedUp;

		public EventChannel MagnetPickedUp;

		public EventChannel SneakersPickedUp;

		public EventChannel DebugTriggerAllMysteryPowerups;

		public EventChannel DisplayFreshMoves;

		public EventChannel DisplayDoubleTapForHoverboard;

		public EventChannel DisplayYouRock;

		public EventChannel HeadstartEndedEvent;

		public EventChannel BoostersOpenWindowEvent;

		public EventChannel JetpackStarted;

		public EventChannel PogostickStarted;
	}
}
