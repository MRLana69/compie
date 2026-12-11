using TopRun;
using UnityEngine;

namespace UI
{
	public class FriendHelperHighScore : MonoBehaviour
	{
		[SerializeField]
		private UILabel _friendRank;

		[SerializeField]
		private UISprite _unrankedBulletPoint;

		[SerializeField]
		private UILabel _friendName;

		[SerializeField]
		private UILabel _friendScore;

		[SerializeField]
		private UITexture _friendPicture;

		[SerializeField]
		private UISprite _friendBackground;

		[SerializeField]
		private UISprite _medal;

		[SerializeField]
		private UISprite _shadow;

		[SerializeField]
		private UISprite _flag;

		private const int SCORE_SPACING = 10;

		private Color32 _cellBackgroundColorLocalUser;

		private Color32 _cellBackgroundColorClear;

		private Color32 _cellBackgroundColorDark;

		[SerializeField]
		private Texture2D _dummyImage;

		private bool _isLocalUser;

		private bool _isDummy;

		private Friend _friend;

		private bool _initialized;

		public void InitLocalUser(int ranking, bool backgroundActive = false, bool isPlayerRanked = true)
		{
		}

		public void InitFriend(Friend friend, int ranking, bool backgroundActive = false)
		{
		}

		public void InitDummy(LeaderboardDummyData.LeaderboardDummy dummy, int ranking, bool backgroundActive)
		{
		}

		private void ResizeNameIfNeeded()
		{
		}

		private void InitializeMedal()
		{
		}

		private void HideMedal()
		{
		}

		private void SetMedalForRank(IRank rankData, IManager manager)
		{
		}

		private void SetTemporaryMedal(int rank)
		{
		}

		private void OnDestroy()
		{
		}

		public void Refresh()
		{
		}

		private void OnFriendUpdatedHandler()
		{
		}

		private void OnLocalUserUpdated()
		{
		}
	}
}
