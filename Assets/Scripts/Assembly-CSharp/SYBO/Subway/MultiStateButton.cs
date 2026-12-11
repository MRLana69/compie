using System;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class MultiStateButton<T> : MonoBehaviour
	{
		[Serializable]
		public class MultiButtonState
		{
			public T StateType;

			public GameObject RootVisuals;

			public SYBOButton Button;

			public ToggleButton Toggle;

			public Action OnShow;
		}

		protected T ButtonType { get; private set; }

		protected abstract MultiButtonState[] GetButtonStates();

		protected abstract T GetButtonType();

		protected virtual void Awake()
		{
		}

		public void RefreshButton()
		{
		}

		protected virtual void UpdateButton(T state)
		{
		}

		protected void HookOnShowCallback(T state, Action onShow)
		{
		}

		public bool IsCurrentType(T type)
		{
			return false;
		}

		protected virtual void OnButtonClicked(T state)
		{
		}

		protected virtual void OnToggleClicked(T state, bool isOn)
		{
		}
	}
}
