using UnityEngine;

namespace SYBO.Subway.Placeholders.PrefabProviders
{
	public class PlaceholderPrefabProvider : PlaceholderPrefabProviderBase
	{
		[SerializeField]
		protected Transform _prefab;

		[SerializeField]
		public DeviceInfo.PerformanceLevel MinDevicePerformance;

		protected bool evaluated;

		public Transform Prefab
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal override int PrefabCount => 0;

		internal override void Evaluate()
		{
		}

		internal override Transform GetPrefab(int prefabIndex)
		{
			return null;
		}
	}
}
