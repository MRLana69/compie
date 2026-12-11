using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class CharacterEffectsConfig : ScriptableObject
	{
		[SerializeField]
		private ModelAttachPointType _shadowReferenceCenterPoint;

		[SerializeField]
		private GameObject _shadowPrefab;

		[Space]
		[SerializeField]
		private GameObject _jetpackCloud;

		[SerializeField]
		private GameObject _jetpackPuff;

		[SerializeField]
		private GameObject _pogostickCloud;

		[Space]
		[SerializeField]
		private GameObject _hoverboardCrashEffect;

		[SerializeField]
		private GameObject _coinPickupFX;

		[SerializeField]
		private GameObject _powerupPickupFX;

		[SerializeField]
		private GameObject _dizzyStarsFX;

		[SerializeField]
		private Vector3 _coinMagnetEffectsOffset;

		[SerializeField]
		private BushCollisionEffectController _bushLeavesFX;

		[SerializeField]
		private RollDirtEffectController _rollDirtFX;

		[SerializeField]
		private GameObject _grindFX;

		[SerializeField]
		private GameObject _mysteryPowerupFX;

		[SerializeField]
		private GameObject _scoreBoosterFx;

		[SerializeField]
		private GameObject _scoreBoosterMaxFx;

		[SerializeField]
		private float _scoreBoosterFxDelay;

		public GameObject ShadowPrefab => null;

		public ModelAttachPointType ShadowReferenceCenterPoint => null;

		public GameObject JetpackCloud => null;

		public GameObject JetpackPuff => null;

		public GameObject PogostickCloud => null;

		public GameObject HoverboardCrashEffect => null;

		public GameObject CoinPickupFX => null;

		public GameObject PowerupPickupFX => null;

		public GameObject DizzyStarsFX => null;

		public BushCollisionEffectController BushLeavesFX => null;

		public RollDirtEffectController RollDirtFX => null;

		public GameObject GrindFX => null;

		public GameObject MysteryPowerupFX => null;

		public GameObject ScoreBoosterFx => null;

		public GameObject ScoreBoosterMaxFx => null;

		public float ScoreBoosterFxDelay => 0f;
	}
}
