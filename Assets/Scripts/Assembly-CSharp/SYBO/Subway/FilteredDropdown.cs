using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class FilteredDropdown : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _headline;

		[SerializeField]
		private TMP_Dropdown _dropdown;

		[SerializeField]
		private TMP_InputField _filterInput;

		[SerializeField]
		private string _initialText;

		private string _defaultOption;

		[CompilerGenerated]
		private Action<string> m_OnSelectionChanged;

		private List<string> _allOptions;

		private List<string> _currentOptions;

		public string CurrentSelection { get; private set; }

		public int CurrentSelectionIndex { get; private set; }

		public event Action<string> OnSelectionChanged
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

		public void Setup(List<string> options)
		{
		}

		public void SetDefaultOption(string defaultOption)
		{
		}

		public bool IsDefaultSelected()
		{
			return false;
		}

		private void OnDestroy()
		{
		}

		private void RemoveListeners()
		{
		}

		private void HandleFilterChanged(string text)
		{
		}

		private void AddDefaultOptionToCurrent()
		{
		}

		private void HandleDropdownChanged(int value)
		{
		}

		private void UpdateDropdown()
		{
		}
	}
}
