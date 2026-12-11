namespace SYBO.RunnerCore.BuildingBlocks
{
	public interface ISectionIterator
	{
		Chunk GetNextChunkPrefab(SyboRandom random);

		bool HasNextChunk();

		void PrepareSection(SyboRandom random);
	}
}
