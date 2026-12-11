using System.Collections;
using System.Collections.Generic;

namespace SYBO.Subway.Routes.Builders.Worker
{
	public class RouteBuilderWorker
	{
		private class WorkWrapper
		{
			private readonly Stack<IEnumerator> _workStack;

			public readonly RouteChunk Chunk;

			public readonly WorkType WorkType;

			private int _workIteration;

			public bool IsDone => false;

			public WorkWrapper(RouteChunk chunk, Stack<IEnumerator> workStack, WorkType workType)
			{
			}

			public bool Work()
			{
				return false;
			}

			public void WorkUntilDone()
			{
			}
		}

		private enum WorkType
		{
			Spawning = 0,
			Despawning = 1
		}

		private const float WorkSpeedupDistanceFactorDefault = 0f;

		private const float WorkSpeedupDistanceFactorMax = 1f;

		private const float WorkTimeAllowanceMin = 0.002f;

		private const float WorkTimeAllowanceMax = 0.005f;

		private const int SpawnSpeedupDistance = 100;

		private const int CleanupSpeedupDistance = 1830;

		private Dictionary<RouteChunk, WorkWrapper> _chunkToWorkWrapperMap;

		private Queue<WorkWrapper> _spawnWorkQueue;

		private Queue<WorkWrapper> _despawnWorkQueue;

		private Queue<WorkWrapper> _activeWorkQueue;

		public void EnqueueSpawnWork(RouteChunk chunk, IEnumerator workRoutine, bool instantComplete = false)
		{
		}

		public void EnqueueDespawnWork(RouteChunk chunk, IEnumerator workRoutine, bool instantComplete = false)
		{
		}

		private void EnqueueWork(RouteChunk chunk, IEnumerator workRoutine, WorkType workType, bool instantComplete = false)
		{
		}

		private void SwitchActiveWorkQueue()
		{
		}

		private float ComputeDistanceFactor(float chunkEdgeZ, float requiredDonePositionZ, float workRampupDistance)
		{
			return 0f;
		}

		public void UpdateWorker(float reqPositionReadyGameZ, float reqPositionCleanedUpGameZ)
		{
		}
	}
}
