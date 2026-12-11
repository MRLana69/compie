using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class InfoPopupItemWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _titleText;

		[SerializeField]
		private TextMeshProLocalized _descriptionText;

		[SerializeField]
		private GameObject _imageRoot;

		[SerializeField]
		private ImageLoader _iconLoader;

		private string _titleKey;

		private string _descriptionKey;

		public void SetData(InfoPopupItemData data)
		{
		}

		private string GetLocalizedTitle()
		{
			return null;
		}

		private string GetLocalizedDescription()
		{
			return null;
		}
	}
}
