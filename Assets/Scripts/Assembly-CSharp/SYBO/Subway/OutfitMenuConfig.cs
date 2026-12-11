using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class OutfitMenuConfig : OutfitBaseConfig, ICharacterOutfitMenuConfig, ICharacterOutfitConfig, IModelOffsetProvider
	{
		private const string MenuName = "Outfit Menu Config";

		[SerializeField]
		[Space]
		private int _animatorIndexParameter;

		[SerializeField]
		private RuntimeAnimatorController _poseAnimator;

		[SerializeField]
		private bool _customizePoseVisuals;

		[SerializeField]
		private CharacterOutfitVisuals _visualsForPoseAnimator;

		[SerializeField]
		private RuntimeAnimatorController _menuAnimator;

		[SerializeField]
		private bool _showPropsForMenuAnimator;

		[SerializeField]
		private List<MenuModelTransformOffset> _screenOffsets;

		public RuntimeAnimatorController MenuAnimator => null;

		public RuntimeAnimatorController PoseAnimator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<MenuModelTransformOffset> Offsets => null;

		public override void ApplyToCharacter(ICharacterGraphics graphics, bool useOutfitAnimator = true, bool spawnProps = true)
		{
		}

		public void ApplyModelOffsetForScreen(MenuModelPlacement screenPlacement, Transform modelRoot)
		{
		}
	}
}
