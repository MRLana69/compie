using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class AgeScrollEntry : ScrollingSelectorElement
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private string _blankText;

		public void ShowMonth(int month)
		{
		}

		public void ShowYear(int year)
		{
		}

		public void ShowBlank()
		{
		}
	}
}
