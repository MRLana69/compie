using SYBO.Subway.Info;
using UnityEngine;

namespace UI.ModelCamera
{
	public class ModelScreenData
	{
		private Transform _modelTranform;

		private GameObject _modelGo;

		public CharacterModel characterModel { get; private set; }

		public Camera camera { get; private set; }

		public Characters.CharacterId characterId { get; set; }

		public int themeVersion { get; set; }

		public Transform modelTranform => null;

		public GameObject modelGo => null;

		public Transform cameraTransform => null;

		public bool isModelActive => false;

		public bool isCameraActive => false;

		public int cameraLayer => 0;

		public ModelScreenData(GameObject modelGo, Camera camera, Characters.CharacterId characterId, int themeVersion)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		public void UpdateCharacterDataIfNeeded(Characters.CharacterId charId, int currentlySelectedThemeVersion)
		{
		}
	}
}
