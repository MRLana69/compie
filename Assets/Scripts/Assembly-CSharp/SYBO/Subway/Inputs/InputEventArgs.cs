using System;
using UnityEngine;

namespace SYBO.Subway.Inputs
{
	public class InputEventArgs : EventArgs
	{
		private InputType _inputType;

		private float _timeStamp;

		private KeyCode _keyCode;

		public InputType InputType => InputType.None;

		public float TimeStamp => 0f;

		public KeyCode KeyCode => KeyCode.None;

		public InputEventArgs(InputType inputType)
		{
		}

		public InputEventArgs(InputType inputType, KeyCode keyCode)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
