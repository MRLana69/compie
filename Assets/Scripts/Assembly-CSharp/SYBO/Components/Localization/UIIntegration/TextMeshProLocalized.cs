using TMPro;
using UnityEngine;

namespace SYBO.Components.Localization.UIIntegration
{
	public class TextMeshProLocalized : BaseLocalized<TMP_Text>
	{
		private const string EscapedBreakLine = "\\n";

		private const string UnescapedBreakLine = "\n";

		protected override void SetLocalizedText(string value)
		{
		}

		public void SetColor(Color color)
		{
		}

		public override void SetTextDirectly(string text)
		{
		}
	}
}
