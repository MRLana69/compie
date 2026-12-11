using System;
using System.Runtime.CompilerServices;

namespace SYBO.Subway
{
	public class RunSessionVariable
	{
		private float _value;

		[CompilerGenerated]
		private Action m_OnChanged;

		[CompilerGenerated]
		private Action<bool> m_OnToggle;

		private bool _isActive;

		public int Value => 0;

		public event Action OnChanged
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

		public event Action<bool> OnToggle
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

		public void Reset()
		{
		}

		public void Add(float value)
		{
		}

		public void Activate()
		{
		}

		public void Toggle(bool active)
		{
		}
	}
}
