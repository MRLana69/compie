using SYBO.Ads.Adapter;
using SYBO.Components.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AdAdapterToggle : SYBOButton
	{
		[SerializeField]
		private Image _toggleImage;

		[SerializeField]
		private AdAdapter _adapter;

		[SerializeField]
		private Sprite _enableSprite;

		[SerializeField]
		private Sprite _disableSprite;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAdapterSegmentChanged(AdAdapter adapter)
		{
		}

		private void UpdateToggleState()
		{
		}

		protected override void Clicked()
		{
		}
	}
}
