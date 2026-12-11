using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class HuntsMainMenuWidget : MonoBehaviour
	{
		[SerializeField]
		private GameObject _seasonHuntRoot;

		[SerializeField]
		private SeasonHuntProgressWidget _seasonHuntProgress;

		[SerializeField]
		private GameObject _wordHuntRoot;

		[SerializeField]
		private SYBOButton _button;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void RefreshSeasonHunt()
		{
		}
	}
}
