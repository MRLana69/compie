using System.Globalization;
using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class LanguageSettingsButtonWidget : SettingsButtonWidget
	{
		[SerializeField]
		private ImageLoader _languageImageLoader;

		[SerializeField]
		private TextMeshProLocalized _languageLabel;

		public virtual void InitializeButton(CultureInfo cultureInfo)
		{
		}
	}
}
