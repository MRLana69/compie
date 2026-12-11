using UnityEngine;

public class AvatarEyeAnimation : MonoBehaviour
{
	[SerializeField]
	private float blinkTime;

	[SerializeField]
	private float blinkWaitTimeMax;

	[SerializeField]
	private float blinkWaitTimeMin;

	[SerializeField]
	private float shiftEyeHorizontalLimit;

	[SerializeField]
	private float shiftEyeVerticalLimit;

	[SerializeField]
	private float shiftEyeHorizontalMultiplier;

	[SerializeField]
	private float shiftEyeVerticalMultiplier;

	[SerializeField]
	private Transform headboneTransform;

	[SerializeField]
	private GameObject testTargetPoint;

	[SerializeField]
	private Vector2 maxLookOffset;

	[SerializeField]
	private GameObject targetPosition;

	[SerializeField]
	private Vector3 popupMenuFocusPointOffset;

	[SerializeField]
	private Vector3 characterMenuFocusPointOffset;

	[SerializeField]
	private Vector3 boardMenuFocusPointOffset;

	[SerializeField]
	private Vector3 duelsScreenFocusPointOffset;

	[SerializeField]
	private float timeToMoveFocus;

	[SerializeField]
	private float timeBetweenFocusShiftMax;

	[SerializeField]
	private float timeBetweenFocusShiftMin;

	[SerializeField]
	private bool animate;

	private SkinnedMeshRenderer _headMesh;

	private Transform _eyeFocusOrigin;

	private Transform _eyeFocusTarget;

	private Transform _eyeSwitch;

	private Transform _blendshapeController;

	private GameObject _duelsScreensPrefab;

	private float blinkWaitEndTime;

	private float blinkEndTime;

	private float currentHorizontalLimit;

	private float currentVerticalLimit;

	private Vector3 toprunFocusPointOffset;

	private Vector3 originalPosition;

	private Vector3 originalRotation;

	private Vector3 newTargetPosition;

	private Vector3 lookToCamera;

	private Vector2 offsetVector;

	private float endTimeToShift;

	private bool useFocuPoint;

	private bool shiftToFocusBlink;

	private int _eyeMaterialID;

	private bool IsEyeControlledByAnimation => false;

	public void Initialize(GameObject eyeFocus, Transform headJoint, Transform eyeSwitch, Transform eyeFocusOrigin, Transform eyeFocusTarget, Transform blendshapeController, SkinnedMeshRenderer headMesh, int eyeMaterialID)
	{
	}

	public void DuelsScreenAnimateEyes(GameObject root, Vector3 offset)
	{
	}

	public void AnimateEyes(UIModelController.ModelScreen modelScreen)
	{
	}

	public void StopAnimatingEyes()
	{
	}

	private void ForceBlink()
	{
	}

	private void UpdateEyeBlinking()
	{
	}

	private Vector3 GetFocusPoint()
	{
		return default;
	}

	private void ShiftFocusPoint(Vector3 focusPoint)
	{
	}

	private void ResetEyes()
	{
	}

	private void UpdateGetNewFocusPoint()
	{
	}

	private void UpdateAnimatedEyes()
	{
	}

	private void AnimateEyes()
	{
	}

	private void Update()
	{
	}
}
