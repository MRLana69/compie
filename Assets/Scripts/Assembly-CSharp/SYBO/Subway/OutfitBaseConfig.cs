using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class OutfitBaseConfig : ScriptableObject, ICharacterOutfitConfig
	{
		private const string MenuName = "Outfit Base Config";

		[SerializeField]
		protected CharacterOutfitVisuals _visuals;

		[SerializeField]
		protected CharacterEyesConfig _eyeConfig;

		[SerializeField]
		protected GameObject _props;

		public virtual void ApplyToCharacter(ICharacterGraphics graphics, bool useOutfitAnimator = true, bool spawnProps = true)
		{
		}

		public static string IdToOutfitConfig(string id, string outfitId, OutfitVisualMode visualMode)
		{
			return null;
		}

		public static string FallbackId(OutfitVisualMode visualMode)
		{
			return null;
		}
	}
}
