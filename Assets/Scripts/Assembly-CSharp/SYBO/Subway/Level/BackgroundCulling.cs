using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class BackgroundCulling
	{
		private struct CullingBlock
		{
			public int CullingStartGamePositionZ;

			public int CullingEndGamePositionZ;
		}

		private const string BackgroundCullingAlphaPropertyName = "_BackgroundCullingAlpha";

		private const float FadeOutOffset = 100f;

		public EnvironmentType EnvironmentType;

		public Mesh CullingMesh;

		public float CullingStartOffset;

		private LinkedList<CullingBlock> _cullingBlocks;

		private Transform _transform;

		private MeshRenderer _renderer;

		private static float CullingOffset => 0f;

		public void Initialize(Material material, int renderQueue)
		{
		}

		public void SetCullingStartZ(int gamePositionZ)
		{
		}

		public void SetCullingEndZ(int gamePositionZ)
		{
		}

		public void UpdateCulling(float gamePositionZ)
		{
		}

		public void Reset()
		{
		}

		private static float CalculateCullingAlpha(float gamePositionZ, CullingBlock block)
		{
			return 0f;
		}
	}
}
