using System;

namespace SYBO.Components.UI
{
	[Serializable]
	public class Entry
	{
		public SliceEventTriggerType EventID;

		public TriggerEvent Callback;
	}
}
