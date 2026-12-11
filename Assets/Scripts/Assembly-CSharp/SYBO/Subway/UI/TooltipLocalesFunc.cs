using System;

namespace SYBO.Subway.UI
{
	public class TooltipLocalesFunc : ITooltipLocale
	{
		private Func<string> _locale;

		public TooltipLocalesFunc(Func<string> locale)
		{
		}

		public string GetTranslatedText()
		{
			return null;
		}

		public static implicit operator Func<string>(TooltipLocalesFunc locale)
		{
			return null;
		}

		public static explicit operator TooltipLocalesFunc(Func<string> locale)
		{
			return null;
		}
	}
}
