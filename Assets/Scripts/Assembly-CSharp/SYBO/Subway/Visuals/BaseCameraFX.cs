using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class BaseCameraFX : MonoBehaviour
	{
		[SerializeField]
		private GameObject _onGameObject;

		[SerializeField]
		private GameObject _offGameObject;

		[HideInInspector]
		private CameraFXState _cameraFXState;

		public CameraFXState CameraFXState
		{
			get
			{
				return CameraFXState.On;
			}
			set
			{
			}
		}

		protected virtual void Start()
		{
		}
	}
}
