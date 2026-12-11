using DG.Tweening;
using UnityEngine;

namespace SYBO.Subway
{
	public class DefaultTeleportEffectController : TeleportEffectController
	{
		private const string ParamFloat_GameSpeed = "GameSpeed";

		[SerializeField]
		protected Material _teleportFXMaterial;

		[SerializeField]
		private GameObject _warpEffectPrefab;

		[SerializeField]
		private float _warpSpeedScale;

		[SerializeField]
		private float _warpPlayOffset;

		[SerializeField]
		private Vector3 _endModelScale;

		protected Material[] _hoverboardMaterialsCache;

		private Animator _warpEffectAnimator;

		protected Renderer[] _hoverboardRenderers;

		private float _timer;

		private float _warpPlayTime;

		private float _teleportDuration;

		private Tweener _scaleTween;

		protected CharacterGraphicsController _characterGraphics;

		public override void Initialize(CharacterInfo characterInfo)
		{
		}

		private void Update()
		{
		}

		public override void OnLaneChangingStarted(int direction)
		{
		}

		protected virtual void EngageStayBehind()
		{
		}

		protected virtual void SetupMaterialCache()
		{
		}

		protected virtual void SetupRendererCache()
		{
		}

		private void OnTeleportUpdate()
		{
		}

		public override void OnLaneChangingFinished()
		{
		}

		private void EndEffect()
		{
		}

		protected virtual void ReapplyCachedMaterials()
		{
		}

		public override void Cleanup()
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
