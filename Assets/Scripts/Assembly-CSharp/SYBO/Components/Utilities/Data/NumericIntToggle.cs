using System;
using SYBO.Components.Base.Interfaces;
using UnityEngine;

namespace SYBO.Components.Utilities.Data
{
	[Serializable]
	public class NumericIntToggle : NumericToggle, IChangeable
	{
		[SerializeField]
		private int _value;

		[HideInInspector]
		[SerializeField]
		private int _valueOriginal;

		public int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public NumericIntToggle()
		{
		}

		public NumericIntToggle(int value, bool isEnabled = true, string inspectorMessage = "(Default)")
		{
		}

		private void Initialize(int value, bool isEnabled, string message)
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
