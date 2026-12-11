using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class WordyWeekendPanel : DailyEventPanel
	{
		private class HuntCharacterInfo
		{
			private readonly Animator _imageAnimator;

			private readonly CharacterOutfitIdentifier _assetId;

			private bool _loadingCancelled;

			private HuntCharacterPosition _position;

			public string CharacterId { get; }

			public MenuCharacter MenuCharacter { get; }

			public RenderImage RenderImage { get; }

			public HuntCharacterPosition Position
			{
				get
				{
					return HuntCharacterPosition.Active;
				}
				set
				{
				}
			}

			public HuntCharacterInfo(string characterId, CharacterOutfitIdentifier assetId, MenuCharacter menuCharacter, RenderImage renderImage)
			{
			}

			public void Initialize()
			{
			}

			public void LoadCharacter()
			{
			}

			public void CancelLoading()
			{
			}

			private void HandleLoadSuccess()
			{
			}

			private void HandleLoadError()
			{
			}

			private void SetAnimationState(HuntCharacterPosition position)
			{
			}
		}

		private enum HuntCharacterPosition
		{
			Past = -2,
			Previous = -1,
			Active = 0,
			Next = 1,
			Future = 2
		}

		[SerializeField]
		private GameObject _characterHuntDisplay;

		[SerializeField]
		private WordHuntStateWidget _characterHuntState;

		[SerializeField]
		private GameObject _characterSkipGroup;

		[SerializeField]
		private GameObject _characterSkipKeys;

		[SerializeField]
		private PriceDisplay _characterSkipPriceDisplay;

		[SerializeField]
		private GameObject _characterSkipAds;

		[SerializeField]
		private AdsButtonWidget _characterSkipAdsButton;

		[SerializeField]
		private List<RenderImage> _characterRenderImages;

		[SerializeField]
		private GameObject _previousCompletedCheck;

		[SerializeField]
		private List<MenuCharacter> _huntCharacters;

		[SerializeField]
		private CharacterActionButtonWidget _characterButton;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private Queue<RenderImage> _freeRenderImages;

		private Queue<MenuCharacter> _freeMenuCharacters;

		private List<HuntCharacterInfo> _huntCharactersInfo;

		private bool _isAdAvailable;

		private bool _loadRequestCancelled;

		private Transform _modelsRoot;

		public override void SetData(string eventId)
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelsRoot)
		{
		}

		public override void Cleanup()
		{
		}

		private void ShowCharacterHuntDisplay()
		{
		}

		private void RefreshCharacterHuntElements()
		{
		}

		private void PrepareFutureCharacter()
		{
		}

		private void PrepareHuntCharacter(string charId, HuntCharacterPosition position)
		{
		}

		private void PrepareCharacterHuntSkip()
		{
		}

		private void UpdateHuntButton()
		{
		}

		private void UpdateSkipButtons()
		{
		}

		private void InitializeAdsButton()
		{
		}

		private void DismissAdsButton()
		{
		}

		private void HandleAdWatchSuccess()
		{
		}

		private void HandleAdWatchCancelled()
		{
		}

		private void HandleAdRequestFailure()
		{
		}

		private bool IsActiveHuntCharacterAvailable()
		{
			return false;
		}

		private bool TryGetActiveHunt(out HuntCharacterInfo active)
		{
			active = null;
			return false;
		}

		public void SkipCharacterHuntKeys()
		{
		}

		private void SkipCharacterHunt()
		{
		}
	}
}
