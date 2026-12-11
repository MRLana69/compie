using JetBrains.Annotations;
using UnityEngine;

namespace UI.Screens
{
	public class GameOverTabHelper : MonoBehaviour
	{
		[SerializeField]
		private GameObject _leaderboardTabActive;

		[SerializeField]
		private GameObject _leaderboardTabInactive;

		[SerializeField]
		private UILabel _leaderboardTabLabel;

		[SerializeField]
		private GameObject _toprunTabActive;

		[SerializeField]
		private GameObject _toprunTabInactive;

		[SerializeField]
		private UILabel _toprunTabLabel;

		[SerializeField]
		private UISprite _toprunTabFlag;

		private const int TOPRUN_LABEL_PIXEL_OFFSET_X = 14;

		private const int TOPRUN_LABEL_PIXEL_OFFSET_Y = -2;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void RefreshFlag()
		{
		}

		[UsedImplicitly]
		public void LeaderboardTapped()
		{
		}

		[UsedImplicitly]
		public void TopRunTapped()
		{
		}

		private void SetLabelActive(UILabel label, bool isActive)
		{
		}
	}
}
