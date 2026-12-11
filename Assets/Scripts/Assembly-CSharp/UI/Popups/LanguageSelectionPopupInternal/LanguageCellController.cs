using Kiloo.Common.LocalizationManager;
using UnityEngine;

namespace UI.Popups.LanguageSelectionPopupInternal
{
	public class LanguageCellController : MonoBehaviour
	{
		private const string SPRITENAME_SELECTED = "icon_character_selected";

		private readonly Color32 _normalTextColor;

		private readonly Color32 _selectedTextColor;

		[SerializeField]
		private UILabel _languageLabel;

		[SerializeField]
		private UISprite _statusSprite;

		public Locale locale { get; private set; }

		public void UpdateContent(Locale newLocale)
		{
		}
	}
}
