namespace SYBO.RunnerCore.BuildingBlocks
{
	public struct SectionInstance
	{
		public ISectionIterator Iterator;

		public SectionConfig Config;

		public bool IsValid => false;
	}
}
