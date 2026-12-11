using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class FootstepAudioClipInfo : AudioClipInfo
	{
		[SerializeField]
		private FootstepMapping[] _mapping;

		private CharacterMotor _characterMotor;

		private int _lastSurfaceFetchFrame;

		private SurfaceKind _lastSurface;

		public override AudioClip Clip => null;

		public override float MinPitch => 0f;

		public override float MaxPitch => 0f;

		public override float MinVolume => 0f;

		public override float MaxVolume => 0f;

		private SurfaceKind GetSurface()
		{
			return SurfaceKind.None;
		}

		private FootstepMapping GetMappingForSurface(SurfaceKind surface)
		{
			return null;
		}
	}
}
