using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.UI
{
	public class SYBOButton : Clickable
	{
		private const string AnimatorParameterIsPointerOnTop = "IsPointerOnTop";

		private const string AnimatorParameterIsPressed = "IsPressed";

		private const string AnimatorParameterInteractionChanged = "InteractionChanged";

		private const string AnimatorParameterIsDisabled = "IsDisabled";

		public UnityEvent OnClick;

		[SerializeField]
		protected Animator _animator;

		private bool _hasMappedStringsToHashes;

		private int _isPointerOnTopHash;

		private int _isPressedHash;

		private int _interactionChangedHash;

		private int _disabledHash;

		private bool _isDisabled;

		private bool _hasDisabledVisuals;

		public bool IsDisabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected virtual void Awake()
		{
		}

		protected virtual void OnAwake()
		{
		}

		protected override void Clicked()
		{
		}

		public override void UpdateVisuals()
		{
		}
	}
}
