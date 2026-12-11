using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;
using NaughtyAttributes;
using UnityEngine;

namespace Kiloo.Common.LocalizationManager
{
	public class LegalTextData : ScriptableObject
	{
		private const string RESOURCE_PATH = "Kiloo/LocalizationManager/LegalTextData";

		private static LegalTextData _instance;

		private LegalLanguage _currentLanguage;

		[SerializeField]
		public TermKeys termKeys;

		[SerializeField]
		private LegalLanguage _fallbackLanguage;

		[ReorderableList]
		public List<LegalLanguage> legalLanguages;

		public static LegalTextData instance => null;

		private void Load()
		{
		}

		public string GetLegalText(string key)
		{
			return null;
		}

		public CultureInfo GetLegalCulture()
		{
			return null;
		}

		private void DetectLocale()
		{
		}

		public void SetLocale(string localeString)
		{
		}

		private void SetLanguage(Locale locale)
		{
		}

		[UsedImplicitly]
		private void SyncLanguageKeys()
		{
		}

		private void SyncLanguage(LegalLanguage lang)
		{
		}

		[UsedImplicitly]
		private void FillEmptyTermsWithFallback()
		{
		}

		private void FillMissingLanguageWithFallback(LegalLanguage lang)
		{
		}
	}
}
