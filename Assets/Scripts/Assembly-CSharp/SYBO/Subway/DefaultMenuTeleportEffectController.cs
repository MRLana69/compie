using DG.Tweening;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class DefaultMenuTeleportEffectController : MenuTeleportEffectController
	{
		[SerializeField]
		private Material _teleportFXMaterial;

		[SerializeField]
		private GameObject _warpEffectPrefab;

		[SerializeField]
		private ModelAttachPointType _warpAttachPoint;

		[SerializeField]
		private Vector3 _endModelScale;

		[SerializeField]
		private float _teleportStartDuration;

		[SerializeField]
		private float _teleportEndDuration;

		private Animator _warpEffectAnimator;

		private Material[] _hoverboardMaterialsCache;

		private Tweener _scaleTween;

		private Transform RootTransform => null;

		private void Update()
		{
		}

		public override void Cleanup()
		{
		}

		public override void TeleportStart()
		{
		}

		public override void TeleportEnd()
		{
		}

		private void InitWarp()
		{
		}

		private void PlayWarp()
		{
		}
	}
}
