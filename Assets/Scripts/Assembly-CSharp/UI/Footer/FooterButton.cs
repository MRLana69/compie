using System;
using JetBrains.Annotations;
using UI.Breadcrumbs;
using UnityEngine;

namespace UI.Footer
{
	public class FooterButton : MonoBehaviour
	{
		public class FooterPayload
		{
			public Action clicked;

			public string iconName;

			public ButtonColorScheme colorScheme;

			public int width;

			public string title;

			public Breadcrumb.BreadcrumbEvent[] breadcrumbEvents;

			public Vector3 iconOffset;
		}

		[SerializeField]
		private UIWidget _baseWidget;

		[SerializeField]
		private Collider _collider;

		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private UISprite _overlay;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private Breadcrumb _breadcrumb;

		private FooterPayload _payload;

		public void Init(FooterPayload payload)
		{
		}

		public void SetSelectedState(bool selected)
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}

		[UsedImplicitly]
		private void OnPress(bool pressed)
		{
		}
	}
}
