using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class ShadowEffectController : CacheBehavior
	{
		private const float AnimationTolerance = 36f;

		private const float SquaredJumpHeight = 1000f;

		private const float MinShadowSize = 1f;

		private const float MaxShadowSize = 1.75f;

		private const float MinShadowAlpha = 0.4f;

		private const float MaxShadowAlpha = 1f;

		private const float ShadowTrackOffset = 0.6f;

		[SerializeField]
		private MeshRenderer _renderer;

		[SerializeField]
		private bool _raycastShadowPositioning;

		private Color _materialColor;

		private Material _material;

		private float _shadowOffset;

		private RaycastHit[] hits;

		private int hitCount;

		private int collisionMask;

		public Transform CharacterCenter { get; set; }

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void OnDrawGizmos()
		{
		}

		public void SetVisible(bool visible)
		{
		}

		public void ToggleShadow()
		{
		}

		public void EnableExtraOffset(bool enabled)
		{
		}

		public void SetShadowMaterial(Material material)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
