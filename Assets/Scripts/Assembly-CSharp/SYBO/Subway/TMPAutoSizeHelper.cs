using System.Text;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class TMPAutoSizeHelper : MonoBehaviour
	{
		private enum UpdateType
		{
			Disabled = 0,
			TextChange = 1,
			NumberChange = 2
		}

		[SerializeField]
		private TextMeshProUGUI _text;

		private StringBuilder _previousPadText;

		public void SetText(string text)
		{
		}

		public void SetVisible(bool visible)
		{
		}

		public void SetRapidNumberText(StringBuilder stringBuilderText)
		{
		}

		public void Resize()
		{
		}
	}
}
