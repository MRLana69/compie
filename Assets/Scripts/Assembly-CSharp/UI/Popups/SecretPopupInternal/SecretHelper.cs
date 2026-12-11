using UnityEngine;

namespace UI.Popups.SecretPopupInternal
{
	public class SecretHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _secretValue;

		[SerializeField]
		private UILabel _secretInfo;

		[SerializeField]
		private UILabel _secretTitle;

		[SerializeField]
		private UILabel _secretInfo2;

		[SerializeField]
		private UILabel _secretValue2;

		public void UpdateInfo(string info, string value)
		{
		}

		public void UpdateTitle(string title)
		{
		}

		public void UpdateInfoDouble(string info, string value, string info2, string value2)
		{
		}
	}
}
