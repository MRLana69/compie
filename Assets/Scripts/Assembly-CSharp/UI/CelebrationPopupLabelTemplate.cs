using Info;
using Missions;
using SYBO.Subway.Info;
using UI.Generic.Layout;
using UI.Popups.BoardBundlePopupInternal;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace UI
{
	public class CelebrationPopupLabelTemplate : MonoBehaviour
	{
		public UILabel bigLabel;

		public UILabel subLabel;

		[SerializeField]
		private GameObject normalStateGO;

		[SerializeField]
		private GameObject megaJackpotStateGO;

		[SerializeField]
		private GameObject awardStateGO;

		[SerializeField]
		private GameObject topRunStateGO;

		[SerializeField]
		private GameObject characterEventStateGO;

		[SerializeField]
		private GameObject doubleUpEventStateGO;

		[SerializeField]
		private GameObject boardThemesObjct;

		[SerializeField]
		private UILabel jackpotBigLabel;

		[SerializeField]
		private UILabel jackpotSubLabel;

		[SerializeField]
		private UILabel awardTopDescriptionLabel;

		[SerializeField]
		private UILabel awardBigLabel;

		[SerializeField]
		private UILabel awardBottomDescriptionLabel;

		[SerializeField]
		private UILabel doubleUpTitleLabel;

		[SerializeField]
		private UILabel doubleUpSubLabel;

		public UILabel doubleUpItemLabel;

		[SerializeField]
		private UILabel doubleUpDescribtionLabel;

		[SerializeField]
		private UILabel topRunTopDescriptionLabel;

		[SerializeField]
		private UILabel topRunBigLabel;

		[SerializeField]
		private UILabel topRunScore;

		[SerializeField]
		private UILabel topRunWeekNr;

		[SerializeField]
		private UILabel topRunCountry;

		[SerializeField]
		private UISprite topRunCountryFlag;

		[SerializeField]
		private Layout _topRunCountryLayout;

		[SerializeField]
		private UILabel topRunCheckMarkText;

		[SerializeField]
		private UILabel characterEventWordNumber;

		[SerializeField]
		private UILabel characterEventWordNumberShadow;

		[SerializeField]
		private UILabel characterEventWord;

		[SerializeField]
		private HorizontalLayout themeLayout;

		[SerializeField]
		private BundleIcon bundleIcon1;

		[SerializeField]
		private BundleIcon bundleIcon2;

		public float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void OnEnable()
		{
		}

		public void Init(int backgroundDepth)
		{
		}

		public void SetupPowerup(UpgradeType upgrade, int amount, bool doubled = false)
		{
		}

		public void SetupCoins()
		{
		}

		public void UpdateCoins(int amount, bool isMegaJackpot = false, bool doubled = false)
		{
		}

		public void SetupKeys(int amount, bool doubled = false)
		{
		}

		public void SetupToken(Characters.CharacterId characterId, int amount, bool doubled = false)
		{
		}

		public void SetupTrophy(Trophies.Trophy trophy)
		{
		}

		public void SetupMedal()
		{
		}

		public void SetupCharacter(string charName)
		{
		}

		public void SetupSpecialBoard(string boardName)
		{
		}

		public void SetupBoardBundle(Boards.BoardId boardID, HoverboardThemes.HoverboardTheme theme1, HoverboardThemes.HoverboardTheme theme2)
		{
		}

		public void SetupEventSpecialBoard(string boardName)
		{
		}

		public void SetupAward(string awardTitle, int rewardAmount, AwardTierType type)
		{
		}

		public void SetupTopRun(int score, int rank, int weekNumber)
		{
		}

		public void SetupMultiply(CelebrationReward reward)
		{
		}

		public void SetupCharacterWordEvent(int wordNumber, string word)
		{
		}

		private string GetEventLabelPrefix()
		{
			return null;
		}

		private string _GetPowerupLabel(UpgradeType type, int amount)
		{
			return null;
		}

		private string _GetTrophyLabel(Trophies.Trophy trophy)
		{
			return null;
		}

		private string _GetCoinsLabel(int amount)
		{
			return null;
		}

		private string _GetKeysLabel(int amount)
		{
			return null;
		}

		private void SetMaxLineCountNicely(UILabel label, int maxLineCount)
		{
		}
	}
}
