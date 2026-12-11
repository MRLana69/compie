using System;
using SYBO.Common.Utilities;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.Environments
{
	[Serializable]
	public class TransitionConfig
	{
		[Serializable]
		private class WeightRandomizedTransitionPrefabContainer : WeightRandomizedPrefabContainter<WeightedTransitionPrefab, Transform>
		{
			public EnvironmentKind[] ExcludeEnvironments;

			public float SpawnProbability;
		}

		[Serializable]
		private class WeightedTransitionPrefab : WeightedPrefab<Transform>
		{
		}

		[SerializeField]
		private EnvironmentKind _environmentKind;

		[SerializeField]
		private WeightRandomizedTransitionPrefabContainer _transitionStart;

		[SerializeField]
		private WeightRandomizedTransitionPrefabContainer _transitionEnd;

		public EnvironmentKind EnvironmentKind => null;

		public void Initialize()
		{
		}

		public bool TryGetStartPrefab(EnvironmentKind fromEnvironment, SyboRandom random, out Transform prefab)
		{
			prefab = null;
			return false;
		}

		public bool TryGetEndPrefab(EnvironmentKind toEnvironment, SyboRandom random, out Transform prefab)
		{
			prefab = null;
			return false;
		}
	}
}
