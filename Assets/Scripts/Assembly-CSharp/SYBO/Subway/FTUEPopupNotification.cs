using UnityEngine;

namespace SYBO.Subway
{
	public class FTUEPopupNotification : MonoBehaviour
	{
		[SerializeField]
		private FTUEPopupItem _ftuePopupItem;

		private void OnEnable()
		{
		}

		public bool ShouldShow()
		{
			return false;
		}

		public void ShowView()
		{
		}
	}
}
