using System;
using System.Collections.Generic;
using SYBO.Common.Utilities;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class MeshContainer : SingletonMonoBehaviour<MeshContainer>
	{
		private Dictionary<Mesh, ModelInfo> _combinedMeshes;

		private Dictionary<Mesh, Action<ModelInfo>> _combinedMeshCallbacks;

		private Dictionary<CombineableMeshGroup, ModelInfo> _combinedMeshesGroups;

		private Dictionary<CombineableMeshGroup, Action<ModelInfo>> _combinedMeshGroupCallbacks;

		protected override void SubclassInitialize()
		{
		}

		public void AddMesh(Mesh originalMesh, ModelInfo combinedMeshInfo)
		{
		}

		public void RemoveMesh(Mesh originalMesh)
		{
		}

		public bool TryGetMesh(Mesh originalMesh, out ModelInfo combinedMeshInfo)
		{
			combinedMeshInfo = null;
			return false;
		}

		public bool HasCombinedMesh(Mesh originalMesh)
		{
			return false;
		}

		public void NotifyMeshCombineInProgress(Mesh mesh)
		{
		}

		public void NotifyMeshCombineFailed(Mesh mesh)
		{
		}

		public bool IsMeshCombineInProgress(Mesh mesh)
		{
			return false;
		}

		public void AddMeshGroupCombinedCallback(Mesh mesh, Action<ModelInfo> meshReceiveCallback)
		{
		}

		public void RemoveMeshCombinedCallback(Mesh mesh, Action<ModelInfo> meshReceiveCallback)
		{
		}

		public void AddGroup(CombineableMeshGroup combineableMeshGroup, ModelInfo combinedMeshInfo)
		{
		}

		public void RemoveGroup(CombineableMeshGroup combineableMeshGroup)
		{
		}

		public bool TryGetGroupMesh(CombineableMeshGroup combineableMeshGroup, out ModelInfo combinedMeshInfo)
		{
			combinedMeshInfo = null;
			return false;
		}

		public bool HasGroupMesh(CombineableMeshGroup combineableMeshGroup)
		{
			return false;
		}

		public void NotifyMeshGroupCombineInProgress(CombineableMeshGroup meshGroup)
		{
		}

		public void NotifyMeshGroupCombineCanceled(CombineableMeshGroup meshGroup)
		{
		}

		public bool IsMeshGroupCombineInProgress(CombineableMeshGroup meshGroup)
		{
			return false;
		}

		public void AddMeshGroupCombinedCallback(CombineableMeshGroup meshGroup, Action<ModelInfo> meshReceiveCallback)
		{
		}

		public void RemoveMeshGroupCombinedCallback(CombineableMeshGroup meshGroup, Action<ModelInfo> meshReceiveCallback)
		{
		}
	}
}
