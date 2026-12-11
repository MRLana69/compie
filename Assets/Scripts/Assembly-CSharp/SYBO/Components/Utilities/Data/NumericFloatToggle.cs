using System;
using SYBO.Components.Base.Interfaces;
using UnityEngine;

namespace SYBO.Components.Utilities.Data
{
	[Serializable]
	public class NumericFloatToggle : NumericToggle, IChangeable
	{
		[SerializeField]
		private float _value;

		[SerializeField]
		[HideInInspector]
		private float _valueOriginal;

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

		public NumericFloatToggle()
		{
		}

		public NumericFloatToggle(float value, bool isEnabled = true, string inspectorMessage = "(Default)")
		{
		}

		private void Initialize(float value, bool isEnabled, string message)
		{
		}

		public void Reset()
		{
		}

		public void SoftReset()
		{
		}

		protected override bool IsOriginalValue()
		{
			return false;
		}
	}
}
