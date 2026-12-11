using SYBO.Common;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class MainCharacterSystem : ScriptableObjectSystem
	{
		private CharacterInfo _characterInfo;

		private CameraController _cameraController;

		private CameraRigController _cameraRigController;

		public CharacterInfo MainCharacter => null;

		public CameraController MainCamera => null;

		public CameraRigController MainCameraRig => null;
	}
}
