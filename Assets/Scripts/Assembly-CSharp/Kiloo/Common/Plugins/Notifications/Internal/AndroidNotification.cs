using System.Collections.Generic;

namespace Kiloo.Common.Plugins.Notifications.Internal
{
	internal class AndroidNotification : INotification
	{
		private object _payload;

		public IDictionary<string, object> payload => null;

		// C# has no syntax for parameterized property 'Item'.
		public object get_Item(string key)
		{
			return null;
		}

		public string alert => null;

		public int badge => 0;

		public string sound => null;

		public AndroidNotification(string payload)
		{
		}
	}
}
