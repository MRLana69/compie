namespace SYBO.Subway
{
	public interface ICharacterOutfitConfig
	{
		void ApplyToCharacter(ICharacterGraphics graphics, bool useOutfitAnimator = true, bool spawnProps = true);
	}
}
