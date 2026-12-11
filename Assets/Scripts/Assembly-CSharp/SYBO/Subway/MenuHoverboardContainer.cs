using UnityEngine;

namespace SYBO.Subway
{
	public class MenuHoverboardContainer : MonoBehaviour
	{
		[SerializeField]
		private Transform _modelRoot;

		private HoverboardLoader _loader;

		private BoardController _boardController;

		private string _upgradeId;

		public void ShowHoverboard(string boardId, string upgradeId)
		{
		}

		private void HandleHoverboardLoaded()
		{
		}

		private void HandleHoverboardSetFailed(string boardId)
		{
		}
	}
}
