using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CharacterConfig : ScriptableObject
	{
		public string CharacterId;

		public CharacterOutfit[] Outfits;
	}
}
