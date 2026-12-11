namespace SYBO.Components.Analytics
{
	public class LoggingRandomGen : IMTRandomGen, IRandomGen
	{
		private IMTRandomGen _gen;

		public uint Seed => 0u;

		public int SeedIncrement => 0;

		public LoggingRandomGen(IMTRandomGen gen)
		{
		}

		public uint NextUint()
		{
			return 0u;
		}
	}
}
