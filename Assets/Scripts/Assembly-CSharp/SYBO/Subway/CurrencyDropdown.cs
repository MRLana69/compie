using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrencyDropdown : Dropdown
	{
		private const string YouReceived = "youReceived";

		[SerializeField]
		private CurrencyImage _image;

		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _descriptionText;

		public void Initialize(Currency currency, int amount)
		{
		}
	}
}
