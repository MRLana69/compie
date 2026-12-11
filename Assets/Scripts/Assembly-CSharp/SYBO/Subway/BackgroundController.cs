using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class BackgroundController : MonoBehaviour
	{
		[SerializeField]
		private BoolVariable _runPaused;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private Material _baseMaterial;

		[SerializeField]
		private Material _DepthMaterial;

		private float _distanceFromPlayer;

		private List<BackgroundLayerController> _layers;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void HandleThemePrepared(ThemeConfig themeConfig)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
