using System;
using SYBO.Components.Utilities;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Utilities
{
	[ExecuteInEditMode]
	public class DebugSettings : SingletonMonoBehaviour<DebugSettings>
	{
		[NonSerialized]
		public bool _active;

		[SerializeField]
		private bool _unlockedSceneCamera;

		[SerializeField]
		private bool _characterInvincible;

		[SerializeField]
		private bool _dontUseAssetBundlesInEditor;

		[SerializeField]
		private bool _useManifestsForAssetBundlesInEditor;

		[SerializeField]
		private bool _dontUseIdles;

		[SerializeField]
		private bool _forceHighResCharacterTextures;

		[SerializeField]
		private bool _editorDevicePerformanceLevelOverride;

		[SerializeField]
		private DeviceInfo.PerformanceLevel _editorDevicePerformanceLevel;

		[SerializeField]
		private bool _useDebugZDistanceTargetPosition;

		[SerializeField]
		private bool _useQueuedEnvironmentKinds;

		[SerializeField]
		private EnvironmentKind[] _queuedEnvironmentKinds;

		public static bool IsAllowed => false;

		public static bool UnlockedSceneCamera => false;

		public static bool CharacterInvincible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool DontUseBaseBundleInEditor
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool UseManifestsForAssetBundlesInEditor => false;

		public static bool DontUseIdles
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool ForceHighResCharacterTextures => false;

		public static bool OverrideEditorDevicePerformanceLevel => false;

		public static DeviceInfo.PerformanceLevel EditorDevicePerformanceLevel => DeviceInfo.PerformanceLevel.Low;

		public static bool UseDebugZDistanceTargetPosition
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool UseQueuedEnvironmentKinds
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static EnvironmentKind[] QueuedEnvironmentKinds
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected override void SubclassInitialize()
		{
		}

		private static void CheckIsAllowed()
		{
		}

		private void ValidateEnvironmentKinds()
		{
		}
	}
}
