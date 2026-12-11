using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class Currency : IEquatable<Currency>
	{
		private static Dictionary<string, CurrencyType> _parsedTypes;

		[EnumAsString]
		[IgnoreIfDefault]
		[Required]
		public CurrencyType CurrencyType;

		[IgnoreIfDefault]
		public int Value;

		[EnumAsString]
		[IgnoreIfDefault]
		public IAPType IAPType;

		[IgnoreIfDefault]
		public string IAPId;

		public string AdPlacement;

		public bool IsIAP => false;

		public bool IsToken => false;

		public bool IsAdCost => false;

		public override string ToString()
		{
			return null;
		}

		public Currency Clone()
		{
			return null;
		}

		public static bool IsTokenType(CurrencyType type)
		{
			return false;
		}

		public bool Equals(Currency other)
		{
			return false;
		}

		public static CurrencyType ToCurrency(string currencyString)
		{
			return CurrencyType.None;
		}

		public bool IsExpirable()
		{
			return false;
		}

		public static bool IsNormalCurrencyOrScoreBooster(CurrencyType type)
		{
			return false;
		}

		public static Currency Parse(JsonDict jsonDict)
		{
			return null;
		}
	}
}
