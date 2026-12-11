using System.Collections.Generic;
using UnityEngine;

public class CountryManager
{
	private enum LocaleComponents
	{
		language = 0,
		countryCode = 1
	}

	private static CountryManager _instance;

	public static CountryManager instance => null;

	private CountryManager()
	{
	}

	public string GetDefaultCountryCodeFromDevice()
	{
		return null;
	}

	public List<Country> GetListOfCountries()
	{
		return null;
	}

	public int GetCurrentCountryIndex()
	{
		return 0;
	}

	private static string GetCountryCodeFromLocale(string deviceLocale)
	{
		return null;
	}

	public Country GetCurrentTournamentCountry()
	{
		return null;
	}

	public static void LogError(string msg, Object context = null)
	{
	}

	public static void LogWarning(string msg, Object context = null)
	{
	}

	public static void Log(string msg, Object context = null)
	{
	}
}
