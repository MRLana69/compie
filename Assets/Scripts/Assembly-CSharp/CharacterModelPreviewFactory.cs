using System;
using SYBO.Subway.Info;
using UnityEngine;

public class CharacterModelPreviewFactory : MonoBehaviour
{
	[Serializable]
	public class ModelSetupObject
	{
		public AnimationClip ScrollbarPose;

		public AnimationClip ScrollbarHeadPose;

		public AnimationClip EventScreenPose;

		public AnimationClip NameEventScreenIdle;

		public GameObject model;

		public bool UseCustomEventScreenIdle;
	}

	[SerializeField]
	private GameObject characterModelPreviewPrefab;

	[SerializeField]
	private CharacterAssetFactory characterAssetFactory;

	[SerializeField]
	private AnimationClip facebookIdle;

	[SerializeField]
	private AnimationClip defaultEventScreenPose;

	[SerializeField]
	private AnimationClip defaultEnventScreenIdle;

	[SerializeField]
	private Shader eventScreenShader;

	[SerializeField]
	private Shader eventScreenOutfitShader;

	[SerializeField]
	private float _nameEventScreenCharacterFadeFactor;

	[SerializeField]
	private float _nameEventScreenShadowFadeFactor;

	private SkinnedMeshRenderer headMesh;

	private static CharacterModelPreviewFactory instance;

	public static CharacterModelPreviewFactory Instance => null;

	public void GetCharacterModelPreview(string name, int version, Action<GameObject> onSuccess, bool asynchronous)
	{
	}

	public void GetEventPopupModel(string name, int version, bool useSpecialAsset, Action<GameObject> onSuccess)
	{
	}

	public void GetCharacterWordEventScreenModel(string name, int version, Action<CharacterScreenController> onSuccess)
	{
	}

	public void GetSimpleScreenModel(Characters.CharacterId charId, int themeIndex, Action<CharacterScreenController> onSuccess)
	{
	}

	public void BuildCharacter(string name, int version, bool useSpecialAsset, bool useAnimatedEyes, bool forceLOD0, Action<ModelSetupObject> onSucess, bool asynchronous = false)
	{
	}

	private void OnDestroy()
	{
	}
}
