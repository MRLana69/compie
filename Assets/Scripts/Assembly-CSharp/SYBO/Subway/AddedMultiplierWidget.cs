using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class AddedMultiplierWidget : MonoBehaviour
	{
		[SerializeField]
		private GameObject _visualRoot;

		[SerializeField]
		private TextMeshProUGUI _multiplierText;

		[SerializeField]
		private string _multiplierFormat;

		[SerializeField]
		private int _minValueForDisplay;

		[SerializeField]
		private StackedMultiplierListWidget _tooltipObject;

		[SerializeField]
		private Transform _tooltipParent;

		[SerializeField]
		private bool _instantiateTooltip;

		private IReadOnlyList<AddedScoreMultiplier> _multipliers;

		public void SetItemMultipliers(string itemId, TemporaryMultiplierType multiplierType)
		{
		}

		public void SetMultipliers(IReadOnlyList<AddedScoreMultiplier> multipliers)
		{
		}

		public void SetMultiplier(int value)
		{
		}

		public void Hide()
		{
		}

		public void ShowToolTip()
		{
		}
	}
}
