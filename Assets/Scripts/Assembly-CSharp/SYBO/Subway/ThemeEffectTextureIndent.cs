using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectTextureIndent : ThemeEffectSegments
	{
		private const int TextureSize = 16;

		[SerializeField]
		private MeshRenderer _rendererSegmentA;

		[SerializeField]
		private MeshRenderer _rendererSegmentB;

		[SerializeField]
		private Material _materialSegmentA;

		[SerializeField]
		private Material _materialSegmentB;

		[SerializeField]
		private float _UVPadding;

		[SerializeField]
		private Transform _staticSegment;

		[SerializeField]
		private float _distanceForIndent;

		[SerializeField]
		private float _trackWidth;

		[SerializeField]
		private ParticleSystem _playerParticleSpray;

		private Texture2D _textureSegmentA;

		private Texture2D _textureSegmentB;

		private Material _clonedMaterialSegmentA;

		private Material _clonedMaterialSegmentB;

		protected Texture2D _activeTextureSegment;

		protected Texture2D _inactiveTextureSegment;

		protected float[] _localActivePixelData;

		protected float[] _localInactivePixelData;

		private bool _isIndenting;

		private CharacterMotor _characterMotor;

		public override void OnEnable()
		{
		}

		public override void Initialize(Transform root)
		{
		}

		protected override void OnSegmentSwap()
		{
		}

		private void UpdateStaticSegments()
		{
		}

		protected override void OnUpdateActiveEffect()
		{
		}

		protected virtual void OnIndentChange(bool showIndent)
		{
		}

		protected virtual bool ShouldIndent()
		{
			return false;
		}

		protected void ShowExplosion(Vector3 characterPos, Transform segment, Texture2D texture, float[] pixelData)
		{
		}

		private float FillIn(Vector3 characterPos, Transform segment, Texture2D texture, float[] pixelData)
		{
			return 0f;
		}

		private void GetPixelPosition(Vector3 characterPos, Transform segment, out int pixelX, out int pixelY, out float intensity)
		{
			pixelX = default;
			pixelY = default;
			intensity = default;
		}

		private void ApplyColorChange(int pixelX, int pixelY, float intensity, Texture2D texture, float[] pixelData)
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
