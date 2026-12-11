using System;

namespace SYBO.Subway
{
	[Serializable]
	public class CharacterOutfit
	{
		public string OutfitId;

		public OutfitBaseConfig Run;

		public OutfitIdleConfig Idle;

		public OutfitMenuConfig Menu;

		public void ApplyToCharacter(ICharacterGraphics graphics, OutfitVisualMode visualMode, bool usePoseAnimator = true, bool spawnProps = true)
		{
		}
	}
}
