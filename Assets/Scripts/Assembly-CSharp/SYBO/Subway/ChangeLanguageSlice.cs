using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChangeLanguageSlice : Slice
	{
		private const string ChangeHeaderKey = "ui.settings.change";

		private const string ChangeContentKey = "ui.shortTexts.confirmLanguage";

		[SerializeField]
		private TMP_Text _currentLanguageLabel;

		[SerializeField]
		private LanguageSettingsButtonWidget _languageSettingsButtonPrefab;

		[SerializeField]
		private Transform _settingsButtonRoot;

		private List<SettingsButtonWidget> _buttons;

		private string _currentLanguage;

		private string _wantedLanguage;

		public override void PrepareShow()
		{
		}

		private void HandleOnSelectLanguage(string language)
		{
		}

		private void HandleOnChangeLanguageResult(UIDialogWindowResult dialogWindowResult)
		{
		}

		private void ExecuteLanguageChange()
		{
		}
	}
}
