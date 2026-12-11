using System;
using System.Runtime.CompilerServices;
using SYBO.Common.Events;

namespace SYBO.Common.Data
{
	public class GatedValue
	{
		private float _minimumValue;

		private float _maximumValue;

		private float _value;

		private float[] _gateValues;

		[CompilerGenerated]
		private EventHandler<ValueChangedEventArgs> m_OnValueChanged;

		public float MinimumValue => 0f;

		public float MaximumValue => 0f;

		public float Value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float[] GateValues
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Gate Gate => Gate.Empty;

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

		public GatedValue(float minimumValue, float maximumValue, float defaultValue, float[] gateValues)
		{
		}

		private void RaiseOnValueChanged(ValueChangedEventArgs valueChangedEventArgs)
		{
		}
	}
}
