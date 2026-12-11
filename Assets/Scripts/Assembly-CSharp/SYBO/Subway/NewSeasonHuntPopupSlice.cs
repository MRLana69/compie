using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class NewSeasonHuntPopupSlice : Slice
	{
		[SerializeField]
		private TextMeshProUGUI _cityText;

		[SerializeField]
		private ImageLoader _imageLoader;

		public override void PrepareShow()
		{
		}
	}
}
