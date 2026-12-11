using System;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MultiplierTooltipEntry : MonoBehaviour
	{
		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private TextMeshProUGUI _multiplierAmount;

		public void Initialize(int multiplier, TimeSpan timeleft)
		{
		}
	}
}
