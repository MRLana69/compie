using System.Collections.Generic;

namespace SYBO.Components.Analytics
{
	public class SyboRandom
	{
		private IRandomGen _randomGen;

		public SyboRandom()
		{
		}

		public SyboRandom(IRandomGen randomGen)
		{
		}

		public static IRandomGen MakeRandomGen()
		{
			return null;
		}

		public void SetGenerator(IRandomGen randomGen)
		{
		}

		public uint NextUint()
		{
			return 0u;
		}

		public float NextFloat()
		{
			return 0f;
		}

		public double NextDouble()
		{
			return 0.0;
		}

		public float Value()
		{
			return 0f;
		}

		public bool Bool()
		{
			return false;
		}

		public int Range(int min, int max)
		{
			return 0;
		}

		public float Range(float min, float max)
		{
			return 0f;
		}

		public T RandomElement<T>(T[] array)
		{
			return default;
		}

		public T RandomElementNoRepeats<T>(T[] array, T lastPickedElement) where T : class
		{
			return null;
		}

		public T RandomElementNoRepeats<T>(IList<T> array, T lastPickedElement) where T : class
		{
			return null;
		}

		public T RandomElement<T>(IList<T> array)
		{
			return default;
		}

		public int RandomElementIndex<T>(ICollection<T> array)
		{
			return 0;
		}

		public void Shuffle<T>(IList<T> list)
		{
		}
	}
}
