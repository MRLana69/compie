using UnityEngine;

namespace SYBO.Subway.Level
{
	public class Environment : EnvironmentObject
	{
		[SerializeField]
		private EnvironmentKind _environmentKind;

		[SerializeField]
		private int _blockCount;

		public EnvironmentKind EnvironmentKind => null;

		public int BlockCount => 0;

		private void OnValidate()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
