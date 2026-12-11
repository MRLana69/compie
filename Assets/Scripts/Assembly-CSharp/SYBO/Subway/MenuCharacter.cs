using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway
{
	public class MenuCharacter : BaseCharacterDisplay
	{
		private enum PoseType
		{
			None = 0,
			Scroll = 1,
			Event = 2,
			EventBreath = 3
		}

		private readonly List<AnimatorClipInfo> _animationClipInfoData;

		[SerializeField]
		private ParticleSystem _starParticles;

		[SerializeField]
		private CharacterGraphics _characterGraphics;

		[SerializeField]
		private CharacterPropsController _propsController;

		[SerializeField]
		private CharacterEffectsController _effectController;

		[SerializeField]
		private Transform _eyeFocusPoint;

		[SerializeField]
		private bool _initializeOnStart;

		[SerializeField]
		private string _characterBundle;

		[SerializeField]
		private string _outfitId;

		[SerializeField]
		private RuntimeAnimatorController _customController;

		[SerializeField]
		private PoseType _defaultPose;

		[SerializeField]
		private MenuModelPlacement _screenPlacement;

		[SerializeField]
		private bool _useUnlockIdles;

		public Action OnInitializeComplete;

		private MenuHoverboardController[] _menuHoverboardControllers;

		private ConstrainedAnimationSelector[] _hoverboardAnimationSelectors;

		private Vector3 _defaultPosition;

		private Quaternion _defaultRotation;

		private bool _hasCachedPosition;

		private bool _usePoseAnimatorOnLoad;

		private Action _successCallbackOnLoad;

		private Action _errorCallbackOnLoad;

		private ICharacterOutfitConfig _currentOutfit;

		[CompilerGenerated]
		private Action m_OnCharacterLoaded;

		public CharacterGraphics CharacterGraphics => null;

		public CharacterPropsController PropsController => null;

		public CharacterEffectsController EffectsController => null;

		public MenuModelPlacement ScreenPlacement
		{
			get
			{
				return MenuModelPlacement.None;
			}
			set
			{
			}
		}

		public MenuBoardController BoardController => null;

		public event Action OnCharacterLoaded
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

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void SetVisible(bool visible)
		{
		}

		private void OnDestroy()
		{
		}

		public void Initialize()
		{
		}

		public void LoadCharacterOutfits(string characterId, string[] outfitIds, Action success = null, Action error = null)
		{
		}

		public void LoadCharacterOutfit(string characterId, string outfitId, Action success = null, Action error = null)
		{
		}

		public bool ShowLoadedOutfit(string outfitId, bool useOutfitAnimator = true)
		{
			return false;
		}

		public void LoadAndShowCharacter(string characterId, string outfitId, OutfitVisualMode purpose, bool useOutfitAnimator = true, Action success = null, Action error = null)
		{
		}

		private void LoadCharacter(string characterId, string outfitId, OutfitVisualMode purpose)
		{
		}

		protected override void OnAssetsLoaded(OutfitBaseConfig[] outfits)
		{
		}

		protected override void OnAssetsFailed()
		{
		}

		private void ShowLoadedOutfit(ICharacterOutfitConfig outfit)
		{
		}

		private void ShowOutfitDefault(ICharacterOutfitConfig outfit)
		{
		}

		private void CachePositionBeforeOffset()
		{
		}

		public void ShowOutfitIdles(ICharacterOutfitConfig outfit)
		{
		}

		public void ShowCustomAnimator(RuntimeAnimatorController animatorController)
		{
		}

		private void ShowDefaultPose()
		{
		}

		private void SetAnimatorTrigger(int trigger)
		{
		}

		public void TriggerTopRunCelebration()
		{
		}

		public void TriggerHighScoreAnimation()
		{
		}

		public void SetUseUnlockOutfitIdles(bool useUnlockIdles)
		{
		}

		public void TriggerUnlockOutfitIdles()
		{
		}

		public void PrepareForHoverboardPreview()
		{
		}

		public void CleanLoadRequest()
		{
		}

		public void LoadHoverboard(string boardId, string[] upgrades, Action success, Action failed)
		{
		}

		public void ShowHoverboardWithUpgrades(string[] upgrades)
		{
		}

		public void LoadAndShowHoverboard(string boardId, string[] upgrades, Action callback)
		{
		}

		public void PlayHoverboardUnlockAnimation()
		{
		}

		public void PlayHoverboardUnlockAnimation(AnimatorStateConstraints unlockAnimationConstraints, AnimatorStateConstraints idleAnimationConstraints)
		{
		}

		private IEnumerator SetUnlockTriggerDelayed()
		{
			return null;
		}

		public void PlayHoverboardPreviewAnimation()
		{
		}

		public void PlayHoverboardPreviewAnimation(string upgradeForAnimation)
		{
		}

		public void PlayHoverboardPreviewAnimation(AnimatorStateConstraints introAnimationConstraints, AnimatorStateConstraints idleAnimationConstraints, bool forceTrigger = false)
		{
		}

		public void OnEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		private void ApplyHoverboardAnimationConstraints(AnimatorStateConstraints animationStateConstraints)
		{
		}

		private bool IsPlayingIntroAnimation(string clipName)
		{
			return false;
		}

		public void SetStarParticlesActive(bool status)
		{
		}

		public void AssignEyeFocusPoint(Transform eyeFocusPoint)
		{
		}

		private void ShowShadow()
		{
		}
	}
}
