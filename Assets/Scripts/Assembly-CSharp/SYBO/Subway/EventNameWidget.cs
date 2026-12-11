using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class EventNameWidget : MonoBehaviour
	{
		private enum NameVisibility
		{
			Default = 0,
			ShowIfNotScoreBonusEvent = 1
		}

		[SerializeField]
		private TextMeshProLocalized _label;

		[SerializeField]
		private string _defaultScoreBonusEventKey;

		[SerializeField]
		private GameObject _eventNameRoot;

		[SerializeField]
		private NameVisibility _nameVisibility;

		private string _eventId;

		private bool _isScoreBonusEvent;

		public void ShowItemEventName(INonConsumableItem item)
		{
		}

		public void ShowCharacterEventName(string characterId)
		{
		}

		public void ShowCharacterEventName(AvailableCharacter character)
		{
		}

		public void ShowBoardEventName(string boardId)
		{
		}

		public void ShowBoardEventName(AvailableBoard board)
		{
		}

		private void UpdateVisibility()
		{
		}

		private string GetLocalizedEventName()
		{
			return null;
		}
	}
}
