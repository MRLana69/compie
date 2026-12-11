using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public interface ICharacterOutfitRunConfig : ICharacterOutfitConfig
	{
		ModelAttachPointType SprayCanAttachPoint { get; }

		GameObject SprayCanPrefab { get; }

		RuntimeAnimatorController RunAnimator { get; }

		List<CharacterAnimatorStateEvents> RunAnimatorStateEvents { get; }
	}
}
