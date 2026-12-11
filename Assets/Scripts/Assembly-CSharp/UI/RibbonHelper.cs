using UI.Generic.Layout;
using UnityEngine;

namespace UI
{
	public class RibbonHelper : MonoBehaviour
	{
		public class RibbonPayload
		{
			public bool shouldShow;

			public string line1;

			public string line2;

			public string line3;
		}

		[SerializeField]
		private UILabel _line1;

		[SerializeField]
		private UILabel _line2;

		[SerializeField]
		private UILabel _line3;

		[SerializeField]
		private Layout _layout;

		public void Setup(RibbonPayload payload)
		{
		}
	}
}
