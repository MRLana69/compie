using UnityEngine;

namespace WeeklyHunt
{
	public class PrizeIconPrefabData : ScriptableObject
	{
		private static PrizeIconPrefabData _instance;

		[SerializeField]
		private GameObject _keyIconPrefab;

		[SerializeField]
		private GameObject _coinIconPrefab;

		[SerializeField]
		private GameObject _superMysteryBoxIconPrefab;

		[SerializeField]
		private GameObject _tokenMysteryBoxIconPrefab;

		[SerializeField]
		private GameObject _hoverboardIconPrefab;

		[SerializeField]
		private GameObject _scoreBoosterIconPrefab;

		[SerializeField]
		private GameObject _headstartIconPrefab;

		[SerializeField]
		private GameObject _christmasBoardIconPrefab;

		[SerializeField]
		private GameObject _rioBoard2IconPrefab;

		[SerializeField]
		private GameObject _northpoleBoard2016IconPrefab;

		[SerializeField]
		private GameObject _cherryBoardIconPrefab;

		[SerializeField]
		private GameObject _chickyBoardIconPrefab;

		[SerializeField]
		private GameObject _eagleBoardIconPrefab;

		public static PrizeIconPrefabData instance => null;

		public GameObject GetPrefab(WeeklyHuntData.PrizeData prizeData)
		{
			return null;
		}
	}
}
