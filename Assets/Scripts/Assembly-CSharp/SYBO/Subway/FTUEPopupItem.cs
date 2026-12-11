using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class FTUEPopupItem : ScriptableObject
	{
		[SerializeField]
		private string _notificationPath;

		[SerializeField]
		private ViewConfigId _targetViewId;

		[SerializeField]
		private string _id;

		[SerializeField]
		private int[] _runTargets;

		[SerializeField]
		private bool _requiresSocialProvider;

		[SerializeField]
		private bool _requiresFacebook;

		[SerializeField]
		private bool _showWhenConnectedToFacebook;

		[SerializeField]
		private bool _activeOnExactRuns;

		[SerializeField]
		private bool _checkRewardsEnabled;

		[SerializeField]
		private bool _requiresInternetConnection;

		[SerializeField]
		private bool _debug;

		public string ID => null;

		private int TotalRuns => 0;

		public string NotificationPath => null;

		public virtual bool ShouldShow()
		{
			return false;
		}

		public void ShowPopup(StateInfoWithCallbacks stateInfo = null)
		{
		}

		private void MarkAsSeen()
		{
		}

		public void AddOrUpdateNotification()
		{
		}

		public virtual bool ShouldShowNotification()
		{
			return false;
		}
	}
}
