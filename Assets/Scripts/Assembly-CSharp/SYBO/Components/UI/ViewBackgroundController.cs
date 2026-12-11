using UnityEngine;

namespace SYBO.Components.UI
{
	public class ViewBackgroundController : MonoBehaviour
	{
		[SerializeField]
		private BaseViewBackground _popupBackground;

		[SerializeField]
		private Transform _backgroundRoot;

		public BaseViewBackground DisplayedBackground { get; set; }

		public bool PrepareBackgroundForView(ViewConfig view)
		{
			return false;
		}

		public int UpdateBackgroundDepth(int depth)
		{
			return 0;
		}

		private void SetBackground(BaseViewBackground background, int nextSliceDepth = -1)
		{
		}
	}
}
