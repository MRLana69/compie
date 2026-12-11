using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class ToolboxPrefab : MonoBehaviour
	{
		public enum PlacementLocationType
		{
			Default = 0,
			Top = 1,
			Back = 2
		}

		public PlacementLocationType PlacementLocation;

		public string TransformParentPath;

		public string ToolboxHierarchyPath;

		public bool RequireSelectedChunk;
	}
}
