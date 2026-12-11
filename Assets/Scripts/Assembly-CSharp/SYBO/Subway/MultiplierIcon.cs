using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class MultiplierIcon : MonoBehaviour
	{
		[CompilerGenerated]
		private Action m_OnAnimationDone;

		[SerializeField]
		private Image _secondaryMultiplierIcon;

		[SerializeField]
		private Image _animatedIcon;

		[SerializeField]
		private UIAnimation _uiAnimation;

		[SerializeField]
		private TextMeshProUGUI _animatedStarText;

		[SerializeField]
		private ParticleSystem _particleSystem;

		[SerializeField]
		private GameObject _flyToAnimationRoot;

		private Slice _multiplierRewardSlice;

		public event Action OnAnimationDone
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

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnProfileMerged(ProfileModel model)
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void HandlePurchaseComplete(ProductData productData)
		{
		}

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier outfit)
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard board)
		{
		}

		private void Refresh()
		{
		}

		public void TriggerFlyToAnimation(int amount, ScoreMultiplierType type)
		{
		}

		private IEnumerator SetTextDelayed(int amount)
		{
			return null;
		}

		private void HandleAnimationDone()
		{
		}
	}
}
