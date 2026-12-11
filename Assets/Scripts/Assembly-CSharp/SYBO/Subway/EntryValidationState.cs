namespace SYBO.Subway
{
	internal enum EntryValidationState
	{
		Valid = 0,
		NoSpawnIDFound = 1,
		ZeroWeight = 2,
		TooClose = 3,
		WrongGroup = 4,
		NoWordHunt = 5,
		NoTokens = 6,
		NoMysteryPowerup = 7
	}
}
