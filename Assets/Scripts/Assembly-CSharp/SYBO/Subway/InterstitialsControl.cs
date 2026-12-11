using UnityEngine;

namespace SYBO.Subway
{
	public abstract class InterstitialsControl : MonoBehaviour
	{
		[SerializeField]
		private string[] _viewsIdsToIgnoreInterstitials;

		[SerializeField]
		private string[] _viewIdsToCheck;

		[SerializeField]
		private InterstitialLocation[] _allLocations;

		private bool _ignoreInterstitials;

		private InterstitialsHelper _interstitialsHelper;

		private void Awake()
		{
		}

		public bool AttemptShowInterstitial()
		{
			return false;
		}

		protected abstract InterstitialLocation GetInterstitialLocation();

		public void HandleNavigationManagerGoBack()
		{
		}
	}
}
