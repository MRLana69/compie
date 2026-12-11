using System;

namespace SYBO.Subway.UI
{
	public class TooltipLocalesRaw : ITooltipLocale
	{
		private string _locale;

		private object[] _arguments;

		public TooltipLocalesRaw(string locale)
		{
		}

		public TooltipLocalesRaw(string locale, params object[] arguments)
		{
		}

		public string GetTranslatedText()
		{
			return null;
		}

		public static implicit operator Func<string>(TooltipLocalesRaw locale)
		{
			return null;
		}

		public static explicit operator TooltipLocalesRaw(string locale)
		{
			return null;
		}
	}
}
