using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.AssetManagement;
using TMPro;

namespace SYBO.Subway.Meta
{
	public class LocalizationManager
	{
		[CompilerGenerated]
		private Action m_OnLocalizationLoaded;

		[CompilerGenerated]
		private Action<CultureInfo> m_OnLocalizationFailed;

		private const string Separator = ".";

		private uint[] NonBreakingSpaceCodes;

		public bool IsLoaded;

		private NumberFormatInfo _numberFormat;

		private Dictionary<string, string> _fallbackFonts;

		private AbstractAssetLoaderGroup _nextLoader;

		private AbstractAssetLoaderGroup _prevLoader;

		private StringBuilder _builder;

		private Log _logger;

		private IPluralRule _plural;

		private char _pluralDelimitter;

		private LocalizationSettings _settings;

		private FontAssetConfiguration _currentFallbackFont;

		private TaskCompletionSource<bool> _assetsCompletionTask;

		private const string NumberFormatter = "n0";

		private string[] _monthKeys;

		public Dictionary<string, string> Locales { get; private set; }

		public CultureInfo CurrentCulture { get; private set; }

		public event Action OnLocalizationLoaded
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

		public event Action<CultureInfo> OnLocalizationFailed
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

		private void FixBreakingSpaces(TMP_FontAsset font)
		{
		}

		public Task<bool> LoadDefault()
		{
			return null;
		}

		public Task<bool> Load(CultureInfo cultureInfo)
		{
			return null;
		}

		private void TryToLoad(CultureInfo cultureInfo)
		{
		}

		private void OnAssetsLoaded()
		{
		}

		private void OnAssetsFailed()
		{
		}

		public string GetString(string localizationNamespace, string entry, string field)
		{
			return null;
		}

		public string GetOrDefault(string key, string defaultValue)
		{
			return null;
		}

		public string GetString(string key)
		{
			return null;
		}

		public string FormatString(string key, object argument)
		{
			return null;
		}

		public string FormatString(string key, object argumentA, object argumentB)
		{
			return null;
		}

		public string FormatString(string key, object argumentA, object argumentB, object argumentC)
		{
			return null;
		}

		public string FormatString(string key, params object[] arguments)
		{
			return null;
		}

		public string FormatNumber(int number)
		{
			return null;
		}

		public string FormatNumber(IFormattable number)
		{
			return null;
		}

		public string FormatNumber(long number)
		{
			return null;
		}

		public string FormatNumber(float number)
		{
			return null;
		}

		public string FormatNumber(double number)
		{
			return null;
		}

		public string FormatDateSimplified(DateTime time)
		{
			return null;
		}

		public string GetPluralForm(string key, int number)
		{
			return null;
		}

		public bool HasKey(string key)
		{
			return false;
		}

		private IPluralRule CreatePluralRule(CultureInfo culture)
		{
			return null;
		}
	}
}
