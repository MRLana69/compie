using System;
using System.Collections.Generic;
using SYBO.Subway.Level;
using SYBO.Subway.Level.Environments;
using SYBO.Subway.Visuals;
using UnityEngine;

namespace SYBO.Subway.Themes
{
	public class Theme : ScriptableObject
	{
		[Serializable]
		private class ThemePreloadSetting
		{
			[SerializeField]
			[HideInInspector]
			private string _prefabName;

			[SerializeField]
			private Transform _prefab;

			[SerializeField]
			private int _preloadAmountLowPerf;

			[SerializeField]
			private int _preloadAmountMediumPerf;

			[SerializeField]
			private int _preloadAmountHighPerf;

			public Transform Prefab => null;

			public ThemePreloadSetting(Transform prefab)
			{
			}

			public void SetPreloadAmount(DeviceInfo.PerformanceLevel perfLevel, int amount)
			{
			}

			public int GetPreloadAmount(DeviceInfo.PerformanceLevel perfLevel)
			{
				return 0;
			}
		}

		public const string ThemesPath = "Assets/Themes";

		private const float MinFogTransitionDistance = 1f;

		public const string GenericAssetDirectoryName = "0.00_Generic";

		[SerializeField]
		private Background _background;

		[SerializeField]
		private DistantEnvironmentController.DistantObjectGlobalConfig _distantObjectGlobalConfig;

		[SerializeField]
		private DistantEnvironmentController.DistantObjectConfig[] _distantObjectConfigs;

		[SerializeField]
		private TransitionConfig[] _environmentTransitionConfigs;

		[SerializeField]
		private Color _fogColor;

		[SerializeField]
		private float _fogStartDistance;

		[SerializeField]
		private float _fogEndDistance;

		[SerializeField]
		private float _backgroundStartDistance;

		[SerializeField]
		private float _distantFogStartDistance;

		[SerializeField]
		private float _distantFogEndDistance;

		[SerializeField]
		private float _distantBackgroundStartDistance;

		[SerializeField]
		private Color _glowGoldColor;

		[SerializeField]
		private Material _glowGold;

		[SerializeField]
		private float _glowGoldFalloff;

		[SerializeField]
		private ThemeEffect[] _effects;

		[SerializeField]
		private bool _roofedCullingEnabled;

		[SerializeField]
		private EnvironmentType[] _roofedCullingEnvironmentsHigh;

		[SerializeField]
		private EnvironmentType[] _roofedCullingEnvironmentsLow;

		[SerializeField]
		private RoofedCulling.CustomRoofedCulling[] _roofedCullingEnvironmentsCustom;

		[SerializeField]
		private Color _rollImpactRockColor;

		[SerializeField]
		private Color _rollImpactDustColorMin;

		[SerializeField]
		private Color _rollImpactDustColorMax;

		[SerializeField]
		private MaterialGroup[] _devicePerformanceRelativeMaterials;

		[SerializeField]
		private GenericAndThemePrefabGroup[] _prefabMappingsGeneric;

		[SerializeField]
		private RouteEnvironmentModelAssets[] _routeEnvironmentModelAssets;

		public const string FieldPatternGroundAsset = "_groundAssets.";

		[SerializeField]
		private GroundAssetGroup _groundAssets;

		[SerializeField]
		private List<EnvironmentKind> _baseIgnoredEnvironmentKinds;

		[SerializeField]
		private AudioClip _gameMusic;

		[SerializeField]
		private List<ThemePreloadSetting> _themePreloadSettings;

		[NonSerialized]
		private bool _initialized;

		private Dictionary<GameObject, GameObject> _genericToThemePrefabDict;

		private Dictionary<Material, Material> _devicePerformanceRelativeMaterialsDict;

		public Shader BackgroundLayerCommonMaterialShader => null;

		public float BackgroundLayerSpacing => 0f;

		public float BackgroundSkylineLeftLimit => 0f;

		public float BackgroundSkylineRightLimit => 0f;

		public BackgroundLayer[] BackgroundLayers => null;

		public BackgroundCulling[] BackgroundCulling => null;

		public Color BackgroundCullingColor => default;

		public DistantEnvironmentController.DistantObjectGlobalConfig DistantObjectGlobalConfig => null;

		public DistantEnvironmentController.DistantObjectConfig[] DistantObjectConfigs => null;

		public Color FogColor => default;

		public Color BackgroundGradientTopColor => default;

		public Color BackgroundGradientBottomColor => default;

		public float FogStartDistance => 0f;

		public float FogEndDistance => 0f;

		public float BackgroundStartDistance => 0f;

		public float DistantFogStartDistance => 0f;

		public float DistantFogEndDistance => 0f;

		public float DistantBackgroundStartDistance => 0f;

		public float BackgroundGradientBottom => 0f;

		public float BackgroundGradientTop => 0f;

		public Material GlowGoldMaterial => null;

		public Color GlowGoldColor => default;

		public float GlowGoldFalloff => 0f;

		public ThemeEffect[] Effects => null;

		public bool RoofedCullingEnabled => false;

		public EnvironmentType[] RoofedCullingEnvironmentsHigh => null;

		public EnvironmentType[] RoofedCullingEnvironmentsLow => null;

		public RoofedCulling.CustomRoofedCulling[] RoofedCullingEnvironmentsCustom => null;

		public AudioClip GameMusic => null;

		public Color RollImpactRockColor => default;

		public Color RollImpactDustColorMin => default;

		public Color RollImpactDustColorMax => default;

		public GenericAndThemePrefabGroup[] GenericToThemePrefabMappingGroups => null;

		public RouteEnvironmentModelAssets[] RouteEnvironmentModelAssets => null;

		public GroundAssetGroup GroundAssets => default;

		public string ThemePath => null;

		public TransitionConfig[] EnvironmentTransitionConfigs => null;

		private void OnEnable()
		{
		}

		private void EditorInitData()
		{
		}

		public void Initialize()
		{
		}

		public void InitializeEnvironmentTransitions()
		{
		}

		public void PrepoolPrefabs()
		{
		}

		public bool TryGetDevicePerformanceRelativeMaterial(Material material, out Material performanceRelative)
		{
			performanceRelative = null;
			return false;
		}

		public bool TryGetThemePrefabFromGeneric(GameObject genericPrefab, out GameObject themePrefab)
		{
			themePrefab = null;
			return false;
		}

		public bool TryGetSynchronizedThemeAssetFromGeneric(GameObject genericPrefab, out GameObject themePrefab)
		{
			themePrefab = null;
			return false;
		}

		public bool ShouldIgnoreBase(EnvironmentKind envKind)
		{
			return false;
		}

		public float GetCameraDistanceToClosestBackgroundLayer()
		{
			return 0f;
		}
	}
}
