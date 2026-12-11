using System;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class DataConsentSlice : Slice
	{
		[SerializeField]
		private GameObject _consentPanel;

		[SerializeField]
		private TextMeshProUGUI _regionText;

		private Action _onConsentProvided;

		private bool _handleAttConsent;

		public override void PrepareShow()
		{
		}

		public void HandleConsentChosen(bool consentGiven)
		{
		}

		private void Close()
		{
		}
	}
}
