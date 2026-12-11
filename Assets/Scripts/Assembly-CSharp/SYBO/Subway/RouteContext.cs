using SYBO.Components.Pooling;
using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Entities;

namespace SYBO.Subway
{
	public class RouteContext
	{
		public ChunkBuilder ChunkBuilder;

		public SyboRandom Random;

		public RouteConfig RouteConfig;

		public EntityManager EntityManager;

		public SpawnPool BlockPool;

		public SpawnPool ChunkPool;

		public SectionConfig SectionConfig;
	}
}
