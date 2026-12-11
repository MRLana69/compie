using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ThemedTrackConfiguration
	{
		public TrackType TrackType;

		public Mesh MeshLOD0;

		public Mesh MeshLOD1;

		public Material[] Materials;
	}
}
