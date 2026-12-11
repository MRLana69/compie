using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class RadioGroup : MonoBehaviour
	{
		private class ToggleButtonContainer
		{
			public Action<int, bool> OnToggle;

			public int Index;

			public ToggleButton ToggleButton;

			public ToggleButtonContainer(int index, ToggleButton toggleButton)
			{
			}

			private void HandleToggled(bool state)
			{
			}
		}

		public RadioEvent OnIndexChosen;

		[SerializeField]
		private bool _initializeOnAwake;

		[Space]
		[SerializeField]
		private bool _silentInitialize;

		[SerializeField]
		private int _activeStartIndex;

		private List<ToggleButton> _toggleButtons;

		private List<ToggleButtonContainer> _toggleButtonContainers;

		public bool IsInitialized { get; private set; }

		public bool IsTogglesInitialized { get; private set; }

		private void Start()
		{
		}

		public void InitializeToggles(bool force = false)
		{
		}

		public void Initialize(bool silentInitialize = false, int activeStartIndex = 0)
		{
		}

		private void HandleButtonToggled(int index, bool state)
		{
		}
	}
}
