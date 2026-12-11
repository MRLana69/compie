using UnityEngine;

namespace SYBO.Components.UI
{
	public class InteractionBlocker : MonoBehaviour
	{
		private static InteractionBlocker _instance;

		private bool _didGetFirstEnableRequest;

		public static bool IsBlocking
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool ActiveState
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}
	}
}
