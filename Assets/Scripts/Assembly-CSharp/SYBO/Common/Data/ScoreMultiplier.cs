using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace SYBO.Common.Data
{
	public class ScoreMultiplier
	{
		public class ValueChangedEventArgs : EventArgs
		{
			private float _newValue;

			private float _oldValue;

			public float NewValue => 0f;

			public float OldValue => 0f;

			public ValueChangedEventArgs(float newValue, float oldValue)
			{
			}
		}

		private float[] _multiplierArray;

		private int _multiplierArrayIndex;

		private float _coolDownDurationMS;

		private float _minimumPositiveScoreDeltaToIncreaseMultiplier;

		private int _originalMultiplierArrayIndex;

		private float _scoreDeltaSinceLastIncreaseToMultiplier;

		private IEnumerator _coolDownCoroutine;

		[CompilerGenerated]
		private EventHandler<ValueChangedEventArgs> m_OnValueChanged;

		public float[] MultiplierArray => null;

		public int MultiplierArrayIndex
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public float CoolDownDurationMS
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Value => 0f;

		public float MinimumPositiveScoreDeltaToIncreaseMultiplier
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public event EventHandler<ValueChangedEventArgs> OnValueChanged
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

		public ScoreMultiplier(int multiplierArrayIndex, float[] multiplierArray, float minimumPositiveScoreDeltaToIncreaseMultiplier = 1f)
		{
		}

		public void Reset()
		{
		}

		public float NotifyScoreWasChanged(Score score, float delta)
		{
			return 0f;
		}

		private void RestartCoolDownCoroutine()
		{
		}

		private void StopCoolDownCoroutine()
		{
		}

		private IEnumerator CoolDownCoroutine()
		{
			return null;
		}

		private void RaiseOnValueChanged(ValueChangedEventArgs valueChangedEventArgs)
		{
		}
	}
}
