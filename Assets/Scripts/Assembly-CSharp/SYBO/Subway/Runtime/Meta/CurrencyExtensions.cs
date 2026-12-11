using SYBO.Subway.Meta;

namespace SYBO.Subway.Runtime.Meta
{
	public static class CurrencyExtensions
	{
		public static bool IsExpirableCurrency(this CurrencyType type)
		{
			return false;
		}
	}
}
