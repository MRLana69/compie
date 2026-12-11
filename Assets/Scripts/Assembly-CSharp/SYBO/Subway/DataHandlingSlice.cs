using System;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class DataHandlingSlice : Slice
	{
		[SerializeField]
		private GameObject _dataHandlingPanel;

		[SerializeField]
		private TextMeshProUGUI _regionText;

		private Action _onInformationSeen;

		public override void PrepareShow()
		{
		}

		public void HandleDataHandlingDismissed()
		{
		}
	}
}
