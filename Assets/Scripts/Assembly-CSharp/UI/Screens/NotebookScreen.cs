using UnityEngine;

namespace UI.Screens
{
	public class NotebookScreen : UIScreen
	{
		[SerializeField]
		private UIWidget _background;

		private bool _hasAdjustedSafeAreaOffsets;

		public override void AdjustToResolution()
		{
		}

		private void CheckSafeArea()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}
	}
}
