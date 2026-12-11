using System;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.RunnerCore.Powers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PowerupIndicator : MonoBehaviour
	{
		[CompilerGenerated]
		private Action<PowerupIndicator> m_Shown;

		[CompilerGenerated]
		private Action<PowerupIndicator> m_Hidden;

		[SerializeField]
		private CanvasGroup _rootCanvas;

		[SerializeField]
		private TMP_Text _countLabel;

		[SerializeField]
		private ProgressBar _durationBar;

		[SerializeField]
		private Image _durationBarBase;

		[SerializeField]
		private Gradient _durationBarGradient;

		[SerializeField]
		private CanvasGroup _durationBarCanvas;

		[SerializeField]
		private IntVariable _powerUpCountVariable;

		[SerializeField]
		private FloatVariable _durationVariable;

		[SerializeField]
		private Animation _cooldownAnimation;

		[SerializeField]
		private UIAnimation _uiAnimation;

		[SerializeField]
		private string _powerId;

		[SerializeField]
		private float _finishAnimationTime;

		[SerializeField]
		private bool _debug;

		private RectTransform _rectTransform;

		private PowerSystem _powerSystem;

		private Power _activePower;

		private const string CooldownAnim = "PowerupCooldown";

		public bool IsShown { get; private set; }

		public bool InCooldown => false;

		private bool ShouldHideIndicator => false;

		public float FillDegree => 0f;

		public event Action<PowerupIndicator> Shown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PowerupIndicator> Hidden
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Initialize()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void AttemptFetchPower()
		{
		}

		private void UpdateProgressBar(Image durationBarBase, Gradient durationBarGradient, CanvasGroup durationBarGraphics)
		{
		}

		private void UpdateAnimation()
		{
		}

		public void SetPosition(Vector3 referencePosition)
		{
		}

		public void ShowIndicator()
		{
		}

		private void UpdateCountLabel()
		{
		}

		private void HideIndicator()
		{
		}

		private void HandlePowerActived(Power power)
		{
		}

		private void OnPowerupVariableChanged(int value)
		{
		}

		private void ResetAnimationScale()
		{
		}
	}
}
