using System;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Screens
{
	public abstract class UIScreen : MonoBehaviour
	{
		[UsedImplicitly]
		[SerializeField]
		public bool showOldFooterSection;

		[SerializeField]
		protected GameObject _footerPrefab;

		[SerializeField]
		protected int _selectedFooterButton;

		protected UIFooterHandler _footerHandler;

		private bool _footerInitialized;

		private bool _isActive;

		private string _screenShowFlurryEventName;

		[NonSerialized]
		public string screenName;

		protected const float DEFAULT_OFFSET_POPUP = -13f;

		public bool isActive => false;

		public string parentScreen { protected get; set; }

		protected virtual float screenOffset => 0f;

		public void InitializeScreen()
		{
		}

		protected virtual void Init()
		{
		}

		public void ShowIfInactive()
		{
		}

		public void HideIfActive()
		{
		}

		private void PreInit()
		{
		}

		private void PreShow()
		{
		}

		private void PostHide()
		{
		}

		protected virtual void Show()
		{
		}

		protected virtual void Hide()
		{
		}

		public virtual string GetFlurryName()
		{
			return null;
		}

		public virtual void LoseFocus()
		{
		}

		public virtual void GainFocus()
		{
		}

		public virtual void AdjustToResolution()
		{
		}

		public virtual bool BlocksCelebrationPopup()
		{
			return false;
		}

		public virtual bool ShouldShowTopBar()
		{
			return false;
		}

		public virtual void BackButtonPressed()
		{
		}

		protected float CalculateCenterOffsetFromTopOffset(float desiredTopOffset)
		{
			return 0f;
		}

		private void InitFooter()
		{
		}

		public static bool IsScreenHeightOutOfProportion()
		{
			return false;
		}

		protected GameObject InitializeCoinbox(UIWidget widgetAnchor, bool fundsEnabled, bool coinsEnabled, bool keysEnabled, float xOffset = 0f, float yOffset = 0f, float zOffset = 0f)
		{
			return null;
		}

		protected void UpdateCoinboxPosition(GameObject coinbox, UIWidget widgetAnchor, float xOffset = 0f, float yOffset = 0f, float zOffset = 0f)
		{
		}
	}
}
