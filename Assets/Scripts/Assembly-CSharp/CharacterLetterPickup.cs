using System.Collections;

public class CharacterLetterPickup : LetterPickup
{
	public char Letter
	{
		set
		{
		}
	}

	private bool HasDailyLetter => false;

	public static bool IsCharacterNameEventActive()
	{
		return false;
	}

	public static bool IsCharacterLetterPickupSpawnable()
	{
		return false;
	}

	private void ReportLetterWasPickedup()
	{
	}

	private char? GetNextCharacterLetterToSpawn()
	{
		return null;
	}

	protected override void OnActivate()
	{
	}

	protected override void OnDeactivate()
	{
	}

	private void DeactivatePickupIfEventHasCompleted()
	{
	}

	private void CharacterNameEventManager_OnLetterCollected(object sender, CharacterNameEventManager.LetterCollectedEventArgs letterCollectedEventArgs)
	{
	}

	private void SSEventsManagerController_OnSSEventChangedHandler()
	{
	}

	public void Reward()
	{
	}

	private IEnumerator RewardCoroutine()
	{
		return null;
	}
}
