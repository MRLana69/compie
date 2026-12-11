using System.Collections.Generic;
using UnityEngine;

public class CharacterModel : MonoBehaviour
{
	[SerializeField]
	private GameObject _rigPrefab;

	[SerializeField]
	private GameObject ShadowPrefab;

	[SerializeField]
	private GameObject rigController;

	[SerializeField]
	private GameObject focusPoint;

	[SerializeField]
	private GameObject charaterAssetFactoryPrefab;

	[SerializeField]
	private TopRunIdleAnimation topRunIdleAnimation;

	[SerializeField]
	private GameObject _shadowPrefab;

	private GameObject currentHoverboard;

	[SerializeField]
	private GameObject _rigController;

	[SerializeField]
	private GameObject _focusPoint;

	[SerializeField]
	private GameObject _sprayCanPrefab;

	[SerializeField]
	private GameObject _coinMagnetPrefab;

	[SerializeField]
	private GameObject _jetpackPrefab;

	[SerializeField]
	private GameObject _pogostickPrefab;

	private Renderer currentHoverboadBasemodel;

	private List<Renderer> currentCustomBoardModelsRenderes;

	[SerializeField]
	private TopRunIdleAnimation _topRunIdleAnimation;

	[OptionalField]
	private GameObject _sprayCanModel;

	[OptionalField]
	private MeshRenderer _meshCoinMagnet;

	[OptionalField]
	private MeshRenderer _meshJetpack;

	[OptionalField]
	private MeshRenderer _meshPogostick;

	[OptionalField]
	private Transform _jetpackCloudPositionL;

	[OptionalField]
	private Transform _jetpackCloudPositionR;

	[OptionalField]
	private Transform[] _jetpackThrusters;

	[OptionalField]
	private Transform _attachPoint1;

	[OptionalField]
	private Transform _attachPoint2;

	[OptionalField]
	private Transform _attachPoint3;

	[OptionalField]
	private Transform _attachPoint4;

	[OptionalField]
	private Transform _attachPoint5;

	[OptionalField]
	private Transform _attachPoint6;

	[OptionalField]
	private Transform _attachPoint7;

	[OptionalField]
	private Transform _attachPoint8;

	[OptionalField]
	private Transform _attachPoint9;

	[OptionalField]
	private SkinnedMeshRenderer _model;

	[OptionalField]
	private SkinnedMeshRenderer _outfitModel;

	[OptionalField]
	private SkinnedMeshRenderer _headModel;

	[OptionalField]
	private SkinnedMeshRenderer _meshSuperSneaker;

	[OptionalField]
	private SkinnedMeshRenderer _doubleJumpers;

	[OptionalField]
	private SkinnedMeshRenderer _rocketSkates;

	[OptionalField]
	private Animation _characterAnimation;

	[OptionalField]
	private Transform _spineTransform;

	[OptionalField]
	private Transform _shoulderTransform;

	[OptionalField]
	private Transform _hip;

	[OptionalField]
	private Transform _leftFoot;

	[OptionalField]
	private Transform _rightFoot;

	[OptionalField]
	private Transform _headJoint;

	[OptionalField]
	private Transform _rightHand;

	private CharacterAssetsBundle _currentModelBundle;

	private MeshRenderer _meshBlobShadow;

	private GameObject _currentHoverboard;

	private List<GameObject> _currentCustomBoardModels;

	private List<Renderer> _currentCustomBoardModelsRenderes;

	private Dictionary<string, SkinnedMeshRenderer> _modelLookupTable;

	private string[] _modelNames;

	private CharacterAssetFactory _charaterAssetFactory;

	private AvatarEyeAnimation _animEye;

	private AvatarAnimations _anim;

	private CharacterRig _characterRig;

	private bool _isVisibleShadow;

	public Renderer CurrentHoverboadBasemodel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<Renderer> CurrentHoverboardModelsRenderes
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsVisibleShadow
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CharacterRig CharacterRig => null;

	public MeshRenderer MeshBlobShadow => null;

	public GameObject CurrentHoverboard => null;

	public List<GameObject> CurrentCustomBoardModels => null;

	public List<Renderer> CurrentCustomBoardModelsRenderes => null;

	public GameObject SprayCanModel => null;

	public MeshRenderer MeshCoinMagnet => null;

	public MeshRenderer MeshJetpack => null;

	public MeshRenderer MeshPogostick => null;

	public Transform JetpackCloudPositionL => null;

	public Transform JetpackCloudPositionR => null;

	public Transform[] JetpackThrusters => null;

	public Transform AttachPoint1 => null;

	public Transform AttachPoint2 => null;

	public Transform AttachPoint3 => null;

	public Transform AttachPoint4 => null;

	public Transform AttachPoint5 => null;

	public Transform AttachPoint6 => null;

	public Transform AttachPoint7 => null;

	public Transform AttachPoint8 => null;

	public Transform AttachPoint9 => null;

	public SkinnedMeshRenderer Model => null;

	public SkinnedMeshRenderer OutfitModel => null;

	public SkinnedMeshRenderer HeadModel => null;

	public SkinnedMeshRenderer MeshSuperSneaker => null;

	public SkinnedMeshRenderer DoubleJumpers => null;

	public SkinnedMeshRenderer RocketSkates => null;

	public Animation CharacterAnimation => null;

	public Transform SpineTransform => null;

	public Transform ShoulderTransform => null;

	public Transform Hip => null;

	public Transform LeftFoot => null;

	public Transform RightFoot => null;

	public Transform HeadJoint => null;

	public Transform RightHand => null;

	public TopRunIdleAnimation TopRunIdleAnimation => null;

	private void Awake()
	{
	}

	private void BuildRig()
	{
	}

	public void InitializeCharacter()
	{
	}

	public void RecreateCharacter()
	{
	}

	public void ChangeCharacterModel(string name, int outfitIndex, bool useSpecialAsset, bool deleteSpecialAsset)
	{
	}

	public void SetCharacterModel(string name, int outfitIndex, bool useSpecialAsset, bool deleteSpecialAsset)
	{
	}

	private void SetupModel(CharacterAssetsBundle characterAssetBundle, string name, int outfitIndex, bool useSpecialAsset, bool deleteSpecialAsset)
	{
	}

	private GameObject GetSprayCanModel()
	{
		return null;
	}

	private MeshRenderer GetCoinMagnet()
	{
		return null;
	}

	private MeshRenderer GetJetpack()
	{
		return null;
	}

	private MeshRenderer GetPogostick()
	{
		return null;
	}

	public GameObject GetHoverboardGameObject()
	{
		return null;
	}

	public HoverboardBundle AddEquippedHoverboard()
	{
		return null;
	}

	public GameObject SetNewHoverboard(GameObject root, GameObject newBoard, string boardName)
	{
		return null;
	}

	public HoverboardBundle AddRandomHoverboard()
	{
		return null;
	}

	public HoverboardBundle AddHoverboard(string name, bool isMenu)
	{
		return null;
	}

	public Renderer AddCustomHoverboardModel(GameObject modelPrefab, bool isMenu, Transform parent)
	{
		return null;
	}

	public void RemoveCurrentHoverboard()
	{
	}

	private void SetupBoard(HoverboardBundle board, bool isMenu)
	{
	}

	public void AddCustomHoverboardVanityMenuFX(GameObject modelPrefab, Transform parent)
	{
	}

	public void DeleteBoardModels()
	{
	}

	public void HideAllPowerups()
	{
	}

	public void HideBlobShadow()
	{
	}

	public void ShowCurrentHoverboard()
	{
	}

	public void HideCurrentHoverboard()
	{
	}

	public void StartEyeAnimations(UIModelController.ModelScreen modelScreen)
	{
	}

	public void StopEyeAnimations()
	{
	}

	public void StartIdleAnimations(UIModelController.ModelScreen modelScreen)
	{
	}

	public void StartIdlePopupAnimations()
	{
	}

	public void StartCustomAnimation(UIModelController.ModelScreen modelScreen, bool useUnscaledTime, params AnimationClip[] clips)
	{
	}

	public void StopIdleAnimations()
	{
	}

	public void PauseIdleAnimations()
	{
	}

	public void ResumeIdleAnimations()
	{
	}

	private void CheckForCharactersToBeInSyncWithStaticData()
	{
	}

	private void OnDestroy()
	{
	}
}
