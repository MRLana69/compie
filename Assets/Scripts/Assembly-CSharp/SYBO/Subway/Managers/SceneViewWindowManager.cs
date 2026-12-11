using System.Collections.Generic;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Managers
{
	public class SceneViewWindowManager : SingletonMonoBehaviour<SceneViewWindowManager>
	{
		private Character _character;

		private bool _isEnabled;

		private SceneViewCameraTargetType __sceneViewCameraTargetType;

		private SceneViewCameraZoomType __sceneViewCameraZoomType;

		protected List<SceneViewCameraTargetType> _sceneViewCameraTargetTypes;

		protected int _sceneViewCameraTargetTypesIndex;

		protected List<SceneViewCameraZoomType> _sceneViewCameraZoomTypes;

		protected int _sceneViewCameraZoomTypesIndex;

		public Character Character
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SceneViewCameraTargetType SceneViewCameraTargetType
		{
			get
			{
				return SceneViewCameraTargetType.Character;
			}
			set
			{
			}
		}

		public SceneViewCameraZoomType SceneViewCameraZoomType
		{
			get
			{
				return SceneViewCameraZoomType.Default;
			}
			set
			{
			}
		}

		public Vector3 GetSceneViewPivot()
		{
			return default;
		}

		public Quaternion GetSceneViewRotation()
		{
			return default;
		}

		protected override void SubclassInitialize()
		{
		}

		public void ShowNextSceneViewCameraTargetType()
		{
		}

		public void ShowNextSceneViewZoomType()
		{
		}

		public bool HasSceneView()
		{
			return false;
		}

		public object GetSceneView()
		{
			return null;
		}

		public void UpdatePropertiesOnSceneView()
		{
		}

		private void RepaintSceneView()
		{
		}
	}
}
