using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.UI
{
	public class ToggleButton : Clickable
	{
		private const string AnimatorParameterIsPointerOnTop = "IsPointerOnTop";

		private const string AnimatorParameterIsPressed = "IsPressed";

		private const string AnimatorParameterToggleState = "ToggleState";

		public ToggleEvent OnToggle;

		public UnityEvent OnToggledOn;

		public UnityEvent OnToggledOff;

		[SerializeField]
		private TextMeshProLocalized _label;

		[SerializeField]
		private bool _initializeOnAwake;

		[SerializeField]
		private Animator _animator;

		public BreadcrumbNotificationNode IngameNotificationNode;

		private bool _isInitialized;

		private bool _toggleState;

		private bool _updateVisualsOnInitialize;

		private bool _hasMappedStringsToHashes;

		private int _isPointerOnTopHash;

		private int _isPressedHash;

		private int _toggleStateHash;

		private RadioGroup _radioGroup;

		public bool ToggleState
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void Initialize(RadioGroup radioGroup = null, bool force = false)
		{
		}

		protected override void Clicked()
		{
		}

		public override void UpdateVisuals()
		{
		}

		public void Toggle()
		{
		}

		public void SilentToggle(bool state)
		{
		}

		private void Toggled()
		{
		}

		public void SetLabel(Func<string> localizationFunction)
		{
		}
	}
}
