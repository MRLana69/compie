namespace SYBO.Components.Analytics
{
	public class UnsyncedMTRandomGen : IMTRandomGen, IRandomGen
	{
		private MTRandomGen _gen;

		public uint Seed => 0u;

		public int SeedIncrement => 0;

		public uint NextUint()
		{
			return 0u;
		}
	}
}
