using System;
using System.Collections;
using System.Collections.Generic;
using Info;
using UnityEngine;

public class HoverboardModelPreviewFactory : MonoBehaviour
{
	[Serializable]
	public class HoverboardModelSetup
	{
		public string name;

		public Vector3 eulerAngles;

		public float menuYPosition;

		public AnimationClip clipHangtime;

		public AnimationClip clipRun;
	}

	[SerializeField]
	private HoverboardModelSetup[] hoverboards;

	[SerializeField]
	private AnimationClip jumperSignature;

	[SerializeField]
	private AnimationClip speederSignature;

	[SerializeField]
	private AnimationClip doublejumperSignature;

	[SerializeField]
	private AnimationClip lowriderSignature;

	[SerializeField]
	private AnimationClip lowriderRunIdle;

	[SerializeField]
	private AnimationClip teleporterSignature;

	[SerializeField]
	private AnimationClip gliderSignature;

	[SerializeField]
	private AnimationClip vanitySignature;

	public Action OnOpenGlider;

	public Action OnCloseGlider;

	public Action OnSpeederStart;

	public Action OnSpeederEnd;

	public Action OnJump;

	private Dictionary<string, HoverboardModelSetup> name2board;

	private string currentIdleClip;

	[SerializeField]
	private GameObject teleboardWarpPrefab;

	[SerializeField]
	private Material teleboardFXMaterial;

	private GameObject teleboardWarp;

	private ATeleboardMenuEffect _teleboardMenuEffect;

	private AnimationState teleboardAnimation;

	private Vector3 teleboardWarpPosition;

	private GliderAnimation gliderAnimation;

	private readonly int id_Teleboard;

	private readonly int id_Glider;

	private Animator animator;

	private Vector3 intialScale;

	private Transform root;

	private Material cachedModelMaterial;

	private Material cachedCustomizationMaterial;

	private Material[] cachedHeadMaterials;

	private Renderer cachedHoverboardBaseModelRenderer;

	private Material cachedHoverboardMaterial;

	private Material cachedSupersneakersMaterial;

	private Material cachedDoubleJumperMaterial;

	private Material[] cachedCustomHoverboardModelMaterials;

	private HoverboardBundle hoverboardBundle;

	private CharacterModel characterModel;

	private bool cachedCustomizationState;

	private bool teleportFxActive;

	private static HoverboardModelPreviewFactory instance;

	public static HoverboardModelPreviewFactory Instance => null;

	public void Awake()
	{
	}

	private void UIScreenController_OnApplicationResumed()
	{
	}

	private void HandleOnPopupShown(string popupName)
	{
	}

	private void HandleOnNavigateToScreen(string obj)
	{
	}

	public GameObject GetHoverboardModelPreview(string name, Boards.BoardId boardId)
	{
		return null;
	}

	public Quaternion GetHoverboardDefaultRotation(string name)
	{
		return default;
	}

	private CharacterModel FindCharacterModel(GameObject characterAnimation)
	{
		return null;
	}

	public void ChangeHoverboard(Boards.BoardId boardId, GameObject hoverboardGO, Animation characterAnimation, bool willUpdateAnimation, bool willAllowSignatureAnimation, Hoverboard.BoardAbility boardAbility)
	{
	}

	private void AddCustomModelsAndFX(HoverboardBundle.CustomSet[] customSets, int customSetIndex, Transform hoverboardRoot)
	{
	}

	public void PlaySignatureMove(HoverboardBundle.CustomSet set, Animation characterAnimation, bool useLowrider)
	{
	}

	private IEnumerator JumpDelayedEvent(float delay)
	{
		return null;
	}

	private IEnumerator SpeederEvents(float waitTime)
	{
		return null;
	}

	private void CachMaterials()
	{
	}

	private void TeleboardStart(float duration)
	{
	}

	private IEnumerator TeleportFXStartScale(float duration)
	{
		return null;
	}

	private void TeleboardEnd(float duration)
	{
	}

	private IEnumerator TeleboardEndTimer(float duration)
	{
		return null;
	}

	public void ResetTeleportFX()
	{
	}

	private void SetEnabledWithinCurrentCustomHoverboardModels(bool isEnabled)
	{
	}

	private void OpenGlider()
	{
	}

	private void CloseGlider()
	{
	}

	public void ResetAnimator()
	{
	}

	private void OnDestroy()
	{
	}
}
