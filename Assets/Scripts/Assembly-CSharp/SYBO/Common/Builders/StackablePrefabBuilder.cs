using System;
using SYBO.Common.Data;
using UnityEngine;

namespace SYBO.Common.Builders
{
	[Serializable]
	public class StackablePrefabBuilder
	{
		private static string _STACKABLE_PREFAB_BUILDER_NAME;

		[SerializeField]
		private StackablePrefabData _stackablePrefabData;

		public StackablePrefabData StackablePrefabData => null;

		public StackablePrefabBuilder(StackablePrefabData stackablePrefabData)
		{
		}

		public GameObject BuildAndAttach(GameObject parentGameObject, Vector3 startWorldPosition, Vector3 endWorldPosition)
		{
			return null;
		}

		private void BuildZDirection(GameObject stackablePrefabBuilder, Vector3 startWorldPosition, Vector3 endWorldPosition, GameObject startPrefab, GameObject midPrefab, GameObject endPrefab)
		{
		}

		private void BuildYDirection(GameObject stackablePrefabBuilder, Vector3 startWorldPosition, Vector3 endWorldPosition, GameObject startPrefab, GameObject midPrefab, GameObject endPrefab)
		{
		}
	}
}
