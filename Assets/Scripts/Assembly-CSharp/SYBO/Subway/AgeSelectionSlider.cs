using SYBO.Components.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AgeSelectionSlider : MonoBehaviour
	{
		private const int MaxAge = 65;

		private const string NoAgeText = "_ _";

		private const string PlusText = "+";

		[SerializeField]
		private Slider _slider;

		[SerializeField]
		private TMP_Text _ageText;

		[SerializeField]
		private SYBOButton _confirmButton;

		private string _currentAge;

		public int Age { get; set; }

		private void Start()
		{
		}

		private void UpdateSelection(float number)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
