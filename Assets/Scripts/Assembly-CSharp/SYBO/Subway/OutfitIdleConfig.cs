using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class OutfitIdleConfig : OutfitBaseConfig, ICharacterOutfitIdleConfig, ICharacterOutfitConfig
	{
		private const string MenuName = "Outfit Idle Config";

		[SerializeField]
		[Space]
		private int _animatorIndexParameter;

		[SerializeField]
		private RuntimeAnimatorController _idleAnimator;

		public RuntimeAnimatorController IdleAnimator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void ApplyToCharacter(ICharacterGraphics graphics, bool useOutfitAnimator = true, bool spawnProps = true)
		{
		}
	}
}
