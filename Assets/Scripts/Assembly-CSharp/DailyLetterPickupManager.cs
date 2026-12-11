using System.Collections.Generic;
using UnityEngine;

public class DailyLetterPickupManager : MonoBehaviour
{
	public const char NO_LETTER = '\0';

	private char letter;

	private HashSet<DailyLetterPickup> pickups;

	private static DailyLetterPickupManager instance;

	public char Letter => '\0';

	public static DailyLetterPickupManager Instance => null;

	private void NotifyPickups()
	{
	}

	public void InitializePickup(DailyLetterPickup pickup)
	{
	}

	public void UpdateLetter()
	{
	}
}
