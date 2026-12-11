using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class MenuBoardController : BoardController
	{
		[SerializeField]
		[Space]
		private AnimatorStateConstraints _menuIntroAnimations;

		[SerializeField]
		private AnimatorStateConstraints _menuIdleAnimations;

		[SerializeField]
		private AnimatorStateConstraints _menuUnlockAnimations;

		[Space]
		[SerializeField]
		private List<MenuModelTransformOffset> _screenOffsets;

		[SerializeField]
		private MenuHoverboardController _menuHoverboardController;

		[SerializeField]
		private bool _lookForMenuHoverboardControllerInChildren;

		public override List<MenuModelTransformOffset> Offsets => null;

		protected override void RefreshPurposeSpecificAdditions()
		{
		}

		protected override void RefreshLogic()
		{
		}

		public AnimatorStateConstraints GetMenuIntroAnimation()
		{
			return null;
		}

		public AnimatorStateConstraints GetMenuIntroAnimation(string upgradeId)
		{
			return null;
		}

		public AnimatorStateConstraints GetSpecificMenuIntroAnimation(string id)
		{
			return null;
		}

		public AnimatorStateConstraints GetMenuIdleAnimation()
		{
			return null;
		}

		public AnimatorStateConstraints GetMenuUnlockAnimation()
		{
			return null;
		}
	}
}
