using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntRewardDropdown : Dropdown
	{
		[SerializeField]
		private SeasonHuntTokenImageLoader _imageLoader;

		[SerializeField]
		private TMP_Text _message;

		public void Initialize(string message)
		{
		}
	}
}
