using UnityEngine;

namespace SYBO.Subway.Level
{
	public class EnvironmentBase : EnvironmentObject
	{
		public enum EnvironmentBaseType
		{
			Tracks = 0,
			Empty = 1
		}

		[SerializeField]
		private EnvironmentBaseType _type;

		[SerializeField]
		private int _numTracks;

		[SerializeField]
		private int _blockCount;

		public EnvironmentBaseType Type => EnvironmentBaseType.Tracks;

		public int NumTracks => 0;

		public int BlockCount => 0;

		private void OnValidate()
		{
		}
	}
}
