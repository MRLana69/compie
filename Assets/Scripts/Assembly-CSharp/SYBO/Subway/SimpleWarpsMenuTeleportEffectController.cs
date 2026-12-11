using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class SimpleWarpsMenuTeleportEffectController : MenuTeleportEffectController
	{
		[SerializeField]
		private GameObject _startWarp;

		[SerializeField]
		private GameObject _endWarp;

		[SerializeField]
		private ModelAttachPointType _warpAttachPoint;

		[SerializeField]
		private Vector3 _scale;

		[SerializeField]
		private float _teleportEndDuration;

		private Quaternion _startWarpRotation;

		private Quaternion _endWarpRotation;

		public override void Initialize(MenuCharacter menuCharacter)
		{
		}

		public override void Cleanup()
		{
		}

		private void Update()
		{
		}

		public override void TeleportStart()
		{
		}

		public override void TeleportEnd()
		{
		}

		private void PlayNextWarp()
		{
		}

		private void HideWarps()
		{
		}
	}
}
