using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public interface ICharacterGraphics
	{
		Animator Animator { get; }

		int OutfitIndex { get; set; }

		void ApplyVisuals(CharacterOutfitVisuals visuals);

		void ApplyAnimatorController(RuntimeAnimatorController animatorController);

		IReadOnlyList<GameObject> AddProps(GameObject propsPrefab);

		void ConfigureEyes(CharacterEyesConfig eyesConfig);
	}
}
