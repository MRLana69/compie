using UnityEngine;

namespace UI.Popups.CloudSaveAdvancedComparisonPopupInternal
{
	public class CloudSaveAdvancedComparisonRow : MonoBehaviour
	{
		public class CloudSaveComparisonRowPayload
		{
			public string name;

			public string localValue;

			public string onlineValue;

			public bool showBackground;

			public bool isLocalImprovement;

			public bool isOnlineImprovement;
		}

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _localValue;

		[SerializeField]
		private UILabel _onlineValue;

		[SerializeField]
		private UISprite _background;

		public void SetupRow(CloudSaveComparisonRowPayload payload)
		{
		}

		private static void ColorTextField(UILabel label, bool isImprovement)
		{
		}
	}
}
