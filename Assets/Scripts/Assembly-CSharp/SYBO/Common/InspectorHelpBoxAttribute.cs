using UnityEngine;

namespace SYBO.Common
{
	public class InspectorHelpBoxAttribute : PropertyAttribute
	{
		public enum MessageTypes
		{
			None = 0,
			Info = 1,
			Warning = 2,
			Error = 3
		}

		public string Text;

		public MessageTypes MessageType;

		public InspectorHelpBoxAttribute(string text, MessageTypes messageType = MessageTypes.None)
		{
		}
	}
}
