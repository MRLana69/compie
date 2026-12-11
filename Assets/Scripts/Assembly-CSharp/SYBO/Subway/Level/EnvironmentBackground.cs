using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Routes;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class EnvironmentBackground : MonoBehaviour
	{
		[SerializeField]
		private List<BackgroundLayer> _backgroundLayers;

		private List<BackgroundCulling> _backgroundCulling;

		private Material _cullingMaterial;

		private Transform _characterCameraTransform;

		private Transform _transform;

		private ThemeManager _themeManager;

		private Theme _theme;

		private WaitForSeconds _waitForOneSecond;

		private float _layerSpacing;

		private EnvironmentType _lastSpawnedEnvironmentType;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private IEnumerator Start()
		{
			return null;
		}

		private void ThemeManager_ThemeChanged(Theme theme)
		{
		}

		private void ResetBackground(Theme theme)
		{
		}

		private void LateUpdate()
		{
		}

		private void ExecuteOnEachBackgroundLayer(Action<BackgroundLayer> actionToExecute)
		{
		}

		private void UpdateLayer(BackgroundLayer layer)
		{
		}

		private void ClearData(BackgroundLayer layer)
		{
		}

		private void PrepareLayer(BackgroundLayer layer)
		{
		}

		private BackgroundObject InitializeBackgroundObject(BackgroundObject bgObject, BackgroundLayer layer)
		{
			return null;
		}

		private void PlaceMovingSingleObjects(List<BackgroundObject> singleObjects, BackgroundLayer layer)
		{
		}

		private void PlaceSkylineFillObjects(BackgroundLayer layer)
		{
		}

		private float GetMaxBoundsSizeX(IEnumerable<MeshRenderer> meshRenderers)
		{
			return 0f;
		}

		private int UpdateMovingSingleObjects(List<BackgroundObject> singleObjects, BackgroundLayer layer, int spawnElementIndex)
		{
			return 0;
		}

		private void UpdateSkylineFillMovement(List<BackgroundObject> bgObjects, BackgroundLayer layer)
		{
		}

		private float GetZ(int layerIndex)
		{
			return 0f;
		}

		private void SetObjectVisibility(BackgroundObject bo, bool visibility)
		{
		}

		private void RouteChunk_OnEnvironmentSegmentSpawned(EnvironmentKind kind, int gamePositionZ, Route route)
		{
		}

		private void Game_OnMenuScreenShown()
		{
		}
	}
}
