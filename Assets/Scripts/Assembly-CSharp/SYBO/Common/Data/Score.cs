using System;
using System.Runtime.CompilerServices;

namespace SYBO.Common.Data
{
	public class Score
	{
		public class ValueChangedEventArgs : EventArgs
		{
			private float _newValue;

			private float _oldValue;

			private float _deltaValue;

			public float NewValue => 0f;

			public float OldValue => 0f;

			public float DeltaValue => 0f;

			public ValueChangedEventArgs(float newValue, float oldValue, float deltaValue)
			{
			}
		}

		private float _value;

		private float _originalValue;

		private ScoreMultiplier _scoreMultiplier;

		[CompilerGenerated]
		private EventHandler<ValueChangedEventArgs> m_OnValueChanged;

		public float Value
		{
			get
			{
				return 0f;
			}
			private set
			{
			}
		}

		public ScoreMultiplier ScoreMultiplier => null;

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

		public Score(float originalValue)
		{
		}

		public Score(float originalValue, ScoreMultiplier scoreMultiplier)
		{
		}

		public void Reset()
		{
		}

		public float ValueChangeBy(float baseScoreDelta)
		{
			return 0f;
		}

		private float ValueChangeTo(float newBaseScore)
		{
			return 0f;
		}

		private void RaiseOnValueChanged(ValueChangedEventArgs valueChangedEventArgs)
		{
		}
	}
}
