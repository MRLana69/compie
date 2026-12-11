using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class InfoPopup : Slice
	{
		[SerializeField]
		private TextMeshProLocalized _titleText;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private GameObject _speechBubbleRoot;

		[SerializeField]
		private TextMeshProLocalized _speeechBubbleText;

		[SerializeField]
		private RectTransform _itemsRoot;

		[SerializeField]
		private InfoPopupItemWidget _itemWidgetPrefab;

		private string _titleKey;

		private string _speechBubbleKey;

		public override void PrepareShow()
		{
		}

		private void Populate(InfoPopupData data)
		{
		}

		private string GetLocalizedTitle()
		{
			return null;
		}

		private string GetLocalizedSpeechBubble()
		{
			return null;
		}
	}
}
