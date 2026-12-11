using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class BoardUpgradeConfig : ScriptableObject
	{
		[SerializeField]
		private bool _disableOptionalBaseModel;

		[SerializeField]
		private List<BoardAddition> _modelAdditions;

		[SerializeField]
		private List<BoardAddition> _menuAdditions;

		[SerializeField]
		private List<BoardAddition> _runAdditions;

		[SerializeField]
		private List<BoardAddition> _thumbnailAdditions;

		[Space]
		[SerializeField]
		private uint _animationPriority;

		[SerializeField]
		private HoverboardAnimationData _runAnimationData;

		[SerializeField]
		private AnimatorStateConstraints _menuIntroAnimations;

		[SerializeField]
		private AnimatorStateConstraints _menuIdleAnimations;

		[SerializeField]
		private AnimatorStateConstraints _menuUnlockAnimations;

		public bool DisableOptionalBaseModel => false;

		public List<BoardAddition> ModelAdditions => null;

		public List<BoardAddition> MenuVfx => null;

		public List<BoardAddition> RunVfx => null;

		public List<BoardAddition> ThumbnailAdditions => null;

		public int AnimationPriority => 0;

		public HoverboardAnimationData RunAnimationData => null;

		public AnimatorStateConstraints MenuIntroAnimations => null;

		public AnimatorStateConstraints MenuIdleAnimations => null;

		public AnimatorStateConstraints MenuUnlockAnimations => null;
	}
}
