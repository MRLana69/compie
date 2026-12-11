using System;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class AgeGateSlice : Slice
	{
		[SerializeField]
		private AgeSelectionSlider _ageSlider;

		[SerializeField]
		private TextMeshProUGUI _regionText;

		private Action _onAgeProvided;

		public override void PrepareShow()
		{
		}

		public void HandleAgeConfirmed()
		{
		}

		public void SkipChecks(int age)
		{
		}

		private void Close()
		{
		}
	}
}
