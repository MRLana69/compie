using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class EventTesterPopup : UIPopup
	{
		[SerializeField]
		private SelectPopupButton _eventTypePopupButton;

		[SerializeField]
		private SelectPopupButton _charPopupButton;

		[SerializeField]
		private SelectPopupButton _boardPopupButton;

		[SerializeField]
		private SelectPopupButton _hoursLeftPopupButton;

		[SerializeField]
		private SelectPopupButton _eventCategoryPopupButton;

		[SerializeField]
		private GameObject boardTypeButton;

		[SerializeField]
		private GameObject characterTypeButton;

		[SerializeField]
		private GameObject _eventCategoryButton;

		[SerializeField]
		private GameObject enableButton;

		[SerializeField]
		private GameObject disableButton;

		[SerializeField]
		private GameObject _updateButton;

		private string _hoursLeft;

		private string _charType;

		private string _boardType;

		private string _eventType;

		private string _eventCategory;

		protected override void Init()
		{
		}

		private List<string> GetEventTypes()
		{
			return null;
		}

		public void EventTypeSelected()
		{
		}

		public void CharSelected()
		{
		}

		public void BoardSelected()
		{
		}

		public void EventCategorySelected()
		{
		}

		public void NewTimeLimitSelected()
		{
		}

		private void CheckDirty(string originalValue, string newValue)
		{
		}

		[UsedImplicitly]
		public void UpdateEvent()
		{
		}

		public void EnableEvent()
		{
		}

		public void DisableEvent()
		{
		}
	}
}
