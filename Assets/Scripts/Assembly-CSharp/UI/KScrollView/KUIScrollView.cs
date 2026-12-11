using UnityEngine;

namespace UI.KScrollView
{
	public class KUIScrollView : UIScrollView
	{
		public ScrollView scrollView;

		public override Bounds bounds => default;

		protected override bool shouldMove => false;
	}
}
