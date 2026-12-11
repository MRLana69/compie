using System.Runtime.Serialization;

namespace System.Globalization;

[Serializable]
internal class EraInfo
{
	internal int era;

	internal long ticks;

	internal int yearOffset;

	internal int minEraYear;

	internal int maxEraYear;

	[OptionalField]
	internal string eraName;

	[OptionalField]
	internal string abbrevEraName;

	[OptionalField]
	internal string englishEraName;

	internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear)
	{
	}

	internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName)
	{
	}
}
