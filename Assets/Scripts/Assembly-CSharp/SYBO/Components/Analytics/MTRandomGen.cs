using System;
using System.Runtime.CompilerServices;

namespace SYBO.Components.Analytics
{
	public class MTRandomGen : IMTRandomGen, IRandomGen
	{
		private const int N = 624;

		private const int M = 397;

		private const uint UPPER_MASK = 2147483648u;

		private const uint LOWER_MASK = 2147483647u;

		private static readonly uint[] MAG01;

		private uint[] _mt;

		private int _mti;

		private uint _initialSeed;

		private int _randomIncrement;

		[CompilerGenerated]
		private Action<int> m_OnRandomIncrementChanged;

		public uint Seed => 0u;

		public int SeedIncrement => 0;

		public event Action<int> OnRandomIncrementChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public MTRandomGen(uint seed, int increment)
		{
		}

		private void Twist()
		{
		}

		public uint NextUint()
		{
			return 0u;
		}
	}
}
