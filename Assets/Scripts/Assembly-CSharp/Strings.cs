using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using AppRefresh;
using Kiloo.Common.LocalizationManager;
using Kiloo.Common.Utility;
using UnityEngine;

public static class Strings
{
	public class StringsLanguage
	{
		public Locale locale;

		public string resourcesPath;
	}

	private static Dictionary<string, string> _currentLanguageMap;

	private static Dictionary<string, string> _defaultLanguageMap;

	public static bool gibberish;

	private static StringsLanguage _language;

	private const string LOCALE_FILE_ENDING = "_locale";

	private const string RESOURCE_FOLDER_PATH = "Kiloo/LocalizationManager/text";

	public static List<StringsLanguage> languages;

	private static bool _hasInited;

	private static readonly IJsonSerializer _jsonConverter;

	[CompilerGenerated]
	private static Action m_languageChanged;

	public static StringsLanguage defaultLanguage { get; private set; }

	public static StringsLanguage language
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static CultureInfo cultureInfo => null;

	public static event Action languageChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static void Init(LocaleData data)
	{
	}

	private static void OnRefresh(RefreshType refreshType)
	{
	}

	public static StringsLanguage DetermineBestLanguage()
	{
		return null;
	}

	private static void VerifyLocaleResources()
	{
	}

	public static string Get(string key)
	{
		return null;
	}

	public static string GetDefault(string key)
	{
		return null;
	}

	public static string GetLegal(string key)
	{
		return null;
	}

	private static string GetFromMap(string key, Dictionary<string, string> map)
	{
		return null;
	}

	public static bool IsMapped(string keyString)
	{
		return false;
	}

	private static Dictionary<string, string> LoadLanguageMap(StringsLanguage lang, bool forceLoad = false)
	{
		return null;
	}

	public static Dictionary<string, string> DeserializeObject(string s)
	{
		return null;
	}

	public static string SerializeObject(Dictionary<string, string> data)
	{
		return null;
	}

	private static void Log(string text, UnityEngine.Object context = null)
	{
	}

	public static CultureInfo GetLegalCultureInfo()
	{
		return null;
	}

	private static string AddLocaleSuffix(string key)
	{
		return null;
	}

	public static bool HasLocalizedOnlineSettings(string key)
	{
		return false;
	}

	public static string GetLocalizedOnlineSettings(string key, string defaultValue)
	{
		return null;
	}

	public static bool TryGetLocalizedOnlineSettings(string key, out string valueString)
	{
		valueString = null;
		return false;
	}
}
