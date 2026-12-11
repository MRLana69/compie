using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class ThemeConfig : KeyScriptableObject
	{
		public Theme Theme;

		public BoundaryConfig Boundaries;

		public Mesh GuardMesh;

		public Mesh DogMesh;

		public Material GuardAndDogMaterial;

		public RuntimeAnimatorController GuardAnimatorControllerOverride;

		public RuntimeAnimatorController DogAnimatorControllerOverride;

		public AudioClip BackgroundMusic;

		public float BackgroundMusicVolume;

		public Material Lights;

		public Color TrainLight;

		public List<ThemeEffect> ThemeEffects;

		public Color BushCollisionColor;

		public Color RollDirtRockColor;

		public Color RollDirtDustColorMin;

		public Color RollDirtDustColorMax;

		public Color FogColor;

		public float FogStartDistance;

		public float FogEndDistance;

		public float CameraFar;

		private Transform _linkedSun;

		public float LightDirect;

		public float LightAmbient;

		public Vector3 LightDirection;

		public Color LightColor;

		public float DistanceFromPlayer;

		public Material OverrideShadowMaterial;

		public Material Skybox;

		public Vector2 Limits;

		public bool ForceSkylineToBack;

		public List<BackgroundLayer> BackgroundLayers;

		public LegendaryPrefabConfig[] LegendaryPrefabs;

		public void ApplyRenderSettings()
		{
		}

		public string GetCityId()
		{
			return null;
		}
	}
}
