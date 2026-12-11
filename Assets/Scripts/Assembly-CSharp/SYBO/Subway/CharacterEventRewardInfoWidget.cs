using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterEventRewardInfoWidget : MonoBehaviour
	{
		private const string CharacterHuntNameCompletedKey = "ui.rewardDetails.nameCompleted";

		[SerializeField]
		private GameObject _fallbackTitle;

		[SerializeField]
		private TextMeshProUGUI _formattedIndexText;

		[SerializeField]
		private string _indexFormat;

		[SerializeField]
		private Color _rewardIndexColor;

		[SerializeField]
		private TextMeshProUGUI _nameText;

		public void Populate(string characterName, int index)
		{
		}
	}
}
