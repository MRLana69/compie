using System;

public class CharacterModifierCollectionChangedEventArgs : EventArgs
{
	private CharacterModifierCollectionChangeType _characterModifierCollectionChangeType;

	private CharacterModifier _characterModifier;

	public CharacterModifierCollectionChangeType CharacterModifierCollectionChangeType => CharacterModifierCollectionChangeType.Added;

	public CharacterModifier CharacterModifier => null;

	public CharacterModifierCollectionChangedEventArgs(CharacterModifierCollectionChangeType characterModifierCollectionChangeType, CharacterModifier characterModifier)
	{
	}
}
