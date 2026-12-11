using System;
using SYBO.Components.Pooling;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ModularRewardWidget : BaseRewardWidget
	{
		[Serializable]
		private class TypedRewardContainer
		{
			public RewardType RewardType;

			public ModularRewardContainer RewardContainer;

			public NameDisplayMode NameDisplayMode;
		}

		[SerializeField]
		private TypedRewardContainer[] _rewardContainers;

		[SerializeField]
		private Transform _containerRoot;

		[SerializeField]
		private bool _useSpawnPool;

		[SerializeField]
		private string _spawnPoolName;

		[SerializeField]
		private bool _cleanupBeforeDestroying;

		private ModularRewardContainer _currentRewardContainer;

		protected SpawnPool _spawnPool;

		private Camera _currentRenderCamera;

		private Transform _currentModelRoot;

		private RewardItemData _rewardItemData;

		public RewardItemData RewardItemData => null;

		public ModularRewardContainer CurrentContainer => null;

		public Transform ContainerRoot => null;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		public override void Cleanup()
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		private ModularRewardContainer GetContainer(RewardType type)
		{
			return null;
		}

		private NameDisplayMode GetNameDisplayMode(RewardType rewardType)
		{
			return NameDisplayMode.None;
		}

		public ModularRewardContainer GetContainerPrefab(RewardType type)
		{
			return null;
		}

		private void PrepareSpawning()
		{
		}

		private void DestroyCurrentContainer()
		{
		}
	}
}
