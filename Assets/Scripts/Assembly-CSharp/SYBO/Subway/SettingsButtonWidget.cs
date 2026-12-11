using System;
using SYBO.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SettingsButtonWidget : UIRecycleScrollingElement
	{
		public Action<string> OnClicked;

		[SerializeField]
		private TMP_Text _buttonText;

		[SerializeField]
		private Image _checkBox;

		public string Data { get; protected set; }

		public void InitializeButton(string buttonText, string buttonData)
		{
		}

		public void SetSelected(bool selected)
		{
		}

		public void HandleOnClicked()
		{
		}
	}
}
