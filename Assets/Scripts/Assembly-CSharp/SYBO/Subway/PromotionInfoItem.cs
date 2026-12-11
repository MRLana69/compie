using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PromotionInfoItem : MonoBehaviour
	{
		[SerializeField]
		private Color _ownedTextColor;

		[SerializeField]
		private Color _ownedBGColor;

		private Color _originalColor;

		[SerializeField]
		private TextMeshProLocalized _text;

		[SerializeField]
		private TMP_Text _TMP_Text;

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private GameObject _ownedIndicator;

		[SerializeField]
		private Image _backgroundImage;

		private UIItemVisualsSystem _itemVisualsSystem;

		internal void SetData(RewardItemData item)
		{
		}

		private void CheckOwnedCharacter(string id)
		{
		}

		private void CheckOwnedBoard(string id)
		{
		}

		private void SetOwned(bool owned)
		{
		}

		private void SetCharacterName(string id)
		{
		}
	}
}
