using UnityEngine;

namespace SYBO.Subway
{
	public interface ICharacterOutfitMenuConfig : ICharacterOutfitConfig
	{
		RuntimeAnimatorController MenuAnimator { get; }
	}
}
