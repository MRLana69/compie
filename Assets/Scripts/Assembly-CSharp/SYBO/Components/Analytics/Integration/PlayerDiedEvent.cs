using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class PlayerDiedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public int GameID;

		[SerializeField]
		public int RunTime;

		[SerializeField]
		public string DeathCause;

		[SerializeField]
		public string LastObstacle;

		[SerializeField]
		public float Speed;

		[SerializeField]
		public string Chunk;

		[SerializeField]
		public string ChunkPrev;

		[SerializeField]
		public string ChunkNext;

		[SerializeField]
		public float PositionInChunk;

		[SerializeField]
		public string Lane;

		[SerializeField]
		public int MaxFrameTime2s;

		public override string EventName => null;
	}
}
