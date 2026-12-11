using System;

namespace SYBO.Common.Events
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
}
