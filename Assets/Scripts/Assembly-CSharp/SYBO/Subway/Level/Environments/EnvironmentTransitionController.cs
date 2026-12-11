using System.Collections.Generic;
using SYBO.Components.Utilities;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.Environments
{
	public class EnvironmentTransitionController : SingletonMonoBehaviour<EnvironmentTransitionController>
	{
		private EnvironmentKind _lastEnvironmentKind;

		private Queue<Transform> _spawnedTransitions;

		protected override void SubclassInitialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void RouteChunk_OnEnvironmentSegmentSpawned(EnvironmentKind environmentKind, int gamePositionZ, Route route)
		{
		}

		private void Spawn(Transform prefab, int gamePositionZ)
		{
		}

		private void Game_OnGameEnded()
		{
		}

		private void LateUpdate()
		{
		}

		private void DespawnFirstInstance()
		{
		}
	}
}
