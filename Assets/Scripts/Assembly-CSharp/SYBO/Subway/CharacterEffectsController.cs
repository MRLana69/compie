using System.Collections;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.Pooling;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterEffectsController : MonoBehaviour
	{
		[SerializeField]
		private string _effectsPoolName;

		[SerializeField]
		private CharacterEffectsConfig _config;

		[SerializeField]
		private Transform _effectsRoot;

		[SerializeField]
		private Transform _effectsRootUpper;

		[SerializeField]
		private Transform _hoverboardCrashEffectRoot;

		[SerializeField]
		private Transform _jetpackPuffEffectRoot;

		[SerializeField]
		private Transform _mysteryPickupEffectRoot;

		[SerializeField]
		private ParticleSystem _reviveEffect;

		[SerializeField]
		private ModelAttachPointType _magnetVFXAttachPoint;

		[SerializeField]
		private ModelAttachPointType _regularCoinVFXAttachPoint;

		[SerializeField]
		private Vector3 _regularCoinVFXAttachPointOffset;

		[SerializeField]
		private EventChannelBool _mysteryPowerupSelected;

		[SerializeField]
		private ShadowEffectController _shadowController;

		private SpawnPool _pool;

		private ParticleSystem _hoverboardCrashEffect;

		private ParticleSystem _mysterPickupEffect;

		private JetpackEffectsController _jetpackEffects;

		private PogostickEffectsController _pogostickEffects;

		private DizzyStarsEffectsController _dizzyStarsEffect;

		private Transform _shadowEffect;

		private BushCollisionEffectController _bushLeavesEffect;

		private RollDirtEffectController _rollDirtEffect;

		private Transform _grindEffect;

		private ThemeConfig _currentTheme;

		private List<ThemeEffect> _currentThemeEffects;

		private PowerupPickupAnimation _powerupPickupAnimation;

		private Transform _coinEffectsTransform;

		private Transform _powerupEffectsTransform;

		private Animator[] _scoreBoosterEffectAnimators;

		private ParticleSystem _scoreBoosterMaxEffect;

		public ModelAttachPoints CharacterAttachPoints { get; set; }

		public Transform CurrentShadow => null;

		private void Start()
		{
		}

		private void CreateEffectsPool()
		{
		}

		public void PrepareForRun()
		{
		}

		public void SetTheme(ThemeConfig themeConfig)
		{
		}

		private void RemoveOldThemeEffects()
		{
		}

		private void AddThemeEffects()
		{
		}

		public void ShowJetpackEffects(bool show, ModelAttachPoints jetpackAttachPoints = null)
		{
		}

		public void ShowJetpackBoostEffect(float time = 1.5f)
		{
		}

		public void ShowJetpackPuffEffect()
		{
		}

		public void ShowPogostickEffects(bool show, ModelAttachPoints pogostickAttachPoints = null)
		{
		}

		public void ShowScoreBoosterEffects(int tier, bool maxTier)
		{
		}

		private IEnumerator ShowScoreBoosterEffect(Animator animator, float delay)
		{
			return null;
		}

		public Transform ShowShadow()
		{
			return null;
		}

		public void HideShadow()
		{
		}

		public void ShowDizzyStars()
		{
		}

		public void HideDizzyStars()
		{
		}

		public void ShowHoverboardCrashEffect()
		{
		}

		public void ShowReviveEffect()
		{
		}

		public void ShowMysteryPowerupEffect(bool board)
		{
		}

		public void ShowBushLeaves()
		{
		}

		public void HideBushLeaves()
		{
		}

		public void ShowRollDirt()
		{
		}

		public void HideRollDirt()
		{
		}

		public void ShowGrind()
		{
		}

		public void HideGrind()
		{
		}

		public Transform PlayEffectOnCharacter(GameObject effectPrefab, ModelAttachPointType modelAttachPoint = null, bool usePool = false)
		{
			return null;
		}

		public void StopEffectOnCharacter(Transform effectTransform)
		{
		}

		public void HideAll()
		{
		}

		private Transform ShowEffect(GameObject prefab, Transform parent, bool usePool = true)
		{
			return null;
		}

		public void MoveCoinVFXToMagnet()
		{
		}

		public void ResetCoinVFX()
		{
		}

		private void Update()
		{
		}

		public void Reset()
		{
		}
	}
}
