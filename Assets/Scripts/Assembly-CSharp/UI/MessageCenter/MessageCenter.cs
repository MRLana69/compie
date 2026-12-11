using UnityEngine;

namespace UI.MessageCenter
{
	public class MessageCenter : MonoBehaviour
	{
		private static MessageCenter _instance;

		public static MessageCenter instance => null;

		public static bool IsInstanced => false;

		private void Awake()
		{
		}
	}
}
