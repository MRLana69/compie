using UnityEngine;

public class CharacterRig : MonoBehaviour
{
	[SerializeField]
	private string modelName;

	[SerializeField]
	private string outfitModelName;

	[SerializeField]
	private string headModelName;

	[SerializeField]
	private string meshSuperSneakerName;

	[SerializeField]
	private string doubleJumpersName;

	[SerializeField]
	private string rocketSkatesName;

	[SerializeField]
	private string spineTransformName;

	[SerializeField]
	private string rightShoulderTransformName;

	[SerializeField]
	private string attachPoint1Name;

	[SerializeField]
	private string attachPoint2Name;

	[SerializeField]
	private string attachPoint3Name;

	[SerializeField]
	private string attachPoint4Name;

	[SerializeField]
	private string attachPoint5Name;

	[SerializeField]
	private string attachPoint6Name;

	[SerializeField]
	private string attachPoint7Name;

	[SerializeField]
	private string attachPoint8Name;

	[SerializeField]
	private string attachPoint9Name;

	[SerializeField]
	private string hipName;

	[SerializeField]
	private string leftFootName;

	[SerializeField]
	private string rightFootName;

	[SerializeField]
	private string headJointName;

	[SerializeField]
	private string rightHandName;

	[SerializeField]
	private string eyeFocusPointOriginName;

	[SerializeField]
	private string eyeFocusPointTargetName;

	[SerializeField]
	private string eyeSwitchName;

	[SerializeField]
	private string blendShapeControllerName;

	[SerializeField]
	private Material powerupMaterial;

	[OptionalField]
	private Animation characterAnimation;

	[OptionalField]
	private AvatarAnimations avatarAnimations;

	[OptionalField]
	private CharacterCustomization characterCustomization;

	[OptionalField]
	private SkinnedMeshRenderer model;

	[OptionalField]
	private SkinnedMeshRenderer outfitModel;

	[OptionalField]
	private SkinnedMeshRenderer headModel;

	[OptionalField]
	private SkinnedMeshRenderer meshSuperSneaker;

	[OptionalField]
	private SkinnedMeshRenderer doubleJumpers;

	[OptionalField]
	private SkinnedMeshRenderer rocketSkates;

	[OptionalField]
	private Transform spineTransform;

	[OptionalField]
	private Transform rightShoulderTransform;

	[OptionalField]
	private Transform attachPoint1;

	[OptionalField]
	private Transform attachPoint2;

	[OptionalField]
	private Transform attachPoint3;

	[OptionalField]
	private Transform attachPoint4;

	[OptionalField]
	private Transform attachPoint5;

	[OptionalField]
	private Transform attachPoint6;

	[OptionalField]
	private Transform attachPoint7;

	[OptionalField]
	private Transform attachPoint8;

	[OptionalField]
	private Transform attachPoint9;

	[OptionalField]
	private Transform hip;

	[OptionalField]
	private Transform leftFoot;

	[OptionalField]
	private Transform rightFoot;

	[OptionalField]
	private Transform headJoint;

	[OptionalField]
	private Transform rightHand;

	[OptionalField]
	private Transform eyeFocusTarget;

	[OptionalField]
	private Transform eyeFocusOrigin;

	[OptionalField]
	private Transform eyeSwitch;

	[OptionalField]
	private Transform blendShapeController;

	public Animation CharacterAnimation => null;

	public AvatarAnimations AvatarAnimations => null;

	public CharacterCustomization CharacterCustomization => null;

	public SkinnedMeshRenderer Model => null;

	public SkinnedMeshRenderer OutfitModel => null;

	public SkinnedMeshRenderer HeadModel => null;

	public SkinnedMeshRenderer MeshSuperSneaker => null;

	public SkinnedMeshRenderer DoubleJumpers => null;

	public SkinnedMeshRenderer RocketSkates => null;

	public Transform SpineTransform => null;

	public Transform ShoulderTransform => null;

	public Transform AttachPoint1 => null;

	public Transform AttachPoint2 => null;

	public Transform AttachPoint3 => null;

	public Transform AttachPoint4 => null;

	public Transform AttachPoint5 => null;

	public Transform AttachPoint6 => null;

	public Transform AttachPoint7 => null;

	public Transform AttachPoint8 => null;

	public Transform AttachPoint9 => null;

	public Transform Hip => null;

	public Transform LeftFoot => null;

	public Transform RightFoot => null;

	public Transform HeadJoint => null;

	public Transform RightHand => null;

	public Transform EyeFocusTarget => null;

	public Transform EyeFocusOrigin => null;

	public Transform EyeSwitch => null;

	public Transform BlendShapeController => null;

	private void Awake()
	{
	}
}
