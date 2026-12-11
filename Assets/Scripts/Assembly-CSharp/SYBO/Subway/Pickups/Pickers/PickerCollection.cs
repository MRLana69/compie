using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Pickups.Pickers
{
	public class PickerCollection
	{
		private List<IPicker> _iPickerList;

		private PickupManager _pickupManager;

		[CompilerGenerated]
		private Action<PickerRemoveRequestEventArgs> m_OnPickerRemoveRequest;

		public event Action<PickerRemoveRequestEventArgs> OnPickerRemoveRequest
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

		public PickerCollection(PickupManager pickupManager)
		{
		}

		public void Add(IPicker iPicker)
		{
		}

		public bool HasPickerOfType<T>()
		{
			return false;
		}

		public IPicker GetItemAtIndex(int i)
		{
			return null;
		}

		public void Remove(IPicker iPicker)
		{
		}

		public void UpdatePickers()
		{
		}

		private void IPicker_OnRemoveRequest(PickerRemoveRequestEventArgs pickerRemoveRequestEvent)
		{
		}
	}
}
