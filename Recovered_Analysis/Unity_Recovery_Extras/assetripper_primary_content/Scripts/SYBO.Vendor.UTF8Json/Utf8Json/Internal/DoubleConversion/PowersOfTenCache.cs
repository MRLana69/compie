namespace Utf8Json.Internal.DoubleConversion;

internal static class PowersOfTenCache
{
	private static readonly CachedPower[] kCachedPowers;

	public static void GetCachedPowerForBinaryExponentRange(int min_exponent, int max_exponent, out DiyFp power, out int decimal_exponent)
	{
		power = default;
		decimal_exponent = default;
	}

	public static void GetCachedPowerForDecimalExponent(int requested_exponent, out DiyFp power, out int found_exponent)
	{
		power = default;
		found_exponent = default;
	}
}
