using System.Collections.Generic;
using SYBO.Components.Utilities;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Managers
{
	public class AssetManager : SingletonMonoBehaviour<AssetManager>
	{
		private Dictionary<EnvironmentBaseInfo, Transform> _combinedEnvBaseModels;

		protected override void SubclassInitialize()
		{
		}

		public Transform GetEnvironmentBaseModel(EnvironmentBaseInfo envBaseInfo)
		{
			return null;
		}

		private void CreateModelInstances(out GroundAssetGroup instances)
		{
			instances = default;
		}

		private void DestroyModelInstances(ref GroundAssetGroup ga)
		{
		}

		public void CombineGroundModels()
		{
		}

		public void CombineEnvironmentBaseModelsAndStore(EnvironmentBaseInfo envBaseInfo, Transform left, Transform mid, Transform right, int preloadAmount = 2)
		{
		}

		public static Transform[] GetEnvironmentBasePrefabs(EnvironmentBaseInfo envBaseInfo)
		{
			return null;
		}

		public static Transform[] GetPrefabsForBaseInfo(GroundAssetGroup ga, EnvironmentBaseInfo envBaseInfo)
		{
			return null;
		}
	}
}
