namespace SYBO.Subway
{
	public interface ICharacterAnimationProp
	{
		void Initialize(CharacterGraphics characterGraphics);

		void Refresh(CharacterGraphics characterGraphics);

		void Cleanup();
	}
}
