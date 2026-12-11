using SYBO.Common;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	public class LandingChunkHelper : MonoBehaviour
	{
		[SerializeField]
		private EventChannelFloat _landingPlacedEvent;

		[SerializeField]
		private Chunk _chunk;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void OnPrepared(Chunk chunk)
		{
		}
	}
}
