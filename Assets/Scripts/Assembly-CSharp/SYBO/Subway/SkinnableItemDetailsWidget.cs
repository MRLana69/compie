using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class SkinnableItemDetailsWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _itemNameText;

		[SerializeField]
		private TextMeshProLocalized _skinNameText;

		[SerializeField]
		private GameObject _skinButtonsRoot;

		[SerializeField]
		protected NonConsumableItemSkinButton _skinButtonsPrefab;

		[SerializeField]
		private UIElementSpawner _uiElementSpawner;

		[SerializeField]
		protected SkinnableItemActionButton _actionButton;

		[SerializeField]
		private GameObject _eventBanner;

		[SerializeField]
		private EventNameWidget _eventName;

		[SerializeField]
		private GameObject _scoreMultiplierGroup;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		[SerializeField]
		private UITimeIndicator _offerTimer;

		[SerializeField]
		protected SYBOButton _bundleOfferButton;

		[SerializeField]
		private RectTransform _frontCanvasRoot;

		[SerializeField]
		private RectTransform[] _frontElements;

		[SerializeField]
		private GameObject _loadingState;

		[SerializeField]
		private GameObject[] _loadingCompletedStateElements;

		[SerializeField]
		private GameObject _loadingFailedState;

		[SerializeField]
		private CrewMultiplierWidget _crewMultiplierWidget;

		[CompilerGenerated]
		private Action<string> m_OnSelectionSkinChanged;

		public float _yOffset;

		protected NonConsumableItemSkinButton[] _skinButtons;

		public abstract ISkinnableItem Item { get; set; }

		protected abstract TemporaryMultiplierType MultiplierType { get; }

		public bool IsLoaded { get; protected set; }

		protected abstract string ProductGroupId { get; }

		public string SelectedSkin { get; set; }

		protected NonConsumableItemSkinButton SelectedSkinButton { get; set; }

		public event Action<string> OnSelectionSkinChanged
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

		protected virtual void OnEnable()
		{
		}

		private IEnumerator Start()
		{
			return null;
		}

		protected virtual void OnDisable()
		{
		}

		private void MoveElementsToFrontCanvas()
		{
		}

		private void SetFrontCanvasActive(bool active)
		{
		}

		public void DisplayItem(ISkinnableItem item, string selectedSkinId = null, bool forceRebuild = false)
		{
		}

		public virtual void SetVisible(bool visible)
		{
		}

		protected virtual void Populate()
		{
		}

		private void ShowCrewMultiplier()
		{
		}

		protected virtual int GetCrewMultiplierForItem()
		{
			return 0;
		}

		private void SpawnSkinButtons()
		{
		}

		private void HideSkinButtons()
		{
		}

		protected virtual void BuildSkinButton(NonConsumableItemSkinButton button, int index)
		{
		}

		public virtual void Refresh()
		{
		}

		protected virtual void LoadAndShowItem()
		{
		}

		protected virtual void CleanupLoadedItem()
		{
		}

		protected abstract string GetLocalizedItemName();

		protected abstract string GetLocalizedSkinName();

		protected virtual void ShowSkinDetails(string skinId)
		{
		}

		protected virtual void HandleSkinButtonSelected(NonConsumableItemSkinButton skinButton)
		{
		}

		protected virtual bool ShouldShowSkinName(string skinId)
		{
			return false;
		}

		protected virtual string GetCurrentEventId()
		{
			return null;
		}

		protected virtual void UpdateActionButton(string skinId)
		{
		}

		private void ShowEventBanner()
		{
		}

		protected void ShowPromotionElements()
		{
		}

		protected void HideEventAndPromotionElements()
		{
		}

		private void ShowOfferTimer(string timeSlotId)
		{
		}

		private void ShowOfferTimer(DateTime endTime)
		{
		}

		protected void NotifyLoadingStarted()
		{
		}

		protected virtual void NotifyLoadingCompleted(bool success)
		{
		}
	}
}
