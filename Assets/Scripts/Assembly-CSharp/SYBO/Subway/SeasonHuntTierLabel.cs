using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTierLabel : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _tierIndexText;

		[SerializeField]
		private GameObject _labelRoot;

		[SerializeField]
		private GameObject _giftRoot;

		public void SetData(SeasonHuntTier tier)
		{
		}
	}
}
