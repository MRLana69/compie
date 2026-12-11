using System;
using System.Runtime.CompilerServices;
using SYBO.Subway.Level;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Themes
{
	public class ThemeManager : MonoBehaviour
	{
		[SerializeField]
		private Vector4 _distortion;

		[SerializeField]
		private Theme _theme;

		private Theme _themeRefDuplicate;

		private CameraCulling _cameraCulling;

		private float _backgroundStartDistance;

		private float _backgroundToFogBlendStartDistance;

		private static bool _applicationQuitting;

		private static ThemeManager _instance;

		[CompilerGenerated]
		private Action<Theme> m_ThemeChanged;

		public Theme Theme => null;

		public bool DistortionYFlipped
		{
			set
			{
			}
		}

		public static ThemeManager Instance => null;

		public event Action<Theme> ThemeChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void PrepoolThemePrefabs()
		{
		}

		private void Update()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnValidate()
		{
		}

		private void OnDestroy()
		{
		}

		public void ForceRefresh()
		{
		}

		private void ResetTheme()
		{
		}

		private void SetShaderStates()
		{
		}

		private void UIScreenController_OnApplicationResumed()
		{
		}

		public int GetEnvironmentModelVariationCount(RouteCategory routeCategory, EnvironmentKind envTypeInfo)
		{
			return 0;
		}

		public bool NeedSameVariationForAllSegments(EnvironmentType envType)
		{
			return false;
		}

		public Transform GetEnvironmentSegmentModel(RouteCategory routeCategory, EnvironmentKind envKind, EnvironmentSequence sequence, EnvironmentSide side, int variation)
		{
			return null;
		}

		private EnvironmentSegmentParts? GetSequenceModel(EnvironmentSegmentSequence segments, EnvironmentSequence sequence)
		{
			return null;
		}
	}
}
