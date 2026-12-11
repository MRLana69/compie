using System;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class FootstepMapping
	{
		public SurfaceKind SurfaceKind;

		public AudioClip AudioClip;

		public float MinPitch;

		public float MaxPitch;

		public float MinVolume;

		public float MaxVolume;
	}
}
