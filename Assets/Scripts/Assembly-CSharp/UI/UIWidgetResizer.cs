using UnityEngine;

namespace UI
{
	public class UIWidgetResizer : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _anchorBackground;

		private const int PIXELS_OUTSIDE_THE_BACKGROUND = 84;

		private void OnEnable()
		{
		}

		public void AdjustAnchorBackgroundToResolution()
		{
		}
	}
}
