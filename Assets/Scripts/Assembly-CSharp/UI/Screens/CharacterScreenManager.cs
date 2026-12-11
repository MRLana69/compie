using System;
using System.Runtime.CompilerServices;
using SYBO.Subway.Info;

namespace UI.Screens
{
	public class CharacterScreenManager
	{
		public enum CharacterPurchaseInitiator
		{
			none = 0,
			characterScreen = 1,
			characterNameEvent = 2,
			limitedCharacterPopup = 3,
			BirthdayCharacterComeback = 4
		}

		private static CharacterScreenManager _instance;

		private bool _purchaseInProgress;

		private bool _facebookLoginRunning;

		private CharacterPurchaseInitiator _characterPurchaseInitiator;

		[CompilerGenerated]
		private static Action<Characters.CharacterId, int> m_characterUnlocked;

		[CompilerGenerated]
		private static Action m_characterUnlockedFailure;

		[CompilerGenerated]
		private static Action m_onCharacterSelected;

		[CompilerGenerated]
		private static Action m_onFacebookStatusChanged;

		public Characters.CharacterId currentlyShownCharacter { get; set; }

		public int currentlyShownThemeIndex { get; set; }

		public static CharacterScreenManager Instance => null;

		public static event Action<Characters.CharacterId, int> characterUnlocked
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

		public static event Action characterUnlockedFailure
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

		public static event Action onCharacterSelected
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

		public static event Action onFacebookStatusChanged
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

		private CharacterScreenManager()
		{
		}

		public void PurchaseCharacter(CharacterPurchaseInitiator initiator, Characters.CharacterId characterId, int themeIndex, int priceOverride = -1)
		{
		}

		public void PurchaseCharacterWithInapp(CharacterPurchaseInitiator initiator, Characters.CharacterId characterId)
		{
		}

		public void CharacterPurchaseSuccessful(Characters.CharacterId purchasedCharacter, int themeIndex)
		{
		}

		public void CharacterPurchaseFailure()
		{
		}

		private void OnCharacterUnlocked(Characters.CharacterId character, int outfit)
		{
		}

		public void SelectCharacter(Characters.CharacterId charId, int themeIndex)
		{
		}

		public void StartLoginToFacebook()
		{
		}

		public void OnFacebookLoginResult(bool loggedIn)
		{
		}

		private void OnFacebookLoginStopped()
		{
		}

		private void QueueFacebookFailSlideIn(Action onFinishCallback)
		{
		}

		private void FacebookStatusChanged(bool success)
		{
		}

		public void OnFacebookCharacterUnlocked()
		{
		}

		public void OnFirstPurchaseCharacterUnlocked()
		{
		}

		public bool IsFacebookLoginRunning()
		{
			return false;
		}

		public void OnFacebookLogout()
		{
		}

		public void OnCharacterScreenHide()
		{
		}

		public Characters.CharacterId? GetCharacterTypeActiveInEvent()
		{
			return null;
		}

		public int GetLastSelectedThemeForCharacterType(Characters.CharacterId charId)
		{
			return 0;
		}
	}
}
