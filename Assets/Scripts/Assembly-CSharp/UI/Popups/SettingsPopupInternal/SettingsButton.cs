using System;
using JetBrains.Annotations;
using UI.Breadcrumbs;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups.SettingsPopupInternal
{
	public class SettingsButton : MonoBehaviour
	{
		public class SettingsButtonPayload
		{
			public Action<UILabel> setTitle;

			public Action<UILabel> setDescription;

			public string descriptionID;

			public Action onClick;

			public Action<GameObject> setOfflineIndicator;

			public string iconName;

			public Vector3 iconOffset;

			public Breadcrumb.BreadcrumbEvent[] breadcrumbEvents;

			public Func<bool> shouldDisable;

			public Action<UISprite> setIcon;
		}

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UISprite _offIndicatorIcon;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private Layout _layout;

		[SerializeField]
		private Breadcrumb _breadcrumb;

		[SerializeField]
		private UISprite _disableOverlay;

		[SerializeField]
		private Collider _buttonCollider;

		private SettingsButtonPayload _payload;

		private bool buttonDisabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void InitButton(SettingsButtonPayload payload)
		{
		}

		[UsedImplicitly]
		public void OnClick()
		{
		}

		private void SetupButton()
		{
		}

		public void Refresh()
		{
		}

		private void OnEnable()
		{
		}
	}
}
