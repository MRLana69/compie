using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeInfoSlice : Slice
	{
		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private GameObject _defaultTopImageRoot;

		[SerializeField]
		private GameObject _cityTopImageRoot;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private GameObject _currencyAccessRoot;

		[SerializeField]
		private TextMeshProLocalized _currencyAccessText;

		[SerializeField]
		private GameObject _coinChallengeRoot;

		public override void PrepareShow()
		{
		}
	}
}
