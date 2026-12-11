using UnityEngine;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class SafeAreaProfiles : ScriptableObject
	{
		[SerializeField]
		private SafeAreaProfile[] _profiles;

		public Rect GetSafeAreaForDevice()
		{
			return default;
		}
	}
}
