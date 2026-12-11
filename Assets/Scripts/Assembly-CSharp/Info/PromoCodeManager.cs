using System;
using System.Collections.Generic;
using Kiloo.Common.Backend.CodeRedemption;
using Kiloo.Common.Utility;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace Info
{
	public class PromoCodeManager
	{
		private class PromoCodeData
		{
			public string appVersion { get; set; }

			public string codeId { get; set; }

			public bool testCode { get; set; }

			public bool restoration { get; set; }

			public string[] boardIds { get; set; }

			public string keys { get; set; }

			public string coins { get; set; }

			public string[] characterIds { get; set; }
		}

		private class CelebrationData
		{
			public CelebrationRewardType rewardType { get; set; }

			public UpgradeType upgradeType { get; set; }

			public int amount { get; set; }

			public UnlockItemSource unlockItemSource { get; set; }

			public Characters.CharacterId characterId { get; set; }

			public Boards.BoardId boardId { get; set; }

			public CelebrationRewardOrigin origin { get; set; }
		}

		private static PromoCodeManager _instance;

		private const string BASE_URL = "https://coderedemption.kiloo-games.com";

		private IJsonSerializer _jsonSerializer;

		private ICodeRedemptionServer<PromoCodeData> _codeRedemptionServer;

		private string _code;

		private Action<int> _showErrorCode;

		private Coroutine _getPayloadRoutine;

		private const string RESTORATION = "Restoration";

		private const string PROMOTIONAL = "Promotional";

		public int restoredNumberOfCharacters;

		public int restoredNumberOfKeys;

		public int restoredNumberOfCoins;

		public int restoredNumberOfBoards;

		private const int NO_CODE_ENTERED = 0;

		private const int UPDATE_APP_ERROR = 100;

		private const int CONTACT_SUPPORT_ERROR = 101;

		private const int CONTENT_ALREADY_OWNED = 102;

		private const int TRY_AGAIN_ERROR = 7000;

		private const int CODE_DOES_NOT_EXIST = 7004;

		private const int CODE_ALREADY_USED = 7007;

		public Action<object, PromoCodeEventArgs> promoCodeUsed { get; set; }

		public static PromoCodeManager instance => null;

		public void StopGetRoutine()
		{
		}

		public void ActivateCode(string code, Action<int> errorCode)
		{
		}

		private bool IsAppVersionHighEnough(string version)
		{
			return false;
		}

		private void GetPayloadAsync()
		{
		}

		private string[] SplitErrorMessage(string errorMessage)
		{
			return null;
		}

		private bool PromoCodeIsUsed()
		{
			return false;
		}

		private void SavePromoCode()
		{
		}

		private bool PromoCodeIdIsUsed(PromoCodeData payload)
		{
			return false;
		}

		private void SavePromoCodeId(PromoCodeData payload)
		{
		}

		private void PostPayloadConfirmationAsync()
		{
		}

		private bool ProcessPayload(PromoCodeData payload)
		{
			return false;
		}

		private void UnlockCharacters(List<Characters.CharacterId> charactersToUnlock)
		{
		}

		private void UnlockBoards(List<Boards.BoardId> boardsToUnlock)
		{
		}

		private bool PrepareRestorationContent(PromoCodeData payload)
		{
			return false;
		}

		private List<Boards.BoardId> ValidateBoardIds(string[] boardStrings)
		{
			return null;
		}

		private List<Characters.CharacterId> ValidateCharacterIds(string[] characterStrings)
		{
			return null;
		}

		private void SetupCharacterCelebration(List<Characters.CharacterId> charactersToUnlock)
		{
		}

		private void SetupBoardCelebration(List<Boards.BoardId> boardsToUnlock)
		{
		}

		private bool PrepareCelebrationScreens(PromoCodeData payload)
		{
			return false;
		}

		private void PromoCodeErrorLogging(string errorType, string errorCourse)
		{
		}

		private void PromoCodeConfirmationLogging(string value)
		{
		}

		private void PromoCodeUsedFlurryLogging(bool restoration, int numOfCharacters, int numOfBoards, int numOfCoins, int numOfKeys)
		{
		}

		private void SetupCelebrationScreen(CelebrationData celebrationData)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
