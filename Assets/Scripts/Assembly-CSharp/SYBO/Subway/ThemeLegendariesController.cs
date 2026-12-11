using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeLegendariesController : MonoBehaviour
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private EventChannel _gameEndedEvent;

		private Transform _characterTransform;

		private LegendaryPrefabInstance[] _instances;

		private void Awake()
		{
		}

		private void OnGameEnded()
		{
		}

		private void OnWorldRepositioned(float distance)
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

		private void DestroyInstance()
		{
		}
	}
}
