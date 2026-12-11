using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemedTrack : ThemedAsset
	{
		[SerializeField]
		private List<ThemedTrackConfiguration> _configurations;

		[SerializeField]
		private MeshRenderer _meshRendererLOD0;

		[SerializeField]
		private MeshFilter _meshFilterLOD0;

		[SerializeField]
		private MeshRenderer _meshRendererLOD1;

		[SerializeField]
		private MeshFilter _meshFilterLOD1;

		public void SetType(TrackType trackType)
		{
		}

		private ThemedTrackConfiguration GetConfig(TrackType trackType)
		{
			return null;
		}
	}
}
